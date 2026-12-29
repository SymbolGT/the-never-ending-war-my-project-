using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007E2")]
internal delegate void OnCancelLoginCallbackInternal(ref CancelLoginCallbackInfoInternal data);
