using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041E")]
public struct KickMemberOptions
{
	[Token(Token = "0x17000437")]
	[field: Token(Token = "0x4000BD6")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001257")]
		[Address(RVA = "0x1B864A0", Offset = "0x1B824A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001258")]
		[Address(RVA = "0x1B864A8", Offset = "0x1B824A8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000438")]
	[field: Token(Token = "0x4000BD7")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001259")]
		[Address(RVA = "0x1B864B0", Offset = "0x1B824B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600125A")]
		[Address(RVA = "0x1B864B8", Offset = "0x1B824B8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000439")]
	[field: Token(Token = "0x4000BD8")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x600125B")]
		[Address(RVA = "0x1B864C0", Offset = "0x1B824C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600125C")]
		[Address(RVA = "0x1B864C8", Offset = "0x1B824C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
