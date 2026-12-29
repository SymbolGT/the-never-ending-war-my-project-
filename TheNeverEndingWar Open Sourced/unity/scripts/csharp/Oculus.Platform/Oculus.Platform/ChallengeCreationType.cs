using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200009A")]
public enum ChallengeCreationType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400015F")]
	Unknown,
	[Description("USER_CREATED")]
	[Preserve]
	[Token(Token = "0x4000160")]
	UserCreated,
	[Description("DEVELOPER_CREATED")]
	[Preserve]
	[Token(Token = "0x4000161")]
	DeveloperCreated
}
