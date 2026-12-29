using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000DC")]
public enum DetailedAgeCategory
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400027A")]
	Unknown,
	[Description("CHILD")]
	[Preserve]
	[Token(Token = "0x400027B")]
	Child,
	[Description("EARLY_TEEN")]
	[Preserve]
	[Token(Token = "0x400027C")]
	EarlyTeen,
	[Description("LATE_TEEN")]
	[Preserve]
	[Token(Token = "0x400027D")]
	LateTeen,
	[Description("ADULT")]
	[Preserve]
	[Token(Token = "0x400027E")]
	Adult
}
