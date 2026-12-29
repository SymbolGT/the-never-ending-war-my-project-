using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002E9")]
internal delegate void OnRoomBeforeJoinCallbackInternal(ref RoomBeforeJoinCallbackInfoInternal data);
