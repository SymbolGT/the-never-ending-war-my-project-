using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000CB")]
public enum ActionDisplayType
{
	[Description("ICONABLE")]
	[Preserve]
	[Token(Token = "0x4000239")]
	Iconable,
	[Description("ICONABLE_COLORLESS")]
	[Preserve]
	[Token(Token = "0x400023A")]
	IconableColorless,
	[Description("TEXT_ONLY")]
	[Preserve]
	[Token(Token = "0x400023B")]
	TextOnly,
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400023C")]
	Unknown
}
