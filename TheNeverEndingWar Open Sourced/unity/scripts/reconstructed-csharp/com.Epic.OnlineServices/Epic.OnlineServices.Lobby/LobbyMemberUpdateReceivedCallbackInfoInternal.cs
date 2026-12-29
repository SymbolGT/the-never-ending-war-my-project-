using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000451")]
internal struct LobbyMemberUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberUpdateReceivedCallbackInfo>
{
	[Token(Token = "0x4000CBB")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000CBC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000CBD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700047C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600134D")]
		[Address(RVA = "0x1B8CB40", Offset = "0x1B88B40", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600134E")]
	[Address(RVA = "0x1B8CB48", Offset = "0x1B88B48", Length = "0xEC")]
	public unsafe void Get(out LobbyMemberUpdateReceivedCallbackInfo other)
	{
		other.LobbyId__BackingField = null;
		other.TargetUserId__BackingField = null;
		other.ClientData__BackingField = null;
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
	}
}
