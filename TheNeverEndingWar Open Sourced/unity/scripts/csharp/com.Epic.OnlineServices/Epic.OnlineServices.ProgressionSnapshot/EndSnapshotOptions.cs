using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000306")]
public struct EndSnapshotOptions
{
	[Token(Token = "0x17000304")]
	[field: Token(Token = "0x40008E6")]
	[field: FieldOffset(Offset = "0x0")]
	public uint SnapshotId
	{
		[Token(Token = "0x6000E39")]
		[Address(RVA = "0x1B75ED8", Offset = "0x1B71ED8", Length = "0x8")]
		get;
		[Token(Token = "0x6000E3A")]
		[Address(RVA = "0x1B75EE0", Offset = "0x1B71EE0", Length = "0x8")]
		set;
	}
}
