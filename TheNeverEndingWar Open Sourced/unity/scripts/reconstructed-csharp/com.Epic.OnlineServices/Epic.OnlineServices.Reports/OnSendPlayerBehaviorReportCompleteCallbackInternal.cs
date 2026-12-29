using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Reports;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20001DF")]
internal delegate void OnSendPlayerBehaviorReportCompleteCallbackInternal(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data);
