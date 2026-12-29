using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000053")]
internal struct UserInfoDataInternal : IGettable<UserInfoData>
{
	[Token(Token = "0x40001E2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001E3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40001E4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Country;

	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_PreferredLanguage;

	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Nickname;

	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DisplayNameSanitized;

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x1B49B70", Offset = "0x1B45B70", Length = "0x144")]
	public unsafe void Get(out UserInfoData other)
	{
		other.UserId__BackingField = null;
		other.DisplayName__BackingField = null;
		other.Nickname__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		EpicAccountId epicAccountId = default;
		other.UserId__BackingField = epicAccountId;
		// not recovered: Method not found @1833880
		Helper.Get(m_Country, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to2);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj3 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_PreferredLanguage, out Utf8String to3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj4 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_Nickname, out Utf8String to4);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj5 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayNameSanitized, out Utf8String to5);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to5;
		// not recovered: Method not found @1833880
	}
}
