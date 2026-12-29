using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000B1")]
public enum SegmentEventType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40001D0")]
	Unknown,
	[Description("START")]
	[Preserve]
	[Token(Token = "0x40001D1")]
	Start,
	[Description("END")]
	[Preserve]
	[Token(Token = "0x40001D2")]
	End,
	[Description("UPDATE")]
	[Preserve]
	[Token(Token = "0x40001D3")]
	Update,
	[Description("PAUSE")]
	[Preserve]
	[Token(Token = "0x40001D4")]
	Pause,
	[Description("RESUME")]
	[Preserve]
	[Token(Token = "0x40001D5")]
	Resume,
	[Description("END_ABORT")]
	[Preserve]
	[Token(Token = "0x40001D6")]
	EndAbort,
	[Description("CHANGE_SETTING")]
	[Preserve]
	[Token(Token = "0x40001D7")]
	ChangeSetting,
	[Description("HEARTBEAT")]
	[Preserve]
	[Token(Token = "0x40001D8")]
	Heartbeat
}
