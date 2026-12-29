using System.ComponentModel;
using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x200008F")]
public enum AppStatus
{
	[Description("UNKNOWN")]
	[Preserve]
	[Token(Token = "0x400013D")]
	Unknown,
	[Description("ENTITLED")]
	[Preserve]
	[Token(Token = "0x400013E")]
	Entitled,
	[Description("DOWNLOAD_QUEUED")]
	[Preserve]
	[Token(Token = "0x400013F")]
	DownloadQueued,
	[Description("DOWNLOADING")]
	[Preserve]
	[Token(Token = "0x4000140")]
	Downloading,
	[Description("INSTALLING")]
	[Preserve]
	[Token(Token = "0x4000141")]
	Installing,
	[Description("INSTALLED")]
	[Preserve]
	[Token(Token = "0x4000142")]
	Installed,
	[Description("UNINSTALLING")]
	[Preserve]
	[Token(Token = "0x4000143")]
	Uninstalling,
	[Description("INSTALL_QUEUED")]
	[Preserve]
	[Token(Token = "0x4000144")]
	InstallQueued
}
