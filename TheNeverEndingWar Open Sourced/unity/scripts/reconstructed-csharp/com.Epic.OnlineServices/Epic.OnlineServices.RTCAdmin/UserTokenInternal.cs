using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002C1")]
internal struct UserTokenInternal : IGettable<UserToken>
{
	[Token(Token = "0x4000824")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000825")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x4000826")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Token;

	[Token(Token = "0x6000D17")]
	[Address(RVA = "0x1B7137C", Offset = "0x1B6D37C", Length = "0xC8")]
	public unsafe void Get(out UserToken other)
	{
		other.ProductUserId__BackingField = null;
		other.Token__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		ProductUserId productUserId = default;
		other.ProductUserId__BackingField = productUserId;
		// not recovered: Method not found @1833880
		Helper.Get(m_Token, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
	}
}
