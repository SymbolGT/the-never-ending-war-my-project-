using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20006C0")]
internal delegate void OnLinkAccountCallbackInternal(ref LinkAccountCallbackInfoInternal data);
