using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200009C")]
public enum ChallengeVisibility
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000169")]
	Unknown,
	[Description("INVITE_ONLY")]
	[Preserve]
	[Token(Token = "0x400016A")]
	InviteOnly,
	[Description("PUBLIC")]
	[Preserve]
	[Token(Token = "0x400016B")]
	Public,
	[Description("PRIVATE")]
	[Preserve]
	[Token(Token = "0x400016C")]
	Private
}
