using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000B0")]
public enum MetricType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40001BD")]
	Unknown,
	[Description("ACTION")]
	[Preserve]
	[Token(Token = "0x40001BE")]
	Action,
	[Description("DAMAGE")]
	[Preserve]
	[Token(Token = "0x40001BF")]
	Damage,
	[Description("DEATH")]
	[Preserve]
	[Token(Token = "0x40001C0")]
	Death,
	[Description("DISCOVERY")]
	[Preserve]
	[Token(Token = "0x40001C1")]
	Discovery,
	[Description("DISTANCE")]
	[Preserve]
	[Token(Token = "0x40001C2")]
	Distance,
	[Description("FRICTION")]
	[Preserve]
	[Token(Token = "0x40001C3")]
	Friction,
	[Description("OUTCOME")]
	[Preserve]
	[Token(Token = "0x40001C4")]
	Outcome,
	[Description("PROGRESSION")]
	[Preserve]
	[Token(Token = "0x40001C5")]
	Progression,
	[Description("PREQ")]
	[Preserve]
	[Token(Token = "0x40001C6")]
	Preq,
	[Description("PURCHASE")]
	[Preserve]
	[Token(Token = "0x40001C7")]
	Purchase,
	[Description("RATE")]
	[Preserve]
	[Token(Token = "0x40001C8")]
	Rate,
	[Description("REWARD_CURRENCY")]
	[Preserve]
	[Token(Token = "0x40001C9")]
	RewardCurrency,
	[Description("REWARD_ITEMS")]
	[Preserve]
	[Token(Token = "0x40001CA")]
	RewardItems,
	[Description("REWARD_POINTS")]
	[Preserve]
	[Token(Token = "0x40001CB")]
	RewardPoints,
	[Description("REWARD_STATUS")]
	[Preserve]
	[Token(Token = "0x40001CC")]
	RewardStatus,
	[Description("SOCIAL")]
	[Preserve]
	[Token(Token = "0x40001CD")]
	Social,
	[Description("OTHER")]
	[Preserve]
	[Token(Token = "0x40001CE")]
	Other
}
