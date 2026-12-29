using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000618")]
public enum RedeemEntitlementsResultListType
{
	[Token(Token = "0x40010DD")]
	Redeemed,
	[Token(Token = "0x40010DE")]
	PreviouslyRedeemed,
	[Token(Token = "0x40010DF")]
	Invalid
}
