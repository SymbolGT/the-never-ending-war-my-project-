using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000805")]
internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	[Token(Token = "0x4001650")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001651")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001652")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ApplicationId;

	[Token(Token = "0x4001653")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ClientId;

	[Token(Token = "0x4001654")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4001655")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_SandboxId;

	[Token(Token = "0x4001656")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DeploymentId;

	[Token(Token = "0x4001657")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4001658")]
	[FieldOffset(Offset = "0x40")]
	private int m_IsExternalAccountInfoPresent;

	[Token(Token = "0x4001659")]
	[FieldOffset(Offset = "0x44")]
	private ExternalAccountType m_ExternalAccountIdType;

	[Token(Token = "0x400165A")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_ExternalAccountId;

	[Token(Token = "0x400165B")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_ExternalAccountDisplayName;

	[Token(Token = "0x400165C")]
	[FieldOffset(Offset = "0x58")]
	private IntPtr m_Platform;

	[Token(Token = "0x17000850")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002174")]
		[Address(RVA = "0x1BC805C", Offset = "0x1BC405C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6002175")]
	[Address(RVA = "0x1BC8064", Offset = "0x1BC4064", Length = "0x1FC")]
	public unsafe void Get(out VerifyIdTokenCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.ApplicationId__BackingField = null;
		other.ProductId__BackingField = null;
		other.DeploymentId__BackingField = null;
		other.IsExternalAccountInfoPresent__BackingField = false;
		other.ExternalAccountDisplayName__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_ApplicationId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_ClientId, out Utf8String to3);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_ProductId, out Utf8String to4);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj4 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_SandboxId, out Utf8String to5);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj5 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_DeploymentId, out Utf8String to6);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj6 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to7);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj7 = to7;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsExternalAccountInfoPresent, out bool to8);
		other.IsExternalAccountInfoPresent__BackingField = to8;
		other.ExternalAccountIdType__BackingField = m_ExternalAccountIdType;
		Helper.Get(m_ExternalAccountId, out Utf8String to9);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 72));
		obj8 = to9;
		// not recovered: Method not found @1833880
		Helper.Get(m_ExternalAccountDisplayName, out Utf8String to10);
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 80));
		obj9 = to10;
		// not recovered: Method not found @1833880
		Helper.Get(m_Platform, out Utf8String to11);
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 88));
		obj10 = to11;
		// not recovered: Method not found @1833880
	}
}
