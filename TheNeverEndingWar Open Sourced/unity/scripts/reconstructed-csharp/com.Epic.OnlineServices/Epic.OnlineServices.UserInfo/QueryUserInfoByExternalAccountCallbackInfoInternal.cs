using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004B")]
internal struct QueryUserInfoByExternalAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByExternalAccountCallbackInfo>
{
	[Token(Token = "0x40001C2")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40001C3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40001C4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001C5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ExternalAccountId;

	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x20")]
	private ExternalAccountType m_AccountType;

	[Token(Token = "0x40001C7")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700003A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x1B49670", Offset = "0x1B45670", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x1B49678", Offset = "0x1B45678", Length = "0x11C")]
	public unsafe void Get(out QueryUserInfoByExternalAccountCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.AccountType__BackingField = ExternalAccountType.Epic;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_ExternalAccountId, out Utf8String to2);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to2;
		// not recovered: Method not found @1833880
		other.AccountType__BackingField = m_AccountType;
		// not recovered: Method not found @1EA0CC8
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
	}
}
