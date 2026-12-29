using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out LogMessage other)
	{
		other.Message__BackingField = null;
		other.Level__BackingField = LogLevel.Off;
		other.Category__BackingField = null;
		Helper.Get(m_Category, out Utf8String to);
		other.Category__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Message, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		_ = m_Level;
	}
}
