using System.Runtime.InteropServices;

namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000525")]
internal delegate void OnCreateUserCallbackInternal(ref CreateUserCallbackInfoInternal data);
