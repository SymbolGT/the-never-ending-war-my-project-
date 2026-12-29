using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000C4")]
public enum NetSyncConnectionStatus
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000220")]
	Unknown,
	[Description("CONNECTING")]
	[Preserve]
	[Token(Token = "0x4000221")]
	Connecting,
	[Description("DISCONNECTED")]
	[Preserve]
	[Token(Token = "0x4000222")]
	Disconnected,
	[Description("CONNECTED")]
	[Preserve]
	[Token(Token = "0x4000223")]
	Connected
}
