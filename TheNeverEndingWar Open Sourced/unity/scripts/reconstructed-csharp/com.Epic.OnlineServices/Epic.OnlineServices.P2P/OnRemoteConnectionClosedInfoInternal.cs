using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000894")]
internal struct OnRemoteConnectionClosedInfoInternal : ICallbackInfoInternal, IGettable<OnRemoteConnectionClosedInfo>
{
	[Token(Token = "0x40017F7")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017F8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017F9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017FA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x40017FB")]
	[FieldOffset(Offset = "0x20")]
	private ConnectionClosedReason m_Reason;

	[Token(Token = "0x170008F3")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60023A3")]
		[Address(RVA = "0x1BD1F64", Offset = "0x1BCDF64", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60023A4")]
	[Address(RVA = "0x1BD1F6C", Offset = "0x1BCDF6C", Length = "0x148")]
	public unsafe void Get(out OnRemoteConnectionClosedInfo other)
	{
		other.ClientData__BackingField = null;
		other.RemoteUserId__BackingField = null;
		_ = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		other.Reason__BackingField = ConnectionClosedReason.Unknown;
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
		_ = m_Reason;
	}
}
