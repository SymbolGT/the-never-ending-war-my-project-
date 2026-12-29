using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using PlayEveryWare.EpicOnlineServices.Samples.Apple;
using UnityEngine;
using UnityEngine.Events;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600048A")]
		[Address(RVA = "0x1C4642C", Offset = "0x1C4242C", Length = "0x28")]
		public _003CSetConnectLogoutRetryVisibleRoutine_003Ed__83(int _003C_003E1__state)
		{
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
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x1C44EAC", Offset = "0x1C40EAC", Length = "0x28")]
		public _003CStartLoginWithSteamDelayed_003Ed__65(int _003C_003E1__state)
		{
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
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000496")]
		[Address(RVA = "0x1C44CD0", Offset = "0x1C40CD0", Length = "0x28")]
		public _003CTurnButtonOnAfter15Sec_003Ed__63(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x1C47D00", Offset = "0x1C43D00", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000498")]
		[Address(RVA = "0x1C47D04", Offset = "0x1C43D04", Length = "0x164")]
		private bool MoveNext()
		{
			return false;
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
	private void Awake()
	{
	}

	[Token(Token = "0x6000436")]
	[Address(RVA = "0x1C41484", Offset = "0x1C3D484", Length = "0x68")]
	private void CacheIdInputField(string value)
	{
	}

	[Token(Token = "0x6000437")]
	[Address(RVA = "0x1C414EC", Offset = "0x1C3D4EC", Length = "0x68")]
	private void CacheTokenField(string value)
	{
	}

	[Token(Token = "0x6000438")]
	[Address(RVA = "0x1C41554", Offset = "0x1C3D554", Length = "0xC8")]
	public void OnLoginTypeChanged(int value)
	{
	}

	[Token(Token = "0x6000439")]
	[Address(RVA = "0x1C4268C", Offset = "0x1C3E68C", Length = "0x30")]
	public void OnConnectDropdownChange()
	{
	}

	[Token(Token = "0x600043A")]
	[Address(RVA = "0x1C423F4", Offset = "0x1C3E3F4", Length = "0xB0")]
	private ExternalCredentialType GetConnectType()
	{
		return ExternalCredentialType.Epic;
	}

	[Token(Token = "0x600043B")]
	[Address(RVA = "0x1C426BC", Offset = "0x1C3E6BC", Length = "0x50")]
	public void Start()
	{
	}

	[Token(Token = "0x600043C")]
	[Address(RVA = "0x1C42A34", Offset = "0x1C3EA34", Length = "0x32C")]
	private void SetupSceneDropdown()
	{
	}

	[Token(Token = "0x600043D")]
	[Address(RVA = "0x1C42D60", Offset = "0x1C3ED60", Length = "0x38")]
	private void EnterPressedToLogin()
	{
	}

	[Token(Token = "0x600043E")]
	[Address(RVA = "0x1C43230", Offset = "0x1C3F230", Length = "0x188")]
	private static void PreventDeselection(ref GameObject previouslySelectedGameObject)
	{
	}

	[Token(Token = "0x600043F")]
	[Address(RVA = "0x1C433B8", Offset = "0x1C3F3B8", Length = "0x15C")]
	private static bool ShouldInputBeHandled()
	{
		return false;
	}

	[Token(Token = "0x6000440")]
	[Address(RVA = "0x1C43514", Offset = "0x1C3F514", Length = "0xD0")]
	private static bool ShouldSetSelectedGameObject()
	{
		return false;
	}

	[Token(Token = "0x6000441")]
	[Address(RVA = "0x1C43684", Offset = "0x1C3F684", Length = "0x1DC")]
	private static void SetSelectedGameObject(ref GameObject firstGameObject, ref GameObject findSelectable)
	{
	}

	[Token(Token = "0x6000442")]
	[Address(RVA = "0x1C43860", Offset = "0x1C3F860", Length = "0x468")]
	private static void HandleTabInput()
	{
	}

	[Token(Token = "0x6000443")]
	[Address(RVA = "0x1C43D88", Offset = "0x1C3FD88", Length = "0x164")]
	private void HandleEnterInput()
	{
	}

	[Token(Token = "0x6000444")]
	[Address(RVA = "0x1C43FA0", Offset = "0x1C3FFA0", Length = "0x78")]
	private static void HandleInput(ref GameObject previouslySelected, ref GameObject firstSelected, ref GameObject findSelectable)
	{
	}

	[Token(Token = "0x6000445")]
	[Address(RVA = "0x1C44018", Offset = "0x1C40018", Length = "0xCC")]
	public void Update()
	{
	}

	[Token(Token = "0x6000446")]
	[Address(RVA = "0x1C41FAC", Offset = "0x1C3DFAC", Length = "0x448")]
	private void ConfigureUIForDevAuthLogin()
	{
	}

	[Token(Token = "0x6000447")]
	[Address(RVA = "0x1C4161C", Offset = "0x1C3D61C", Length = "0x3F0")]
	private void ConfigureUIForAccountPortalLogin()
	{
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x1C41A0C", Offset = "0x1C3DA0C", Length = "0x2D0")]
	private void ConfigureUIForPersistentLogin()
	{
	}

	[Token(Token = "0x6000449")]
	[Address(RVA = "0x1C41CDC", Offset = "0x1C3DCDC", Length = "0x2D0")]
	private void ConfigureUIForExternalAuth()
	{
	}

	[Token(Token = "0x600044A")]
	[Address(RVA = "0x1C440E4", Offset = "0x1C400E4", Length = "0x2D0")]
	private void ConfigureUIForExchangeCode()
	{
	}

	[Token(Token = "0x600044B")]
	[Address(RVA = "0x1C443B4", Offset = "0x1C403B4", Length = "0x4AC")]
	private void ConfigureUIForConnectLogin()
	{
	}

	[Token(Token = "0x600044C")]
	[Address(RVA = "0x1C4270C", Offset = "0x1C3E70C", Length = "0x328")]
	private void InitConnectDropdown()
	{
	}

	[Token(Token = "0x600044D")]
	[Address(RVA = "0x1C424A4", Offset = "0x1C3E4A4", Length = "0x1E8")]
	private void ConfigureUIForLogin()
	{
	}

	[Token(Token = "0x600044E")]
	[Address(RVA = "0x1C44860", Offset = "0x1C40860", Length = "0x188")]
	private void ConfigureUIForLogout()
	{
	}

	[Token(Token = "0x600044F")]
	[Address(RVA = "0x1C449E8", Offset = "0x1C409E8", Length = "0x25C")]
	public void OnLogoutButtonClick()
	{
	}

	[Token(Token = "0x6000450")]
	[Address(RVA = "0x1C44C44", Offset = "0x1C40C44", Length = "0x10")]
	private bool SelectedLoginTypeRequiresUsername()
	{
		return false;
	}

	[Token(Token = "0x6000451")]
	[Address(RVA = "0x1C44C54", Offset = "0x1C40C54", Length = "0x10")]
	private bool SelectedLoginTypeRequiresPassword()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CTurnButtonOnAfter15Sec_003Ed__63))]
	[Token(Token = "0x6000452")]
	[Address(RVA = "0x1C44C64", Offset = "0x1C40C64", Length = "0x6C")]
	private IEnumerator TurnButtonOnAfter15Sec()
	{
		return null;
	}

	[Token(Token = "0x6000453")]
	[Address(RVA = "0x1C44CF8", Offset = "0x1C40CF8", Length = "0x130")]
	private void StartLoginWithSteam()
	{
	}

	[IteratorStateMachine(typeof(_003CStartLoginWithSteamDelayed_003Ed__65))]
	[Token(Token = "0x6000454")]
	[Address(RVA = "0x1C44E30", Offset = "0x1C40E30", Length = "0x7C")]
	private IEnumerator StartLoginWithSteamDelayed(Action action, float secondsToDelay = 0.5f)
	{
		return null;
	}

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x1C42D98", Offset = "0x1C3ED98", Length = "0x498")]
	public void OnLoginButtonClick()
	{
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x1C44ED4", Offset = "0x1C40ED4", Length = "0x208")]
	private void AcquireTokenForConnectLogin(ExternalCredentialType externalType)
	{
	}

	[Token(Token = "0x6000457")]
	[Address(RVA = "0x1C45190", Offset = "0x1C41190", Length = "0x9C")]
	private void ConnectSteamSessionTicket()
	{
	}

	[Token(Token = "0x6000458")]
	[Address(RVA = "0x1C4522C", Offset = "0x1C4122C", Length = "0x9C")]
	private void ConnectSteamAppTicket()
	{
	}

	[Token(Token = "0x6000459")]
	[Address(RVA = "0x1C452C8", Offset = "0x1C412C8", Length = "0x134")]
	private void ConnectDeviceId()
	{
	}

	[Token(Token = "0x600045A")]
	[Address(RVA = "0x1C458F4", Offset = "0x1C418F4", Length = "0x168")]
	private void CreateDeviceCallback(ref CreateDeviceIdCallbackInfo callbackInfo)
	{
	}

	[Token(Token = "0x600045B")]
	[Address(RVA = "0x1C450DC", Offset = "0x1C410DC", Length = "0xB4")]
	private void ConnectGoogleId()
	{
	}

	[Token(Token = "0x600045C")]
	[Address(RVA = "0x1C453FC", Offset = "0x1C413FC", Length = "0x114")]
	private void ConnectAppleId()
	{
	}

	[Token(Token = "0x600045D")]
	[Address(RVA = "0x1C45510", Offset = "0x1C41510", Length = "0x128")]
	private void ConnectDiscord()
	{
	}

	[Token(Token = "0x600045E")]
	[Address(RVA = "0x1C45638", Offset = "0x1C41638", Length = "0x18C")]
	private void ConnectOpenId()
	{
	}

	[Token(Token = "0x600045F")]
	[Address(RVA = "0x1C457C4", Offset = "0x1C417C4", Length = "0x130")]
	private void ConnectOculus()
	{
	}

	[Token(Token = "0x6000460")]
	[Address(RVA = "0x1C45C64", Offset = "0x1C41C64", Length = "0xC4")]
	private void OnOculusProofReceived(string idAndNonce, string OculusID)
	{
	}

	[Token(Token = "0x6000461")]
	[Address(RVA = "0x1C45D28", Offset = "0x1C41D28", Length = "0xE0")]
	private void StartConnectLoginWithToken(ExternalCredentialType externalType, string token, string displayName = null)
	{
	}

	[Token(Token = "0x6000462")]
	[Address(RVA = "0x1C45E08", Offset = "0x1C41E08", Length = "0x190")]
	private void ConnectLoginTokenCallback(Epic.OnlineServices.Connect.LoginCallbackInfo connectLoginCallbackInfo)
	{
	}

	[Token(Token = "0x6000463")]
	[Address(RVA = "0x1C45F98", Offset = "0x1C41F98", Length = "0x120")]
	private void StartConnectLoginWithEpicAccount(EpicAccountId LocalUserId)
	{
	}

	[Token(Token = "0x6000464")]
	[Address(RVA = "0x1C460C0", Offset = "0x1C420C0", Length = "0x30C")]
	public void StartLoginWithLoginTypeAndTokenCallback(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x6000465")]
	[Address(RVA = "0x1C463CC", Offset = "0x1C423CC", Length = "0x60")]
	public void OnRemovePersistentTokenButtonClick()
	{
	}

	[IteratorStateMachine(typeof(_003CSetConnectLogoutRetryVisibleRoutine_003Ed__83))]
	[Token(Token = "0x6000466")]
	[Address(RVA = "0x1C413EC", Offset = "0x1C3D3EC", Length = "0x98")]
	private IEnumerator SetConnectLogoutRetryVisibleRoutine(bool visible, Result result = Result.Success, float delayHide = 0f)
	{
		return null;
	}

	[Token(Token = "0x6000467")]
	[Address(RVA = "0x1C46454", Offset = "0x1C42454", Length = "0xC8")]
	public void OnConnectLogoutRetryClicked()
	{
	}

	[Token(Token = "0x6000468")]
	[Address(RVA = "0x1C4651C", Offset = "0x1C4251C", Length = "0x15C")]
	private void StartConnectLogoutWithRetryUI()
	{
	}

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x1C46678", Offset = "0x1C42678", Length = "0x14")]
	public UILoginMenu()
	{
	}
}
