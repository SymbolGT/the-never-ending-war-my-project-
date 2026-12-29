using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200010F")]
internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
{
	[Token(Token = "0x400041B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400041C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x400041D")]
	[FieldOffset(Offset = "0x10")]
	private AttributeDataValueInternal m_Value;

	[Token(Token = "0x400041E")]
	[FieldOffset(Offset = "0x18")]
	private AttributeType m_ValueType;

	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x1B54B30", Offset = "0x1B50B30", Length = "0xD8")]
	public void Get(out AttributeData other)
	{
		other = default;
	}

	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x1B54D84", Offset = "0x1B50D84", Length = "0xE4")]
	public void Set(ref AttributeData other)
	{
	}

	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x1B54E68", Offset = "0x1B50E68", Length = "0x60")]
	public void Dispose()
	{
	}
}
