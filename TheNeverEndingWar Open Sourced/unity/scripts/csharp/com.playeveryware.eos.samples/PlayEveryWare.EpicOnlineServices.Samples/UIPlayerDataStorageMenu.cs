using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C5")]
public class UIPlayerDataStorageMenu : SampleMenu
{
	[Header("Player Data Storage UI")]
	[Token(Token = "0x40003E5")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField NewFileNameTextBox;

	[Token(Token = "0x40003E6")]
	[FieldOffset(Offset = "0x40")]
	public GameObject FilesContentParent;

	[Token(Token = "0x40003E7")]
	[FieldOffset(Offset = "0x48")]
	public GameObject UIFileNameEntryPrefab;

	[Token(Token = "0x40003E8")]
	[FieldOffset(Offset = "0x50")]
	public Text RemoteViewText;

	[Token(Token = "0x40003E9")]
	[FieldOffset(Offset = "0x58")]
	public Text LocalViewText;

	[Token(Token = "0x40003EA")]
	[FieldOffset(Offset = "0x60")]
	public Text CurrentFileNameText;

	[Token(Token = "0x40003EB")]
	[FieldOffset(Offset = "0x68")]
	public Dropdown AddItemDropdown;

	[Token(Token = "0x40003EC")]
	[FieldOffset(Offset = "0x70")]
	private string currentSelectedFile;

	[Token(Token = "0x40003ED")]
	[FieldOffset(Offset = "0x78")]
	private PlayerDataInventory currentInventory;

	[Token(Token = "0x40003EE")]
	[FieldOffset(Offset = "0x80")]
	private HashSet<string> fileNames;

	[Token(Token = "0x40003EF")]
	[FieldOffset(Offset = "0x88")]
	private List<UIFileNameEntry> fileNameUIEntries;

	[Token(Token = "0x600052C")]
	[Address(RVA = "0x1C50300", Offset = "0x1C4C300", Length = "0x90")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600052D")]
	[Address(RVA = "0x1C50390", Offset = "0x1C4C390", Length = "0xAC")]
	private void Start()
	{
	}

	[Token(Token = "0x600052E")]
	[Address(RVA = "0x1C5043C", Offset = "0x1C4C43C", Length = "0x5CC")]
	private void UpdateFileListUI()
	{
	}

	[Token(Token = "0x600052F")]
	[Address(RVA = "0x1C50A08", Offset = "0x1C4CA08", Length = "0x12C")]
	public void RefreshButtonOnClick()
	{
	}

	[Token(Token = "0x6000530")]
	[Address(RVA = "0x1C50B34", Offset = "0x1C4CB34", Length = "0x1D4")]
	public void NewFileButtonOnClick()
	{
	}

	[Token(Token = "0x6000531")]
	[Address(RVA = "0x1C50D08", Offset = "0x1C4CD08", Length = "0x180")]
	public void SaveButtonOnClick()
	{
	}

	[Token(Token = "0x6000532")]
	[Address(RVA = "0x1C50E88", Offset = "0x1C4CE88", Length = "0x1F4")]
	public void DownloadButtonOnClick()
	{
	}

	[Token(Token = "0x6000533")]
	[Address(RVA = "0x1C5107C", Offset = "0x1C4D07C", Length = "0x1C8")]
	public void DuplicateButtonOnClick()
	{
	}

	[Token(Token = "0x6000534")]
	[Address(RVA = "0x1C51244", Offset = "0x1C4D244", Length = "0x120")]
	public void DeleteButtonOnClick()
	{
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x1C51364", Offset = "0x1C4D364", Length = "0xD4")]
	private void FileListOnClick(string fileName)
	{
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x1C51438", Offset = "0x1C4D438", Length = "0x1C4")]
	private void UpdateRemoteView(string fileName)
	{
	}

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1C51604", Offset = "0x1C4D604", Length = "0x204")]
	public void AddItemOnClick()
	{
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1C51808", Offset = "0x1C4D808", Length = "0xC8")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1C518D0", Offset = "0x1C4D8D0", Length = "0xF0")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1C519C0", Offset = "0x1C4D9C0", Length = "0xD0")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x1C51A90", Offset = "0x1C4DA90", Length = "0xAC")]
	public void NeedSelectedFileHandler(SelectableStateHandler toUpdate)
	{
	}

	[Token(Token = "0x600053C")]
	[Address(RVA = "0x1C51B3C", Offset = "0x1C4DB3C", Length = "0x104")]
	public UIPlayerDataStorageMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
