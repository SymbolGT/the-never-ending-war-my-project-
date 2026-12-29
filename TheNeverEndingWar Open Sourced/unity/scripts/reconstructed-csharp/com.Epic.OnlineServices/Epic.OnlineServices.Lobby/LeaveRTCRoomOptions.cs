using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000428")]
public struct LeaveRTCRoomOptions
{
	[Token(Token = "0x17000448")]
	[field: Token(Token = "0x4000BF4")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001283")]
		[Address(RVA = "0x1B86A60", Offset = "0x1B82A60", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001284")]
		[Address(RVA = "0x1B86A68", Offset = "0x1B82A68", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000449")]
	[field: Token(Token = "0x4000BF5")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001285")]
		[Address(RVA = "0x1B86A70", Offset = "0x1B82A70", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001286")]
		[Address(RVA = "0x1B86A78", Offset = "0x1B82A78", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
