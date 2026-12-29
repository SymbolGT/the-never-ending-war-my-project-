using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000292")]
public struct UpdateParticipantVolumeCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700025D")]
	[field: Token(Token = "0x4000787")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x1B6E8EC", Offset = "0x1B6A8EC", Length = "0x8")]
		get;
		[Token(Token = "0x6000C35")]
		[Address(RVA = "0x1B6E8F4", Offset = "0x1B6A8F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700025E")]
	[field: Token(Token = "0x4000788")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000C36")]
		[Address(RVA = "0x1B6E8FC", Offset = "0x1B6A8FC", Length = "0x8")]
		get;
		[Token(Token = "0x6000C37")]
		[Address(RVA = "0x1B6E904", Offset = "0x1B6A904", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700025F")]
	[field: Token(Token = "0x4000789")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C38")]
		[Address(RVA = "0x1B6E90C", Offset = "0x1B6A90C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C39")]
		[Address(RVA = "0x1B6E914", Offset = "0x1B6A914", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000260")]
	[field: Token(Token = "0x400078A")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000C3A")]
		[Address(RVA = "0x1B6E91C", Offset = "0x1B6A91C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C3B")]
		[Address(RVA = "0x1B6E924", Offset = "0x1B6A924", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000261")]
	[field: Token(Token = "0x400078B")]
	[field: FieldOffset(Offset = "0x20")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x6000C3C")]
		[Address(RVA = "0x1B6E92C", Offset = "0x1B6A92C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C3D")]
		[Address(RVA = "0x1B6E934", Offset = "0x1B6A934", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000262")]
	[field: Token(Token = "0x400078C")]
	[field: FieldOffset(Offset = "0x28")]
	public float Volume
	{
		[Token(Token = "0x6000C3E")]
		[Address(RVA = "0x1B6E93C", Offset = "0x1B6A93C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C3F")]
		[Address(RVA = "0x1B6E944", Offset = "0x1B6A944", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000C40")]
	[Address(RVA = "0x1B6E94C", Offset = "0x1B6A94C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000C41")]
	[Address(RVA = "0x1B6E954", Offset = "0x1B6A954", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
