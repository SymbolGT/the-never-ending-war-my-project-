using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069C")]
internal struct ExternalAccountInfoInternal : IGettable<ExternalAccountInfo>
{
	[Token(Token = "0x40011F2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011F3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x40011F4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40011F5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x40011F6")]
	[FieldOffset(Offset = "0x20")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x40011F7")]
	[FieldOffset(Offset = "0x28")]
	private long m_LastLoginTime;

	[Token(Token = "0x6001BCA")]
	[Address(RVA = "0x1BB17AC", Offset = "0x1BAD7AC", Length = "0x124")]
	public unsafe void Get(out ExternalAccountInfo other)
	{
		_ = 0;
		other.ProductUserId__BackingField = null;
		other.AccountId__BackingField = null;
		other.LastLoginTime__BackingField = (DateTimeOffset?)(object)0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		ProductUserId productUserId = default;
		other.ProductUserId__BackingField = productUserId;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_AccountId, out Utf8String to2);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj3 = to2;
		// not recovered: Method not found @1833880
		_ = m_AccountIdType;
		Helper.Get(m_LastLoginTime, out DateTimeOffset? _);
		_ = 0;
	}
}
