using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20002DA")]
internal delegate void OnBlockParticipantCallbackInternal(ref BlockParticipantCallbackInfoInternal data);
