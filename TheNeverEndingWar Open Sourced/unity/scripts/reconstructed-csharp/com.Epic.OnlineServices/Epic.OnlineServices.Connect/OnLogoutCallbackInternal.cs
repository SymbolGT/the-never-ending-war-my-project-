using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20006C9")]
internal delegate void OnLogoutCallbackInternal(ref LogoutCallbackInfoInternal data);
