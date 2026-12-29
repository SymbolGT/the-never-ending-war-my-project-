using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000A0")]
public enum ConsentStatus
{
	[Description("DEFAULT_NOT_SEEN")]
	[Preserve]
	[Token(Token = "0x400017E")]
	DefaultNotSeen,
	[Description("SEEN")]
	[Preserve]
	[Token(Token = "0x400017F")]
	Seen,
	[Description("WITHDRAWN")]
	[Preserve]
	[Token(Token = "0x4000180")]
	Withdrawn,
	[Description("CONSENTED")]
	[Preserve]
	[Token(Token = "0x4000181")]
	Consented
}
