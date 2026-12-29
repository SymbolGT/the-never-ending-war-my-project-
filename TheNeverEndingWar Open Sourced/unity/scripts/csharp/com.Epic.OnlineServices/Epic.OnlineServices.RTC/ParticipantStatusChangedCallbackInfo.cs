using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F2")]
public struct ParticipantStatusChangedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170002E4")]
	[field: Token(Token = "0x4000896")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000DD6")]
		[Address(RVA = "0x1B74444", Offset = "0x1B70444", Length = "0x8")]
		get;
		[Token(Token = "0x6000DD7")]
		[Address(RVA = "0x1B7444C", Offset = "0x1B7044C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002E5")]
	[field: Token(Token = "0x4000897")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000DD8")]
		[Address(RVA = "0x1B74454", Offset = "0x1B70454", Length = "0x8")]
		get;
		[Token(Token = "0x6000DD9")]
		[Address(RVA = "0x1B7445C", Offset = "0x1B7045C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002E6")]
	[field: Token(Token = "0x4000898")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000DDA")]
		[Address(RVA = "0x1B74464", Offset = "0x1B70464", Length = "0x8")]
		get;
		[Token(Token = "0x6000DDB")]
		[Address(RVA = "0x1B7446C", Offset = "0x1B7046C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002E7")]
	[field: Token(Token = "0x4000899")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x6000DDC")]
		[Address(RVA = "0x1B74474", Offset = "0x1B70474", Length = "0x8")]
		get;
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0x1B7447C", Offset = "0x1B7047C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002E8")]
	[field: Token(Token = "0x400089A")]
	[field: FieldOffset(Offset = "0x20")]
	public RTCParticipantStatus ParticipantStatus
	{
		[Token(Token = "0x6000DDE")]
		[Address(RVA = "0x1B74484", Offset = "0x1B70484", Length = "0x8")]
		get;
		[Token(Token = "0x6000DDF")]
		[Address(RVA = "0x1B7448C", Offset = "0x1B7048C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002E9")]
	[field: Token(Token = "0x400089B")]
	[field: FieldOffset(Offset = "0x28")]
	public ParticipantMetadata[] ParticipantMetadata
	{
		[Token(Token = "0x6000DE0")]
		[Address(RVA = "0x1B74494", Offset = "0x1B70494", Length = "0x8")]
		get;
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0x1B7449C", Offset = "0x1B7049C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002EA")]
	[field: Token(Token = "0x400089C")]
	[field: FieldOffset(Offset = "0x30")]
	public bool ParticipantInBlocklist
	{
		[Token(Token = "0x6000DE2")]
		[Address(RVA = "0x1B744A4", Offset = "0x1B704A4", Length = "0x8")]
		get;
		[Token(Token = "0x6000DE3")]
		[Address(RVA = "0x1B744AC", Offset = "0x1B704AC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000DE4")]
	[Address(RVA = "0x1B744B4", Offset = "0x1B704B4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000DE5")]
	[Address(RVA = "0x1B744BC", Offset = "0x1B704BC", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
