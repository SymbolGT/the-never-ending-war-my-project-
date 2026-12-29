using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000087")]
public enum AnalyticsSegmentEventType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000107")]
	Unknown,
	[Description("START")]
	[Preserve]
	[Token(Token = "0x4000108")]
	Start,
	[Description("UPDATE")]
	[Preserve]
	[Token(Token = "0x4000109")]
	Update,
	[Description("PAUSE")]
	[Preserve]
	[Token(Token = "0x400010A")]
	Pause,
	[Description("RESUME")]
	[Preserve]
	[Token(Token = "0x400010B")]
	Resume,
	[Description("END")]
	[Preserve]
	[Token(Token = "0x400010C")]
	End,
	[Description("END_ABORT")]
	[Preserve]
	[Token(Token = "0x400010D")]
	EndAbort,
	[Description("CHANGE_SETTING")]
	[Preserve]
	[Token(Token = "0x400010E")]
	ChangeSetting,
	[Description("HEARTBEAT")]
	[Preserve]
	[Token(Token = "0x400010F")]
	Heartbeat
}
