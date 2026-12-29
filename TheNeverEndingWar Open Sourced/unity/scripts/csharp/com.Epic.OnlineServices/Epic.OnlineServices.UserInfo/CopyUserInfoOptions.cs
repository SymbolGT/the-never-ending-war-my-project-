using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000035")]
public struct CopyUserInfoOptions
{
	[Token(Token = "0x17000021")]
	[field: Token(Token = "0x4000196")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x1B482A0", Offset = "0x1B442A0", Length = "0x8")]
		get;
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x1B482A8", Offset = "0x1B442A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000022")]
	[field: Token(Token = "0x4000197")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x1B482B0", Offset = "0x1B442B0", Length = "0x8")]
		get;
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x1B482B8", Offset = "0x1B442B8", Length = "0x8")]
		set;
	}
}
