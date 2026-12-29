using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006ED")]
internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	[Token(Token = "0x4001287")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001288")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001289")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x400128A")]
	[FieldOffset(Offset = "0x18")]
	private int m_IsAccountInfoPresent;

	[Token(Token = "0x400128B")]
	[FieldOffset(Offset = "0x1C")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x400128C")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_AccountId;

	[Token(Token = "0x400128D")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Platform;

	[Token(Token = "0x400128E")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DeviceType;

	[Token(Token = "0x400128F")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_ClientId;

	[Token(Token = "0x4001290")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4001291")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_SandboxId;

	[Token(Token = "0x4001292")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_DeploymentId;

	[Token(Token = "0x1700070C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001D08")]
		[Address(RVA = "0x1BB6CD0", Offset = "0x1BB2CD0", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001D09")]
	[Address(RVA = "0x1BB6CD8", Offset = "0x1BB2CD8", Length = "0x1F4")]
	public unsafe void Get(out VerifyIdTokenCallbackInfo other)
	{
		other.DeploymentId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ProductUserId__BackingField = null;
		other.AccountId__BackingField = null;
		other.DeviceType__BackingField = null;
		other.ProductId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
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
		Helper.Get(m_IsAccountInfoPresent, out bool to2);
		other.IsAccountInfoPresent__BackingField = to2;
		other.AccountIdType__BackingField = m_AccountIdType;
		Helper.Get(m_AccountId, out Utf8String to3);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj5 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_Platform, out Utf8String to4);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_DeviceType, out Utf8String to5);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj7 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_ClientId, out Utf8String to6);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj8 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_ProductId, out Utf8String to7);
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		obj9 = to7;
		// not recovered: Method not found @1833880
		Helper.Get(m_SandboxId, out Utf8String to8);
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 72));
		obj10 = to8;
		// not recovered: Method not found @1833880
		Helper.Get(m_DeploymentId, out Utf8String to9);
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 80));
		obj11 = to9;
		// not recovered: Method not found @1833880
	}
}
