using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053F")]
internal struct QueryPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPermissionsCallbackInfo>
{
	[Token(Token = "0x4000E4F")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E50")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E51")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E52")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_KWSUserId;

	[Token(Token = "0x4000E53")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_DateOfBirth;

	[Token(Token = "0x4000E54")]
	[FieldOffset(Offset = "0x28")]
	private int m_IsMinor;

	[Token(Token = "0x4000E55")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_ParentEmail;

	[Token(Token = "0x17000539")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001684")]
		[Address(RVA = "0x1B9AFE0", Offset = "0x1B96FE0", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001685")]
	[Address(RVA = "0x1B9AFE8", Offset = "0x1B96FE8", Length = "0x160")]
	public unsafe void Get(out QueryPermissionsCallbackInfo other)
	{
		other.ParentEmail__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.DateOfBirth__BackingField = null;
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
		Helper.Get(m_KWSUserId, out Utf8String to2);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj5 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_DateOfBirth, out Utf8String to3);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj6 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsMinor, out bool to4);
		other.IsMinor__BackingField = to4;
		Helper.Get(m_ParentEmail, out Utf8String to5);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj7 = to5;
		// not recovered: Method not found @1833880
	}
}
