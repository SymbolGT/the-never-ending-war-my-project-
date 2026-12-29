using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000092")]
public enum LaunchResult
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400014B")]
	Unknown,
	[Description("SUCCESS")]
	[Preserve]
	[Token(Token = "0x400014C")]
	Success,
	[Description("FAILED_ROOM_FULL")]
	[Preserve]
	[Token(Token = "0x400014D")]
	FailedRoomFull,
	[Description("FAILED_GAME_ALREADY_STARTED")]
	[Preserve]
	[Token(Token = "0x400014E")]
	FailedGameAlreadyStarted,
	[Description("FAILED_ROOM_NOT_FOUND")]
	[Preserve]
	[Token(Token = "0x400014F")]
	FailedRoomNotFound,
	[Description("FAILED_USER_DECLINED")]
	[Preserve]
	[Token(Token = "0x4000150")]
	FailedUserDeclined,
	[Description("FAILED_OTHER_REASON")]
	[Preserve]
	[Token(Token = "0x4000151")]
	FailedOtherReason
}
