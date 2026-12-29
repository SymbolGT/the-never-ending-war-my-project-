using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000416")]
public struct JoinLobbyOptions
{
	[Token(Token = "0x17000426")]
	[field: Token(Token = "0x4000BB6")]
	[field: FieldOffset(Offset = "0x0")]
	public LobbyDetails LobbyDetailsHandle
	{
		[Token(Token = "0x600122D")]
		[Address(RVA = "0x1B85F00", Offset = "0x1B81F00", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600122E")]
		[Address(RVA = "0x1B85F08", Offset = "0x1B81F08", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000427")]
	[field: Token(Token = "0x4000BB7")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600122F")]
		[Address(RVA = "0x1B85F10", Offset = "0x1B81F10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001230")]
		[Address(RVA = "0x1B85F18", Offset = "0x1B81F18", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000428")]
	[field: Token(Token = "0x4000BB8")]
	[field: FieldOffset(Offset = "0x10")]
	public bool PresenceEnabled
	{
		[Token(Token = "0x6001231")]
		[Address(RVA = "0x1B85F20", Offset = "0x1B81F20", Length = "0x8")]
		get;
		[Token(Token = "0x6001232")]
		[Address(RVA = "0x1B85F28", Offset = "0x1B81F28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000429")]
	[field: Token(Token = "0x4000BB9")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe LocalRTCOptions? LocalRTCOptions
	{
		[CompilerGenerated]
		[Token(Token = "0x6001233")]
		[Address(RVA = "0x1B85F30", Offset = "0x1B81F30", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.JoinLobbyOptions)+28]
			_ = 0;
			return (LocalRTCOptions?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001234")]
		[Address(RVA = "0x1B85F44", Offset = "0x1B81F44", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Lobby.LocalRTCOptions>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x1700042A")]
	[field: Token(Token = "0x4000BBA")]
	[field: FieldOffset(Offset = "0x30")]
	public bool CrossplayOptOut
	{
		[Token(Token = "0x6001235")]
		[Address(RVA = "0x1B85F58", Offset = "0x1B81F58", Length = "0x8")]
		get;
		[Token(Token = "0x6001236")]
		[Address(RVA = "0x1B85F60", Offset = "0x1B81F60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700042B")]
	[field: Token(Token = "0x4000BBB")]
	[field: FieldOffset(Offset = "0x34")]
	public LobbyRTCRoomJoinActionType RTCRoomJoinActionType
	{
		[Token(Token = "0x6001237")]
		[Address(RVA = "0x1B85F68", Offset = "0x1B81F68", Length = "0x8")]
		get;
		[Token(Token = "0x6001238")]
		[Address(RVA = "0x1B85F70", Offset = "0x1B81F70", Length = "0x8")]
		set;
	}
}
