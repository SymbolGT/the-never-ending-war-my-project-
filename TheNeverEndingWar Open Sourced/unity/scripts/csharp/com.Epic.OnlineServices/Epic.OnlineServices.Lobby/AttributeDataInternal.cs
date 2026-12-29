using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003ED")]
internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
{
	[Token(Token = "0x4000B23")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B24")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000B25")]
	[FieldOffset(Offset = "0x10")]
	private AttributeDataValueInternal m_Value;

	[Token(Token = "0x4000B26")]
	[FieldOffset(Offset = "0x18")]
	private AttributeType m_ValueType;

	[Token(Token = "0x600116F")]
	[Address(RVA = "0x1B84188", Offset = "0x1B80188", Length = "0xDC")]
	public void Get(out AttributeData other)
	{
		other = default;
	}

	[Token(Token = "0x6001170")]
	[Address(RVA = "0x1B843E8", Offset = "0x1B803E8", Length = "0xE8")]
	public void Set(ref AttributeData other)
	{
	}

	[Token(Token = "0x6001171")]
	[Address(RVA = "0x1B844D0", Offset = "0x1B804D0", Length = "0x64")]
	public void Dispose()
	{
	}
}
