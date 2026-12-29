using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004E1")]
public struct UpdateLobbyModificationOptions
{
	[Token(Token = "0x170004E0")]
	[field: Token(Token = "0x4000D78")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001534")]
		[Address(RVA = "0x1B95370", Offset = "0x1B91370", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001535")]
		[Address(RVA = "0x1B95378", Offset = "0x1B91378", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004E1")]
	[field: Token(Token = "0x4000D79")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001536")]
		[Address(RVA = "0x1B95380", Offset = "0x1B91380", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001537")]
		[Address(RVA = "0x1B95388", Offset = "0x1B91388", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
