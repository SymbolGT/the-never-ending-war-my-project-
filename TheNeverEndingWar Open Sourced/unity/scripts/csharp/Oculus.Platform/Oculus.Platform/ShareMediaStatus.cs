using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000C2")]
public enum ShareMediaStatus
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400021C")]
	Unknown,
	[Description("SHARED")]
	[Preserve]
	[Token(Token = "0x400021D")]
	Shared,
	[Description("CANCELED")]
	[Preserve]
	[Token(Token = "0x400021E")]
	Canceled
}
