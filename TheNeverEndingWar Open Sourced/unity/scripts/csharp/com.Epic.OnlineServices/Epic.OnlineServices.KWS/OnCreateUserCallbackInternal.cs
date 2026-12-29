using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000525")]
internal delegate void OnCreateUserCallbackInternal(ref CreateUserCallbackInfoInternal data);
