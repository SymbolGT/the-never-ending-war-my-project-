using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007EB")]
internal delegate void OnLoginCallbackInternal(ref LoginCallbackInfoInternal data);
