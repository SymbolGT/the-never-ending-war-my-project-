using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000BA")]
public enum LeaderboardStartAt
{
	[Description("TOP")]
	[Preserve]
	[Token(Token = "0x4000202")]
	Top,
	[Description("CENTERED_ON_VIEWER")]
	[Preserve]
	[Token(Token = "0x4000203")]
	CenteredOnViewer,
	[Description("CENTERED_ON_VIEWER_OR_TOP")]
	[Preserve]
	[Token(Token = "0x4000204")]
	CenteredOnViewerOrTop,
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000205")]
	Unknown
}
