using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000093")]
public enum LaunchType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000153")]
	Unknown,
	[Description("NORMAL")]
	[Preserve]
	[Token(Token = "0x4000154")]
	Normal,
	[Description("INVITE")]
	[Preserve]
	[Token(Token = "0x4000155")]
	Invite,
	[Description("COORDINATED")]
	[Preserve]
	[Token(Token = "0x4000156")]
	Coordinated,
	[Description("DEEPLINK")]
	[Preserve]
	[Token(Token = "0x4000157")]
	Deeplink
}
