using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200013A")]
internal delegate void OnEndSessionCallbackInternal(ref EndSessionCallbackInfoInternal data);
