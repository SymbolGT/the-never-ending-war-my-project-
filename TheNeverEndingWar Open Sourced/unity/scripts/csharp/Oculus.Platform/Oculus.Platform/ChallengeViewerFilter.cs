using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200009B")]
public enum ChallengeViewerFilter
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000163")]
	Unknown,
	[Description("ALL_VISIBLE")]
	[Preserve]
	[Token(Token = "0x4000164")]
	AllVisible,
	[Description("PARTICIPATING")]
	[Preserve]
	[Token(Token = "0x4000165")]
	Participating,
	[Description("INVITED")]
	[Preserve]
	[Token(Token = "0x4000166")]
	Invited,
	[Description("PARTICIPATING_OR_INVITED")]
	[Preserve]
	[Token(Token = "0x4000167")]
	ParticipatingOrInvited
}
