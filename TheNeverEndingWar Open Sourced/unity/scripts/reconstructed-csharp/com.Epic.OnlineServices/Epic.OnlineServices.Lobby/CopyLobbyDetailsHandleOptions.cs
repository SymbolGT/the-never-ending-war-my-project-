using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F4")]
public struct CopyLobbyDetailsHandleOptions
{
	[Token(Token = "0x170003E6")]
	[field: Token(Token = "0x4000B36")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600118B")]
		[Address(RVA = "0x1B84A4C", Offset = "0x1B80A4C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600118C")]
		[Address(RVA = "0x1B84A54", Offset = "0x1B80A54", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003E7")]
	[field: Token(Token = "0x4000B37")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600118D")]
		[Address(RVA = "0x1B84A5C", Offset = "0x1B80A5C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600118E")]
		[Address(RVA = "0x1B84A64", Offset = "0x1B80A64", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
