using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200015E")]
internal delegate void OnStartSessionCallbackInternal(ref StartSessionCallbackInfoInternal data);
