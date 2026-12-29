using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000079")]
public abstract class SampleMenu : MonoBehaviour
{
	[Header("Controller")]
	[Token(Token = "0x400020F")]
	[FieldOffset(Offset = "0x20")]
	public GameObject UIFirstSelected;

	[Token(Token = "0x4000210")]
	[FieldOffset(Offset = "0x28")]
	public GameObject UIParent;

	[Token(Token = "0x4000211")]
	[FieldOffset(Offset = "0x30")]
	private bool? _hidden;

	[Token(Token = "0x1700001A")]
	public bool Hidden
	{
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x1C2F984", Offset = "0x1C2B984", Length = "0x18")]
		get
		{
			return false;
		}
		[Token(Token = "0x6000305")]
		[Address(RVA = "0x1C2F99C", Offset = "0x1C2B99C", Length = "0x30")]
		private set
		{
		}
	}

	[Token(Token = "0x1700001B")]
	[field: Token(Token = "0x4000212")]
	[field: FieldOffset(Offset = "0x32")]
	public bool RequiresAuthentication
	{
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x1C2F9CC", Offset = "0x1C2B9CC", Length = "0x8")]
		get;
	}

	[Token(Token = "0x1700001C")]
	[field: Token(Token = "0x4000213")]
	[field: FieldOffset(Offset = "0x33")]
	public bool StartsHidden
	{
		[Token(Token = "0x6000307")]
		[Address(RVA = "0x1C2F9D4", Offset = "0x1C2B9D4", Length = "0x8")]
		get;
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0x1C2D944", Offset = "0x1C29944", Length = "0x30")]
	protected SampleMenu(bool startsHidden = true, bool requiresAuthentication = true)
	{
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x1C2F9DC", Offset = "0x1C2B9DC", Length = "0x14")]
	private void OnAuthenticationChanged(bool authenticated, AuthenticationListener.LoginChangeKind authenticationChangeType)
	{
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x1C2C558", Offset = "0x1C28558", Length = "0xB8")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x1C2C6DC", Offset = "0x1C286DC", Length = "0xB8")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x1C2FC80", Offset = "0x1C2BC80", Length = "0x10")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x1C2FC90", Offset = "0x1C2BC90", Length = "0x4")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x1C2F9F0", Offset = "0x1C2B9F0", Length = "0x1B0")]
	public void Show()
	{
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x1C2FBA0", Offset = "0x1C2BBA0", Length = "0xE0")]
	public void Hide()
	{
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x1C2FE78", Offset = "0x1C2BE78", Length = "0x4")]
	protected virtual void ShowInternal()
	{
	}

	[Token(Token = "0x6000311")]
	[Address(RVA = "0x1C2FE7C", Offset = "0x1C2BE7C", Length = "0x4")]
	protected virtual void HideInternal()
	{
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x1C2FC94", Offset = "0x1C2BC94", Length = "0x1E4")]
	private void SetSelected(bool reset = true)
	{
	}

	[Conditional("SAMPLE_MENU_DEBUG")]
	[Token(Token = "0x6000313")]
	[Address(RVA = "0x1C2FE80", Offset = "0x1C2BE80", Length = "0xB0")]
	protected void Log(string message, [CallerMemberName] string memberName = "")
	{
	}
}
