using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088A")]
internal struct OnPeerConnectionInterruptedInfoInternal : ICallbackInfoInternal, IGettable<OnPeerConnectionInterruptedInfo>
{
	[Token(Token = "0x40017E6")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017E7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017E8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017E9")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x170008E7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002377")]
		[Address(RVA = "0x1BD14E8", Offset = "0x1BCD4E8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6002378")]
	[Address(RVA = "0x1BD14F0", Offset = "0x1BCD4F0", Length = "0x140")]
	public unsafe void Get(out OnPeerConnectionInterruptedInfo other)
	{
		other.ClientData__BackingField = null;
		other.RemoteUserId__BackingField = null;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CE0D18]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		Helper.Get<SocketIdInternal, SocketId>(m_SocketId, out SocketId? _);
		object obj7 = obj5 + 24;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
	}
}
