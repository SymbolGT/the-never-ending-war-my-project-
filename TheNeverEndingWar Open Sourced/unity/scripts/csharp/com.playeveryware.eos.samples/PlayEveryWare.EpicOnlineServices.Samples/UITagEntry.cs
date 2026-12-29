using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C7")]
public class UITagEntry : MonoBehaviour
{
	[Token(Token = "0x40003F2")]
	[FieldOffset(Offset = "0x20")]
	public Text TagTxt;

	[Token(Token = "0x6000541")]
	[Address(RVA = "0x1C51C6C", Offset = "0x1C4DC6C", Length = "0x8")]
	public UITagEntry()
	{
	}
}
