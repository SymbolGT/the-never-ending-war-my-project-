using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E7")]
public enum VoipMuteState
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40002AA")]
	Unknown,
	[Description("MUTED")]
	[Preserve]
	[Token(Token = "0x40002AB")]
	Muted,
	[Description("UNMUTED")]
	[Preserve]
	[Token(Token = "0x40002AC")]
	Unmuted
}
