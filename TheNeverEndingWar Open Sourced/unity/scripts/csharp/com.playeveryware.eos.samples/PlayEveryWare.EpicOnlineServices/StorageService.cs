using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using PlayEveryWare.EpicOnlineServices.Events;
using PlayEveryWare.EpicOnlineServices.Samples;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000010")]
public abstract class StorageService<T> : EOSService
{
	[Token(Token = "0x2000011")]
	protected enum FileTransferResult
	{
		[Token(Token = "0x4000033")]
		FailRequest,
		[Token(Token = "0x4000034")]
		CancelRequest,
		[Token(Token = "0x4000035")]
		ContinueReading
	}

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x0")]
	protected T CurrentTransferHandle;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x0")]
	protected string CurrentTransferName;

	[CompilerGenerated]
	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x0")]
	private EOSResultEventHandler m_OnFileDownloaded;

	[Token(Token = "0x400002F")]
	protected const uint MAX_CHUNK_SIZE = 4096u;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x0")]
	protected Dictionary<string, EOSTransferInProgress> _transfersInProgress;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x0")]
	protected Dictionary<string, string> _locallyCachedData;

	[Token(Token = "0x14000002")]
	public event EOSResultEventHandler OnFileDownloaded
	{
		[CompilerGenerated]
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x23568B4", Offset = "0x23528B4", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x2356964", Offset = "0x2352964", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x2356A14", Offset = "0x2352A14", Length = "0x144")]
	protected void ClearCurrentTransfer()
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x2356B58", Offset = "0x2352B58", Length = "0x8")]
	public Dictionary<string, string> GetLocallyCachedData()
	{
		return null;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x2356B60", Offset = "0x2352B60", Length = "0x244")]
	protected bool TryCancelTransferHandle()
	{
		return false;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x2356DA4", Offset = "0x2352DA4", Length = "0x304")]
	protected void FinishFileDownload(string fileName, Result result)
	{
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x23570A8", Offset = "0x23530A8", Length = "0x44")]
	protected bool IsTransferring()
	{
		return false;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x23570EC", Offset = "0x23530EC", Length = "0x16C")]
	protected void CancelCurrentTransfer()
	{
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x2357258", Offset = "0x2353258", Length = "0x2C4")]
	protected FileTransferResult ReceiveData(string fileName, ArraySegment<byte> data, uint totalSize)
	{
		return default;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x235751C", Offset = "0x235351C", Length = "0x100")]
	protected StorageService()
		: base(requiresAuthentication: false)
	{
	}
}
