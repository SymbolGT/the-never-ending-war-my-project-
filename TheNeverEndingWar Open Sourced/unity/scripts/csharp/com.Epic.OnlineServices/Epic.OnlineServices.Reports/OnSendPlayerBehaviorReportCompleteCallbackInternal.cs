using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20001DF")]
internal delegate void OnSendPlayerBehaviorReportCompleteCallbackInternal(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data);
