using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000084")]
public enum AchievementType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x40000F0")]
	Unknown,
	[Description("SIMPLE")]
	[Preserve]
	[Token(Token = "0x40000F1")]
	Simple,
	[Description("BITFIELD")]
	[Preserve]
	[Token(Token = "0x40000F2")]
	Bitfield,
	[Description("COUNT")]
	[Preserve]
	[Token(Token = "0x40000F3")]
	Count
}
