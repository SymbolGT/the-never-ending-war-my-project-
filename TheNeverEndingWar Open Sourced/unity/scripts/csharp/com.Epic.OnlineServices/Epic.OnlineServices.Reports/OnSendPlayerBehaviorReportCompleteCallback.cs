using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001DE")]
public delegate void OnSendPlayerBehaviorReportCompleteCallback(ref SendPlayerBehaviorReportCompleteCallbackInfo data);
