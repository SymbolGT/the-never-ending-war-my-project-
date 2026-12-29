using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200007F")]
public enum AbuseReportVideoMode
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40000DF")]
	Unknown,
	[Description("COLLECT")]
	[Preserve]
	[Token(Token = "0x40000E0")]
	Collect,
	[Description("OPTIONAL")]
	[Preserve]
	[Token(Token = "0x40000E1")]
	Optional,
	[Description("SKIP")]
	[Preserve]
	[Token(Token = "0x40000E2")]
	Skip
}
