using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000539")]
internal struct PermissionsUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PermissionsUpdateReceivedCallbackInfo>
{
	[Token(Token = "0x4000E39")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E3A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E3B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_KWSUserId;

	[Token(Token = "0x4000E3C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DateOfBirth;

	[Token(Token = "0x4000E3D")]
	[FieldOffset(Offset = "0x20")]
	private int m_IsMinor;

	[Token(Token = "0x4000E3E")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParentEmail;

	[Token(Token = "0x1700052C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001664")]
		[Address(RVA = "0x1B9ACA4", Offset = "0x1B96CA4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001665")]
	[Address(RVA = "0x1B9ACAC", Offset = "0x1B96CAC", Length = "0x154")]
	public unsafe void Get(out PermissionsUpdateReceivedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.KWSUserId__BackingField = null;
		other.IsMinor__BackingField = false;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_KWSUserId, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_DateOfBirth, out Utf8String to3);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsMinor, out bool to4);
		other.IsMinor__BackingField = to4;
		Helper.Get(m_ParentEmail, out Utf8String to5);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj6 = to5;
		// not recovered: Method not found @1833880
	}
}
