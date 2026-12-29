using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000B9")]
public enum LeaderboardFilterType
{
	[Description("NONE")]
	[Preserve]
	[Token(Token = "0x40001FD")]
	None,
	[Description("FRIENDS")]
	[Preserve]
	[Token(Token = "0x40001FE")]
	Friends,
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40001FF")]
	Unknown,
	[Description("USER_IDS")]
	[Preserve]
	[Token(Token = "0x4000200")]
	UserIds
}
