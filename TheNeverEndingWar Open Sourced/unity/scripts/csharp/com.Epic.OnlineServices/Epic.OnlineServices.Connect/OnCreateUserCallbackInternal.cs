using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20006BA")]
internal delegate void OnCreateUserCallbackInternal(ref CreateUserCallbackInfoInternal data);
