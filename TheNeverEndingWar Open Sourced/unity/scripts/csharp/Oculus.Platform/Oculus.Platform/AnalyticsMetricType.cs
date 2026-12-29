using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000086")]
public enum AnalyticsMetricType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40000F5")]
	Unknown,
	[Description("ACTION")]
	[Preserve]
	[Token(Token = "0x40000F6")]
	Action,
	[Description("DAMAGE")]
	[Preserve]
	[Token(Token = "0x40000F7")]
	Damage,
	[Description("DEATH")]
	[Preserve]
	[Token(Token = "0x40000F8")]
	Death,
	[Description("DISCOVERY")]
	[Preserve]
	[Token(Token = "0x40000F9")]
	Discovery,
	[Description("DISTANCE")]
	[Preserve]
	[Token(Token = "0x40000FA")]
	Distance,
	[Description("FRICTION")]
	[Preserve]
	[Token(Token = "0x40000FB")]
	Friction,
	[Description("OUTCOME")]
	[Preserve]
	[Token(Token = "0x40000FC")]
	Outcome,
	[Description("PROGRESSION")]
	[Preserve]
	[Token(Token = "0x40000FD")]
	Progression,
	[Description("RATE")]
	[Preserve]
	[Token(Token = "0x40000FE")]
	Rate,
	[Description("REWARD_CURRENCY")]
	[Preserve]
	[Token(Token = "0x40000FF")]
	RewardCurrency,
	[Description("REWARD_ITEMS")]
	[Preserve]
	[Token(Token = "0x4000100")]
	RewardItems,
	[Description("REWARD_POINTS")]
	[Preserve]
	[Token(Token = "0x4000101")]
	RewardPoints,
	[Description("REWARD_STATUS")]
	[Preserve]
	[Token(Token = "0x4000102")]
	RewardStatus,
	[Description("SOCIAL")]
	[Preserve]
	[Token(Token = "0x4000103")]
	Social,
	[Description("PREQ")]
	[Preserve]
	[Token(Token = "0x4000104")]
	Preq,
	[Description("OTHER")]
	[Preserve]
	[Token(Token = "0x4000105")]
	Other
}
