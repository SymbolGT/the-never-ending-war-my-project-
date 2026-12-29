using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007F1")]
internal delegate void OnLogoutCallbackInternal(ref LogoutCallbackInfoInternal data);
