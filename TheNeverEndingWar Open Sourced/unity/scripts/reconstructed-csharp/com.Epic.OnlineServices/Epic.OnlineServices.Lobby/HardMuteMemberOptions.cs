using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200040A")]
public struct HardMuteMemberOptions
{
	[Token(Token = "0x1700040E")]
	[field: Token(Token = "0x4000B89")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60011F1")]
		[Address(RVA = "0x1B8575C", Offset = "0x1B8175C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011F2")]
		[Address(RVA = "0x1B85764", Offset = "0x1B81764", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700040F")]
	[field: Token(Token = "0x4000B8A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60011F3")]
		[Address(RVA = "0x1B8576C", Offset = "0x1B8176C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011F4")]
		[Address(RVA = "0x1B85774", Offset = "0x1B81774", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000410")]
	[field: Token(Token = "0x4000B8B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x60011F5")]
		[Address(RVA = "0x1B8577C", Offset = "0x1B8177C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011F6")]
		[Address(RVA = "0x1B85784", Offset = "0x1B81784", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000411")]
	[field: Token(Token = "0x4000B8C")]
	[field: FieldOffset(Offset = "0x18")]
	public bool HardMute
	{
		[Token(Token = "0x60011F7")]
		[Address(RVA = "0x1B8578C", Offset = "0x1B8178C", Length = "0x8")]
		get;
		[Token(Token = "0x60011F8")]
		[Address(RVA = "0x1B85794", Offset = "0x1B81794", Length = "0x8")]
		set;
	}
}
