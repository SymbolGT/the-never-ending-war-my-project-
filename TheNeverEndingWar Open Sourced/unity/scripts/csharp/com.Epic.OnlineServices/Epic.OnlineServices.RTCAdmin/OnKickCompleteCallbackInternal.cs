using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002AF")]
internal delegate void OnKickCompleteCallbackInternal(ref KickCompleteCallbackInfoInternal data);
