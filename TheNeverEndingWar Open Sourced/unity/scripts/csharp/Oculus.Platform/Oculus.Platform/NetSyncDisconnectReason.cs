using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000C5")]
public enum NetSyncDisconnectReason
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000225")]
	Unknown,
	[Description("LOCAL_TERMINATED")]
	[Preserve]
	[Token(Token = "0x4000226")]
	LocalTerminated,
	[Description("SERVER_TERMINATED")]
	[Preserve]
	[Token(Token = "0x4000227")]
	ServerTerminated,
	[Description("FAILED")]
	[Preserve]
	[Token(Token = "0x4000228")]
	Failed,
	[Description("LOST")]
	[Preserve]
	[Token(Token = "0x4000229")]
	Lost
}
