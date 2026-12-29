using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000B2")]
public enum SegmentType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40001DA")]
	Unknown,
	[Description("CHANGE_SETTING")]
	[Preserve]
	[Token(Token = "0x40001DB")]
	ChangeSetting,
	[Description("CUTSCENE")]
	[Preserve]
	[Token(Token = "0x40001DC")]
	Cutscene,
	[Description("ENTER_QUEUE")]
	[Preserve]
	[Token(Token = "0x40001DD")]
	EnterQueue,
	[Description("LOBBY")]
	[Preserve]
	[Token(Token = "0x40001DE")]
	Lobby,
	[Description("MAIN")]
	[Preserve]
	[Token(Token = "0x40001DF")]
	Main,
	[Description("MENU")]
	[Preserve]
	[Token(Token = "0x40001E0")]
	Menu,
	[Description("STORE")]
	[Preserve]
	[Token(Token = "0x40001E1")]
	Store,
	[Description("TUTORIAL")]
	[Preserve]
	[Token(Token = "0x40001E2")]
	Tutorial,
	[Description("PREQ")]
	[Preserve]
	[Token(Token = "0x40001E3")]
	Preq,
	[Description("OTHER")]
	[Preserve]
	[Token(Token = "0x40001E4")]
	Other
}
