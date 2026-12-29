using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000AC")]
public enum OfferTerm
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400019A")]
	Unknown = 0,
	[Description("WEEKLY")]
	[Preserve]
	[Token(Token = "0x400019B")]
	Weekly = 1,
	[Description("BIWEEKLY")]
	[Preserve]
	[Token(Token = "0x400019C")]
	Biweekly = 2,
	[Description("MONTHLY")]
	[Preserve]
	[Token(Token = "0x400019D")]
	Monthly = 3,
	[Description("QUARTERLY")]
	[Preserve]
	[Token(Token = "0x400019E")]
	Quarterly = 4,
	[Description("SEMIANNUAL")]
	[Preserve]
	[Token(Token = "0x400019F")]
	Semiannual = 5,
	[Description("ANNUAL")]
	[Preserve]
	[Token(Token = "0x40001A0")]
	Annual = 6,
	[Description("BIANNUAL")]
	[Preserve]
	[Token(Token = "0x40001A1")]
	Biannual = 7,
	[Token(Token = "0x40001A2")]
	UNKNOWN = Unknown,
	[Token(Token = "0x40001A3")]
	WEEKLY = Weekly,
	[Token(Token = "0x40001A4")]
	BIWEEKLY = Biweekly,
	[Token(Token = "0x40001A5")]
	MONTHLY = Monthly,
	[Token(Token = "0x40001A6")]
	QUARTERLY = Quarterly,
	[Token(Token = "0x40001A7")]
	SEMIANNUAL = Semiannual,
	[Token(Token = "0x40001A8")]
	ANNUAL = Annual,
	[Token(Token = "0x40001A9")]
	BIANNUAL = Biannual
}
