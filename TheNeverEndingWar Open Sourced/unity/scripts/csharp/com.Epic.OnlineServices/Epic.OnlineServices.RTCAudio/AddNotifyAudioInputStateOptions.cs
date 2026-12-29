using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200020D")]
public struct AddNotifyAudioInputStateOptions
{
	[Token(Token = "0x170001EC")]
	[field: Token(Token = "0x400067F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A59")]
		[Address(RVA = "0x1B653A0", Offset = "0x1B613A0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x1B653A8", Offset = "0x1B613A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001ED")]
	[field: Token(Token = "0x4000680")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x1B653B0", Offset = "0x1B613B0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A5C")]
		[Address(RVA = "0x1B653B8", Offset = "0x1B613B8", Length = "0x8")]
		set;
	}
}
