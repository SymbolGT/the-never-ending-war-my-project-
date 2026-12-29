using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000AD")]
public enum OfferType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40001AB")]
	Unknown = 0,
	[Description("INTRO_OFFER")]
	[Preserve]
	[Token(Token = "0x40001AC")]
	IntroOffer = 1,
	[Description("FREE_TRIAL")]
	[Preserve]
	[Token(Token = "0x40001AD")]
	FreeTrial = 2,
	[Token(Token = "0x40001AE")]
	UNKNOWN = Unknown,
	[Token(Token = "0x40001AF")]
	INTRO_OFFER = IntroOffer,
	[Token(Token = "0x40001B0")]
	INTROOFFER = IntroOffer,
	[Token(Token = "0x40001B1")]
	FREE_TRIAL = FreeTrial,
	[Token(Token = "0x40001B2")]
	FREETRIAL = FreeTrial
}
