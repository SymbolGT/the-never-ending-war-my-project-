using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000DA")]
public enum AccountAgeCategory
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000271")]
	Unknown,
	[Description("CH")]
	[Preserve]
	[Token(Token = "0x4000272")]
	Ch,
	[Description("TN")]
	[Preserve]
	[Token(Token = "0x4000273")]
	Tn,
	[Description("AD")]
	[Preserve]
	[Token(Token = "0x4000274")]
	Ad
}
