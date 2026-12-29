using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000BE")]
public enum LivestreamingMicrophoneStatus
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400020E")]
	Unknown,
	[Description("MICROPHONE_ON")]
	[Preserve]
	[Token(Token = "0x400020F")]
	MicrophoneOn,
	[Description("MICROPHONE_OFF")]
	[Preserve]
	[Token(Token = "0x4000210")]
	MicrophoneOff
}
