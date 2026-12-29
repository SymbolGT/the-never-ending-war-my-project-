using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003E6")]
public struct AddNotifyRTCRoomConnectionChangedOptions
{
	[Token(Token = "0x170003D9")]
	[field: Token(Token = "0x4000B16")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId_DEPRECATED
	{
		[Token(Token = "0x600115E")]
		[Address(RVA = "0x1B83EFC", Offset = "0x1B7FEFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600115F")]
		[Address(RVA = "0x1B83F04", Offset = "0x1B7FF04", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003DA")]
	[field: Token(Token = "0x4000B17")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId_DEPRECATED
	{
		[Token(Token = "0x6001160")]
		[Address(RVA = "0x1B83F0C", Offset = "0x1B7FF0C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001161")]
		[Address(RVA = "0x1B83F14", Offset = "0x1B7FF14", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
