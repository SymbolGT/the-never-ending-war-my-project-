using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000080")]
public enum ReportRequestResponse
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40000E4")]
	Unknown,
	[Description("HANDLED")]
	[Preserve]
	[Token(Token = "0x40000E5")]
	Handled,
	[Description("UNHANDLED")]
	[Preserve]
	[Token(Token = "0x40000E6")]
	Unhandled,
	[Description("UNAVAILABLE")]
	[Preserve]
	[Token(Token = "0x40000E7")]
	Unavailable
}
