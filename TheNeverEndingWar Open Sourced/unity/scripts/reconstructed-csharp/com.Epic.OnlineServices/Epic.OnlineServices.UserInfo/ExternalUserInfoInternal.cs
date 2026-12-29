using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000038")]
internal struct ExternalUserInfoInternal : IGettable<ExternalUserInfo>
{
	[Token(Token = "0x400019F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001A0")]
	[FieldOffset(Offset = "0x4")]
	private ExternalAccountType m_AccountType;

	[Token(Token = "0x40001A1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AccountId;

	[Token(Token = "0x40001A2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40001A3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DisplayNameSanitized;

	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x1B483E0", Offset = "0x1B443E0", Length = "0xD4")]
	public unsafe void Get(out ExternalUserInfo other)
	{
		other.AccountType__BackingField = ExternalAccountType.Epic;
		other.DisplayName__BackingField = null;
		other.AccountType__BackingField = m_AccountType;
		Helper.Get(m_AccountId, out Utf8String to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayNameSanitized, out Utf8String to3);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to3;
		// not recovered: Method not found @1833880
	}
}
