using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000583")]
internal struct OnBlockedUsersUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnBlockedUsersUpdateInfo>
{
	[Token(Token = "0x4000EF4")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EF5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EF6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000EF7")]
	[FieldOffset(Offset = "0x18")]
	private int m_Blocked;

	[Token(Token = "0x17000576")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600176C")]
		[Address(RVA = "0x1B9F1A8", Offset = "0x1B9B1A8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600176D")]
	[Address(RVA = "0x1B9F1B0", Offset = "0x1B9B1B0", Length = "0x108")]
	public unsafe void Get(out OnBlockedUsersUpdateInfo other)
	{
		other.ClientData__BackingField = null;
		other.TargetUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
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
		Helper.Get(m_Blocked, out bool _);
	}
}
