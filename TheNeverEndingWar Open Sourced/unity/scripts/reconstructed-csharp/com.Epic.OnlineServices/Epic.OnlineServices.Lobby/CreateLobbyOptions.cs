using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F8")]
public struct CreateLobbyOptions
{
	[Token(Token = "0x170003EC")]
	[field: Token(Token = "0x4000B41")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600119B")]
		[Address(RVA = "0x1B84C7C", Offset = "0x1B80C7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600119C")]
		[Address(RVA = "0x1B84C84", Offset = "0x1B80C84", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003ED")]
	[field: Token(Token = "0x4000B42")]
	[field: FieldOffset(Offset = "0x8")]
	public uint MaxLobbyMembers
	{
		[Token(Token = "0x600119D")]
		[Address(RVA = "0x1B84C8C", Offset = "0x1B80C8C", Length = "0x8")]
		get;
		[Token(Token = "0x600119E")]
		[Address(RVA = "0x1B84C94", Offset = "0x1B80C94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003EE")]
	[field: Token(Token = "0x4000B43")]
	[field: FieldOffset(Offset = "0xC")]
	public LobbyPermissionLevel PermissionLevel
	{
		[Token(Token = "0x600119F")]
		[Address(RVA = "0x1B84C9C", Offset = "0x1B80C9C", Length = "0x8")]
		get;
		[Token(Token = "0x60011A0")]
		[Address(RVA = "0x1B84CA4", Offset = "0x1B80CA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003EF")]
	[field: Token(Token = "0x4000B44")]
	[field: FieldOffset(Offset = "0x10")]
	public bool PresenceEnabled
	{
		[Token(Token = "0x60011A1")]
		[Address(RVA = "0x1B84CAC", Offset = "0x1B80CAC", Length = "0x8")]
		get;
		[Token(Token = "0x60011A2")]
		[Address(RVA = "0x1B84CB4", Offset = "0x1B80CB4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003F0")]
	[field: Token(Token = "0x4000B45")]
	[field: FieldOffset(Offset = "0x11")]
	public bool AllowInvites
	{
		[Token(Token = "0x60011A3")]
		[Address(RVA = "0x1B84CBC", Offset = "0x1B80CBC", Length = "0x8")]
		get;
		[Token(Token = "0x60011A4")]
		[Address(RVA = "0x1B84CC4", Offset = "0x1B80CC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003F1")]
	[field: Token(Token = "0x4000B46")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String BucketId
	{
		[Token(Token = "0x60011A5")]
		[Address(RVA = "0x1B84CCC", Offset = "0x1B80CCC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011A6")]
		[Address(RVA = "0x1B84CD4", Offset = "0x1B80CD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003F2")]
	[field: Token(Token = "0x4000B47")]
	[field: FieldOffset(Offset = "0x20")]
	public bool DisableHostMigration
	{
		[Token(Token = "0x60011A7")]
		[Address(RVA = "0x1B84CDC", Offset = "0x1B80CDC", Length = "0x8")]
		get;
		[Token(Token = "0x60011A8")]
		[Address(RVA = "0x1B84CE4", Offset = "0x1B80CE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003F3")]
	[field: Token(Token = "0x4000B48")]
	[field: FieldOffset(Offset = "0x21")]
	public bool EnableRTCRoom
	{
		[Token(Token = "0x60011A9")]
		[Address(RVA = "0x1B84CEC", Offset = "0x1B80CEC", Length = "0x8")]
		get;
		[Token(Token = "0x60011AA")]
		[Address(RVA = "0x1B84CF4", Offset = "0x1B80CF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003F4")]
	[field: Token(Token = "0x4000B49")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe LocalRTCOptions? LocalRTCOptions
	{
		[CompilerGenerated]
		[Token(Token = "0x60011AB")]
		[Address(RVA = "0x1B84CFC", Offset = "0x1B80CFC", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.CreateLobbyOptions)+38]
			_ = 0;
			return (LocalRTCOptions?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60011AC")]
		[Address(RVA = "0x1B84D10", Offset = "0x1B80D10", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Lobby.LocalRTCOptions>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x170003F5")]
	[field: Token(Token = "0x4000B4A")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x60011AD")]
		[Address(RVA = "0x1B84D24", Offset = "0x1B80D24", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011AE")]
		[Address(RVA = "0x1B84D2C", Offset = "0x1B80D2C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003F6")]
	[field: Token(Token = "0x4000B4B")]
	[field: FieldOffset(Offset = "0x48")]
	public bool EnableJoinById
	{
		[Token(Token = "0x60011AF")]
		[Address(RVA = "0x1B84D34", Offset = "0x1B80D34", Length = "0x8")]
		get;
		[Token(Token = "0x60011B0")]
		[Address(RVA = "0x1B84D3C", Offset = "0x1B80D3C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003F7")]
	[field: Token(Token = "0x4000B4C")]
	[field: FieldOffset(Offset = "0x49")]
	public bool RejoinAfterKickRequiresInvite
	{
		[Token(Token = "0x60011B1")]
		[Address(RVA = "0x1B84D44", Offset = "0x1B80D44", Length = "0x8")]
		get;
		[Token(Token = "0x60011B2")]
		[Address(RVA = "0x1B84D4C", Offset = "0x1B80D4C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003F8")]
	[field: Token(Token = "0x4000B4D")]
	[field: FieldOffset(Offset = "0x50")]
	public unsafe uint[] AllowedPlatformIds
	{
		[Token(Token = "0x60011B3")]
		[Address(RVA = "0x1B84D54", Offset = "0x1B80D54", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011B4")]
		[Address(RVA = "0x1B84D5C", Offset = "0x1B80D5C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003F9")]
	[field: Token(Token = "0x4000B4E")]
	[field: FieldOffset(Offset = "0x58")]
	public bool CrossplayOptOut
	{
		[Token(Token = "0x60011B5")]
		[Address(RVA = "0x1B84D64", Offset = "0x1B80D64", Length = "0x8")]
		get;
		[Token(Token = "0x60011B6")]
		[Address(RVA = "0x1B84D6C", Offset = "0x1B80D6C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003FA")]
	[field: Token(Token = "0x4000B4F")]
	[field: FieldOffset(Offset = "0x5C")]
	public LobbyRTCRoomJoinActionType RTCRoomJoinActionType
	{
		[Token(Token = "0x60011B7")]
		[Address(RVA = "0x1B84D74", Offset = "0x1B80D74", Length = "0x8")]
		get;
		[Token(Token = "0x60011B8")]
		[Address(RVA = "0x1B84D7C", Offset = "0x1B80D7C", Length = "0x8")]
		set;
	}
}
