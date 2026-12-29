using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D6")]
internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	[Token(Token = "0x40015E3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40015E4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40015E5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40015E6")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PinGrantInfo;

	[Token(Token = "0x40015E7")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x40015E8")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_AccountFeatureRestrictedInfo_DEPRECATED;

	[Token(Token = "0x40015E9")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_SelectedAccountId_DEPRECATED;

	[Token(Token = "0x17000817")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60020A8")]
		[Address(RVA = "0x1BC4B6C", Offset = "0x1BC0B6C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60020A9")]
	[Address(RVA = "0x1BC4B74", Offset = "0x1BC0B74", Length = "0x1C4")]
	public unsafe void Get(out LoginCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		_ = 0;
		_ = 0;
		other.ContinuanceToken__BackingField = null;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0648]
		object obj2 = 0;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDFC68]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE0670]
		object obj4 = 0;
		Helper.Get(m_ClientData, out object to);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj5 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		Helper.Get<PinGrantInfoInternal, PinGrantInfo>(m_PinGrantInfo, out PinGrantInfo? to2);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		other.PinGrantInfo__BackingField = to2;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0F94
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 80));
		AccountFeatureRestrictedInfo? accountFeatureRestrictedInfo = default;
		other.AccountFeatureRestrictedInfo_DEPRECATED__BackingField = accountFeatureRestrictedInfo;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 88));
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
	}
}
