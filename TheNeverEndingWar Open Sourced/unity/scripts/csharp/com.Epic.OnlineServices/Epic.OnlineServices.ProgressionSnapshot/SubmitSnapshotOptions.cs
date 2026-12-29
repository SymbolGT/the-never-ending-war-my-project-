using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000311")]
public struct SubmitSnapshotOptions
{
	[Token(Token = "0x1700030B")]
	[field: Token(Token = "0x40008F7")]
	[field: FieldOffset(Offset = "0x0")]
	public uint SnapshotId
	{
		[Token(Token = "0x6000E62")]
		[Address(RVA = "0x1B76E00", Offset = "0x1B72E00", Length = "0x8")]
		get;
		[Token(Token = "0x6000E63")]
		[Address(RVA = "0x1B76E08", Offset = "0x1B72E08", Length = "0x8")]
		set;
	}
}
