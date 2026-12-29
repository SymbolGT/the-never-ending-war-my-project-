using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using PlayEveryWare.EpicOnlineServices.Samples.Apple;
using PlayEveryWare.EpicOnlineServices.Samples.Discord;
using PlayEveryWare.EpicOnlineServices.Samples.Oculus;
using PlayEveryWare.EpicOnlineServices.Samples.OpenId;
using PlayEveryWare.EpicOnlineServices.Samples.Steam;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000AA")]
public class UILoginMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000AF")]
	private sealed class _003CSetConnectLogoutRetryVisibleRoutine_003Ed__83 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000356")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000357")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000358")]
		[FieldOffset(Offset = "0x20")]
		public UILoginMenu _003C_003E4__this;

		[Token(Token = "0x4000359")]
		[FieldOffset(Offset = "0x28")]
		public float delayHide;

		[Token(Token = "0x400035A")]
		[FieldOffset(Offset = "0x2C")]
		public Result result;

		[Token(Token = "0x400035B")]
		[FieldOffset(Offset = "0x30")]
		public bool visible;

		[Token(Token = "0x17000028")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600048D")]
			[Address(RVA = "0x1C47BA8", Offset = "0x1C43BA8", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x17000029")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600048F")]
			[Address(RVA = "0x1C47BE8", Offset = "0x1C43BE8", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600048A")]
		[Address(RVA = "0x1C4642C", Offset = "0x1C4242C", Length = "0x28")]
		public _003CSetConnectLogoutRetryVisibleRoutine_003Ed__83(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x1C478C8", Offset = "0x1C438C8", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x600048C")]
		[Address(RVA = "0x1C478CC", Offset = "0x1C438CC", Length = "0x2DC")]
		private bool MoveNext()
		{
			UILoginMenu uILoginMenu = _003C_003E4__this;
			object obj4;
			UnityEngine.Object obj5;
			if (_003C_003E1__state != 1)
			{
				bool flag = _003C_003E1__state == 0;
				object obj = !flag;
				if (obj != null)
				{
					goto IL_0443;
				}
				_003C_003E1__state = -1;
				if ((object)_003C_003E4__this != null)
				{
					if (!(uILoginMenu.ConnectLogoutRetryUI != null))
					{
						goto IL_0443;
					}
					if ((object)uILoginMenu.ConnectLogoutRetryUI != null)
					{
						if (uILoginMenu.ConnectLogoutRetryUI.activeSelf && delayHide > 0f)
						{
							// not recovered: Unmanaged memory load: [3CD4DC8]
							object obj2 = 0;
							WaitForSeconds waitForSeconds = new WaitForSeconds(delayHide);
							object obj3 = this + 24;
							obj3 = waitForSeconds;
							// not recovered: Method not found @1833880
							_ = 1;
							return true;
						}
						obj4 = _003C_003E4__this + 176;
						obj5 = (UnityEngine.Object)obj4;
						goto IL_048d;
					}
				}
			}
			else
			{
				_003C_003E1__state = -1;
				if ((object)_003C_003E4__this != null)
				{
					obj4 = _003C_003E4__this + 176;
					obj5 = (UnityEngine.Object)obj4;
					goto IL_048d;
				}
			}
			goto IL_0451;
			IL_04da:
			EventSystem current;
			GameObject selectedGameObject;
			current.SetSelectedGameObject(selectedGameObject);
			goto IL_0443;
			IL_0451:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0443:
			return false;
			IL_048d:
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj6 = 0;
				object obj7 = obj4;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE4E28]
				object format = 0;
				object arg = default;
				string text = string.Format((string)format, arg);
				if (obj4 == null)
				{
					goto IL_0451;
				}
				object obj8 = obj7;
				// not recovered: Indirect call: [v312 @ X8_v20+5E0] (should have been resolved before IL gen)
			}
			if ((object)uILoginMenu.ConnectLogoutRetryUI != null)
			{
				uILoginMenu.ConnectLogoutRetryUI.SetActive(visible);
				if (~(visible ? 1u : 0u) == 0)
				{
					if ((object)uILoginMenu.ConnectLogoutRetryUI != null)
					{
						Transform transform = uILoginMenu.ConnectLogoutRetryUI.transform;
						if ((object)transform != null)
						{
							transform.SetAsLastSibling();
							if (!(uILoginMenu.ConnectLogoutRetryButton != null))
							{
								goto IL_0443;
							}
							if ((object)uILoginMenu.ConnectLogoutRetryButton != null)
							{
								uILoginMenu.ConnectLogoutRetryButton.interactable = true;
								current = EventSystem.current;
								if ((object)uILoginMenu.ConnectLogoutRetryButton != null)
								{
									GameObject gameObject = uILoginMenu.ConnectLogoutRetryButton.gameObject;
									if ((object)current != null)
									{
										selectedGameObject = gameObject;
										goto IL_04da;
									}
								}
							}
						}
					}
				}
				else
				{
					EventSystem current2 = EventSystem.current;
					if (!(current2 != null) || !(uILoginMenu.UIFirstSelected != null))
					{
						goto IL_0443;
					}
					current = EventSystem.current;
					if ((object)current != null)
					{
						selectedGameObject = uILoginMenu.UIFirstSelected;
						goto IL_04da;
					}
				}
			}
			goto IL_0451;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600048E")]
		[Address(RVA = "0x1C47BB0", Offset = "0x1C43BB0", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000B0")]
	private sealed class _003CStartLoginWithSteamDelayed_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400035C")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400035D")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400035E")]
		[FieldOffset(Offset = "0x20")]
		public float secondsToDelay;

		[Token(Token = "0x400035F")]
		[FieldOffset(Offset = "0x28")]
		public Action action;

		[Token(Token = "0x1700002A")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000493")]
			[Address(RVA = "0x1C47CB8", Offset = "0x1C43CB8", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x1700002B")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000495")]
			[Address(RVA = "0x1C47CF8", Offset = "0x1C43CF8", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x1C44EAC", Offset = "0x1C40EAC", Length = "0x28")]
		public _003CStartLoginWithSteamDelayed_003Ed__65(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x1C47BF0", Offset = "0x1C43BF0", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000492")]
		[Address(RVA = "0x1C47BF4", Offset = "0x1C43BF4", Length = "0xC4")]
		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					Action action = this.action;
					_003C_003E1__state = -1;
					if (this.action == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					// not recovered: Indirect call: v56.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4DC8]
				object obj = 0;
				_003C_003E1__state = -1;
				WaitForSeconds waitForSeconds = new WaitForSeconds(secondsToDelay);
				object obj2 = this + 24;
				obj2 = waitForSeconds;
				// not recovered: Method not found @1833880
				_003C_003E1__state = 1;
			}
			return _003C_003E1__state == 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x1C47CC0", Offset = "0x1C43CC0", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000B1")]
	private sealed class _003CTurnButtonOnAfter15Sec_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000360")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000361")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000362")]
		[FieldOffset(Offset = "0x20")]
		public UILoginMenu _003C_003E4__this;

		[Token(Token = "0x4000363")]
		[FieldOffset(Offset = "0x28")]
		private int _003Ci_003E5__2;

		[Token(Token = "0x1700002C")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000499")]
			[Address(RVA = "0x1C47E68", Offset = "0x1C43E68", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x1700002D")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600049B")]
			[Address(RVA = "0x1C47EA8", Offset = "0x1C43EA8", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000496")]
		[Address(RVA = "0x1C44CD0", Offset = "0x1C40CD0", Length = "0x28")]
		public _003CTurnButtonOnAfter15Sec_003Ed__63(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x1C47D00", Offset = "0x1C43D00", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000498")]
		[Address(RVA = "0x1C47D04", Offset = "0x1C43D04", Length = "0x164")]
		private unsafe bool MoveNext()
		{
			if (_003C_003E1__state != 1)
			{
				bool flag = _003C_003E1__state == 0;
				object obj = !flag;
				if (obj == null)
				{
					_003C_003E1__state = -1;
					_003Ci_003E5__2 = 15;
					goto IL_0159;
				}
				goto IL_025a;
			}
			UILoginMenu uILoginMenu = _003C_003E4__this;
			_003C_003E1__state = -1;
			if ((object)_003C_003E4__this != null)
			{
				Text loginButtonText = uILoginMenu.loginButtonText;
				int num = this + 40;
				string text = ((int*)num)->ToString();
				// not recovered: Unmanaged memory load: [3CD4FD0]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CE4E40]
				object obj3 = 0;
				string text2 = uILoginMenu._OriginalloginButtonText + (string)obj2 + text + (string)obj3;
				if ((object)uILoginMenu.loginButtonText != null)
				{
					nint num2 = (nint)loginButtonText;
					// not recovered: Indirect call: [v220 @ X8_v13 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
					int num3 = _003Ci_003E5__2 - 1;
					bool flag2 = num3 < 1;
					_003Ci_003E5__2 = num3;
					if (!flag2)
					{
						goto IL_0159;
					}
					if ((object)uILoginMenu.loginButton != null)
					{
						uILoginMenu.loginButton.enabled = true;
						Text loginButtonText2 = uILoginMenu.loginButtonText;
						if ((object)uILoginMenu.loginButtonText != null)
						{
							nint num4 = (nint)loginButtonText2;
							// not recovered: Indirect call: [v96 @ X8_v16 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
							goto IL_025a;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_025a:
			return false;
			IL_0159:
			// not recovered: Unmanaged memory load: [3CD51C0]
			object obj4 = 0;
			WaitForSecondsRealtime waitForSecondsRealtime = new WaitForSecondsRealtime(1f);
			object obj5 = this + 24;
			obj5 = waitForSecondsRealtime;
			// not recovered: Method not found @1833880
			_ = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x1C47E70", Offset = "0x1C43E70", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[Header("Authentication UI")]
	[Token(Token = "0x400031F")]
	[FieldOffset(Offset = "0x20")]
	public Text DemoTitle;

	[Token(Token = "0x4000320")]
	[FieldOffset(Offset = "0x28")]
	public Dropdown SceneSwitcherDropDown;

	[Token(Token = "0x4000321")]
	[FieldOffset(Offset = "0x30")]
	public Dropdown loginTypeDropdown;

	[Token(Token = "0x4000322")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform idContainer;

	[Token(Token = "0x4000323")]
	[FieldOffset(Offset = "0x40")]
	public Text idText;

	[Token(Token = "0x4000324")]
	[FieldOffset(Offset = "0x48")]
	public UIConsoleInputField idInputField;

	[Token(Token = "0x4000325")]
	[FieldOffset(Offset = "0x50")]
	public Text tokenText;

	[Token(Token = "0x4000326")]
	[FieldOffset(Offset = "0x58")]
	public UIConsoleInputField tokenInputField;

	[Token(Token = "0x4000327")]
	[FieldOffset(Offset = "0x60")]
	public UITooltip tokenTooltip;

	[Token(Token = "0x4000328")]
	[FieldOffset(Offset = "0x68")]
	public RectTransform connectTypeContainer;

	[Token(Token = "0x4000329")]
	[FieldOffset(Offset = "0x70")]
	public Dropdown connectTypeDropdown;

	[Token(Token = "0x400032A")]
	[FieldOffset(Offset = "0x78")]
	public Text loginButtonText;

	[Token(Token = "0x400032B")]
	[FieldOffset(Offset = "0x80")]
	private string _OriginalloginButtonText;

	[Token(Token = "0x400032C")]
	[FieldOffset(Offset = "0x88")]
	public Button loginButton;

	[Token(Token = "0x400032D")]
	[FieldOffset(Offset = "0x90")]
	private Coroutine PreventLogIn;

	[Token(Token = "0x400032E")]
	[FieldOffset(Offset = "0x98")]
	public Button logoutButton;

	[Token(Token = "0x400032F")]
	[FieldOffset(Offset = "0xA0")]
	public Button removePersistentTokenButton;

	[Token(Token = "0x4000330")]
	[FieldOffset(Offset = "0xA8")]
	public GameObject ConnectLogoutRetryUI;

	[Token(Token = "0x4000331")]
	[FieldOffset(Offset = "0xB0")]
	public Text ConnectLogoutResultCodeText;

	[Token(Token = "0x4000332")]
	[FieldOffset(Offset = "0xB8")]
	public Button ConnectLogoutRetryButton;

	[Token(Token = "0x4000333")]
	[FieldOffset(Offset = "0xC0")]
	public UnityEvent OnLogin;

	[Token(Token = "0x4000334")]
	[FieldOffset(Offset = "0xC8")]
	public UnityEvent OnLogout;

	[Header("Scene Information")]
	[Token(Token = "0x4000335")]
	[FieldOffset(Offset = "0xD0")]
	public SceneData SceneInformation;

	[Header("Controller")]
	[Token(Token = "0x4000336")]
	[FieldOffset(Offset = "0xD8")]
	public GameObject UIFirstSelected;

	[Token(Token = "0x4000337")]
	[FieldOffset(Offset = "0xE0")]
	public GameObject UIFindSelectable;

	[Token(Token = "0x4000338")]
	[FieldOffset(Offset = "0xE8")]
	private GameObject selectedGameObject;

	[Token(Token = "0x4000339")]
	private const LoginCredentialType connect = (LoginCredentialType)(-1);

	[Token(Token = "0x400033A")]
	[FieldOffset(Offset = "0xF0")]
	private LoginCredentialType loginType;

	[Token(Token = "0x400033B")]
	private const ExternalCredentialType invalidConnectType = (ExternalCredentialType)(-1);

	[Token(Token = "0x400033C")]
	[FieldOffset(Offset = "0xF4")]
	private ExternalCredentialType connectType;

	[Token(Token = "0x400033D")]
	[FieldOffset(Offset = "0xF8")]
	private EOSSignInWithAppleManager signInWithAppleManager;

	[Token(Token = "0x400033E")]
	public static string IdGlobalCache;

	[Token(Token = "0x400033F")]
	public static string TokenGlobalCache;

	[Token(Token = "0x4000340")]
	private static LoginCredentialType? LastSuccessLoginType;

	[Token(Token = "0x6000435")]
	[Address(RVA = "0x1C41274", Offset = "0x1C3D274", Length = "0x178")]
	private unsafe void Awake()
	{
		UIConsoleInputField uIConsoleInputField = idInputField;
		InputField inputField = uIConsoleInputField.InputField;
		// not recovered: Unmanaged memory load: [3CE4A10]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE49F8]
		object obj2 = 0;
		UnityAction<System.__Canon> call = new UnityAction<System.__Canon>(this, (IntPtr)obj2);
		((UnityEvent<System.__Canon>)(object)inputField.m_OnDidEndEdit).AddListener(call);
		UIConsoleInputField uIConsoleInputField2 = tokenInputField;
		InputField inputField2 = uIConsoleInputField2.InputField;
		// not recovered: Unmanaged memory load: [3CE4A00]
		object obj3 = 0;
		UnityAction<System.__Canon> call2 = new UnityAction<System.__Canon>(this, (IntPtr)obj3);
		// not recovered: Unmanaged memory load: [3CE4A08]
		object obj4 = 0;
		((UnityEvent<System.__Canon>)(object)inputField2.m_OnDidEndEdit).AddListener(call2);
		object obj5 = obj4;
		loginType = LoginCredentialType.AccountPortal;
		// not recovered: Unmanaged memory load: [v134 @ X0_v11+98]
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)((nint)0 + (nint)16);
		if (_Il2CppInt32Enum != (object)0)
		{
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum value = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum?*)_Il2CppInt32Enum)->Value;
			loginType = (LoginCredentialType)value;
		}
		IEnumerator routine = SetConnectLogoutRetryVisibleRoutine(visible: false);
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x6000436")]
	[Address(RVA = "0x1C41484", Offset = "0x1C3D484", Length = "0x68")]
	private void CacheIdInputField(string value)
	{
		// not recovered: Unmanaged memory load: [3CE4A08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj3 = 0;
		obj3 = value;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000437")]
	[Address(RVA = "0x1C414EC", Offset = "0x1C3D4EC", Length = "0x68")]
	private void CacheTokenField(string value)
	{
		// not recovered: Unmanaged memory load: [3CE4A08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000438")]
	[Address(RVA = "0x1C41554", Offset = "0x1C3D554", Length = "0xC8")]
	public void OnLoginTypeChanged(int value)
	{
		if (value > 2)
		{
			if (value != 3)
			{
				LoginCredentialType loginCredentialType;
				if (value != 4)
				{
					if (value != 5)
					{
						goto IL_0119;
					}
					loginCredentialType = (LoginCredentialType)(-1);
				}
				else
				{
					loginCredentialType = LoginCredentialType.ExchangeCode;
				}
				loginType = loginCredentialType;
			}
			else
			{
				loginType = LoginCredentialType.ExternalAuth;
				ConfigureUIForExternalAuth();
			}
		}
		else if (value != 1)
		{
			if (value != 2)
			{
				goto IL_0119;
			}
			loginType = LoginCredentialType.PersistentAuth;
			ConfigureUIForPersistentLogin();
		}
		else
		{
			loginType = LoginCredentialType.AccountPortal;
			ConfigureUIForAccountPortalLogin();
		}
		goto IL_012f;
		IL_012f:
		object obj = loginType + 1;
		ExternalCredentialType externalCredentialType;
		if (obj != null)
		{
			externalCredentialType = (ExternalCredentialType)(-1);
		}
		else
		{
			ExternalCredentialType externalCredentialType2 = GetConnectType();
			externalCredentialType = externalCredentialType2;
		}
		connectType = externalCredentialType;
		ConfigureUIForLogin();
		return;
		IL_0119:
		loginType = LoginCredentialType.Developer;
		ConfigureUIForDevAuthLogin();
		goto IL_012f;
	}

	[Token(Token = "0x6000439")]
	[Address(RVA = "0x1C4268C", Offset = "0x1C3E68C", Length = "0x30")]
	public void OnConnectDropdownChange()
	{
		object obj = loginType + 1;
		if (obj == null)
		{
			ExternalCredentialType externalCredentialType = GetConnectType();
			connectType = externalCredentialType;
			ConfigureUIForLogin();
		}
	}

	[Token(Token = "0x600043A")]
	[Address(RVA = "0x1C423F4", Offset = "0x1C3E3F4", Length = "0xB0")]
	private ExternalCredentialType GetConnectType()
	{
		if ((object)connectTypeDropdown != null)
		{
			List<Dropdown.OptionData> options = connectTypeDropdown.options;
			Dropdown dropdown = connectTypeDropdown;
			if ((object)connectTypeDropdown != null && options != null)
			{
				System.__Canon _Canon = ((List<System.__Canon>)(object)options)[dropdown.m_Value];
				if (_Canon != null)
				{
					// not recovered: Unmanaged memory load: [v44 @ X0_v6 (System.__Canon)+10]
					bool flag = Enum.TryParse<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((string)0, out var result);
					bool flag2 = !flag;
					object obj = !flag2;
					object obj2 = ~obj;
					if (obj2 == null)
					{
						return (ExternalCredentialType)result;
					}
					return (ExternalCredentialType)(-1);
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (ExternalCredentialType)ex;
	}

	[Token(Token = "0x600043B")]
	[Address(RVA = "0x1C426BC", Offset = "0x1C3E6BC", Length = "0x50")]
	public void Start()
	{
		Text text = loginButtonText;
		nint num = (nint)text;
		// not recovered: Indirect call: [v8 @ X8_v1 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
		object obj = this + 128;
		object obj2 = default;
		obj = obj2;
		// not recovered: Method not found @1833880
		InitConnectDropdown();
		ConfigureUIForLogin();
		SetupSceneDropdown();
	}

	[Token(Token = "0x600043C")]
	[Address(RVA = "0x1C42A34", Offset = "0x1C3EA34", Length = "0x32C")]
	private void SetupSceneDropdown()
	{
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DB8]
		object obj2 = 0;
		Scene activeScene = SceneManager.GetActiveScene();
		Scene scene = default;
		string text = scene.name;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v76 @ X8_v6+98]
		object obj5 = 0;
		string text2 = (string)obj5;
		List<System.__Canon> list = new List<System.__Canon>();
		System.__Canon _Canon = (System.__Canon)obj2;
		SceneData sceneInformation = SceneInformation;
		bool flag = (object)SceneInformation == null;
		string text3 = text;
		if (!flag)
		{
			SampleSceneInfo[] scenes = sceneInformation.scenes;
			bool flag2 = sceneInformation.scenes == null;
			text3 = text;
			if (!flag2)
			{
				object obj6 = scenes.Length;
				if (scenes.Length < 1)
				{
					goto IL_03b3;
				}
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj7 = 0;
				nint num2 = default;
				nint num = num2;
				object obj8 = 0;
				string text4 = (string)obj5;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag3;
					num2 = num;
					text3 = text;
					if (obj9 != null)
					{
						break;
					}
					object obj10 = (object)sceneInformation.scenes + obj8;
					// not recovered: Unmanaged memory load: [v209 @ X8_v22+20]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v209 @ X8_v22+20]
					bool flag4 = (nint)0 == 0;
					num2 = num;
					text3 = text;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v128 @ X26_v7+10]
						bool flag5 = (string)0 == text;
						// not recovered: Unmanaged memory load: [v128 @ X26_v7+18]
						_Canon = (System.__Canon)0;
						bool flag6 = !flag5;
						object obj12 = !flag6;
						object obj13 = ~obj12;
						System.__Canon _Canon2;
						if (obj13 == null)
						{
							// not recovered: Unmanaged memory load: [v128 @ X26_v7+18]
							_Canon2 = (System.__Canon)0;
						}
						else
						{
							_Canon2 = (System.__Canon)(object)text4;
						}
						bool flag7 = list == null;
						num2 = 0;
						text3 = text;
						if (!flag7)
						{
							System.__Canon[] items = list._items;
							object obj14 = obj7;
							int version = list._version + 1;
							list._version = version;
							bool flag8 = list._items == null;
							num2 = 0;
							text3 = text;
							if (!flag8)
							{
								bool flag9 = list._size < items.Length;
								object obj15 = !flag9;
								if (obj15 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag10 = list._size < items.Length;
									object obj16 = !flag10;
									num2 = 0;
									text3 = text;
									if (obj16 != null)
									{
										break;
									}
									object obj17 = list._items + list._size;
									object obj18 = obj17 + 32;
									obj18 = _Canon;
									// not recovered: Method not found @1833880
									num2 = 0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v107 @ X9_v8+38]
									object obj19 = 0;
									// not recovered: Unmanaged memory load: [v388 @ X8_v26+58]
									num2 = 0;
									list.AddWithResize(_Canon);
								}
								obj6 = scenes.Length;
								obj8++;
								bool flag11 = (nint)obj8 < scenes.Length;
								text2 = (string)(object)_Canon2;
								num = num2;
								text4 = (string)(object)_Canon2;
								if (flag11)
								{
									continue;
								}
								goto IL_03b3;
							}
						}
					}
					goto IL_05c2;
				}
				goto IL_05d0;
			}
		}
		goto IL_05c2;
		IL_05c2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05d0;
		IL_03b3:
		bool flag12 = string.IsNullOrEmpty(text2);
		bool flag13 = !flag12;
		object obj20 = !flag13;
		text3 = text;
		_Canon = null;
		if (obj20 == null)
		{
			bool flag14 = list == null;
			text3 = text;
			_Canon = null;
			if (!flag14)
			{
				// not recovered: Unmanaged memory load: [3CE4AB0]
				object obj21 = 0;
				_Canon = (System.__Canon)obj21;
				list.Sort();
				bool flag15 = (object)SceneSwitcherDropDown == null;
				text3 = text;
				if (!flag15)
				{
					SceneSwitcherDropDown.ClearOptions();
					bool flag16 = (object)SceneSwitcherDropDown == null;
					text3 = text;
					_Canon = null;
					if (!flag16)
					{
						// not recovered: Unmanaged memory load: [3CD7F08]
						text3 = (string)0;
						SceneSwitcherDropDown.AddOptions((List<string>)(object)list);
						nint num2 = (nint)text3;
						int num3 = list.IndexOf((System.__Canon)(object)text2);
						bool flag17 = (object)SceneSwitcherDropDown == null;
						_Canon = (System.__Canon)(object)text2;
						if (!flag17)
						{
							SceneSwitcherDropDown.value = num3;
							Dropdown sceneSwitcherDropDown = SceneSwitcherDropDown;
							bool flag18 = (object)SceneSwitcherDropDown == null;
							num2 = 0;
							_Canon = (System.__Canon)num3;
							if (!flag18)
							{
								// not recovered: Unmanaged memory load: [3CE4AE8]
								object obj22 = 0;
								// not recovered: Unmanaged memory load: [3CE4AE0]
								object obj23 = 0;
								UnityAction<int> call = new UnityAction<int>(this, (IntPtr)obj23);
								num2 = (nint)obj23;
								bool flag19 = sceneSwitcherDropDown.m_OnValueChanged == null;
								_Canon = (System.__Canon)(object)this;
								if (!flag19)
								{
									sceneSwitcherDropDown.m_OnValueChanged.AddListener(call);
									return;
								}
							}
						}
					}
				}
			}
			goto IL_05c2;
		}
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		string text5 = default;
		string text6 = default;
		string message = text5 + text3 + text6;
		// not recovered: Method not found @18338E0
		ArgumentException ex2 = new ArgumentException(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
		IL_05d0:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600043D")]
	[Address(RVA = "0x1C42D60", Offset = "0x1C3ED60", Length = "0x38")]
	private void EnterPressedToLogin()
	{
		Button button = loginButton;
		nint num = (nint)button;
		// not recovered: Indirect call: [v8 @ X8_v1 (Il2CppClass<UnityEngine.UI.Button>)+1C0] (should have been resolved before IL gen)
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj != null)
		{
			OnLoginButtonClick();
		}
	}

	[Token(Token = "0x600043E")]
	[Address(RVA = "0x1C43230", Offset = "0x1C3F230", Length = "0x188")]
	private unsafe static void PreventDeselection(ref GameObject previouslySelectedGameObject)
	{
		EventSystem current = EventSystem.current;
		ref GameObject reference;
		if (current.m_CurrentSelected != null)
		{
			EventSystem current2 = EventSystem.current;
			if (current2.m_CurrentSelected != previouslySelectedGameObject)
			{
				EventSystem current3 = EventSystem.current;
				reference = ref *(GameObject*)current3.m_CurrentSelected;
				// not recovered: Method not found @1833880
				return;
			}
		}
		EventSystem current4 = EventSystem.current;
		bool flag = current4.m_CurrentSelected == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			EventSystem current5 = EventSystem.current;
			if (current5.m_CurrentSelected.activeInHierarchy)
			{
				return;
			}
		}
		bool flag3 = previouslySelectedGameObject == null;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 == null)
		{
			bool activeInHierarchy = previouslySelectedGameObject.activeInHierarchy;
			bool flag5 = !activeInHierarchy;
			object obj3 = !flag5;
			if (obj3 != null)
			{
				goto IL_01ce;
			}
		}
		EventSystem current6 = EventSystem.current;
		reference = ref *(GameObject*)current6.m_FirstSelected;
		// not recovered: Method not found @1833880
		goto IL_01ce;
		IL_01ce:
		EventSystem current7 = EventSystem.current;
		current7.SetSelectedGameObject(previouslySelectedGameObject);
	}

	[Token(Token = "0x600043F")]
	[Address(RVA = "0x1C433B8", Offset = "0x1C3F3B8", Length = "0x15C")]
	private static bool ShouldInputBeHandled()
	{
		EventSystem current = EventSystem.current;
		object obj;
		if (null == current)
		{
			// not recovered: Unmanaged memory load: [3CE4B38]
			object message = 0;
			Debug.Log(message);
			obj = 0;
			goto IL_016d;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			bool flag = instance.IsOverlayOpenWithExclusiveInput();
			EventSystem current2 = EventSystem.current;
			if ((object)current2 != null && (object)current2.m_CurrentInputModule != null)
			{
				obj = (flag ? 1 : 0) ^ 1;
				bool sendNavigationEvents = (byte)(obj & 1) != 0;
				current2.m_CurrentInputModule.enabled = sendNavigationEvents;
				EventSystem current3 = EventSystem.current;
				if ((object)current3 != null)
				{
					current3.m_sendNavigationEvents = sendNavigationEvents;
					goto IL_016d;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_016d:
		return (byte)(obj & 1) != 0;
	}

	[Token(Token = "0x6000440")]
	[Address(RVA = "0x1C43514", Offset = "0x1C3F514", Length = "0xD0")]
	private static bool ShouldSetSelectedGameObject()
	{
		bool flag = InputUtility.WasGamepadUsedLastFrame();
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || InputUtility.WasMouseUsedLastFrame())
		{
			EventSystem current = EventSystem.current;
			if ((object)current != null)
			{
				if (!(null != current.m_CurrentSelected))
				{
					return false;
				}
				EventSystem current2 = EventSystem.current;
				if ((object)current2 != null && (object)current2.m_CurrentSelected != null)
				{
					return current2.m_CurrentSelected.activeInHierarchy;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return true;
	}

	[Token(Token = "0x6000441")]
	[Address(RVA = "0x1C43684", Offset = "0x1C3F684", Length = "0x1DC")]
	private static void SetSelectedGameObject(ref GameObject firstGameObject, ref GameObject findSelectable)
	{
		EventSystem current = EventSystem.current;
		bool flag = null != current.m_CurrentSelected;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE4B58]
			object obj2 = 0;
			// not recovered: Method not found @1F3AC48
			// not recovered: Unmanaged memory load: [3CE4A30]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v163 @ X8_v12+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v13+10]
			Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v13+10]
			bool flag3 = (nint)0 == 0;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [3CE4B50]
				object obj7 = 0;
				object obj8 = default;
				Func<System.__Canon, bool> func2 = new Func<System.__Canon, bool>(obj5, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CE4B60]
				obj8 = 0;
				object obj9 = obj3;
				// not recovered: Unmanaged memory load: [v194 @ X8_v19+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v194 @ X8_v19+98]
				object obj11 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				func = func2;
			}
			// not recovered: Unmanaged memory load: [3CE4B48]
			object obj12 = 0;
			// not recovered: Method not found @1E72B88
			UnityEngine.Object obj13 = default;
			if (null != obj13)
			{
				EventSystem current2 = EventSystem.current;
				GameObject gameObject = ((Component)obj13).gameObject;
				current2.SetSelectedGameObject(gameObject);
			}
		}
	}

	[Token(Token = "0x6000442")]
	[Address(RVA = "0x1C43860", Offset = "0x1C3F860", Length = "0x468")]
	private static void HandleTabInput()
	{
		if (!InputUtility.TabWasPressed())
		{
			return;
		}
		EventSystem current = EventSystem.current;
		bool flag = null == current;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		EventSystem current2 = EventSystem.current;
		bool flag3 = null == current2.m_CurrentSelected;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		bool flag5 = InputUtility.ShiftIsPressed();
		EventSystem current3 = EventSystem.current;
		object obj5 = default;
		if (flag5)
		{
			// not recovered: Unmanaged memory load: [3CE4B90]
			object obj3 = 0;
			// not recovered: Method not found @1E8AD04
			object obj4 = obj5;
			// not recovered: Unmanaged memory load: [v286 @ X8_v50+300]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v286 @ X8_v50+308]
			object obj7 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4B90]
			object obj8 = 0;
			// not recovered: Method not found @1E8AD04
			object obj9 = obj5;
			// not recovered: Unmanaged memory load: [v289 @ X8_v47+310]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v289 @ X8_v47+318]
			object obj7 = 0;
		}
		// not recovered: Indirect call: v293 @ X9_v4 (should have been resolved before IL gen)
		UnityEngine.Object obj10 = default;
		bool flag6 = null != obj10;
		bool flag7 = !flag6;
		UnityEngine.Object obj11 = obj10;
		if (!flag7)
		{
			object obj12 = 0;
			UnityEngine.Object obj13 = obj10;
			UnityEngine.Object obj21 = default;
			object obj22;
			do
			{
				GameObject gameObject = ((Component)obj13).gameObject;
				bool activeSelf = gameObject.activeSelf;
				bool flag8 = !activeSelf;
				object obj14 = !flag8;
				obj11 = obj13;
				if (obj14 != null)
				{
					break;
				}
				bool flag9 = InputUtility.ShiftIsPressed();
				nint num = (nint)obj13;
				bool flag10 = !flag9;
				object obj15 = !flag10;
				object obj16 = ~obj15;
				if (obj16 == null)
				{
					object obj17 = 792;
				}
				else
				{
					object obj17 = 776;
				}
				object obj18 = !flag10;
				object obj19 = ~obj18;
				if (obj19 == null)
				{
					object obj20 = 784;
				}
				else
				{
					object obj20 = 768;
				}
				// not recovered: Indirect call: [v324 @ X8_v44 (Il2CppClass<UnityEngine.Object>)+v468 @ X10_v5] (should have been resolved before IL gen)
				bool flag11 = null != obj21;
				bool flag12 = !flag11;
				obj22 = !flag12;
				obj11 = obj21;
				obj12 = 0;
				obj13 = obj21;
			}
			while (obj22 != null);
		}
		if (obj11 != null)
		{
			// not recovered: Unmanaged memory load: [3CE4B68]
			object obj23 = 0;
			// not recovered: Method not found @1E46658
			object obj25 = default;
			object obj24 = obj25 & 1;
			if (obj24 != null)
			{
				EventSystem current4 = EventSystem.current;
				// not recovered: Unmanaged memory load: [3CE4B98]
				object obj26 = 0;
				PointerEventData pointerEventData = new PointerEventData(current4);
				object obj28 = default;
				object obj27 = obj28;
				// not recovered: Indirect call: [v377 @ X8_v42+5C0] (should have been resolved before IL gen)
			}
		}
		else
		{
			Selectable[] allSelectablesArray = Selectable.allSelectablesArray;
			// not recovered: Unmanaged memory load: [3CE4A30]
			object obj29 = 0;
			object obj30 = obj29;
			// not recovered: Unmanaged memory load: [v383 @ X8_v16+98]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v385 @ X8_v17+18]
			Func<System.__Canon, bool> predicate = (Func<System.__Canon, bool>)0;
			// not recovered: Unmanaged memory load: [v385 @ X8_v17+18]
			bool flag13 = (nint)0 == 0;
			object obj32 = !flag13;
			if (obj32 == null)
			{
				// not recovered: Unmanaged memory load: [3CE4B50]
				object obj33 = 0;
				object obj34 = default;
				Func<System.__Canon, bool> func = new Func<System.__Canon, bool>(obj31, (IntPtr)obj34);
				// not recovered: Unmanaged memory load: [3CE4BA8]
				obj34 = 0;
				object obj35 = obj29;
				// not recovered: Unmanaged memory load: [v435 @ X8_v34+98]
				object obj36 = 0;
				// not recovered: Unmanaged memory load: [v435 @ X8_v34+98]
				object obj37 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
				predicate = func;
			}
			IEnumerable<System.__Canon> source = ((IEnumerable<System.__Canon>)(object)allSelectablesArray).Where(predicate);
			object obj38 = obj29;
			// not recovered: Unmanaged memory load: [v428 @ X8_v21+98]
			object obj39 = 0;
			// not recovered: Unmanaged memory load: [v430 @ X8_v22+20]
			Func<System.__Canon, float> keySelector = (Func<System.__Canon, float>)0;
			// not recovered: Unmanaged memory load: [v430 @ X8_v22+20]
			bool flag14 = (nint)0 == 0;
			object obj40 = !flag14;
			if (obj40 == null)
			{
				// not recovered: Unmanaged memory load: [3CE4B88]
				object obj41 = 0;
				object obj42 = default;
				Func<System.__Canon, float> func2 = new Func<System.__Canon, float>(obj39, (IntPtr)obj42);
				// not recovered: Unmanaged memory load: [3CE4BB0]
				obj42 = 0;
				object obj43 = obj29;
				// not recovered: Unmanaged memory load: [v466 @ X8_v30+98]
				object obj44 = 0;
				// not recovered: Unmanaged memory load: [v466 @ X8_v30+98]
				object obj45 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
				keySelector = func2;
			}
			IOrderedEnumerable<System.__Canon> orderedEnumerable = source.OrderByDescending(keySelector);
			// not recovered: Unmanaged memory load: [3CE4B70]
			object obj46 = 0;
			// not recovered: Method not found @1E72224
			UnityEngine.Object obj47 = default;
			obj11 = obj47;
		}
		if (obj11 != null)
		{
			EventSystem current5 = EventSystem.current;
			GameObject gameObject2 = ((Component)obj11).gameObject;
			current5.SetSelectedGameObject(gameObject2);
		}
	}

	[Token(Token = "0x6000443")]
	[Address(RVA = "0x1C43D88", Offset = "0x1C3FD88", Length = "0x164")]
	private void HandleEnterInput()
	{
		if (!InputUtility.WasEnterPressed())
		{
			return;
		}
		EventSystem current = EventSystem.current;
		bool flag = null == current;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		EventSystem current2 = EventSystem.current;
		if (!(null == current2.m_CurrentSelected))
		{
			EventSystem current3 = EventSystem.current;
			// not recovered: Unmanaged memory load: [3CE4BB8]
			object obj2 = 0;
			// not recovered: Method not found @1E8AD04
			EventSystem current4 = EventSystem.current;
			// not recovered: Unmanaged memory load: [3CE4BC0]
			object obj3 = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj4 = default;
			bool flag3 = obj4 != null;
			bool flag4 = !flag3;
			object obj5 = !flag4;
			UnityEngine.Object obj6 = default;
			if (obj5 != null || obj6 != null)
			{
				EnterPressedToLogin();
			}
		}
	}

	[Token(Token = "0x6000444")]
	[Address(RVA = "0x1C43FA0", Offset = "0x1C3FFA0", Length = "0x78")]
	private unsafe static void HandleInput(ref GameObject previouslySelected, ref GameObject firstSelected, ref GameObject findSelectable)
	{
		PreventDeselection(ref previouslySelected);
		if (ShouldInputBeHandled())
		{
			bool flag = ShouldSetSelectedGameObject();
			if (flag)
			{
				SetSelectedGameObject(ref *(flag ? ((GameObject*)1) : ((GameObject*)null)), ref firstSelected);
			}
			HandleTabInput();
		}
	}

	[Token(Token = "0x6000445")]
	[Address(RVA = "0x1C44018", Offset = "0x1C40018", Length = "0xCC")]
	public unsafe void Update()
	{
		bool flag = ConnectLogoutRetryUI != null;
		bool flag2 = !flag;
		ref GameObject firstSelected = ref *(GameObject*)null;
		if (!flag2)
		{
			bool activeSelf = ConnectLogoutRetryUI.activeSelf;
			bool flag3 = !activeSelf;
			object obj = !flag3;
			firstSelected = ref *(GameObject*)null;
			if (obj != null)
			{
				goto IL_0098;
			}
		}
		HandleInput(ref *(GameObject*)(this + 232), ref firstSelected, ref *(GameObject*)null);
		goto IL_0098;
		IL_0098:
		HandleEnterInput();
		if (signInWithAppleManager != null)
		{
			signInWithAppleManager.Update();
		}
	}

	[Token(Token = "0x6000446")]
	[Address(RVA = "0x1C41FAC", Offset = "0x1C3DFAC", Length = "0x448")]
	private unsafe void ConfigureUIForDevAuthLogin()
	{
		// not recovered: Unmanaged memory load: [3CE4A30]
		object obj = 0;
		List<Dropdown.OptionData> options = loginTypeDropdown.options;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v252 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v254 @ X8_v6+28]
		Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v254 @ X8_v6+28]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE43B0]
			object obj5 = 0;
			object obj6 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4A48]
			obj6 = 0;
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v332 @ X8_v36+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v332 @ X8_v36+98]
			object obj9 = (nint)0 + (nint)40;
			// not recovered: Method not found @1833880
			match = predicate;
		}
		// not recovered: Unmanaged memory load: [3CE4A08]
		object obj10 = 0;
		int value = ((List<System.__Canon>)(object)options).FindIndex(match);
		loginTypeDropdown.value = value;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v341 @ X0_v12+98]
		object value2 = 0;
		bool flag2 = string.IsNullOrEmpty((string)value2);
		bool flag3 = !flag2;
		object obj12 = !flag3;
		if (obj12 == null)
		{
			UIConsoleInputField uIConsoleInputField = idInputField;
			object obj13 = obj10;
			// not recovered: Unmanaged memory load: [v361 @ X8_v32+98]
			object text = 0;
			uIConsoleInputField.InputField.text = (string)text;
		}
		object obj14 = obj10;
		// not recovered: Unmanaged memory load: [v355 @ X8_v11+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v356 @ X8_v12+8]
		bool flag4 = string.IsNullOrEmpty((string)0);
		bool flag5 = !flag4;
		object obj16 = !flag5;
		if (obj16 == null)
		{
			UIConsoleInputField uIConsoleInputField2 = tokenInputField;
			object obj17 = obj10;
			// not recovered: Unmanaged memory load: [v367 @ X8_v29+98]
			object obj18 = 0;
			InputField inputField = uIConsoleInputField2.InputField;
			// not recovered: Unmanaged memory load: [v366 @ X8_v30+8]
			inputField.text = (string)0;
		}
		GameObject gameObject = idContainer.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = connectTypeContainer.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = idInputField.gameObject;
		gameObject3.SetActive(value: true);
		GameObject gameObject4 = tokenInputField.gameObject;
		gameObject4.SetActive(value: true);
		GameObject gameObject5 = idText.gameObject;
		gameObject5.SetActive(value: true);
		Text text2 = tokenText;
		// not recovered: Unmanaged memory load: [3CE4A58]
		object obj19 = 0;
		nint num = (nint)text2;
		// not recovered: Indirect call: [v132 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CE4A50]
		object text3 = 0;
		tokenTooltip.Text = (string)text3;
		GameObject gameObject6 = tokenText.gameObject;
		gameObject6.SetActive(value: true);
		GameObject gameObject7 = removePersistentTokenButton.gameObject;
		gameObject7.SetActive(value: false);
		UIConsoleInputField uIConsoleInputField3 = tokenInputField;
		UIConsoleInputField uIConsoleInputField4 = idInputField;
		object obj21 = default;
		object obj20 = (nint)(&obj21) | (nint)8;
		// not recovered: Method not found @1833880
		object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj21, 16));
		// not recovered: Method not found @1833880
		object obj23 = default;
		uIConsoleInputField3.InputFieldButton.navigation = (Navigation)(&obj23);
		object obj24 = (nint)(&obj21) | (nint)8;
		// not recovered: Method not found @1833880
		UIConsoleInputField uIConsoleInputField5 = idInputField;
		object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj21, 16));
		// not recovered: Method not found @1833880
		object obj26 = default;
		loginTypeDropdown.navigation = (Navigation)(&obj26);
		UIConsoleInputField uIConsoleInputField6 = tokenInputField;
		object obj27 = (nint)(&obj21) | (nint)8;
		// not recovered: Method not found @1833880
		object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj21, 16));
		// not recovered: Method not found @1833880
		object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj21, 24));
		// not recovered: Method not found @1833880
		object obj30 = default;
		loginButton.navigation = (Navigation)(&obj30);
	}

	[Token(Token = "0x6000447")]
	[Address(RVA = "0x1C4161C", Offset = "0x1C3D61C", Length = "0x3F0")]
	private unsafe void ConfigureUIForAccountPortalLogin()
	{
		// not recovered: Unmanaged memory load: [3CE4A30]
		object obj = 0;
		List<Dropdown.OptionData> options = loginTypeDropdown.options;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v248 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v250 @ X8_v6+30]
		Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v250 @ X8_v6+30]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE43B0]
			object obj5 = 0;
			object obj6 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4A28]
			obj6 = 0;
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v309 @ X8_v14+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v309 @ X8_v14+98]
			object obj9 = (nint)0 + (nint)48;
			// not recovered: Method not found @1833880
			match = predicate;
		}
		int value = ((List<System.__Canon>)(object)options).FindIndex(match);
		loginTypeDropdown.value = value;
		GameObject gameObject = idContainer.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = connectTypeContainer.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = idInputField.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = tokenInputField.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = idText.gameObject;
		gameObject5.SetActive(value: false);
		GameObject gameObject6 = tokenText.gameObject;
		gameObject6.SetActive(value: false);
		GameObject gameObject7 = removePersistentTokenButton.gameObject;
		gameObject7.SetActive(value: false);
		object obj11 = default;
		object obj10 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj13 = default;
		loginTypeDropdown.navigation = (Navigation)(&obj13);
		object obj14 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 24));
		// not recovered: Method not found @1833880
		object obj17 = default;
		loginButton.navigation = (Navigation)(&obj17);
		GameObject gameObject8 = SceneSwitcherDropDown.gameObject;
		gameObject8.SetActive(value: true);
		GameObject gameObject9 = DemoTitle.gameObject;
		gameObject9.SetActive(value: true);
		GameObject gameObject10 = loginTypeDropdown.gameObject;
		gameObject10.SetActive(value: true);
		Text text = loginButtonText;
		nint num = (nint)text;
		// not recovered: Indirect call: [v229 @ X8_v10 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		if (PreventLogIn != null)
		{
			StopCoroutine(PreventLogIn);
		}
		loginButton.enabled = true;
		GameObject gameObject11 = loginButton.gameObject;
		gameObject11.SetActive(value: true);
		GameObject gameObject12 = logoutButton.gameObject;
		gameObject12.SetActive(value: false);
		EventSystem current = EventSystem.current;
		current.SetSelectedGameObject(UIFirstSelected);
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x1C41A0C", Offset = "0x1C3DA0C", Length = "0x2D0")]
	private unsafe void ConfigureUIForPersistentLogin()
	{
		// not recovered: Unmanaged memory load: [3CE4A30]
		object obj = 0;
		List<Dropdown.OptionData> options = loginTypeDropdown.options;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v6+38]
		Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v6+38]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE43B0]
			object obj5 = 0;
			object obj6 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4A38]
			obj6 = 0;
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v253 @ X8_v12+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v253 @ X8_v12+98]
			object obj9 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
			match = predicate;
		}
		int value = ((List<System.__Canon>)(object)options).FindIndex(match);
		loginTypeDropdown.value = value;
		GameObject gameObject = idContainer.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = connectTypeContainer.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = idInputField.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = tokenInputField.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = idText.gameObject;
		gameObject5.SetActive(value: false);
		GameObject gameObject6 = tokenText.gameObject;
		gameObject6.SetActive(value: false);
		GameObject gameObject7 = removePersistentTokenButton.gameObject;
		gameObject7.SetActive(value: true);
		object obj11 = default;
		object obj10 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj13 = default;
		loginTypeDropdown.navigation = (Navigation)(&obj13);
		object obj14 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 24));
		// not recovered: Method not found @1833880
		object obj17 = default;
		loginButton.navigation = (Navigation)(&obj17);
	}

	[Token(Token = "0x6000449")]
	[Address(RVA = "0x1C41CDC", Offset = "0x1C3DCDC", Length = "0x2D0")]
	private unsafe void ConfigureUIForExternalAuth()
	{
		// not recovered: Unmanaged memory load: [3CE4A30]
		object obj = 0;
		List<Dropdown.OptionData> options = loginTypeDropdown.options;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v6+40]
		Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v6+40]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE43B0]
			object obj5 = 0;
			object obj6 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4A40]
			obj6 = 0;
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v253 @ X8_v12+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v253 @ X8_v12+98]
			object obj9 = (nint)0 + (nint)64;
			// not recovered: Method not found @1833880
			match = predicate;
		}
		int value = ((List<System.__Canon>)(object)options).FindIndex(match);
		loginTypeDropdown.value = value;
		GameObject gameObject = idContainer.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = connectTypeContainer.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = idInputField.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = tokenInputField.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = idText.gameObject;
		gameObject5.SetActive(value: false);
		GameObject gameObject6 = tokenText.gameObject;
		gameObject6.SetActive(value: false);
		GameObject gameObject7 = removePersistentTokenButton.gameObject;
		gameObject7.SetActive(value: false);
		object obj11 = default;
		object obj10 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj13 = default;
		loginTypeDropdown.navigation = (Navigation)(&obj13);
		object obj14 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 24));
		// not recovered: Method not found @1833880
		object obj17 = default;
		loginButton.navigation = (Navigation)(&obj17);
	}

	[Token(Token = "0x600044A")]
	[Address(RVA = "0x1C440E4", Offset = "0x1C400E4", Length = "0x2D0")]
	private unsafe void ConfigureUIForExchangeCode()
	{
		// not recovered: Unmanaged memory load: [3CE4A30]
		object obj = 0;
		List<Dropdown.OptionData> options = loginTypeDropdown.options;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v6+48]
		Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v6+48]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CE43B0]
			object obj5 = 0;
			object obj6 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4BC8]
			obj6 = 0;
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v253 @ X8_v12+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v253 @ X8_v12+98]
			object obj9 = (nint)0 + (nint)72;
			// not recovered: Method not found @1833880
			match = predicate;
		}
		int value = ((List<System.__Canon>)(object)options).FindIndex(match);
		loginTypeDropdown.value = value;
		GameObject gameObject = idContainer.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = connectTypeContainer.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = idInputField.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = tokenInputField.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = idText.gameObject;
		gameObject5.SetActive(value: false);
		GameObject gameObject6 = tokenText.gameObject;
		gameObject6.SetActive(value: false);
		GameObject gameObject7 = removePersistentTokenButton.gameObject;
		gameObject7.SetActive(value: false);
		object obj11 = default;
		object obj10 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj13 = default;
		loginTypeDropdown.navigation = (Navigation)(&obj13);
		object obj14 = (nint)(&obj11) | (nint)8;
		// not recovered: Method not found @1833880
		object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 16));
		// not recovered: Method not found @1833880
		object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 24));
		// not recovered: Method not found @1833880
		object obj17 = default;
		loginButton.navigation = (Navigation)(&obj17);
	}

	[Token(Token = "0x600044B")]
	[Address(RVA = "0x1C443B4", Offset = "0x1C403B4", Length = "0x4AC")]
	private unsafe void ConfigureUIForConnectLogin()
	{
		GameObject gameObject = idContainer.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = connectTypeContainer.gameObject;
		gameObject2.SetActive(value: true);
		GameObject gameObject3 = tokenInputField.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = tokenText.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = removePersistentTokenButton.gameObject;
		gameObject5.SetActive(value: false);
		ExternalCredentialType externalCredentialType = connectType;
		Text text;
		object obj;
		object obj2;
		if (connectType > ExternalCredentialType.DeviceidAccessToken)
		{
			if (connectType == ExternalCredentialType.AppleIdToken)
			{
				loginButton.interactable = false;
				text = loginButtonText;
				// not recovered: Unmanaged memory load: [3CE4BD8]
				obj = 0;
				goto IL_04cf;
			}
			if (connectType != ExternalCredentialType.SteamSessionTicket)
			{
				obj2 = 0;
				goto IL_03c2;
			}
		}
		else
		{
			bool flag = connectType != ExternalCredentialType.SteamAppTicket;
			obj2 = 0;
			if (flag)
			{
				goto IL_04af;
			}
		}
		loginButton.interactable = false;
		text = loginButtonText;
		// not recovered: Unmanaged memory load: [3CE4BE0]
		obj = 0;
		goto IL_04cf;
		IL_04af:
		if (externalCredentialType != ExternalCredentialType.OpenidAccessToken)
		{
			goto IL_03c2;
		}
		Text text2 = tokenText;
		// not recovered: Unmanaged memory load: [3CE4BD0]
		object obj3 = 0;
		nint num = (nint)text2;
		// not recovered: Indirect call: [v167 @ X9_v5 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CE4BE8]
		object text3 = 0;
		tokenTooltip.Text = (string)text3;
		GameObject gameObject6 = tokenInputField.gameObject;
		gameObject6.SetActive(value: true);
		GameObject gameObject7 = tokenText.gameObject;
		gameObject7.SetActive(value: true);
		object obj5 = default;
		object obj4 = (nint)(&obj5) | (nint)8;
		// not recovered: Method not found @1833880
		UIConsoleInputField uIConsoleInputField = tokenInputField;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16));
		// not recovered: Method not found @1833880
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 24));
		// not recovered: Method not found @1833880
		object obj8 = default;
		connectTypeDropdown.navigation = (Navigation)(&obj8);
		UIConsoleInputField uIConsoleInputField2 = tokenInputField;
		object obj9 = (nint)(&obj5) | (nint)8;
		// not recovered: Method not found @1833880
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16));
		// not recovered: Method not found @1833880
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 24));
		// not recovered: Method not found @1833880
		object obj12 = default;
		loginButton.navigation = (Navigation)(&obj12);
		UIConsoleInputField uIConsoleInputField3 = tokenInputField;
		Selectable inputFieldButton = uIConsoleInputField3.InputFieldButton;
		object obj13 = (nint)(&obj5) | (nint)8;
		// not recovered: Method not found @1833880
		object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16));
		// not recovered: Method not found @1833880
		Button button = loginButton;
		obj5 = 4;
		object obj15 = default;
		Navigation navigation = (Navigation)(&obj15);
		goto IL_0500;
		IL_04cf:
		nint num2 = (nint)text;
		// not recovered: Unmanaged memory load: [v456 @ X9_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		obj2 = 0;
		// not recovered: Indirect call: [v456 @ X9_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		externalCredentialType = connectType;
		goto IL_04af;
		IL_03c2:
		object obj16 = (nint)(&obj5) | (nint)8;
		// not recovered: Method not found @1833880
		object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16));
		// not recovered: Method not found @1833880
		object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 24));
		// not recovered: Method not found @1833880
		object obj19 = default;
		connectTypeDropdown.navigation = (Navigation)(&obj19);
		object obj20 = (nint)(&obj5) | (nint)8;
		// not recovered: Method not found @1833880
		object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16));
		// not recovered: Method not found @1833880
		object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 24));
		// not recovered: Method not found @1833880
		button = logoutButton;
		obj5 = 4;
		object obj23 = default;
		navigation = (Navigation)(&obj23);
		inputFieldButton = loginButton;
		goto IL_0500;
		IL_0500:
		inputFieldButton.navigation = navigation;
		object obj24 = (nint)(&obj5) | (nint)8;
		// not recovered: Method not found @1833880
		object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 16));
		// not recovered: Method not found @1833880
		object obj26 = default;
		loginTypeDropdown.navigation = (Navigation)(&obj26);
	}

	[Token(Token = "0x600044C")]
	[Address(RVA = "0x1C4270C", Offset = "0x1C3E70C", Length = "0x328")]
	private void InitConnectDropdown()
	{
		// not recovered: Unmanaged memory load: [3CE4AD0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4A30]
		object obj2 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
		Array values = Enum.GetValues(typeFromHandle);
		IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> source = values.Cast<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v106 @ X8_v11+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v108 @ X8_v12+50]
		Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, bool> predicate = (Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, bool>)0;
		// not recovered: Unmanaged memory load: [v108 @ X8_v12+50]
		bool flag = (nint)0 == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [3CE4AA0]
			object obj6 = 0;
			object obj7 = default;
			Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, bool> func = new Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, bool>(obj4, (IntPtr)obj7);
			// not recovered: Unmanaged memory load: [3CE4AB8]
			obj7 = 0;
			object obj8 = obj2;
			// not recovered: Unmanaged memory load: [v160 @ X8_v34+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v160 @ X8_v34+98]
			object obj10 = (nint)0 + (nint)80;
			// not recovered: Method not found @1833880
			predicate = func;
		}
		IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> source2 = source.Where(predicate);
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v151 @ X8_v14+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v153 @ X8_v15+58]
		Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon> selector = (Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v153 @ X8_v15+58]
		bool flag2 = (nint)0 == 0;
		object obj13 = !flag2;
		if (obj13 == null)
		{
			// not recovered: Unmanaged memory load: [3CE4A98]
			object obj14 = 0;
			object obj15 = default;
			Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon> func2 = new Func<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>(obj12, (IntPtr)obj15);
			// not recovered: Unmanaged memory load: [3CE4AC0]
			obj15 = 0;
			object obj16 = obj2;
			// not recovered: Unmanaged memory load: [v197 @ X8_v30+98]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v197 @ X8_v30+98]
			object obj18 = (nint)0 + (nint)88;
			// not recovered: Method not found @1833880
			selector = func2;
		}
		IEnumerable<System.__Canon> source3 = source2.Select(selector);
		List<System.__Canon> list = source3.ToList();
		list.Sort();
		object obj19 = obj2;
		// not recovered: Unmanaged memory load: [v237 @ X8_v20+98]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v238 @ X8_v21+60]
		Func<System.__Canon, System.__Canon> selector2 = (Func<System.__Canon, System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v238 @ X8_v21+60]
		bool flag3 = (nint)0 == 0;
		object obj21 = !flag3;
		if (obj21 == null)
		{
			// not recovered: Unmanaged memory load: [3CE4AA8]
			object obj22 = 0;
			object obj23 = default;
			Func<System.__Canon, System.__Canon> func3 = new Func<System.__Canon, System.__Canon>(obj20, (IntPtr)obj23);
			// not recovered: Unmanaged memory load: [3CE4AC8]
			obj23 = 0;
			object obj24 = obj2;
			// not recovered: Unmanaged memory load: [v291 @ X8_v25+98]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v291 @ X8_v25+98]
			object obj26 = (nint)0 + (nint)96;
			// not recovered: Method not found @1833880
			selector2 = func3;
		}
		IEnumerable<System.__Canon> source4 = list.Select(selector2);
		List<System.__Canon> options = source4.ToList();
		connectTypeDropdown.options = (List<Dropdown.OptionData>)(object)options;
	}

	[Token(Token = "0x600044D")]
	[Address(RVA = "0x1C424A4", Offset = "0x1C3E4A4", Length = "0x1E8")]
	private void ConfigureUIForLogin()
	{
		if (OnLogout != null)
		{
			OnLogout.Invoke();
		}
		GameObject gameObject = SceneSwitcherDropDown.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = DemoTitle.gameObject;
		gameObject2.SetActive(value: true);
		GameObject gameObject3 = loginTypeDropdown.gameObject;
		gameObject3.SetActive(value: true);
		Text text = loginButtonText;
		nint num = (nint)text;
		// not recovered: Indirect call: [v122 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		if (PreventLogIn != null)
		{
			StopCoroutine(PreventLogIn);
		}
		loginButton.enabled = true;
		loginButton.interactable = true;
		GameObject gameObject4 = loginButton.gameObject;
		gameObject4.SetActive(value: true);
		GameObject gameObject5 = logoutButton.gameObject;
		gameObject5.SetActive(value: false);
		if (loginType > LoginCredentialType.ExchangeCode)
		{
			if (loginType != LoginCredentialType.PersistentAuth)
			{
				if (loginType != LoginCredentialType.ExternalAuth)
				{
					if (loginType != LoginCredentialType.AccountPortal)
					{
						goto IL_0251;
					}
					ConfigureUIForAccountPortalLogin();
				}
				else
				{
					ConfigureUIForExternalAuth();
				}
			}
			else
			{
				ConfigureUIForPersistentLogin();
			}
		}
		else
		{
			object obj = loginType + 1;
			if (obj != null)
			{
				if (loginType != LoginCredentialType.ExchangeCode)
				{
					goto IL_0251;
				}
				ConfigureUIForExchangeCode();
			}
			else
			{
				ConfigureUIForConnectLogin();
			}
		}
		goto IL_0261;
		IL_0261:
		EventSystem current = EventSystem.current;
		current.SetSelectedGameObject(UIFirstSelected);
		return;
		IL_0251:
		ConfigureUIForDevAuthLogin();
		goto IL_0261;
	}

	[Token(Token = "0x600044E")]
	[Address(RVA = "0x1C44860", Offset = "0x1C40860", Length = "0x188")]
	private void ConfigureUIForLogout()
	{
		GameObject gameObject = SceneSwitcherDropDown.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = DemoTitle.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = loginTypeDropdown.gameObject;
		gameObject3.SetActive(value: false);
		GameObject gameObject4 = loginButton.gameObject;
		gameObject4.SetActive(value: false);
		GameObject gameObject5 = logoutButton.gameObject;
		gameObject5.SetActive(value: true);
		GameObject gameObject6 = removePersistentTokenButton.gameObject;
		gameObject6.SetActive(value: false);
		GameObject gameObject7 = idText.gameObject;
		gameObject7.SetActive(value: false);
		GameObject gameObject8 = tokenText.gameObject;
		gameObject8.SetActive(value: false);
		GameObject gameObject9 = idInputField.gameObject;
		gameObject9.SetActive(value: false);
		GameObject gameObject10 = tokenInputField.gameObject;
		gameObject10.SetActive(value: false);
		GameObject gameObject11 = connectTypeContainer.gameObject;
		gameObject11.SetActive(value: false);
		if (OnLogin != null)
		{
			OnLogin.Invoke();
		}
	}

	[Token(Token = "0x600044F")]
	[Address(RVA = "0x1C449E8", Offset = "0x1C409E8", Length = "0x25C")]
	public void OnLogoutButtonClick()
	{
		// not recovered: Unmanaged memory load: [3CE4BF0]
		object obj = 0;
		// not recovered: Method not found @1F3A8E0
		UIReadme uIReadme = default;
		uIReadme?.CloseReadme();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v140 @ X0_v14+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v118 @ X8_v9+8]
		bool flag = (Handle)0 == null;
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		EOSManager.EOSSingleton instance3 = EOSManager.Instance;
		if (flag)
		{
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [v210 @ X0_v34+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj7 = 0;
			object obj8 = default;
			EOSManager.OnConnectLogoutCallback onLogoutCallback = new EOSManager.OnConnectLogoutCallback(this, (IntPtr)obj8);
			// not recovered: Unmanaged memory load: [3CE4BF8]
			obj8 = 0;
			// not recovered: Unmanaged memory load: [v213 @ X8_v20+10]
			instance2.StartConnectLogout((ProductUserId)0, onLogoutCallback);
		}
		else
		{
			object obj9 = obj2;
			// not recovered: Unmanaged memory load: [v216 @ X0_v23+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [3CE15B8]
			object obj11 = 0;
			object obj12 = default;
			Epic.OnlineServices.Auth.OnLogoutCallback onLogoutCallback2 = new Epic.OnlineServices.Auth.OnLogoutCallback(this, (IntPtr)obj12);
			// not recovered: Unmanaged memory load: [3CE4C00]
			obj12 = 0;
			// not recovered: Unmanaged memory load: [v219 @ X8_v13+8]
			instance2.StartAuthLogout((EpicAccountId)0, onLogoutCallback2);
		}
	}

	[Token(Token = "0x6000450")]
	[Address(RVA = "0x1C44C44", Offset = "0x1C40C44", Length = "0x10")]
	private bool SelectedLoginTypeRequiresUsername()
	{
		object obj = loginType - 4;
		return obj == null;
	}

	[Token(Token = "0x6000451")]
	[Address(RVA = "0x1C44C54", Offset = "0x1C40C54", Length = "0x10")]
	private bool SelectedLoginTypeRequiresPassword()
	{
		object obj = loginType - 4;
		return obj == null;
	}

	[IteratorStateMachine(typeof(_003CTurnButtonOnAfter15Sec_003Ed__63))]
	[Token(Token = "0x6000452")]
	[Address(RVA = "0x1C44C64", Offset = "0x1C40C64", Length = "0x6C")]
	private IEnumerator TurnButtonOnAfter15Sec()
	{
		// not recovered: Unmanaged memory load: [3CE4C08]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000453")]
	[Address(RVA = "0x1C44CF8", Offset = "0x1C40CF8", Length = "0x130")]
	private void StartLoginWithSteam()
	{
		// not recovered: Unmanaged memory load: [3CE4C10]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE4C18]
		object obj4 = 0;
		object obj5 = obj2 + 32;
		obj5 = this;
		// not recovered: Method not found @1833880
		SteamManager instance = SteamManager.Instance;
		string text;
		if ((object)instance != null)
		{
			string steamID = instance.GetSteamID();
			object obj6 = obj2 + 16;
			obj6 = steamID;
			// not recovered: Method not found @1833880
			string sessionTicket = instance.GetSessionTicket();
			text = sessionTicket;
		}
		else
		{
			object obj7 = obj2 + 16;
			obj7 = 0;
			// not recovered: Method not found @1833880
			text = null;
		}
		object obj8 = obj2 + 24;
		obj8 = text;
		// not recovered: Method not found @1833880
		Action action = new Action(obj2, (IntPtr)obj4);
		IEnumerator routine = ((UILoginMenu)(object)action).StartLoginWithSteamDelayed(action, 0.5f);
		Coroutine coroutine = StartCoroutine(routine);
	}

	[IteratorStateMachine(typeof(_003CStartLoginWithSteamDelayed_003Ed__65))]
	[Token(Token = "0x6000454")]
	[Address(RVA = "0x1C44E30", Offset = "0x1C40E30", Length = "0x7C")]
	private IEnumerator StartLoginWithSteamDelayed(Action action, float secondsToDelay = 0.5f)
	{
		// not recovered: Unmanaged memory load: [3CE4C20]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 40;
		obj3 = action;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x1C42D98", Offset = "0x1C3ED98", Length = "0x498")]
	public void OnLoginButtonClick()
	{
		string text;
		string text2;
		if (Application.internetReachability != NetworkReachability.NotReachable)
		{
			UIConsoleInputField uIConsoleInputField = idInputField;
			InputField inputField = uIConsoleInputField.InputField;
			text = inputField.m_Text.Trim();
			UIConsoleInputField uIConsoleInputField2 = tokenInputField;
			InputField inputField2 = uIConsoleInputField2.InputField;
			text2 = inputField2.m_Text.Trim();
			if (loginType == LoginCredentialType.Developer)
			{
				object message;
				if (text._stringLength > 0)
				{
					if (text2._stringLength > 0)
					{
						goto IL_00fd;
					}
					// not recovered: Unmanaged memory load: [3CE4B28]
					message = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE4B20]
					message = 0;
				}
				MonoBehaviour.print(message);
				return;
			}
			goto IL_00fd;
		}
		// not recovered: Unmanaged memory load: [3CE4B30]
		object message2 = 0;
		Debug.LogError(message2);
		return;
		IL_00fd:
		loginButton.enabled = false;
		object obj = this + 144;
		if (obj != null)
		{
			StopCoroutine((Coroutine)obj);
		}
		IEnumerator routine = TurnButtonOnAfter15Sec();
		Coroutine preventLogIn = StartCoroutine(routine);
		PreventLogIn = preventLogIn;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE4B18]
		object message3 = 0;
		MonoBehaviour.print(message3);
		if (loginType <= LoginCredentialType.ExchangeCode)
		{
			object obj2 = loginType + 1;
			if (obj2 == null)
			{
				AcquireTokenForConnectLogin(connectType);
				return;
			}
			if (loginType == LoginCredentialType.ExchangeCode)
			{
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				EOSManager.EOSSingleton.EpicLauncherArgs commandLineArgsFromEpicLauncher = EOSManager.EOSSingleton.GetCommandLineArgsFromEpicLauncher();
				// not recovered: Unmanaged memory load: [3CE0F70]
				object obj3 = 0;
				object obj4 = default;
				EOSManager.OnAuthLoginCallback onLoginCallback = new EOSManager.OnAuthLoginCallback(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CE4B08]
				obj4 = 0;
				string token = default;
				instance.StartLoginWithLoginTypeAndToken(loginType, null, token, onLoginCallback);
				return;
			}
		}
		else
		{
			if (loginType == LoginCredentialType.PersistentAuth)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				// not recovered: Unmanaged memory load: [3CE0F70]
				object obj5 = 0;
				object obj6 = default;
				EOSManager.OnAuthLoginCallback onLoginCallback2 = new EOSManager.OnAuthLoginCallback(this, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE4B10]
				obj6 = 0;
				instance2.StartPersistentLogin(onLoginCallback2);
				return;
			}
			if (loginType == LoginCredentialType.ExternalAuth)
			{
				SteamManager instance3 = SteamManager.Instance;
				// not recovered: Unmanaged memory load: [3CE0F70]
				object obj7 = 0;
				object obj8 = default;
				EOSManager.OnAuthLoginCallback onLoginCallback3 = new EOSManager.OnAuthLoginCallback(this, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CE4B08]
				obj8 = 0;
				instance3.StartLoginWithSteam(onLoginCallback3);
				return;
			}
		}
		EOSManager.EOSSingleton instance4 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE0F70]
		object obj9 = 0;
		object obj10 = default;
		EOSManager.OnAuthLoginCallback onLoginCallback4 = new EOSManager.OnAuthLoginCallback(this, (IntPtr)obj10);
		// not recovered: Unmanaged memory load: [3CE4B08]
		obj10 = 0;
		instance4.StartLoginWithLoginTypeAndToken(loginType, text, text2, onLoginCallback4);
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x1C44ED4", Offset = "0x1C40ED4", Length = "0x208")]
	private void AcquireTokenForConnectLogin(ExternalCredentialType externalType)
	{
		object message;
		if (externalType > ExternalCredentialType.OpenidAccessToken)
		{
			switch (externalType)
			{
			case ExternalCredentialType.GoogleIdToken:
				ConnectGoogleId();
				return;
			case ExternalCredentialType.AppleIdToken:
				ConnectAppleId();
				return;
			case ExternalCredentialType.SteamSessionTicket:
				ConnectSteamSessionTicket();
				return;
			case ExternalCredentialType.DeviceidAccessToken:
				ConnectDeviceId();
				return;
			case ExternalCredentialType.OculusUseridNonce:
				ConnectOculus();
				return;
			}
		}
		else if (externalType <= ExternalCredentialType.XblXstsToken)
		{
			object obj = externalType + 1;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CE4C38]
				object obj2 = 0;
				message = obj2;
				goto IL_023e;
			}
			if (externalType == ExternalCredentialType.SteamAppTicket)
			{
				ConnectSteamAppTicket();
				return;
			}
		}
		else
		{
			switch (externalType)
			{
			case ExternalCredentialType.OpenidAccessToken:
				ConnectOpenId();
				return;
			case ExternalCredentialType.DiscordAccessToken:
				ConnectDiscord();
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CE4C28]
		object obj3 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Unmanaged memory load: [3CE4C30]
		object format = 0;
		object arg = default;
		string text = string.Format((string)format, arg);
		message = text;
		goto IL_023e;
		IL_023e:
		Debug.LogError(message);
		loginButton.interactable = true;
	}

	[Token(Token = "0x6000457")]
	[Address(RVA = "0x1C45190", Offset = "0x1C41190", Length = "0x9C")]
	private void ConnectSteamSessionTicket()
	{
		// not recovered: Unmanaged memory load: [3CD8780]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4C50]
		object obj2 = 0;
		SteamManager instance = SteamManager.Instance;
		EOSManager.OnConnectLoginCallback onLoginCallback = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj2);
		instance.StartConnectLoginWithSteamSessionTicket(onLoginCallback);
	}

	[Token(Token = "0x6000458")]
	[Address(RVA = "0x1C4522C", Offset = "0x1C4122C", Length = "0x9C")]
	private void ConnectSteamAppTicket()
	{
		// not recovered: Unmanaged memory load: [3CD8780]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4C50]
		object obj2 = 0;
		SteamManager instance = SteamManager.Instance;
		EOSManager.OnConnectLoginCallback onLoginCallback = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj2);
		instance.StartConnectLoginWithSteamAppTicket(onLoginCallback);
	}

	[Token(Token = "0x6000459")]
	[Address(RVA = "0x1C452C8", Offset = "0x1C412C8", Length = "0x134")]
	private void ConnectDeviceId()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CDB0B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4C58]
		object obj2 = 0;
		ConnectInterface eOSConnectInterface = instance.GetEOSConnectInterface();
		string deviceModel = SystemInfo.deviceModel;
		Utf8String utf8String = deviceModel;
		// not recovered: Method not found @1833880
		OnCreateDeviceIdCallback completionDelegate = new OnCreateDeviceIdCallback(this, (IntPtr)obj2);
		CreateDeviceIdOptions options = default;
		eOSConnectInterface.CreateDeviceId(ref options, null, completionDelegate);
	}

	[Token(Token = "0x600045A")]
	[Address(RVA = "0x1C458F4", Offset = "0x1C418F4", Length = "0x168")]
	private void CreateDeviceCallback(ref CreateDeviceIdCallbackInfo callbackInfo)
	{
		if (!callbackInfo.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (callbackInfo.ResultCode__BackingField != Result.DuplicateNotAllowed)
		{
			bool flag = callbackInfo.ResultCode__BackingField == Result.Success;
			object obj = !flag;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CE4C98]
				object message = 0;
				Debug.LogError(message);
				ConfigureUIForLogin();
				return;
			}
		}
		string userName = Environment.UserName;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8780]
		object obj2 = 0;
		object obj3 = default;
		EOSManager.OnConnectLoginCallback onloginCallback = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj3);
		// not recovered: Unmanaged memory load: [3CE4C50]
		obj3 = 0;
		instance.StartConnectLoginWithOptions(ExternalCredentialType.DeviceidAccessToken, null, userName, onloginCallback);
	}

	[Token(Token = "0x600045B")]
	[Address(RVA = "0x1C450DC", Offset = "0x1C410DC", Length = "0xB4")]
	private void ConnectGoogleId()
	{
		// not recovered: Unmanaged memory load: [3CE4C40]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA538]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE4C48]
		object obj3 = 0;
		SignInWithGoogleManager signInWithGoogleManager = new SignInWithGoogleManager();
		Action<System.__Canon, System.__Canon> action = new Action<System.__Canon, System.__Canon>(this, (IntPtr)obj3);
		action._002Ector((object)this, (IntPtr)obj3);
		signInWithGoogleManager.GetGoogleIdToken((Action<string, string>)action);
	}

	[Token(Token = "0x600045C")]
	[Address(RVA = "0x1C453FC", Offset = "0x1C413FC", Length = "0x114")]
	private void ConnectAppleId()
	{
		// not recovered: Unmanaged memory load: [3CE4C60]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4C70]
		object message = 0;
		// not recovered: Unmanaged memory load: [3CDA538]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE4C68]
		object obj3 = 0;
		EOSSignInWithAppleManager eOSSignInWithAppleManager = new EOSSignInWithAppleManager();
		object obj4 = this + 248;
		obj4 = eOSSignInWithAppleManager;
		// not recovered: Method not found @1833880
		Debug.Log(message);
		Action<System.__Canon, System.__Canon> callback = new Action<System.__Canon, System.__Canon>(this, (IntPtr)obj3);
		signInWithAppleManager.RequestTokenAndUsername((Action<string, string>)callback);
	}

	[Token(Token = "0x600045D")]
	[Address(RVA = "0x1C45510", Offset = "0x1C41510", Length = "0x128")]
	private void ConnectDiscord()
	{
		DiscordManager instance = DiscordManager.Instance;
		if (instance == null)
		{
			// not recovered: Unmanaged memory load: [3CE4C78]
			object message = 0;
			Debug.LogError(message);
			ConfigureUIForLogin();
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE4C50]
			object obj2 = 0;
			DiscordManager instance2 = DiscordManager.Instance;
			EOSManager.OnConnectLoginCallback onLoginCallback = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj2);
			instance2.StartConnectLogin(onLoginCallback, 0);
		}
	}

	[Token(Token = "0x600045E")]
	[Address(RVA = "0x1C45638", Offset = "0x1C41638", Length = "0x18C")]
	private void ConnectOpenId()
	{
		UIConsoleInputField uIConsoleInputField = tokenInputField;
		if ((object)tokenInputField != null)
		{
			InputField inputField = uIConsoleInputField.InputField;
			if ((object)uIConsoleInputField.InputField != null && inputField.m_Text != null)
			{
				string[] array = inputField.m_Text.Split(':');
				if (array != null)
				{
					if (array.Length < 2)
					{
						goto IL_0193;
					}
					if (array[0] != null)
					{
						string text = array[0].Trim();
						if (array[1] != null)
						{
							string text2 = array[1].Trim();
							bool flag = string.IsNullOrEmpty(text);
							bool flag2 = !flag;
							object obj = !flag2;
							if (obj != null || string.IsNullOrEmpty(text2))
							{
								goto IL_0193;
							}
							OpenIdRequestManager instance = OpenIdRequestManager.Instance;
							// not recovered: Unmanaged memory load: [3CD8780]
							object obj2 = 0;
							object obj3 = default;
							EOSManager.OnConnectLoginCallback onLoginCallback = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj3);
							// not recovered: Unmanaged memory load: [3CE4C50]
							obj3 = 0;
							if ((object)instance != null)
							{
								instance.StartConnectLoginWithOpenID(text, text2, onLoginCallback, 0);
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_0193:
		// not recovered: Unmanaged memory load: [3CE4C80]
		object message = 0;
		Debug.LogError(message);
		ConfigureUIForLogin();
	}

	[Token(Token = "0x600045F")]
	[Address(RVA = "0x1C457C4", Offset = "0x1C417C4", Length = "0x130")]
	private void ConnectOculus()
	{
		OculusManager instance = OculusManager.Instance;
		if (instance == null)
		{
			// not recovered: Unmanaged memory load: [3CE4C90]
			object message = 0;
			Debug.LogError(message);
			ConfigureUIForLogin();
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDA538]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE4C88]
			object obj2 = 0;
			OculusManager instance2 = OculusManager.Instance;
			Action<System.__Canon, System.__Canon> callback = new Action<System.__Canon, System.__Canon>(this, (IntPtr)obj2);
			instance2.GetUserProof((Action<string, string>)callback);
		}
	}

	[Token(Token = "0x6000460")]
	[Address(RVA = "0x1C45C64", Offset = "0x1C41C64", Length = "0xC4")]
	private void OnOculusProofReceived(string idAndNonce, string OculusID)
	{
		bool flag = string.IsNullOrEmpty(idAndNonce);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || string.IsNullOrEmpty(OculusID))
		{
			// not recovered: Unmanaged memory load: [3CE4CD0]
			object message = 0;
			Debug.LogError(message);
			ConfigureUIForLogin();
		}
		else
		{
			StartConnectLoginWithToken(ExternalCredentialType.OculusUseridNonce, idAndNonce, OculusID);
		}
	}

	[Token(Token = "0x6000461")]
	[Address(RVA = "0x1C45D28", Offset = "0x1C41D28", Length = "0xE0")]
	private void StartConnectLoginWithToken(ExternalCredentialType externalType, string token, string displayName = null)
	{
		// not recovered: Unmanaged memory load: [3CD8780]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4C50]
		object obj2 = 0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		EOSManager.OnConnectLoginCallback onloginCallback = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj2);
		instance.StartConnectLoginWithOptions(externalType, token, displayName, onloginCallback);
	}

	[Token(Token = "0x6000462")]
	[Address(RVA = "0x1C45E08", Offset = "0x1C41E08", Length = "0x190")]
	private unsafe void ConnectLoginTokenCallback(Epic.OnlineServices.Connect.LoginCallbackInfo connectLoginCallbackInfo)
	{
		if (connectLoginCallbackInfo.ResultCode__BackingField != Result.InvalidUser)
		{
			bool flag = connectLoginCallbackInfo.ResultCode__BackingField == Result.Success;
			object obj = !flag;
			if (obj == null)
			{
				object obj2 = default;
				string text = ((Enum)(&obj2)).ToString();
				// not recovered: Unmanaged memory load: [3CE4CE0]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CE4CE8]
				object obj4 = 0;
				string message = (string)obj3 + text + (string)obj4;
				MonoBehaviour.print(message);
				ConfigureUIForLogout();
			}
			else
			{
				ConfigureUIForLogin();
			}
		}
		else
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8810]
			object obj5 = 0;
			object obj6 = default;
			EOSManager.OnCreateConnectUserCallback onCreateUserCallback = new EOSManager.OnCreateConnectUserCallback(this, (IntPtr)obj6);
			// not recovered: Unmanaged memory load: [3CE4CD8]
			obj6 = 0;
			instance.CreateConnectUserWithContinuanceToken(connectLoginCallbackInfo.ContinuanceToken__BackingField, onCreateUserCallback);
		}
	}

	[Token(Token = "0x6000463")]
	[Address(RVA = "0x1C45F98", Offset = "0x1C41F98", Length = "0x120")]
	private void StartConnectLoginWithEpicAccount(EpicAccountId LocalUserId)
	{
		// not recovered: Unmanaged memory load: [3CE4CF0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Method not found @3AE3A88
	}

	[Token(Token = "0x6000464")]
	[Address(RVA = "0x1C460C0", Offset = "0x1C420C0", Length = "0x30C")]
	public unsafe void StartLoginWithLoginTypeAndTokenCallback(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = default;
		if (loginCallbackInfo.ResultCode__BackingField != Result.Success)
		{
			if (loginCallbackInfo.ResultCode__BackingField != Result.InvalidUser)
			{
				if (loginCallbackInfo.ResultCode__BackingField == Result.AuthPinGrantCode)
				{
					// not recovered: Unmanaged memory load: [3CE4D30]
					object message = 0;
					Debug.LogError(message);
					// not recovered: Unmanaged memory load: [3CE4D40]
					object message2 = 0;
					Debug.LogError(message2);
					object arg;
					if ((PinGrantInfo)loginCallbackInfo.PinGrantInfo__BackingField != (PinGrantInfo)(object)0)
					{
						// not recovered: Unmanaged memory load: [loginCallbackInfo @ X1 (Epic.OnlineServices.Auth.LoginCallbackInfo)+28]
						arg = 0;
					}
					else
					{
						arg = null;
					}
					// not recovered: Unmanaged memory load: [3CE4D18]
					object format = 0;
					string message3 = string.Format((string)format, arg);
					Debug.LogError(message3);
					object arg2;
					if ((PinGrantInfo)loginCallbackInfo.PinGrantInfo__BackingField != (PinGrantInfo)(object)0)
					{
						// not recovered: Unmanaged memory load: [loginCallbackInfo @ X1 (Epic.OnlineServices.Auth.LoginCallbackInfo)+20]
						arg2 = 0;
					}
					else
					{
						arg2 = null;
					}
					// not recovered: Unmanaged memory load: [3CE4D10]
					object format2 = 0;
					string message4 = string.Format((string)format2, arg2);
					Debug.LogError(message4);
					// not recovered: Unmanaged memory load: [3CE4D38]
					object message5 = 0;
					Debug.LogError(message5);
				}
				else
				{
					if (!loginCallbackInfo.ResultCode__BackingField.IsOperationComplete())
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj = 0;
					string text = ((Enum)(&_Il2CppInt32Enum)).ToString();
					// not recovered: Unmanaged memory load: [3CE4D20]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [3CE4CE8]
					object obj3 = 0;
					string message6 = (string)obj2 + text + (string)obj3;
					MonoBehaviour.print(message6);
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)obj;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE4D28]
				object message7 = 0;
				MonoBehaviour.print(message7);
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				// not recovered: Unmanaged memory load: [3CE4D00]
				object obj4 = 0;
				object obj5 = default;
				EOSManager.OnAuthLinkExternalAccountCallback callback = new EOSManager.OnAuthLinkExternalAccountCallback(this, (IntPtr)obj5);
				// not recovered: Unmanaged memory load: [3CE4D08]
				obj5 = 0;
				instance.AuthLinkExternalAccountWithContinuanceToken(loginCallbackInfo.ContinuanceToken__BackingField, LinkAccountFlags.NoFlags, callback);
			}
		}
		else
		{
			StartConnectLoginWithEpicAccount(loginCallbackInfo.LocalUserId__BackingField);
		}
		if (loginCallbackInfo.ResultCode__BackingField != Result.Success)
		{
			ConfigureUIForLogin();
			return;
		}
		_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)loginType;
		// not recovered: Unmanaged memory load: [3CE4A08]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v213 @ X0_v7+98]
		object obj8 = 0;
		_ = 0;
	}

	[Token(Token = "0x6000465")]
	[Address(RVA = "0x1C463CC", Offset = "0x1C423CC", Length = "0x60")]
	public void OnRemovePersistentTokenButtonClick()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemovePersistentToken();
	}

	[IteratorStateMachine(typeof(_003CSetConnectLogoutRetryVisibleRoutine_003Ed__83))]
	[Token(Token = "0x6000466")]
	[Address(RVA = "0x1C413EC", Offset = "0x1C3D3EC", Length = "0x98")]
	private IEnumerator SetConnectLogoutRetryVisibleRoutine(bool visible, Result result = Result.Success, float delayHide = 0f)
	{
		// not recovered: Unmanaged memory load: [3CE4A20]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000467")]
	[Address(RVA = "0x1C46454", Offset = "0x1C42454", Length = "0xC8")]
	public void OnConnectLogoutRetryClicked()
	{
		if (ConnectLogoutRetryButton != null)
		{
			ConnectLogoutRetryButton.interactable = false;
		}
		if (ConnectLogoutResultCodeText != null)
		{
			Text connectLogoutResultCodeText = ConnectLogoutResultCodeText;
			// not recovered: Unmanaged memory load: [3CE4D48]
			object obj = 0;
			nint num = (nint)connectLogoutResultCodeText;
			// not recovered: Indirect call: [v76 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		}
		StartConnectLogoutWithRetryUI();
	}

	[Token(Token = "0x6000468")]
	[Address(RVA = "0x1C4651C", Offset = "0x1C4251C", Length = "0x15C")]
	private void StartConnectLogoutWithRetryUI()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance.HasLoggedInWithConnect())
		{
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			EOSManager.EOSSingleton instance3 = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v141 @ X0_v19+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj4 = 0;
			object obj5 = default;
			EOSManager.OnConnectLogoutCallback onLogoutCallback = new EOSManager.OnConnectLogoutCallback(this, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CE4D50]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v144 @ X8_v8+10]
			instance2.StartConnectLogout((ProductUserId)0, onLogoutCallback);
		}
		else
		{
			IEnumerator routine = SetConnectLogoutRetryVisibleRoutine(visible: false);
			Coroutine coroutine = StartCoroutine(routine);
		}
	}

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x1C46678", Offset = "0x1C42678", Length = "0x14")]
	public UILoginMenu()
	{
		// not recovered: Unmanaged memory load: [A1D590]
		loginType = LoginCredentialType.PasswordDeprecated;
		base._002Ector();
	}

	[Token(Token = "0x600046A")]
	[Address(RVA = "0x1C4668C", Offset = "0x1C4268C", Length = "0x98")]
	static UILoginMenu()
	{
		// not recovered: Unmanaged memory load: [3CE4A08]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v37 @ X9_v1+98]
		object obj6 = 0;
		obj6 = obj5;
		object obj7 = obj;
		// not recovered: Method not found @1833880
		object obj8 = obj2;
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X9_v2+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X9_v2+98]
		object obj12 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v11+98]
		object obj14 = 0;
		_ = 0;
	}
}
