using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000090")]
internal delegate void OnShowReportPlayerCallbackInternal(ref OnShowReportPlayerCallbackInfoInternal data);
