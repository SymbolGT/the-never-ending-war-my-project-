using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000197")]
public struct SessionModificationSetBucketIdOptions
{
	[Token(Token = "0x17000178")]
	[field: Token(Token = "0x400052B")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String BucketId
	{
		[Token(Token = "0x600089B")]
		[Address(RVA = "0x1B5CE78", Offset = "0x1B58E78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600089C")]
		[Address(RVA = "0x1B5CE80", Offset = "0x1B58E80", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
