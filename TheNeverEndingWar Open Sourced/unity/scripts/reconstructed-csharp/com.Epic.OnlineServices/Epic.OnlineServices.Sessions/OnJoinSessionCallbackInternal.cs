using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000140")]
internal delegate void OnJoinSessionCallbackInternal(ref JoinSessionCallbackInfoInternal data);
