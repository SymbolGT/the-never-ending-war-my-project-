using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009D")]
public class UILeaderboardEntry : MonoBehaviour
{
	[Token(Token = "0x40002BB")]
	[FieldOffset(Offset = "0x20")]
	public Text RankTxt;

	[Token(Token = "0x40002BC")]
	[FieldOffset(Offset = "0x28")]
	public Text NameTxt;

	[Token(Token = "0x40002BD")]
	[FieldOffset(Offset = "0x30")]
	public Text ScoreTxt;

	[Token(Token = "0x60003E1")]
	[Address(RVA = "0x1C38B70", Offset = "0x1C34B70", Length = "0x8")]
	public UILeaderboardEntry()
	{
	}
}
