using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200040C")]
public struct IsRTCRoomConnectedOptions
{
	[Token(Token = "0x17000412")]
	[field: Token(Token = "0x4000B92")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60011FB")]
		[Address(RVA = "0x1B858B8", Offset = "0x1B818B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011FC")]
		[Address(RVA = "0x1B858C0", Offset = "0x1B818C0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000413")]
	[field: Token(Token = "0x4000B93")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60011FD")]
		[Address(RVA = "0x1B858C8", Offset = "0x1B818C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011FE")]
		[Address(RVA = "0x1B858D0", Offset = "0x1B818D0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
