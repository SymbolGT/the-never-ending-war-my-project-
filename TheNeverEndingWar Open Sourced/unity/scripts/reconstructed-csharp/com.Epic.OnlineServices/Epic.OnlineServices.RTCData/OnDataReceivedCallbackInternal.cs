using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCData;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20001EE")]
internal delegate void OnDataReceivedCallbackInternal(ref DataReceivedCallbackInfoInternal data);
