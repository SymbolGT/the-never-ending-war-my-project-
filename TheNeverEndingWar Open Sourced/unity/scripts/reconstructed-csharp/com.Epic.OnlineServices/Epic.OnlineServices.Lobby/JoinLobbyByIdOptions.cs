using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000412")]
public struct JoinLobbyByIdOptions
{
	[Token(Token = "0x1700041C")]
	[field: Token(Token = "0x4000BA3")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001215")]
		[Address(RVA = "0x1B85C04", Offset = "0x1B81C04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001216")]
		[Address(RVA = "0x1B85C0C", Offset = "0x1B81C0C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700041D")]
	[field: Token(Token = "0x4000BA4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001217")]
		[Address(RVA = "0x1B85C14", Offset = "0x1B81C14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001218")]
		[Address(RVA = "0x1B85C1C", Offset = "0x1B81C1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700041E")]
	[field: Token(Token = "0x4000BA5")]
	[field: FieldOffset(Offset = "0x10")]
	public bool PresenceEnabled
	{
		[Token(Token = "0x6001219")]
		[Address(RVA = "0x1B85C24", Offset = "0x1B81C24", Length = "0x8")]
		get;
		[Token(Token = "0x600121A")]
		[Address(RVA = "0x1B85C2C", Offset = "0x1B81C2C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700041F")]
	[field: Token(Token = "0x4000BA6")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe LocalRTCOptions? LocalRTCOptions
	{
		[CompilerGenerated]
		[Token(Token = "0x600121B")]
		[Address(RVA = "0x1B85C34", Offset = "0x1B81C34", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.JoinLobbyByIdOptions)+28]
			_ = 0;
			return (LocalRTCOptions?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600121C")]
		[Address(RVA = "0x1B85C48", Offset = "0x1B81C48", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Lobby.LocalRTCOptions>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000420")]
	[field: Token(Token = "0x4000BA7")]
	[field: FieldOffset(Offset = "0x30")]
	public bool CrossplayOptOut
	{
		[Token(Token = "0x600121D")]
		[Address(RVA = "0x1B85C5C", Offset = "0x1B81C5C", Length = "0x8")]
		get;
		[Token(Token = "0x600121E")]
		[Address(RVA = "0x1B85C64", Offset = "0x1B81C64", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000421")]
	[field: Token(Token = "0x4000BA8")]
	[field: FieldOffset(Offset = "0x34")]
	public LobbyRTCRoomJoinActionType RTCRoomJoinActionType
	{
		[Token(Token = "0x600121F")]
		[Address(RVA = "0x1B85C6C", Offset = "0x1B81C6C", Length = "0x8")]
		get;
		[Token(Token = "0x6001220")]
		[Address(RVA = "0x1B85C74", Offset = "0x1B81C74", Length = "0x8")]
		set;
	}
}
