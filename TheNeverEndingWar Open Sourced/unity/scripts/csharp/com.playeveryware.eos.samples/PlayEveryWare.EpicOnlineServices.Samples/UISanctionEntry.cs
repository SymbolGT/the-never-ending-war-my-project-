using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000C2")]
public class UISanctionEntry : MonoBehaviour
{
	[Token(Token = "0x40003DC")]
	[FieldOffset(Offset = "0x20")]
	public Text TimePlaced;

	[Token(Token = "0x40003DD")]
	[FieldOffset(Offset = "0x28")]
	public Text Action;

	[Token(Token = "0x6000526")]
	[Address(RVA = "0x1C50100", Offset = "0x1C4C100", Length = "0x8")]
	public UISanctionEntry()
	{
	}
}
