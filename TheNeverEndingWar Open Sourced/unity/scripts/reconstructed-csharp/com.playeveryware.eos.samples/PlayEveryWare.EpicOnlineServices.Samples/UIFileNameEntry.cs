using System;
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
		Action<string> fileNameOnClick = FileNameOnClick;
		if (FileNameOnClick != null)
		{
			Text fileNameTxt = FileNameTxt;
			nint num = (nint)fileNameTxt;
			// not recovered: Indirect call: [v47 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			IntPtr method_code = ((Delegate)fileNameOnClick).method_code;
			IntPtr method = ((Delegate)fileNameOnClick).method;
			IntPtr invoke_impl = ((Delegate)fileNameOnClick).invoke_impl;
			// not recovered: Indirect jump: v54 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE5340]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x600054E")]
	[Address(RVA = "0x1C531A4", Offset = "0x1C4F1A4", Length = "0x8")]
	public UIFileNameEntry()
	{
	}
}
