#pragma once

// Header-only C++ helpers over the QAROS C API (qar_streaming.h).
//
// - C++17 or newer.
// - Works with both ways of consuming the C API (static link, or
//   QAR_ENABLE_DYNAMIC_LOADING): it only calls the qar_* functions of the header.

#if defined(_MSVC_LANG)
#define QAR_STREAMING_CPP_CPLUSPLUS _MSVC_LANG
#else
#define QAR_STREAMING_CPP_CPLUSPLUS __cplusplus
#endif

#if QAR_STREAMING_CPP_CPLUSPLUS < 201703L
#error "qar_streaming_cpp requires C++17 or newer"
#endif

// Override to include the C API from somewhere else (e.g. the split v0 headers).
#ifdef QAR_STREAMING_CPP_C_HEADER
#include QAR_STREAMING_CPP_C_HEADER
#else
#include <qar_streaming.h>
#endif
