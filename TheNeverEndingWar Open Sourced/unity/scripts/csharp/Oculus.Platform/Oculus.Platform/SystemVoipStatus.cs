using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E4")]
public enum SystemVoipStatus
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000299")]
	Unknown,
	[Description("UNAVAILABLE")]
	[Preserve]
	[Token(Token = "0x400029A")]
	Unavailable,
	[Description("SUPPRESSED")]
	[Preserve]
	[Token(Token = "0x400029B")]
	Suppressed,
	[Description("ACTIVE")]
	[Preserve]
	[Token(Token = "0x400029C")]
	Active
}
