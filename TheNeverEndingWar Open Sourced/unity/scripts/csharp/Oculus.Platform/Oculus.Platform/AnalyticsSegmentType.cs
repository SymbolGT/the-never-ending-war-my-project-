using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000088")]
public enum AnalyticsSegmentType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000111")]
	Unknown,
	[Description("LOADING")]
	[Preserve]
	[Token(Token = "0x4000112")]
	Loading,
	[Description("LOBBY")]
	[Preserve]
	[Token(Token = "0x4000113")]
	Lobby,
	[Description("MAIN")]
	[Preserve]
	[Token(Token = "0x4000114")]
	Main,
	[Description("MENU")]
	[Preserve]
	[Token(Token = "0x4000115")]
	Menu,
	[Description("STORE")]
	[Preserve]
	[Token(Token = "0x4000116")]
	Store,
	[Description("TUTORIAL")]
	[Preserve]
	[Token(Token = "0x4000117")]
	Tutorial,
	[Description("CUTSCENE")]
	[Preserve]
	[Token(Token = "0x4000118")]
	Cutscene,
	[Description("OTHER")]
	[Preserve]
	[Token(Token = "0x4000119")]
	Other
}
