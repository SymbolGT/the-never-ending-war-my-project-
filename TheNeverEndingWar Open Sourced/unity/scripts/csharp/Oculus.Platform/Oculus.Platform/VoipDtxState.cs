using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E6")]
public enum VoipDtxState
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40002A6")]
	Unknown,
	[Description("ENABLED")]
	[Preserve]
	[Token(Token = "0x40002A7")]
	Enabled,
	[Description("DISABLED")]
	[Preserve]
	[Token(Token = "0x40002A8")]
	Disabled
}
