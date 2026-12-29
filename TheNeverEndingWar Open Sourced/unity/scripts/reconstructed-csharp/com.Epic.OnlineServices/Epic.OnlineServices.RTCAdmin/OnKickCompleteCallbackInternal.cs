using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002AF")]
internal delegate void OnKickCompleteCallbackInternal(ref KickCompleteCallbackInfoInternal data);
