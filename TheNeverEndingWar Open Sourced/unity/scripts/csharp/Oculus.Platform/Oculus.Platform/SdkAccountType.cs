using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000DE")]
public enum SdkAccountType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000280")]
	Unknown,
	[Description("OCULUS")]
	[Preserve]
	[Token(Token = "0x4000281")]
	Oculus,
	[Description("FACEBOOK_GAMEROOM")]
	[Preserve]
	[Token(Token = "0x4000282")]
	FacebookGameroom
}
