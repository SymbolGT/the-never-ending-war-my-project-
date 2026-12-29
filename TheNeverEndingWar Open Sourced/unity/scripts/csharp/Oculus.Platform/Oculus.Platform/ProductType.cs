using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000AE")]
public enum ProductType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40001B4")]
	Unknown = 0,
	[Description("DURABLE")]
	[Preserve]
	[Token(Token = "0x40001B5")]
	Durable = 1,
	[Description("CONSUMABLE")]
	[Preserve]
	[Token(Token = "0x40001B6")]
	Consumable = 2,
	[Description("SUBSCRIPTION")]
	[Preserve]
	[Token(Token = "0x40001B7")]
	Subscription = 3,
	[Token(Token = "0x40001B8")]
	UNKNOWN = Unknown,
	[Token(Token = "0x40001B9")]
	DURABLE = Durable,
	[Token(Token = "0x40001BA")]
	CONSUMABLE = Consumable,
	[Token(Token = "0x40001BB")]
	SUBSCRIPTION = Subscription
}
