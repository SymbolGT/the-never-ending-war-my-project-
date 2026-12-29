using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000094")]
public static class AssetFile
{
	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x2F6D7F8", Offset = "0x2F697F8", Length = "0x274")]
	public static Request<AssetFileDeleteResult> Delete(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x2F6DA6C", Offset = "0x2F69A6C", Length = "0x274")]
	public static Request<AssetFileDeleteResult> DeleteById(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x2F6DCE0", Offset = "0x2F69CE0", Length = "0x260")]
	public static Request<AssetFileDeleteResult> DeleteByName(string assetFileName)
	{
		return null;
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x2F6DF40", Offset = "0x2F69F40", Length = "0x274")]
	public static Request<AssetFileDownloadResult> Download(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x2F6E1B4", Offset = "0x2F6A1B4", Length = "0x274")]
	public static Request<AssetFileDownloadResult> DownloadById(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x2F6E428", Offset = "0x2F6A428", Length = "0x320")]
	public static Request<int> DownloadByIdList(ulong[] assetFileIdList)
	{
		return null;
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x2F6E748", Offset = "0x2F6A748", Length = "0x260")]
	public static Request<AssetFileDownloadResult> DownloadByName(string assetFileName)
	{
		return null;
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x2F6E9A8", Offset = "0x2F6A9A8", Length = "0x260")]
	public static Request<int> DownloadByNameList(string[] assetFileNameList)
	{
		return null;
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x2F6EC08", Offset = "0x2F6AC08", Length = "0x274")]
	public static Request<AssetFileDownloadCancelResult> DownloadCancel(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x2F6EE7C", Offset = "0x2F6AE7C", Length = "0x274")]
	public static Request<AssetFileDownloadCancelResult> DownloadCancelById(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x2F6F0F0", Offset = "0x2F6B0F0", Length = "0x260")]
	public static Request<AssetFileDownloadCancelResult> DownloadCancelByName(string assetFileName)
	{
		return null;
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x2F6F350", Offset = "0x2F6B350", Length = "0x21C")]
	public static Request<AssetDetailsList> GetList()
	{
		return null;
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x2F6F56C", Offset = "0x2F6B56C", Length = "0x274")]
	public static Request<AssetDetails> Status(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x2F6F7E0", Offset = "0x2F6B7E0", Length = "0x274")]
	public static Request<AssetDetails> StatusById(ulong assetFileID)
	{
		return null;
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x2F6FA54", Offset = "0x2F6BA54", Length = "0x260")]
	public static Request<AssetDetails> StatusByName(string assetFileName)
	{
		return null;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x2F6FCB4", Offset = "0x2F6BCB4", Length = "0x1D0")]
	public static void SetDownloadUpdateNotificationCallback(Message<AssetFileDownloadUpdate>.Callback callback)
	{
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x2F6FE84", Offset = "0x2F6BE84", Length = "0x224")]
	public static Request<AssetDetailsList> GetNextAssetDetailsListPage(AssetDetailsList list)
	{
		return null;
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x2F700A8", Offset = "0x2F6C0A8", Length = "0x224")]
	public static Request<AssetDetailsList> GetPreviousAssetDetailsListPage(AssetDetailsList list)
	{
		return null;
	}
}
