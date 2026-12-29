using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E5")]
public enum VoipBitrate
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400029E")]
	Unknown,
	[Description("B16000")]
	[Preserve]
	[Token(Token = "0x400029F")]
	B16000,
	[Description("B24000")]
	[Preserve]
	[Token(Token = "0x40002A0")]
	B24000,
	[Description("B32000")]
	[Preserve]
	[Token(Token = "0x40002A1")]
	B32000,
	[Description("B64000")]
	[Preserve]
	[Token(Token = "0x40002A2")]
	B64000,
	[Description("B96000")]
	[Preserve]
	[Token(Token = "0x40002A3")]
	B96000,
	[Description("B128000")]
	[Preserve]
	[Token(Token = "0x40002A4")]
	B128000
}
