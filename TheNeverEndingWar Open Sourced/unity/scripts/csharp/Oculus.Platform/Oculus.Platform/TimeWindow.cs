using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E0")]
public enum TimeWindow
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400028B")]
	Unknown,
	[Description("ONE_HOUR")]
	[Preserve]
	[Token(Token = "0x400028C")]
	OneHour,
	[Description("ONE_DAY")]
	[Preserve]
	[Token(Token = "0x400028D")]
	OneDay,
	[Description("ONE_WEEK")]
	[Preserve]
	[Token(Token = "0x400028E")]
	OneWeek,
	[Description("THIRTY_DAYS")]
	[Preserve]
	[Token(Token = "0x400028F")]
	ThirtyDays,
	[Description("NINETY_DAYS")]
	[Preserve]
	[Token(Token = "0x4000290")]
	NinetyDays
}
