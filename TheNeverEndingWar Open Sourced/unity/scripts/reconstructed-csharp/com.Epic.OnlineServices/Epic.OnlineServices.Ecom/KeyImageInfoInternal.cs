using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out KeyImageInfo other)
	{
		other.Url__BackingField = null;
		other.Width__BackingField = 0u;
		other.Type__BackingField = null;
		Helper.Get(m_Type, out Utf8String to);
		other.Type__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Url, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		_ = m_Width;
		_ = m_Height;
	}
}
