using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Logging;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20003D3")]
internal delegate void LogMessageFuncInternal(ref LogMessageInternal message);
