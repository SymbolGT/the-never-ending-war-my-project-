using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003D1")]
internal struct LogMessageInternal : IGettable<LogMessage>
{
	[Token(Token = "0x4000B0A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_Category;

	[Token(Token = "0x4000B0B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Message;

	[Token(Token = "0x4000B0C")]
	[FieldOffset(Offset = "0x10")]
	private LogLevel m_Level;

	[Token(Token = "0x6001140")]
	[Address(RVA = "0x1B83814", Offset = "0x1B7F814", Length = "0xC0")]
	public void Get(out LogMessage other)
	{
		other = default;
	}
}
