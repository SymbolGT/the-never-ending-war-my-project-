using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.EventSystems;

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

	[CompilerGenerated]
	[Token(Token = "0x4000212")]
	[FieldOffset(Offset = "0x32")]
	private readonly bool RequiresAuthentication__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000213")]
	[FieldOffset(Offset = "0x33")]
	private readonly bool StartsHidden__BackingField;

	[Token(Token = "0x1700001A")]
	public unsafe bool Hidden
	{
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x1C2F984", Offset = "0x1C2B984", Length = "0x18")]
		get
		{
			bool? flag = (bool?)(object)(this + 48);
			if (flag != (object)0)
			{
				return ((bool?*)flag)->Value;
			}
			return true;
		}
		[Token(Token = "0x6000305")]
		[Address(RVA = "0x1C2F99C", Offset = "0x1C2B99C", Length = "0x30")]
		private set
		{
			bool? flag = value;
			_hidden = (bool?)(object)0;
		}
	}

	[Token(Token = "0x1700001B")]
	public bool RequiresAuthentication
	{
		[CompilerGenerated]
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x1C2F9CC", Offset = "0x1C2B9CC", Length = "0x8")]
		get
		{
			return RequiresAuthentication__BackingField;
		}
	}

	[Token(Token = "0x1700001C")]
	public bool StartsHidden
	{
		[CompilerGenerated]
		[Token(Token = "0x6000307")]
		[Address(RVA = "0x1C2F9D4", Offset = "0x1C2B9D4", Length = "0x8")]
		get
		{
			return StartsHidden__BackingField;
		}
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0x1C2D944", Offset = "0x1C29944", Length = "0x30")]
	protected SampleMenu(bool startsHidden = true, bool requiresAuthentication = true)
	{
		StartsHidden__BackingField = startsHidden;
		RequiresAuthentication__BackingField = requiresAuthentication;
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x1C2F9DC", Offset = "0x1C2B9DC", Length = "0x14")]
	private void OnAuthenticationChanged(bool authenticated, AuthenticationListener.LoginChangeKind authenticationChangeType)
	{
		bool flag = !authenticated;
		object obj = !flag;
		if (obj == null && ~(RequiresAuthentication__BackingField ? 1u : 0u) == 0)
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x1C2C558", Offset = "0x1C28558", Length = "0xB8")]
	protected virtual void Awake()
	{
		// not recovered: Unmanaged memory load: [3CE0F50]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4220]
		object obj2 = 0;
		AuthenticationListener instance = AuthenticationListener.Instance;
		AuthenticationListener.AuthenticationChangedEventHandler value = new AuthenticationListener.AuthenticationChangedEventHandler(this, (IntPtr)obj2);
		instance.AuthenticationChanged += value;
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x1C2C6DC", Offset = "0x1C286DC", Length = "0xB8")]
	protected virtual void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CE0F50]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4220]
		object obj2 = 0;
		AuthenticationListener instance = AuthenticationListener.Instance;
		AuthenticationListener.AuthenticationChangedEventHandler value = new AuthenticationListener.AuthenticationChangedEventHandler(this, (IntPtr)obj2);
		instance.AuthenticationChanged -= value;
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x1C2FC80", Offset = "0x1C2BC80", Length = "0x10")]
	protected virtual void OnEnable()
	{
		if (~(StartsHidden__BackingField ? 1u : 0u) == 0)
		{
			Hide();
		}
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x1C2FC90", Offset = "0x1C2BC90", Length = "0x4")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x1C2F9F0", Offset = "0x1C2B9F0", Length = "0x1B0")]
	public unsafe void Show()
	{
		if (~(RequiresAuthentication__BackingField ? 1u : 0u) == 0)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v164 @ X0_v33+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v19+10]
			bool flag = (Handle)0 == null;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v54 @ X8_v19+10]
			if (!((ProductUserId)0).IsValid())
			{
				return;
			}
		}
		bool? flag3 = (bool?)(object)(this + 48);
		if (flag3 == (object)0 || ((bool?*)flag3)->Value)
		{
			bool flag4 = null == UIParent;
			bool flag5 = !flag4;
			object obj5 = !flag5;
			if (obj5 == null)
			{
				UIParent.SetActive(value: true);
			}
			GameObject gameObject = base.gameObject;
			bool flag6 = null == gameObject;
			bool flag7 = !flag6;
			object obj6 = !flag7;
			if (obj6 == null)
			{
				GameObject gameObject2 = base.gameObject;
				gameObject2.SetActive(value: true);
				SetSelected();
				bool? flag8 = false;
				nint num = (nint)this;
				_hidden = (bool?)(object)0;
				// not recovered: Indirect call: [v107 @ X9_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>)+1B0] (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x1C2FBA0", Offset = "0x1C2BBA0", Length = "0xE0")]
	public unsafe void Hide()
	{
		bool? flag = (bool?)(object)(this + 48);
		if (flag != (object)0)
		{
			bool value = ((bool?*)flag)->Value;
			bool flag2 = !value;
			object obj = !flag2;
			if (obj != null)
			{
				return;
			}
		}
		bool flag3 = null == UIParent;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 == null)
		{
			UIParent.SetActive(value: false);
		}
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		bool? flag5 = true;
		nint num = (nint)this;
		_hidden = (bool?)(object)0;
		// not recovered: Indirect call: [v60 @ X9_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>)+1C0] (should have been resolved before IL gen)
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
		EventSystem current = EventSystem.current;
		if (null == current)
		{
			return;
		}
		if (null == UIFirstSelected)
		{
			// not recovered: Unmanaged memory load: [3CE4318]
			object message = 0;
			Debug.LogWarning(message);
		}
		else if (UIFirstSelected.activeSelf && UIFirstSelected.activeInHierarchy)
		{
			bool flag = !reset;
			object obj = !flag;
			if (obj == null)
			{
				EventSystem current2 = EventSystem.current;
				bool flag2 = null != current2.m_CurrentSelected;
				bool flag3 = !flag2;
				object obj2 = !flag3;
				if (obj2 != null)
				{
					return;
				}
			}
			EventSystem current3 = EventSystem.current;
			bool flag4 = UIFirstSelected == current3.m_CurrentSelected;
			bool flag5 = !flag4;
			object obj3 = !flag5;
			if (obj3 == null)
			{
				EventSystem current4 = EventSystem.current;
				current4.SetSelectedGameObject(UIFirstSelected);
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4320]
			object message2 = 0;
			Debug.Log(message2);
		}
	}

	[Conditional("SAMPLE_MENU_DEBUG")]
	[Token(Token = "0x6000313")]
	[Address(RVA = "0x1C2FE80", Offset = "0x1C2BE80", Length = "0xB0")]
	protected void Log(string message, [CallerMemberName] string memberName = "")
	{
		// not recovered: Unmanaged memory load: [3CE4328]
		object format = 0;
		// not recovered: Method not found @1833738
		object arg = default;
		string message2 = string.Format((string)format, arg, message, memberName);
		Debug.Log(message2);
	}
}
