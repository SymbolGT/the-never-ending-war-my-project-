using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000A4")]
public enum MultiplayerErrorErrorKey
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000183")]
	Unknown,
	[Description("DESTINATION_UNAVAILABLE")]
	[Preserve]
	[Token(Token = "0x4000184")]
	DestinationUnavailable,
	[Description("DLC_REQUIRED")]
	[Preserve]
	[Token(Token = "0x4000185")]
	DlcRequired,
	[Description("GENERAL")]
	[Preserve]
	[Token(Token = "0x4000186")]
	General,
	[Description("GROUP_FULL")]
	[Preserve]
	[Token(Token = "0x4000187")]
	GroupFull,
	[Description("INVITER_NOT_JOINABLE")]
	[Preserve]
	[Token(Token = "0x4000188")]
	InviterNotJoinable,
	[Description("LEVEL_NOT_HIGH_ENOUGH")]
	[Preserve]
	[Token(Token = "0x4000189")]
	LevelNotHighEnough,
	[Description("LEVEL_NOT_UNLOCKED")]
	[Preserve]
	[Token(Token = "0x400018A")]
	LevelNotUnlocked,
	[Description("NETWORK_TIMEOUT")]
	[Preserve]
	[Token(Token = "0x400018B")]
	NetworkTimeout,
	[Description("NO_LONGER_AVAILABLE")]
	[Preserve]
	[Token(Token = "0x400018C")]
	NoLongerAvailable,
	[Description("UPDATE_REQUIRED")]
	[Preserve]
	[Token(Token = "0x400018D")]
	UpdateRequired,
	[Description("TUTORIAL_REQUIRED")]
	[Preserve]
	[Token(Token = "0x400018E")]
	TutorialRequired
}
