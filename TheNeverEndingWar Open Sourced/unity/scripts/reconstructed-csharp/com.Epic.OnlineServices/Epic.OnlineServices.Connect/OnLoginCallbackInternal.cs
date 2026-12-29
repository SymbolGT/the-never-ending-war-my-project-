using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20006C3")]
internal delegate void OnLoginCallbackInternal(ref LoginCallbackInfoInternal data);
