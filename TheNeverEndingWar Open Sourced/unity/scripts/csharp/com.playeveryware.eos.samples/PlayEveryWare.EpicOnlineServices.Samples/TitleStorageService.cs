using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices.TitleStorage;
using PlayEveryWare.EpicOnlineServices.Events;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000068")]
public class TitleStorageService : StorageService<TitleStorageFileTransferRequestWrapper>
{
	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x48")]
	private List<string> CurrentFileNames;

	[Token(Token = "0x40001CF")]
	private static readonly Lazy<TitleStorageService> s_LazyInstance;

	[Token(Token = "0x17000017")]
	public static TitleStorageService Instance
	{
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x1C2A4EC", Offset = "0x1C264EC", Length = "0x78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000018")]
	[field: Token(Token = "0x40001D0")]
	[field: FieldOffset(Offset = "0x50")]
	public EOSResultEventHandler QueryListCallback
	{
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x1C2A5EC", Offset = "0x1C265EC", Length = "0x8")]
		get;
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x1C2A5F4", Offset = "0x1C265F4", Length = "0x8")]
		private set;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x1C2A564", Offset = "0x1C26564", Length = "0x88")]
	private TitleStorageService()
	{
	}

	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x1C2A5FC", Offset = "0x1C265FC", Length = "0x8")]
	public List<string> GetCachedCurrentFileNames()
	{
		return null;
	}

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x1C2A604", Offset = "0x1C26604", Length = "0x88")]
	protected override Task InternalRefreshAsync()
	{
		return null;
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x1C2A68C", Offset = "0x1C2668C", Length = "0x290")]
	public void QueryFileList(string[] tags, EOSResultEventHandler QueryFileListCompleted)
	{
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x1C2A91C", Offset = "0x1C2691C", Length = "0x3E4")]
	private void OnQueryFileListCompleted(ref QueryFileListCallbackInfo data)
	{
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x1C2AD00", Offset = "0x1C26D00", Length = "0x244")]
	public void DownloadFile(string fileName, EOSResultEventHandler ReadFileCompleted)
	{
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x1C2AF4C", Offset = "0x1C26F4C", Length = "0x98")]
	private void OnFileReceived(ref ReadFileCallbackInfo data)
	{
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x1C2AFE4", Offset = "0x1C26FE4", Length = "0x15C")]
	private void OnFileTransferProgressUpdated(ref FileTransferProgressCallbackInfo data)
	{
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x1C2B140", Offset = "0x1C27140", Length = "0xD4")]
	private ReadResult OnFileDataReceived(ref ReadFileDataCallbackInfo data)
	{
		return (ReadResult)0;
	}
}
