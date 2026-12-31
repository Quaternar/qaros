#pragma once

// Turns a one-shot `qar_*_async` C call into a C++ completion (see Async.hpp
// for the tokens). Internal to this library.
//
// Relies on the C contract of every async call: when it returns an error the
// callback never fires, when it returns success the callback fires exactly
// once (also on cancellation), and progress never fires after the result.

#include <qar_streaming_cpp/Async.hpp>
#include <qar_streaming_cpp/CancelToken.hpp>

#include <functional>
#include <future>
#include <memory>
#include <string_view>
#include <type_traits>
#include <utility>

namespace qaros
{

namespace detail
{

inline Progress
MakeProgress(QarActionSeverity severity, float percent, const char* message) noexcept
{
	const std::string_view text = message == nullptr ? std::string_view() : message;
	return Progress{ FromNative(severity), percent, text };
}

/// Progress of a blocking C call: `progress_state` is the ProgressHandler.
inline void
OnBlockingProgress(
	QarActionSeverity severity, float percent, const char* message, void* progress_state
) noexcept
{
	(*static_cast<const ProgressHandler*>(progress_state))(
		MakeProgress(severity, percent, message)
	);
}

inline qar_progress_callback_t
BlockingProgressCallback(const CallOptions& options) noexcept
{
	return options.OnProgress ? &OnBlockingProgress : nullptr;
}

inline void*
BlockingProgressState(const CallOptions& options) noexcept
{
	return options.OnProgress ? const_cast<ProgressHandler*>(&options.OnProgress) : nullptr;
}

/// What a C async call gets as `user_state`. Complete() consumes it.
/// `Context` keeps what the result refers to alive (e.g. the session of a
/// render sender being created).
template<typename V>
class Completion
{
public:
	Completion(ProgressHandler progress, std::shared_ptr<void> context)
		: m_progress(std::move(progress))
		, m_context(std::move(context))
	{
	}

	virtual ~Completion() = default;

	virtual void Complete(Result<V> result) noexcept = 0;

	void ReportProgress(const Progress& progress) const
	{
		if(m_progress)
		{
			m_progress(progress);
		}
	}

	template<typename T>
	[[nodiscard]]
	std::shared_ptr<T> Context() const noexcept
	{
		return std::static_pointer_cast<T>(m_context);
	}

private:
	ProgressHandler m_progress;
	std::shared_ptr<void> m_context;
};

template<typename V>
Completion<V>*
AsCompletion(void* user_state) noexcept
{
	return static_cast<Completion<V>*>(user_state);
}

template<typename V>
void
Finish(void* user_state, Result<V> result) noexcept
{
	AsCompletion<V>(user_state)->Complete(std::move(result));
}

template<typename V>
void
OnAsyncProgress(
	QarActionSeverity severity, float percent, const char* message, void* user_state
) noexcept
{
	AsCompletion<V>(user_state)->ReportProgress(MakeProgress(severity, percent, message));
}

/// The C progress callback of an async call completing with V, or none.
template<typename V>
qar_progress_callback_t
AsyncProgressCallback(const CallOptions& options) noexcept
{
	return options.OnProgress ? &OnAsyncProgress<V> : nullptr;
}

template<typename V, typename Handler>
class HandlerCompletion final : public Completion<V>
{
public:
	HandlerCompletion(Handler handler, ProgressHandler progress, std::shared_ptr<void> context)
		: Completion<V>(std::move(progress), std::move(context))
		, m_handler(std::move(handler))
	{
	}

	void Complete(Result<V> result) noexcept override
	{
		const std::unique_ptr<HandlerCompletion> self(this);
		m_handler(std::move(result));
	}

private:
	Handler m_handler;
};

/// `start(user_state, cancel)` makes the C call. A synchronous failure is
/// delivered to `handler` before this returns.
template<typename V, typename Start, typename Handler>
void
StartWithHandler(
	Start& start, CallOptions options, std::shared_ptr<void> context, Handler&& handler
) noexcept
{
	using State = HandlerCompletion<V, std::decay_t<Handler>>;
	auto state = std::make_unique<State>(
		std::forward<Handler>(handler), std::move(options.OnProgress), std::move(context)
	);
	const Status started(start(static_cast<Completion<V>*>(state.get()), options.Cancel));
	State* owned = state.release();
	if(!started.Ok())
	{
		owned->Complete(Result<V>(started));
	}
}

template<typename V>
struct PromiseSetter
{
	std::promise<Result<V>> Promise;
	void operator()(Result<V> result) { Promise.set_value(std::move(result)); }
};

template<typename V, typename Start>
std::future<Result<V>>
StartWithFuture(Start& start, CallOptions options, std::shared_ptr<void> context) noexcept
{
	PromiseSetter<V> setter;
	std::future<Result<V>> future = setter.Promise.get_future();
	StartWithHandler<V>(start, std::move(options), std::move(context), std::move(setter));
	return future;
}

/// Dispatches on the completion token. `start(Completion<V>*, CancelTokenHandle*)`
/// makes the C call with the given user_state and token.
template<typename V, typename Start, typename Token>
auto
Initiate(Start start, CallOptions options, std::shared_ptr<void> context, Token&& token) noexcept
{
	if constexpr(std::is_same_v<std::decay_t<Token>, UseFutureT>)
	{
		return StartWithFuture<V>(start, std::move(options), std::move(context));
	}
	else
	{
		static_assert(
			std::is_invocable_v<std::decay_t<Token>&, Result<V>>,
			"completion must be qaros::UseFuture or callable with qaros::Result<V>"
		);
		StartWithHandler<V>(
			start, std::move(options), std::move(context), std::forward<Token>(token)
		);
	}
}

} // namespace detail

} // namespace qaros
