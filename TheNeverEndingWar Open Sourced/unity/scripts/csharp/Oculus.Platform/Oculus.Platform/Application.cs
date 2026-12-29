using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200008D")]
public static class Application
{
	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x2F6BB2C", Offset = "0x2F67B2C", Length = "0x21C")]
	public static Request<AppDownloadResult> CancelAppDownload()
	{
		return null;
	}

	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x2F6BD48", Offset = "0x2F67D48", Length = "0x21C")]
	public static Request<AppDownloadProgressResult> CheckAppDownloadProgress()
	{
		return null;
	}

	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x2F6BF64", Offset = "0x2F67F64", Length = "0x21C")]
	public static Request<InstalledApplicationList> GetInstalledApplications()
	{
		return null;
	}

	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x2F6C180", Offset = "0x2F68180", Length = "0x21C")]
	public static Request<ApplicationVersion> GetVersion()
	{
		return null;
	}

	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x2F6C39C", Offset = "0x2F6839C", Length = "0x260")]
	public static Request<AppDownloadResult> InstallAppUpdateAndRelaunch(ApplicationOptions deeplink_options = null)
	{
		return null;
	}

	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x2F6C5FC", Offset = "0x2F685FC", Length = "0x2A0")]
	public static Request<string> LaunchOtherApp(ulong appID, ApplicationOptions deeplink_options = null)
	{
		return null;
	}

	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x2F6C89C", Offset = "0x2F6889C", Length = "0x21C")]
	public static Request<AppDownloadResult> StartAppDownload()
	{
		return null;
	}

	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x2F6CAB8", Offset = "0x2F68AB8", Length = "0x224")]
	public static Request<InstalledApplicationList> GetNextInstalledApplicationListPage(InstalledApplicationList list)
	{
		return null;
	}

	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x2F6CCDC", Offset = "0x2F68CDC", Length = "0x224")]
	public static Request<InstalledApplicationList> GetPreviousInstalledApplicationListPage(InstalledApplicationList list)
	{
		return null;
	}
}
