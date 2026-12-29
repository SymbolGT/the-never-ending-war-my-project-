using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200007E")]
public enum AbuseReportType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40000DB")]
	Unknown,
	[Description("OBJECT")]
	[Preserve]
	[Token(Token = "0x40000DC")]
	Object,
	[Description("USER")]
	[Preserve]
	[Token(Token = "0x40000DD")]
	User
}
