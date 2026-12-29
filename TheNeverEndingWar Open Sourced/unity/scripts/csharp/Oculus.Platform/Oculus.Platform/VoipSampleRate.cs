using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E8")]
public enum VoipSampleRate
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40002AE")]
	Unknown,
	[Description("HZ24000")]
	[Preserve]
	[Token(Token = "0x40002AF")]
	Hz24000,
	[Description("HZ44100")]
	[Preserve]
	[Token(Token = "0x40002B0")]
	Hz44100,
	[Description("HZ48000")]
	[Preserve]
	[Token(Token = "0x40002B1")]
	Hz48000
}
