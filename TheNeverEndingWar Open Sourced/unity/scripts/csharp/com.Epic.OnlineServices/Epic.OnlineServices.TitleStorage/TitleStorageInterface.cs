using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DF")]
public sealed class TitleStorageInterface : Handle
{
	[Token(Token = "0x40003A9")]
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003AA")]
	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

	[Token(Token = "0x40003AB")]
	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003AC")]
	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

	[Token(Token = "0x40003AD")]
	public const int DELETECACHEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003AE")]
	public const int DELETECACHE_API_LATEST = 1;

	[Token(Token = "0x40003AF")]
	public const int FILEMETADATA_API_LATEST = 2;

	[Token(Token = "0x40003B0")]
	public const int FILENAME_MAX_LENGTH_BYTES = 64;

	[Token(Token = "0x40003B1")]
	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003B2")]
	public const int GETFILEMETADATACOUNT_API_LATEST = 1;

	[Token(Token = "0x40003B3")]
	public const int QUERYFILELISTOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003B4")]
	public const int QUERYFILELIST_API_LATEST = 1;

	[Token(Token = "0x40003B5")]
	public const int QUERYFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003B6")]
	public const int QUERYFILE_API_LATEST = 1;

	[Token(Token = "0x40003B7")]
	public const int READFILEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x40003B8")]
	public const int READFILE_API_LATEST = 2;

	[Token(Token = "0x6000615")]
	[Address(RVA = "0x1B5238C", Offset = "0x1B4E38C", Length = "0x8")]
	public TitleStorageInterface()
	{
	}

	[Token(Token = "0x6000616")]
	[Address(RVA = "0x1B52394", Offset = "0x1B4E394", Length = "0x28")]
	public TitleStorageInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000617")]
	[Address(RVA = "0x1B523BC", Offset = "0x1B4E3BC", Length = "0xE0")]
	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions options, out FileMetadata? outMetadata)
	{
		outMetadata = null;
		return Result.Success;
	}

	[Token(Token = "0x6000618")]
	[Address(RVA = "0x1B5249C", Offset = "0x1B4E49C", Length = "0xE0")]
	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions options, out FileMetadata? outMetadata)
	{
		outMetadata = null;
		return Result.Success;
	}

	[Token(Token = "0x6000619")]
	[Address(RVA = "0x1B5257C", Offset = "0x1B4E57C", Length = "0x17C")]
	public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
	{
		return Result.Success;
	}

	[Token(Token = "0x600061A")]
	[Address(RVA = "0x1B526F8", Offset = "0x1B4E6F8", Length = "0x98")]
	public uint GetFileMetadataCount(ref GetFileMetadataCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x600061B")]
	[Address(RVA = "0x1B52790", Offset = "0x1B4E790", Length = "0x17C")]
	public void QueryFile(ref QueryFileOptions options, object clientData, OnQueryFileCompleteCallback completionCallback)
	{
	}

	[Token(Token = "0x600061C")]
	[Address(RVA = "0x1B5290C", Offset = "0x1B4E90C", Length = "0x178")]
	public void QueryFileList(ref QueryFileListOptions options, object clientData, OnQueryFileListCompleteCallback completionCallback)
	{
	}

	[Token(Token = "0x600061D")]
	[Address(RVA = "0x1B52A84", Offset = "0x1B4EA84", Length = "0x25C")]
	public TitleStorageFileTransferRequest ReadFile(ref ReadFileOptions options, object clientData, OnReadFileCompleteCallback completionCallback)
	{
		return null;
	}
}
