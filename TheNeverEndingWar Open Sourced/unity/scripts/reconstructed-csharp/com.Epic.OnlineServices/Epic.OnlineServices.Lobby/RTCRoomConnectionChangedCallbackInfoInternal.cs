using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D4")]
internal struct RTCRoomConnectionChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RTCRoomConnectionChangedCallbackInfo>
{
	[Token(Token = "0x4000D49")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D4A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000D4B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000D4C")]
	[FieldOffset(Offset = "0x18")]
	private int m_IsConnected;

	[Token(Token = "0x4000D4D")]
	[FieldOffset(Offset = "0x1C")]
	private Result m_DisconnectReason;

	[Token(Token = "0x170004C7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60014F6")]
		[Address(RVA = "0x1B94C20", Offset = "0x1B90C20", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60014F7")]
	[Address(RVA = "0x1B94C28", Offset = "0x1B90C28", Length = "0x110")]
	public unsafe void Get(out RTCRoomConnectionChangedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_LobbyId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to2;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsConnected, out bool _);
		_ = m_DisconnectReason;
	}
}
