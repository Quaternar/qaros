#pragma once

// What every async method takes: a completion token last, and CallOptions.
//
// - qaros::UseFuture (the default) -> std::future<qaros::Result<V>>
// - any callable f(Result<V>)      -> called on the library thread
//
// Init structs are read when the C call starts. Cancel through
// CallOptions::Cancel.

#include <qar_streaming_cpp/Status.hpp>

#include <functional>
#include <string_view>

namespace qaros
{

struct UseFutureT
{
	explicit UseFutureT() = default;
};

inline constexpr UseFutureT UseFuture{};

struct Progress
{
	ActionSeverity Severity;
	float Percent;
	/// Valid only during the progress call.
	std::string_view Message;
};

/// Runs on the library thread (async) or the calling thread (blocking), never
/// after the result.
using ProgressHandler = std::function<void(const Progress&)>;

/// Optional inputs of a call that can be cancelled or reports progress.
struct CallOptions
{
	/// Not owned. Cancelling it fails the call with a cancellation status.
	CancelTokenHandle* Cancel = nullptr;
	/// Ignored by calls without progress.
	ProgressHandler OnProgress = {};
};

} // namespace qaros
