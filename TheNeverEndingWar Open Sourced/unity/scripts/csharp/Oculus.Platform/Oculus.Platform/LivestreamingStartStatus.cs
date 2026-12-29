using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000BF")]
public enum LivestreamingStartStatus
{
	[Description("SUCCESS")]
	[Preserve]
	[Token(Token = "0x4000212")]
	Success,
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000213")]
	Unknown,
	[Description("NO_PACKAGE_SET")]
	[Preserve]
	[Token(Token = "0x4000214")]
	NoPackageSet,
	[Description("NO_FB_CONNECT")]
	[Preserve]
	[Token(Token = "0x4000215")]
	NoFbConnect,
	[Description("NO_SESSION_ID")]
	[Preserve]
	[Token(Token = "0x4000216")]
	NoSessionId,
	[Description("MISSING_PARAMETERS")]
	[Preserve]
	[Token(Token = "0x4000217")]
	MissingParameters
}
