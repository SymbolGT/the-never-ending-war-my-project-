using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000C7")]
public enum NetSyncVoipStreamMode
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400022F")]
	Unknown,
	[Description("AMBISONIC")]
	[Preserve]
	[Token(Token = "0x4000230")]
	Ambisonic,
	[Description("MONO")]
	[Preserve]
	[Token(Token = "0x4000231")]
	Mono
}
