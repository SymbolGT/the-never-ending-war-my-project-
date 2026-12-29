using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200009F")]
public enum ConsentLaunchOutcome
{
	[Description("NOT_REQUIRED")]
	[Preserve]
	[Token(Token = "0x4000178")]
	NotRequired,
	[Description("DISMISSED")]
	[Preserve]
	[Token(Token = "0x4000179")]
	Dismissed,
	[Description("DENIED")]
	[Preserve]
	[Token(Token = "0x400017A")]
	Denied,
	[Description("APPROVED")]
	[Preserve]
	[Token(Token = "0x400017B")]
	Approved,
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400017C")]
	Unknown
}
