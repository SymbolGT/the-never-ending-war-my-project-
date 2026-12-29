using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000135")]
internal struct LeaveSessionRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveSessionRequestedCallbackInfo>
{
	[Token(Token = "0x400047D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400047E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400047F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SessionName;

	[Token(Token = "0x17000123")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000735")]
		[Address(RVA = "0x1B56218", Offset = "0x1B52218", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000736")]
	[Address(RVA = "0x1B56220", Offset = "0x1B52220", Length = "0xEC")]
	public unsafe void Get(out LeaveSessionRequestedCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.SessionName__BackingField = null;
		other.ClientData__BackingField = null;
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
		Helper.Get(m_SessionName, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
	}
}
