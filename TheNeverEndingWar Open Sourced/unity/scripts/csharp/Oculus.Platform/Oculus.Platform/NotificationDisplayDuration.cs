using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000CD")]
public enum NotificationDisplayDuration
{
	[Description("DEFAULT")]
	[Preserve]
	[Token(Token = "0x4000253")]
	Default,
	[Description("EXTENDED")]
	[Preserve]
	[Token(Token = "0x4000254")]
	Extended
}
