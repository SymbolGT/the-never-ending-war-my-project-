using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002E0")]
internal delegate void OnJoinRoomCallbackInternal(ref JoinRoomCallbackInfoInternal data);
