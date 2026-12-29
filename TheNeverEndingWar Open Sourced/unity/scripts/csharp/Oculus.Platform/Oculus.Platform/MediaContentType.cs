using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000C1")]
public enum MediaContentType
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000219")]
	Unknown,
	[Description("PHOTO")]
	[Preserve]
	[Token(Token = "0x400021A")]
	Photo
}
