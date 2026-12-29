using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007E8")]
internal delegate void OnLinkAccountCallbackInternal(ref LinkAccountCallbackInfoInternal data);
