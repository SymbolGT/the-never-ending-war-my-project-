using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000852")]
public struct GetNextReceivedPacketSizeOptions
{
	[Token(Token = "0x400173A")]
	[FieldOffset(Offset = "0x0")]
	internal byte[] m_RequestedChannel;

	[Token(Token = "0x170008AC")]
	[field: Token(Token = "0x400173B")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600229D")]
		[Address(RVA = "0x1BCC988", Offset = "0x1BC8988", Length = "0x8")]
		get;
		[Token(Token = "0x600229E")]
		[Address(RVA = "0x1BCC990", Offset = "0x1BC8990", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008AD")]
	public byte? RequestedChannel
	{
		[Token(Token = "0x600229F")]
		[Address(RVA = "0x1BCC998", Offset = "0x1BC8998", Length = "0x40")]
		get
		{
			return null;
		}
		[Token(Token = "0x60022A0")]
		[Address(RVA = "0x1BCC9D8", Offset = "0x1BC89D8", Length = "0xD0")]
		set
		{
		}
	}
}
