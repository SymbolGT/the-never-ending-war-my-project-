using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047E")]
internal struct LobbyUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyUpdateReceivedCallbackInfo>
{
	[Token(Token = "0x4000D06")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D07")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000497")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60013C8")]
		[Address(RVA = "0x1B8EA24", Offset = "0x1B8AA24", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60013C9")]
	[Address(RVA = "0x1B8EA2C", Offset = "0x1B8AA2C", Length = "0xB4")]
	public unsafe void Get(out LobbyUpdateReceivedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LobbyId__BackingField = null;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_LobbyId, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
