using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AE")]
public sealed class ModsInterface : Handle
{
	[Token(Token = "0x4000A93")]
	public const int COPYMODINFO_API_LATEST = 1;

	[Token(Token = "0x4000A94")]
	public const int ENUMERATEMODS_API_LATEST = 1;

	[Token(Token = "0x4000A95")]
	public const int INSTALLMOD_API_LATEST = 1;

	[Token(Token = "0x4000A96")]
	public const int MODINFO_API_LATEST = 1;

	[Token(Token = "0x4000A97")]
	public const int MOD_IDENTIFIER_API_LATEST = 1;

	[Token(Token = "0x4000A98")]
	public const int UNINSTALLMOD_API_LATEST = 1;

	[Token(Token = "0x4000A99")]
	public const int UPDATEMOD_API_LATEST = 1;

	[Token(Token = "0x60010BF")]
	[Address(RVA = "0x1B80E38", Offset = "0x1B7CE38", Length = "0x8")]
	public ModsInterface()
	{
	}

	[Token(Token = "0x60010C0")]
	[Address(RVA = "0x1B80E40", Offset = "0x1B7CE40", Length = "0x8")]
	public ModsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60010C1")]
	[Address(RVA = "0x1B80E48", Offset = "0x1B7CE48", Length = "0xE8")]
	public Result CopyModInfo(ref CopyModInfoOptions options, out ModInfo? outEnumeratedMods)
	{
		outEnumeratedMods = null;
		return Result.Success;
	}

	[Token(Token = "0x60010C2")]
	[Address(RVA = "0x1B80F30", Offset = "0x1B7CF30", Length = "0x184")]
	public void EnumerateMods(ref EnumerateModsOptions options, object clientData, OnEnumerateModsCallback completionDelegate)
	{
	}

	[Token(Token = "0x60010C3")]
	[Address(RVA = "0x1B81168", Offset = "0x1B7D168", Length = "0x180")]
	public void InstallMod(ref InstallModOptions options, object clientData, OnInstallModCallback completionDelegate)
	{
	}

	[Token(Token = "0x60010C4")]
	[Address(RVA = "0x1B8139C", Offset = "0x1B7D39C", Length = "0x184")]
	public void UninstallMod(ref UninstallModOptions options, object clientData, OnUninstallModCallback completionDelegate)
	{
	}

	[Token(Token = "0x60010C5")]
	[Address(RVA = "0x1B81694", Offset = "0x1B7D694", Length = "0x184")]
	public void UpdateMod(ref UpdateModOptions options, object clientData, OnUpdateModCallback completionDelegate)
	{
	}
}
