using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087B")]
internal struct OnIncomingConnectionRequestInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingConnectionRequestInfo>
{
	[Token(Token = "0x40017C3")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017C4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017C5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017C6")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x170008D1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600232D")]
		[Address(RVA = "0x1BD0448", Offset = "0x1BCC448", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600232E")]
	[Address(RVA = "0x1BD0450", Offset = "0x1BCC450", Length = "0x140")]
	public unsafe void Get(out OnIncomingConnectionRequestInfo other)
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
