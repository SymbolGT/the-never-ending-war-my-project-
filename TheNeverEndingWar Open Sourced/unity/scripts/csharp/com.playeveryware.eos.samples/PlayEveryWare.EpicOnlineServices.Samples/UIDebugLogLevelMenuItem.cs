using Cpp2ILInjected;
using Epic.OnlineServices.Logging;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000081")]
public class UIDebugLogLevelMenuItem : MonoBehaviour
{
	[Token(Token = "0x4000240")]
	[FieldOffset(Offset = "0x20")]
	public UIDebugLog DebugLog;

	[Token(Token = "0x4000241")]
	[FieldOffset(Offset = "0x28")]
	public Text CategoryText;

	[Token(Token = "0x4000242")]
	[FieldOffset(Offset = "0x30")]
	public Dropdown LogLevelDropdown;

	[Token(Token = "0x4000243")]
	[FieldOffset(Offset = "0x38")]
	private LogCategory logCategory;

	[Token(Token = "0x4000244")]
	private static LogCategory selectedCategory;

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x1C31208", Offset = "0x1C2D208", Length = "0x98")]
	public void SetCategory(LogCategory Category)
	{
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x1C326E0", Offset = "0x1C2E6E0", Length = "0x8")]
	public LogCategory GetCategory()
	{
		return LogCategory.Core;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x1C312A0", Offset = "0x1C2D2A0", Length = "0x198")]
	public void SetLevel(LogLevel Level)
	{
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x1C326F0", Offset = "0x1C2E6F0", Length = "0xFC")]
	public LogLevel GetLevel()
	{
		return LogLevel.Off;
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1C327EC", Offset = "0x1C2E7EC", Length = "0xF8")]
	private LogLevel GetLevel(int optionIndex)
	{
		return LogLevel.Off;
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0x1C30ECC", Offset = "0x1C2CECC", Length = "0x1D8")]
	public void InitDropdown()
	{
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x1C328E4", Offset = "0x1C2E8E4", Length = "0x34")]
	public void OnValueChanged(int newValue)
	{
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x1C32918", Offset = "0x1C2E918", Length = "0x54")]
	public void OnPointerDown()
	{
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x1C3296C", Offset = "0x1C2E96C", Length = "0x9C")]
	public void OnSelect()
	{
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x1C32A08", Offset = "0x1C2EA08", Length = "0x18")]
	private void ScrollToItem()
	{
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x1C32A20", Offset = "0x1C2EA20", Length = "0x8")]
	public UIDebugLogLevelMenuItem()
	{
	}
}
