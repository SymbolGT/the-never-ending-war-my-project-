using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000DB")]
public enum AppAgeCategory
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000276")]
	Unknown,
	[Description("CH")]
	[Preserve]
	[Token(Token = "0x4000277")]
	Ch,
	[Description("NCH")]
	[Preserve]
	[Token(Token = "0x4000278")]
	Nch
}
