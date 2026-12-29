using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000BD")]
public enum LivestreamingAudience
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000209")]
	Unknown,
	[Description("PUBLIC")]
	[Preserve]
	[Token(Token = "0x400020A")]
	Public,
	[Description("FRIENDS")]
	[Preserve]
	[Token(Token = "0x400020B")]
	Friends,
	[Description("ONLY_ME")]
	[Preserve]
	[Token(Token = "0x400020C")]
	OnlyMe
}
