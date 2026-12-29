using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000652")]
internal struct OnRequestToJoinAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinAcceptedCallbackInfo>
{
	[Token(Token = "0x400113F")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001140")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001141")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000667")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001AAA")]
		[Address(RVA = "0x1BACB34", Offset = "0x1BA8B34", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001AAB")]
	[Address(RVA = "0x1BACB3C", Offset = "0x1BA8B3C", Length = "0xEC")]
	public unsafe void Get(out OnRequestToJoinAcceptedCallbackInfo other)
	{
		other.TargetUserId__BackingField = null;
		other.LocalUserId__BackingField = null;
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
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
	}
}
