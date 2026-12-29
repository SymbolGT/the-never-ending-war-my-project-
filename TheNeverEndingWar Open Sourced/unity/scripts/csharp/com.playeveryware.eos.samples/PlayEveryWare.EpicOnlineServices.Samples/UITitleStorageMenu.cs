using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C8")]
public class UITitleStorageMenu : SampleMenu
{
	[Header("Title Storage UI")]
	[Token(Token = "0x40003F3")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField AddTagTextBox;

	[Token(Token = "0x40003F4")]
	[FieldOffset(Offset = "0x40")]
	public UIConsoleInputField FileNameTextBox;

	[Token(Token = "0x40003F5")]
	[FieldOffset(Offset = "0x48")]
	public GameObject TagContentParent;

	[Token(Token = "0x40003F6")]
	[FieldOffset(Offset = "0x50")]
	public GameObject UITagEntryPrefab;

	[Token(Token = "0x40003F7")]
	[FieldOffset(Offset = "0x58")]
	public GameObject FileNameContentParent;

	[Token(Token = "0x40003F8")]
	[FieldOffset(Offset = "0x60")]
	public GameObject UIFileNameEntryPrefab;

	[Token(Token = "0x40003F9")]
	[FieldOffset(Offset = "0x68")]
	public Text FileContent;

	[Token(Token = "0x40003FA")]
	[FieldOffset(Offset = "0x70")]
	private List<string> CurrentTags;

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x1C51C74", Offset = "0x1C4DC74", Length = "0x60")]
	public void AddTagOnClick()
	{
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x1C51F70", Offset = "0x1C4DF70", Length = "0x344")]
	public void ClearTagsOnClick()
	{
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x1C522B4", Offset = "0x1C4E2B4", Length = "0x48")]
	public void AddPlatformTagOnClick()
	{
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x1C51CD4", Offset = "0x1C4DCD4", Length = "0x29C")]
	private bool AddTag(string tag)
	{
		return false;
	}

	[Token(Token = "0x6000546")]
	[Address(RVA = "0x1C522FC", Offset = "0x1C4E2FC", Length = "0x1A4")]
	public void QueryListOnClick()
	{
	}

	[Token(Token = "0x6000547")]
	[Address(RVA = "0x1C524A0", Offset = "0x1C4E4A0", Length = "0x658")]
	private void SetFileListUI(Result result)
	{
	}

	[Token(Token = "0x6000548")]
	[Address(RVA = "0x1C52AF8", Offset = "0x1C4EAF8", Length = "0x24")]
	public void FileNameEntryOnClick(string fileName)
	{
	}

	[Token(Token = "0x6000549")]
	[Address(RVA = "0x1C52B1C", Offset = "0x1C4EB1C", Length = "0x268")]
	public void DownloadOnClick()
	{
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x1C52D84", Offset = "0x1C4ED84", Length = "0x238")]
	public void UpdateFileContent(Result result)
	{
	}

	[Token(Token = "0x600054B")]
	[Address(RVA = "0x1C52FBC", Offset = "0x1C4EFBC", Length = "0xAC")]
	public void MustHaveAtLeastOneTagValidator(SelectableStateHandler toUpdate)
	{
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x1C53068", Offset = "0x1C4F068", Length = "0x90")]
	public UITitleStorageMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
