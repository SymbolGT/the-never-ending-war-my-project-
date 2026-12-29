using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000137")]
internal delegate void OnDestroySessionCallbackInternal(ref DestroySessionCallbackInfoInternal data);
