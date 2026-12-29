using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002EF")]
internal struct OptionInternal : IGettable<Option>
{
	[Token(Token = "0x400088E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400088F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000890")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Value;

	[Token(Token = "0x6000DD0")]
	[Address(RVA = "0x1B742BC", Offset = "0x1B702BC", Length = "0xB4")]
	public void Get(out Option other)
	{
		other = default;
	}
}
