using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000567")]
internal struct UserPreLogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserPreLogoutCallbackInfo>
{
	[Token(Token = "0x4000EB5")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EB6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlatformType;

	[Token(Token = "0x4000EB7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalPlatformUserId;

	[Token(Token = "0x4000EB8")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x4000EB9")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x17000560")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600170D")]
		[Address(RVA = "0x1B9CDC0", Offset = "0x1B98DC0", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600170E")]
	[Address(RVA = "0x1B9CDC8", Offset = "0x1B98DC8", Length = "0x148")]
	public unsafe void Get(out UserPreLogoutCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LocalPlatformUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		other.ProductUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_PlatformType, out Utf8String to2);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj3 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_LocalPlatformUserId, out Utf8String to3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to3;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
	}
}
