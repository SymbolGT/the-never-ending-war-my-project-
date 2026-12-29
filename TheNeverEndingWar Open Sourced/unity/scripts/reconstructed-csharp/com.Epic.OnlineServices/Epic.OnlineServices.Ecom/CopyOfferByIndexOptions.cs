using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005BD")]
public struct CopyOfferByIndexOptions
{
	[Token(Token = "0x170005D9")]
	[field: Token(Token = "0x4000FC6")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600187B")]
		[Address(RVA = "0x1BA1D88", Offset = "0x1B9DD88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600187C")]
		[Address(RVA = "0x1BA1D90", Offset = "0x1B9DD90", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005DA")]
	[field: Token(Token = "0x4000FC7")]
	[field: FieldOffset(Offset = "0x8")]
	public uint OfferIndex
	{
		[Token(Token = "0x600187D")]
		[Address(RVA = "0x1BA1D98", Offset = "0x1B9DD98", Length = "0x8")]
		get;
		[Token(Token = "0x600187E")]
		[Address(RVA = "0x1BA1DA0", Offset = "0x1B9DDA0", Length = "0x8")]
		set;
	}
}
