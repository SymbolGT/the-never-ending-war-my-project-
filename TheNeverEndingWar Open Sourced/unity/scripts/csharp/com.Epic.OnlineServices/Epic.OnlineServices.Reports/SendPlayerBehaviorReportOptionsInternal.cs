using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E6")]
internal struct SendPlayerBehaviorReportOptionsInternal : ISettable<SendPlayerBehaviorReportOptions>, IDisposable
{
	[Token(Token = "0x4000611")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000612")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ReporterUserId;

	[Token(Token = "0x4000613")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReportedUserId;

	[Token(Token = "0x4000614")]
	[FieldOffset(Offset = "0x18")]
	private PlayerReportsCategory m_Category;

	[Token(Token = "0x4000615")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Message;

	[Token(Token = "0x4000616")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Context;

	[Token(Token = "0x60009B6")]
	[Address(RVA = "0x1B6287C", Offset = "0x1B5E87C", Length = "0xB4")]
	public void Set(ref SendPlayerBehaviorReportOptions other)
	{
	}

	[Token(Token = "0x60009B7")]
	[Address(RVA = "0x1B62A60", Offset = "0x1B5EA60", Length = "0x7C")]
	public void Dispose()
	{
	}
}
