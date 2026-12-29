using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007F1")]
internal delegate void OnLogoutCallbackInternal(ref LogoutCallbackInfoInternal data);
