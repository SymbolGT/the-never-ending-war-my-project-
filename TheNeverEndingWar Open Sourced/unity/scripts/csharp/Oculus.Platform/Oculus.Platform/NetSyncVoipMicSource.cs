using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000C6")]
public enum NetSyncVoipMicSource
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400022B")]
	Unknown,
	[Description("NONE")]
	[Preserve]
	[Token(Token = "0x400022C")]
	None,
	[Description("INTERNAL")]
	[Preserve]
	[Token(Token = "0x400022D")]
	Internal
}
