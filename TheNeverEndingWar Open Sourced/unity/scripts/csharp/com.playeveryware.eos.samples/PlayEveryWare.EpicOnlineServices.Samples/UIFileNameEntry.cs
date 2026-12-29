using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C9")]
public class UIFileNameEntry : MonoBehaviour
{
	[Token(Token = "0x40003FB")]
	[FieldOffset(Offset = "0x20")]
	public Text FileNameTxt;

	[Token(Token = "0x40003FC")]
	[FieldOffset(Offset = "0x28")]
	public Action<string> FileNameOnClick;

	[Token(Token = "0x600054D")]
	[Address(RVA = "0x1C530F8", Offset = "0x1C4F0F8", Length = "0xAC")]
	public void FileNameOnClickHandler()
	{
	}

	[Token(Token = "0x600054E")]
	[Address(RVA = "0x1C531A4", Offset = "0x1C4F1A4", Length = "0x8")]
	public UIFileNameEntry()
	{
	}
}
