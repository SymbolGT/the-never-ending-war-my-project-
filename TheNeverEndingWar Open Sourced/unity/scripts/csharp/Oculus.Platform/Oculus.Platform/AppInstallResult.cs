using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200008E")]
public enum AppInstallResult
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x4000133")]
	Unknown,
	[Description("LOW_STORAGE")]
	[Preserve]
	[Token(Token = "0x4000134")]
	LowStorage,
	[Description("NETWORK_ERROR")]
	[Preserve]
	[Token(Token = "0x4000135")]
	NetworkError,
	[Description("DUPLICATE_REQUEST")]
	[Preserve]
	[Token(Token = "0x4000136")]
	DuplicateRequest,
	[Description("INSTALLER_ERROR")]
	[Preserve]
	[Token(Token = "0x4000137")]
	InstallerError,
	[Description("USER_CANCELLED")]
	[Preserve]
	[Token(Token = "0x4000138")]
	UserCancelled,
	[Description("AUTHORIZATION_ERROR")]
	[Preserve]
	[Token(Token = "0x4000139")]
	AuthorizationError,
	[Description("SUCCESS")]
	[Preserve]
	[Token(Token = "0x400013A")]
	Success,
	[Description("NO_NEW_BINARIES_AVAILABLE")]
	[Preserve]
	[Token(Token = "0x400013B")]
	NoNewBinariesAvailable
}
