using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CC")]
public class CopyToClipboard : MonoBehaviour
{
	[Token(Token = "0x4000409")]
	[FieldOffset(Offset = "0x20")]
	public Text Source;

	[Token(Token = "0x6000560")]
	[Address(RVA = "0x1C545A0", Offset = "0x1C505A0", Length = "0x90")]
	public void CopyOnClick()
	{
	}

	[Token(Token = "0x6000561")]
	[Address(RVA = "0x1C54630", Offset = "0x1C50630", Length = "0x8")]
	public CopyToClipboard()
	{
	}
}
