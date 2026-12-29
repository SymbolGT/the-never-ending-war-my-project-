using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000D1")]
public enum PartyUpdateAction
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000267")]
	Unknown,
	[Description("JOIN")]
	[Preserve]
	[Token(Token = "0x4000268")]
	Join,
	[Description("LEAVE")]
	[Preserve]
	[Token(Token = "0x4000269")]
	Leave,
	[Description("INVITE")]
	[Preserve]
	[Token(Token = "0x400026A")]
	Invite,
	[Description("UNINVITE")]
	[Preserve]
	[Token(Token = "0x400026B")]
	Uninvite
}
