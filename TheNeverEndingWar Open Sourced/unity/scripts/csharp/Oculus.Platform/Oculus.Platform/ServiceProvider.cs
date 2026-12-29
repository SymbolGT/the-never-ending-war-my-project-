using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000DF")]
public enum ServiceProvider
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000284")]
	Unknown,
	[Description("DROPBOX")]
	[Preserve]
	[Token(Token = "0x4000285")]
	Dropbox,
	[Description("FACEBOOK")]
	[Preserve]
	[Token(Token = "0x4000286")]
	Facebook,
	[Description("GOOGLE")]
	[Preserve]
	[Token(Token = "0x4000287")]
	Google,
	[Description("INSTAGRAM")]
	[Preserve]
	[Token(Token = "0x4000288")]
	Instagram,
	[Description("REMOTE_MEDIA")]
	[Preserve]
	[Token(Token = "0x4000289")]
	RemoteMedia
}
