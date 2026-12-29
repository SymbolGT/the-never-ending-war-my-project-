using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BE")]
public struct SetParticipantHardMuteOptions
{
	[Token(Token = "0x170002A8")]
	[field: Token(Token = "0x400081B")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000D0B")]
		[Address(RVA = "0x1B712C8", Offset = "0x1B6D2C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D0C")]
		[Address(RVA = "0x1B712D0", Offset = "0x1B6D2D0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002A9")]
	[field: Token(Token = "0x400081C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6000D0D")]
		[Address(RVA = "0x1B712D8", Offset = "0x1B6D2D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0x1B712E0", Offset = "0x1B6D2E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002AA")]
	[field: Token(Token = "0x400081D")]
	[field: FieldOffset(Offset = "0x10")]
	public bool Mute
	{
		[Token(Token = "0x6000D0F")]
		[Address(RVA = "0x1B712E8", Offset = "0x1B6D2E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0x1B712F0", Offset = "0x1B6D2F0", Length = "0x8")]
		set;
	}
}
