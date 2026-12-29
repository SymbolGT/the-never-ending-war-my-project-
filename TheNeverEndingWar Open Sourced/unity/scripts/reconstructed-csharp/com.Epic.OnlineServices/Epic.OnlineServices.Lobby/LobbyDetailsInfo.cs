using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000442")]
public struct LobbyDetailsInfo
{
	[Token(Token = "0x17000453")]
	[field: Token(Token = "0x4000C19")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60012BF")]
		[Address(RVA = "0x1B8795C", Offset = "0x1B8395C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012C0")]
		[Address(RVA = "0x1B87964", Offset = "0x1B83964", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000454")]
	[field: Token(Token = "0x4000C1A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LobbyOwnerUserId
	{
		[Token(Token = "0x60012C1")]
		[Address(RVA = "0x1B8796C", Offset = "0x1B8396C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012C2")]
		[Address(RVA = "0x1B87974", Offset = "0x1B83974", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000455")]
	[field: Token(Token = "0x4000C1B")]
	[field: FieldOffset(Offset = "0x10")]
	public LobbyPermissionLevel PermissionLevel
	{
		[Token(Token = "0x60012C3")]
		[Address(RVA = "0x1B8797C", Offset = "0x1B8397C", Length = "0x8")]
		get;
		[Token(Token = "0x60012C4")]
		[Address(RVA = "0x1B87984", Offset = "0x1B83984", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000456")]
	[field: Token(Token = "0x4000C1C")]
	[field: FieldOffset(Offset = "0x14")]
	public uint AvailableSlots
	{
		[Token(Token = "0x60012C5")]
		[Address(RVA = "0x1B8798C", Offset = "0x1B8398C", Length = "0x8")]
		get;
		[Token(Token = "0x60012C6")]
		[Address(RVA = "0x1B87994", Offset = "0x1B83994", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000457")]
	[field: Token(Token = "0x4000C1D")]
	[field: FieldOffset(Offset = "0x18")]
	public uint MaxMembers
	{
		[Token(Token = "0x60012C7")]
		[Address(RVA = "0x1B8799C", Offset = "0x1B8399C", Length = "0x8")]
		get;
		[Token(Token = "0x60012C8")]
		[Address(RVA = "0x1B879A4", Offset = "0x1B839A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000458")]
	[field: Token(Token = "0x4000C1E")]
	[field: FieldOffset(Offset = "0x1C")]
	public bool AllowInvites
	{
		[Token(Token = "0x60012C9")]
		[Address(RVA = "0x1B879AC", Offset = "0x1B839AC", Length = "0x8")]
		get;
		[Token(Token = "0x60012CA")]
		[Address(RVA = "0x1B879B4", Offset = "0x1B839B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000459")]
	[field: Token(Token = "0x4000C1F")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String BucketId
	{
		[Token(Token = "0x60012CB")]
		[Address(RVA = "0x1B879BC", Offset = "0x1B839BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012CC")]
		[Address(RVA = "0x1B879C4", Offset = "0x1B839C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700045A")]
	[field: Token(Token = "0x4000C20")]
	[field: FieldOffset(Offset = "0x28")]
	public bool AllowHostMigration
	{
		[Token(Token = "0x60012CD")]
		[Address(RVA = "0x1B879CC", Offset = "0x1B839CC", Length = "0x8")]
		get;
		[Token(Token = "0x60012CE")]
		[Address(RVA = "0x1B879D4", Offset = "0x1B839D4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700045B")]
	[field: Token(Token = "0x4000C21")]
	[field: FieldOffset(Offset = "0x29")]
	public bool RTCRoomEnabled
	{
		[Token(Token = "0x60012CF")]
		[Address(RVA = "0x1B879DC", Offset = "0x1B839DC", Length = "0x8")]
		get;
		[Token(Token = "0x60012D0")]
		[Address(RVA = "0x1B879E4", Offset = "0x1B839E4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700045C")]
	[field: Token(Token = "0x4000C22")]
	[field: FieldOffset(Offset = "0x2A")]
	public bool AllowJoinById
	{
		[Token(Token = "0x60012D1")]
		[Address(RVA = "0x1B879EC", Offset = "0x1B839EC", Length = "0x8")]
		get;
		[Token(Token = "0x60012D2")]
		[Address(RVA = "0x1B879F4", Offset = "0x1B839F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700045D")]
	[field: Token(Token = "0x4000C23")]
	[field: FieldOffset(Offset = "0x2B")]
	public bool RejoinAfterKickRequiresInvite
	{
		[Token(Token = "0x60012D3")]
		[Address(RVA = "0x1B879FC", Offset = "0x1B839FC", Length = "0x8")]
		get;
		[Token(Token = "0x60012D4")]
		[Address(RVA = "0x1B87A04", Offset = "0x1B83A04", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700045E")]
	[field: Token(Token = "0x4000C24")]
	[field: FieldOffset(Offset = "0x2C")]
	public bool PresenceEnabled
	{
		[Token(Token = "0x60012D5")]
		[Address(RVA = "0x1B87A0C", Offset = "0x1B83A0C", Length = "0x8")]
		get;
		[Token(Token = "0x60012D6")]
		[Address(RVA = "0x1B87A14", Offset = "0x1B83A14", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700045F")]
	[field: Token(Token = "0x4000C25")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe uint[] AllowedPlatformIds
	{
		[Token(Token = "0x60012D7")]
		[Address(RVA = "0x1B87A1C", Offset = "0x1B83A1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012D8")]
		[Address(RVA = "0x1B87A24", Offset = "0x1B83A24", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
