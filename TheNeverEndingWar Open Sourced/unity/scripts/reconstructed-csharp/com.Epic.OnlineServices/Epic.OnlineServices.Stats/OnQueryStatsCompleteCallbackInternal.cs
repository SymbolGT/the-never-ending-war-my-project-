using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Stats;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20000F0")]
internal delegate void OnQueryStatsCompleteCallbackInternal(ref OnQueryStatsCompleteCallbackInfoInternal data);
