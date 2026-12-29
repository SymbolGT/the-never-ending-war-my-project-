using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002DD")]
internal delegate void OnDisconnectedCallbackInternal(ref DisconnectedCallbackInfoInternal data);
