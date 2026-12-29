using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002B2")]
internal delegate void OnQueryJoinRoomTokenCompleteCallbackInternal(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data);
