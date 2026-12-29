using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20006BA")]
internal delegate void OnCreateUserCallbackInternal(ref CreateUserCallbackInfoInternal data);
