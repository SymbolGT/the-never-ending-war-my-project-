using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000CC")]
public enum ActionIcon
{
	[Description("ACCEPT")]
	[Preserve]
	[Token(Token = "0x400023E")]
	Accept,
	[Description("CLOSE")]
	[Preserve]
	[Token(Token = "0x400023F")]
	Close,
	[Description("DESTINATION")]
	[Preserve]
	[Token(Token = "0x4000240")]
	Destination,
	[Description("CALL")]
	[Preserve]
	[Token(Token = "0x4000241")]
	Call,
	[Description("DISMISS_CALL")]
	[Preserve]
	[Token(Token = "0x4000242")]
	DismissCall,
	[Description("ADD_FRIEND")]
	[Preserve]
	[Token(Token = "0x4000243")]
	AddFriend,
	[Description("INFO")]
	[Preserve]
	[Token(Token = "0x4000244")]
	Info,
	[Description("PARTY")]
	[Preserve]
	[Token(Token = "0x4000245")]
	Party,
	[Description("PLAY")]
	[Preserve]
	[Token(Token = "0x4000246")]
	Play,
	[Description("FOLLOW_ACCEPT")]
	[Preserve]
	[Token(Token = "0x4000247")]
	FollowAccept,
	[Description("FOLLOW_REJECT")]
	[Preserve]
	[Token(Token = "0x4000248")]
	FollowReject,
	[Description("REMOVE")]
	[Preserve]
	[Token(Token = "0x4000249")]
	Remove,
	[Description("FRIENDS")]
	[Preserve]
	[Token(Token = "0x400024A")]
	Friends,
	[Description("CHAT")]
	[Preserve]
	[Token(Token = "0x400024B")]
	Chat,
	[Description("DESTINATION_OUTLINE")]
	[Preserve]
	[Token(Token = "0x400024C")]
	DestinationOutline,
	[Description("TRAVEL")]
	[Preserve]
	[Token(Token = "0x400024D")]
	Travel,
	[Description("DOWNLOAD")]
	[Preserve]
	[Token(Token = "0x400024E")]
	Download,
	[Description("CHECK")]
	[Preserve]
	[Token(Token = "0x400024F")]
	Check,
	[Description("SHARE")]
	[Preserve]
	[Token(Token = "0x4000250")]
	Share,
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000251")]
	Unknown
}
