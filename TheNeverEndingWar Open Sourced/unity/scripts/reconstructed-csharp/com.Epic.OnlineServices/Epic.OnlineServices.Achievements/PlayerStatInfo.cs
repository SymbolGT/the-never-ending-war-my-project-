using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000846")]
public struct PlayerStatInfo
{
	[Token(Token = "0x1700089E")]
	[field: Token(Token = "0x4001716")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Name
	{
		[Token(Token = "0x6002278")]
		[Address(RVA = "0x1BCC578", Offset = "0x1BC8578", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002279")]
		[Address(RVA = "0x1BCC580", Offset = "0x1BC8580", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700089F")]
	[field: Token(Token = "0x4001717")]
	[field: FieldOffset(Offset = "0x8")]
	public int CurrentValue
	{
		[Token(Token = "0x600227A")]
		[Address(RVA = "0x1BCC588", Offset = "0x1BC8588", Length = "0x8")]
		get;
		[Token(Token = "0x600227B")]
		[Address(RVA = "0x1BCC590", Offset = "0x1BC8590", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008A0")]
	[field: Token(Token = "0x4001718")]
	[field: FieldOffset(Offset = "0xC")]
	public int ThresholdValue
	{
		[Token(Token = "0x600227C")]
		[Address(RVA = "0x1BCC598", Offset = "0x1BC8598", Length = "0x8")]
		get;
		[Token(Token = "0x600227D")]
		[Address(RVA = "0x1BCC5A0", Offset = "0x1BC85A0", Length = "0x8")]
		set;
	}
}
