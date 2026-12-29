using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E2")]
internal struct KeyImageInfoInternal : IGettable<KeyImageInfo>
{
	[Token(Token = "0x4001061")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001062")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Type;

	[Token(Token = "0x4001063")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Url;

	[Token(Token = "0x4001064")]
	[FieldOffset(Offset = "0x18")]
	private uint m_Width;

	[Token(Token = "0x4001065")]
	[FieldOffset(Offset = "0x1C")]
	private uint m_Height;

	[Token(Token = "0x600190D")]
	[Address(RVA = "0x1BA57F0", Offset = "0x1BA17F0", Length = "0xC8")]
	public void Get(out KeyImageInfo other)
	{
		other = default;
	}
}
