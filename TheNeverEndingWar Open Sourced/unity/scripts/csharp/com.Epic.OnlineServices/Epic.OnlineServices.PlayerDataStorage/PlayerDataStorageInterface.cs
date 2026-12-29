using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000388")]
public sealed class PlayerDataStorageInterface : Handle
{
	[Token(Token = "0x40009ED")]
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009EE")]
	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

	[Token(Token = "0x40009EF")]
	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F0")]
	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

	[Token(Token = "0x40009F1")]
	public const int DELETECACHEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F2")]
	public const int DELETECACHE_API_LATEST = 1;

	[Token(Token = "0x40009F3")]
	public const int DELETEFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F4")]
	public const int DELETEFILE_API_LATEST = 1;

	[Token(Token = "0x40009F5")]
	public const int DUPLICATEFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F6")]
	public const int DUPLICATEFILE_API_LATEST = 1;

	[Token(Token = "0x40009F7")]
	public const int FILEMETADATA_API_LATEST = 3;

	[Token(Token = "0x40009F8")]
	public const int FILENAME_MAX_LENGTH_BYTES = 64;

	[Token(Token = "0x40009F9")]
	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009FA")]
	public const int GETFILEMETADATACOUNT_API_LATEST = 1;

	[Token(Token = "0x40009FB")]
	public const int QUERYFILELISTOPTIONS_API_LATEST = 2;

	[Token(Token = "0x40009FC")]
	public const int QUERYFILELIST_API_LATEST = 2;

	[Token(Token = "0x40009FD")]
	public const int QUERYFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009FE")]
	public const int QUERYFILE_API_LATEST = 1;

	[Token(Token = "0x40009FF")]
	public const int READFILEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x4000A00")]
	public const int READFILE_API_LATEST = 2;

	[Token(Token = "0x4000A01")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x4000A02")]
	public const int WRITEFILEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x4000A03")]
	public const int WRITEFILE_API_LATEST = 2;

	[Token(Token = "0x6001009")]
	[Address(RVA = "0x1B7E6BC", Offset = "0x1B7A6BC", Length = "0x8")]
	public PlayerDataStorageInterface()
	{
	}

	[Token(Token = "0x600100A")]
	[Address(RVA = "0x1B7E6C4", Offset = "0x1B7A6C4", Length = "0x8")]
	public PlayerDataStorageInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600100B")]
	[Address(RVA = "0x1B7E6CC", Offset = "0x1B7A6CC", Length = "0xE8")]
	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
	{
		outMetadata = null;
		return Result.Success;
	}

	[Token(Token = "0x600100C")]
	[Address(RVA = "0x1B7E7B4", Offset = "0x1B7A7B4", Length = "0xE8")]
	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
	{
		outMetadata = null;
		return Result.Success;
	}

	[Token(Token = "0x600100D")]
	[Address(RVA = "0x1B7E89C", Offset = "0x1B7A89C", Length = "0x184")]
	public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
	{
		return Result.Success;
	}

	[Token(Token = "0x600100E")]
	[Address(RVA = "0x1B7EA20", Offset = "0x1B7AA20", Length = "0x184")]
	public void DeleteFile(ref DeleteFileOptions deleteOptions, object clientData, OnDeleteFileCompleteCallback completionCallback)
	{
	}

	[Token(Token = "0x600100F")]
	[Address(RVA = "0x1B7EBA4", Offset = "0x1B7ABA4", Length = "0x180")]
	public void DuplicateFile(ref DuplicateFileOptions duplicateOptions, object clientData, OnDuplicateFileCompleteCallback completionCallback)
	{
	}

	[Token(Token = "0x6001010")]
	[Address(RVA = "0x1B7ED24", Offset = "0x1B7AD24", Length = "0xAC")]
	public Result GetFileMetadataCount(ref GetFileMetadataCountOptions getFileMetadataCountOptions, out int outFileMetadataCount)
	{
		outFileMetadataCount = default;
		return Result.Success;
	}

	[Token(Token = "0x6001011")]
	[Address(RVA = "0x1B7EDD0", Offset = "0x1B7ADD0", Length = "0x184")]
	public void QueryFile(ref QueryFileOptions queryFileOptions, object clientData, OnQueryFileCompleteCallback completionCallback)
	{
	}

	[Token(Token = "0x6001012")]
	[Address(RVA = "0x1B7EFE0", Offset = "0x1B7AFE0", Length = "0x17C")]
	public void QueryFileList(ref QueryFileListOptions queryFileListOptions, object clientData, OnQueryFileListCompleteCallback completionCallback)
	{
	}

	[Token(Token = "0x6001013")]
	[Address(RVA = "0x1B7F1D8", Offset = "0x1B7B1D8", Length = "0x274")]
	public PlayerDataStorageFileTransferRequest ReadFile(ref ReadFileOptions readOptions, object clientData, OnReadFileCompleteCallback completionCallback)
	{
		return null;
	}

	[Token(Token = "0x6001014")]
	[Address(RVA = "0x1B7F598", Offset = "0x1B7B598", Length = "0x274")]
	public PlayerDataStorageFileTransferRequest WriteFile(ref WriteFileOptions writeOptions, object clientData, OnWriteFileCompleteCallback completionCallback)
	{
		return null;
	}
}
