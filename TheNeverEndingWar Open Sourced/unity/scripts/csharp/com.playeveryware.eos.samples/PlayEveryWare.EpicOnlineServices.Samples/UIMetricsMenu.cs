using System.Text.RegularExpressions;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B6")]
public class UIMetricsMenu : SampleMenu
{
	[Token(Token = "0x4000390")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField DisplayNameVal;

	[Token(Token = "0x4000391")]
	[FieldOffset(Offset = "0x40")]
	public Dropdown ControllerTypeDropdown;

	[Token(Token = "0x4000392")]
	[FieldOffset(Offset = "0x48")]
	public UIConsoleInputField ServerIpVal;

	[Token(Token = "0x4000393")]
	[FieldOffset(Offset = "0x50")]
	public Text ErrorMessageTxt;

	[Token(Token = "0x4000394")]
	[FieldOffset(Offset = "0x58")]
	public UIConsoleInputField SessionIdVal;

	[Token(Token = "0x4000395")]
	[FieldOffset(Offset = "0x60")]
	public Button BeginBtn;

	[Token(Token = "0x4000396")]
	[FieldOffset(Offset = "0x68")]
	public Button EndBtn;

	[Token(Token = "0x4000397")]
	[FieldOffset(Offset = "0x70")]
	private readonly Regex _ipv4Validator;

	[Token(Token = "0x4000398")]
	[FieldOffset(Offset = "0x78")]
	private readonly Regex _ipv6Validator;

	[Token(Token = "0x4000399")]
	[FieldOffset(Offset = "0x80")]
	private EOSMetricsManager MetricsManager;

	[Token(Token = "0x400039A")]
	[FieldOffset(Offset = "0x88")]
	private EOSUserInfoManager UserInfoManager;

	[Token(Token = "0x17000031")]
	[field: Token(Token = "0x400039B")]
	[field: FieldOffset(Offset = "0x90")]
	private bool Initialized
	{
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x1C4AE70", Offset = "0x1C46E70", Length = "0x8")]
		get;
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x1C4AE78", Offset = "0x1C46E78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x1C4AE80", Offset = "0x1C46E80", Length = "0x4")]
	private void Start()
	{
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x1C4AE84", Offset = "0x1C46E84", Length = "0x2BC")]
	private void Initialize()
	{
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x1C4B1A0", Offset = "0x1C471A0", Length = "0x88")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x1C4B228", Offset = "0x1C47228", Length = "0xA0")]
	private bool ValidateIp(ref string ip)
	{
		return false;
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x1C4B2C8", Offset = "0x1C472C8", Length = "0xA8")]
	private void LogError(string error)
	{
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1C4B370", Offset = "0x1C47370", Length = "0x7C")]
	private bool CheckError()
	{
		return false;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1C4B140", Offset = "0x1C47140", Length = "0x60")]
	private void UpdateButtons()
	{
	}

	[Token(Token = "0x60004D1")]
	[Address(RVA = "0x1C4B3EC", Offset = "0x1C473EC", Length = "0x238")]
	public void BeginSessionOnClick()
	{
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x1C4B624", Offset = "0x1C47624", Length = "0x28")]
	public void EndSessionOnClick()
	{
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x1C4B64C", Offset = "0x1C4764C", Length = "0x4")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x60004D4")]
	[Address(RVA = "0x1C4B650", Offset = "0x1C47650", Length = "0x23C")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x1C4B88C", Offset = "0x1C4788C", Length = "0xE4")]
	private void OnLocalUserQueryFinished(EpicAccountId UserId, Result QueryResult)
	{
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x1C4B970", Offset = "0x1C47970", Length = "0xD0")]
	public UIMetricsMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
