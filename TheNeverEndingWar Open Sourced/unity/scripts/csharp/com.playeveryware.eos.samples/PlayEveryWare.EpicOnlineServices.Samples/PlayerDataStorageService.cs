using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices.PlayerDataStorage;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000065")]
public class PlayerDataStorageService : StorageService<PlayerDataStorageFileTransferRequestWrapper>
{
	[CompilerGenerated]
	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x48")]
	private Action m_OnFileListUpdated;

	[Token(Token = "0x40001C7")]
	private static readonly Lazy<PlayerDataStorageService> s_LazyInstance;

	[Token(Token = "0x17000016")]
	public static PlayerDataStorageService Instance
	{
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x1C27A10", Offset = "0x1C23A10", Length = "0x78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000004")]
	public event Action OnFileListUpdated
	{
		[CompilerGenerated]
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x1C278B0", Offset = "0x1C238B0", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x1C27960", Offset = "0x1C23960", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x1C27A88", Offset = "0x1C23A88", Length = "0x8")]
	private PlayerDataStorageService()
	{
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x1C27A90", Offset = "0x1C23A90", Length = "0x168")]
	public void QueryFileList()
	{
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x1C27BF8", Offset = "0x1C23BF8", Length = "0x358")]
	public void DownloadFile(string fileName, Action downloadCompletedCallback = null)
	{
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x1C27F58", Offset = "0x1C23F58", Length = "0x480")]
	public bool StartFileDataUpload(string fileName, Action fileCreatedCallback = null)
	{
		return false;
	}

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x1C283D8", Offset = "0x1C243D8", Length = "0x4AC")]
	private void SetFileList(List<string> fileNames)
	{
	}

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x1C28884", Offset = "0x1C24884", Length = "0x9C")]
	public void AddFile(string fileName, string fileContent, Action fileCreatedCallback = null)
	{
	}

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x1C28978", Offset = "0x1C24978", Length = "0x1EC")]
	public void CopyFile(string sourceFileName, string destinationFileName)
	{
	}

	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x1C28B64", Offset = "0x1C24B64", Length = "0x1C8")]
	public void DeleteFile(string fileName)
	{
	}

	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x1C28D2C", Offset = "0x1C24D2C", Length = "0x70")]
	public string GetCachedFileContent(string fileName)
	{
		return null;
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x1C28920", Offset = "0x1C24920", Length = "0x58")]
	private bool EraseLocalData(string entryName)
	{
		return false;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x1C28D9C", Offset = "0x1C24D9C", Length = "0x1EC")]
	private WriteResult SendData(string fileName, out ArraySegment<byte> data)
	{
		data = default;
		return (WriteResult)0;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x1C28F88", Offset = "0x1C24F88", Length = "0x188")]
	private void FinishFileUpload(string fileName, Action fileUploadCallback = null)
	{
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x1C29110", Offset = "0x1C25110", Length = "0x10")]
	protected override void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x1C29120", Offset = "0x1C25120", Length = "0x88")]
	protected override Task InternalRefreshAsync()
	{
		return null;
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x1C291A8", Offset = "0x1C251A8", Length = "0x480")]
	private void OnQueryFileListCompleted(ref QueryFileListCallbackInfo data)
	{
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x1C29628", Offset = "0x1C25628", Length = "0xD4")]
	private ReadResult OnFileDataReceived(ref ReadFileDataCallbackInfo data)
	{
		return (ReadResult)0;
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x1C296FC", Offset = "0x1C256FC", Length = "0xE4")]
	private void OnFileReceived(ref ReadFileCallbackInfo data)
	{
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x1C297E0", Offset = "0x1C257E0", Length = "0x118")]
	private WriteResult OnFileDataSend(ref WriteFileDataCallbackInfo data, out ArraySegment<byte> outDataBuffer)
	{
		outDataBuffer = default;
		return (WriteResult)0;
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x1C298F8", Offset = "0x1C258F8", Length = "0x1F8")]
	private void OnFileSent(ref WriteFileCallbackInfo data)
	{
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x1C29AF0", Offset = "0x1C25AF0", Length = "0x15C")]
	private void OnFileTransferProgressUpdated(ref FileTransferProgressCallbackInfo data)
	{
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x1C29C4C", Offset = "0x1C25C4C", Length = "0x144")]
	private void OnFileCopied(ref DuplicateFileCallbackInfo data)
	{
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x1C29D90", Offset = "0x1C25D90", Length = "0x144")]
	private void OnFileRemoved(ref DeleteFileCallbackInfo data)
	{
	}
}
