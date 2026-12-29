using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E2")]
public sealed class ReportsInterface : Handle
{
	[Token(Token = "0x4000605")]
	public const int REPORTCONTEXT_MAX_LENGTH = 4096;

	[Token(Token = "0x4000606")]
	public const int REPORTMESSAGE_MAX_LENGTH = 512;

	[Token(Token = "0x4000607")]
	public const int SENDPLAYERBEHAVIORREPORT_API_LATEST = 2;

	[Token(Token = "0x60009A1")]
	[Address(RVA = "0x1B626E8", Offset = "0x1B5E6E8", Length = "0x8")]
	public ReportsInterface()
	{
	}

	[Token(Token = "0x60009A2")]
	[Address(RVA = "0x1B626F0", Offset = "0x1B5E6F0", Length = "0x8")]
	public ReportsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60009A3")]
	[Address(RVA = "0x1B626F8", Offset = "0x1B5E6F8", Length = "0x184")]
	public void SendPlayerBehaviorReport(ref SendPlayerBehaviorReportOptions options, object clientData, OnSendPlayerBehaviorReportCompleteCallback completionDelegate)
	{
	}
}
