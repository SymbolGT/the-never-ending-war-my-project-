using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000E1")]
public enum UserPresenceStatus
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000292")]
	Unknown,
	[Description("ONLINE")]
	[Preserve]
	[Token(Token = "0x4000293")]
	Online,
	[Description("OFFLINE")]
	[Preserve]
	[Token(Token = "0x4000294")]
	Offline
}
