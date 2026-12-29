using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DB")]
public struct SendInviteOptions
{
	[Token(Token = "0x170004D2")]
	[field: Token(Token = "0x4000D5F")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001512")]
		[Address(RVA = "0x1B94FFC", Offset = "0x1B90FFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001513")]
		[Address(RVA = "0x1B95004", Offset = "0x1B91004", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004D3")]
	[field: Token(Token = "0x4000D60")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001514")]
		[Address(RVA = "0x1B9500C", Offset = "0x1B9100C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001515")]
		[Address(RVA = "0x1B95014", Offset = "0x1B91014", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004D4")]
	[field: Token(Token = "0x4000D61")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001516")]
		[Address(RVA = "0x1B9501C", Offset = "0x1B9101C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001517")]
		[Address(RVA = "0x1B95024", Offset = "0x1B91024", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
