using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000047")]
public class EOSManager : MonoBehaviour, IEOSCoroutineOwner
{
	[Token(Token = "0x2000048")]
	public delegate void OnAuthLoginCallback(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo);

	[Token(Token = "0x2000049")]
	public delegate void OnAuthLogoutCallback(Epic.OnlineServices.Auth.LogoutCallbackInfo data);

	[Token(Token = "0x200004A")]
	public delegate void OnConnectLoginCallback(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo);

	[Token(Token = "0x200004B")]
	public delegate void OnConnectLogoutCallback(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo);

	[Token(Token = "0x200004C")]
	public delegate void OnOverlayOccludedChangedDelegate(bool isOccluded);

	[Token(Token = "0x200004D")]
	public delegate void OnCreateConnectUserCallback(CreateUserCallbackInfo createUserCallbackInfo);

	[Token(Token = "0x200004E")]
	public delegate void OnConnectLinkExternalAccountCallback(Epic.OnlineServices.Connect.LinkAccountCallbackInfo linkAccountCallbackInfo);

	[Token(Token = "0x200004F")]
	public delegate void OnAuthLinkExternalAccountCallback(Epic.OnlineServices.Auth.LinkAccountCallbackInfo linkAccountCallbackInfo);

	[Token(Token = "0x2000050")]
	private enum EOSState
	{
		[Token(Token = "0x40000DC")]
		NotStarted,
		[Token(Token = "0x40000DD")]
		Starting,
		[Token(Token = "0x40000DE")]
		Running,
		[Token(Token = "0x40000DF")]
		Suspending,
		[Token(Token = "0x40000E0")]
		Suspended,
		[Token(Token = "0x40000E1")]
		ShuttingDown,
		[Token(Token = "0x40000E2")]
		Shutdown
	}

	[Token(Token = "0x2000051")]
	public class EOSSingleton
	{
		[Token(Token = "0x2000052")]
		public struct EpicLauncherArgs
		{
			[Token(Token = "0x40000F0")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
			public string authLogin;

			[Token(Token = "0x40000F1")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
			public string authPassword;

			[Token(Token = "0x40000F2")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
			public string authType;

			[Token(Token = "0x40000F3")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
			public string epicApp;

			[Token(Token = "0x40000F4")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
			public string epicEnv;

			[Token(Token = "0x40000F5")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
			public string epicUsername;

			[Token(Token = "0x40000F6")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
			public string epicUserID;

			[Token(Token = "0x40000F7")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
			public string epicLocale;

			[Token(Token = "0x40000F8")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
			public string epicSandboxID;

			[Token(Token = "0x40000F9")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
			public string epicDeploymentID;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		[Token(Token = "0x200005F")]
		private struct _003CStartConnectLoginWithEpicAccount_003Ed__55 : IAsyncStateMachine
		{
			[Token(Token = "0x4000114")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000115")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000116")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
			public EOSSingleton _003C_003E4__this;

			[Token(Token = "0x4000117")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
			public EpicAccountId epicAccountId;

			[Token(Token = "0x4000118")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
			public OnConnectLoginCallback onConnectLoginCallback;

			[Token(Token = "0x4000119")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
			private Epic.OnlineServices.Connect.LoginOptions _003CconnectLoginOptions_003E5__2;

			[Token(Token = "0x400011A")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
			private TaskAwaiter<UserLoginInfo> _003C_003Eu__1;

			[Token(Token = "0x60001DA")]
			[Address(RVA = "0x1BE690C", Offset = "0x1BE290C", Length = "0x4F4")]
			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			[Token(Token = "0x60001DB")]
			[Address(RVA = "0x1BE6E00", Offset = "0x1BE2E00", Length = "0xC")]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[Token(Token = "0x40000E3")]
		private const float NetworkStatusUpdateIntervalSecs = 0.5f;

		[Token(Token = "0x40000E4")]
		private static float s_nextNetworkStatusUpdateTime;

		[Token(Token = "0x40000E5")]
		private static EpicAccountId s_localUserId;

		[Token(Token = "0x40000E6")]
		private static ProductUserId s_localProductUserId;

		[Token(Token = "0x40000E7")]
		private static NotifyEventHandle s_notifyLoginStatusChangedCallbackHandle;

		[Token(Token = "0x40000E8")]
		private static NotifyEventHandle s_notifyConnectLoginStatusChangedCallbackHandle;

		[Token(Token = "0x40000E9")]
		private static NotifyEventHandle s_notifyConnectAuthExpirationCallbackHandle;

		[Token(Token = "0x40000EA")]
		private static bool hasSetLoggingCallback;

		[Token(Token = "0x40000EB")]
		private static bool s_hasInitializedPlatform;

		[Token(Token = "0x40000EC")]
		private static readonly bool s_eosUnloadSDKOnShutdown;

		[Token(Token = "0x40000ED")]
		private static PlatformInterface s_eosPlatformInterface;

		[Token(Token = "0x40000EE")]
		public const string EOSBinaryName = "EOSSDK";

		[Token(Token = "0x40000EF")]
		private static Dictionary<string, DLLHandle> LoadedDLLs;

		[Token(Token = "0x6000152")]
		[Address(RVA = "0x1BDFAE0", Offset = "0x1BDBAE0", Length = "0x68")]
		protected void SetLocalUserId(EpicAccountId localUserId)
		{
		}

		[Token(Token = "0x6000153")]
		[Address(RVA = "0x1BDFB48", Offset = "0x1BDBB48", Length = "0x58")]
		public EpicAccountId GetLocalUserId()
		{
			return null;
		}

		[Token(Token = "0x6000154")]
		[Address(RVA = "0x1BDFBA0", Offset = "0x1BDBBA0", Length = "0x80")]
		private string PUIDToString(ProductUserId puid)
		{
			return null;
		}

		[Token(Token = "0x6000155")]
		[Address(RVA = "0x1BDFC20", Offset = "0x1BDBC20", Length = "0x68")]
		protected void SetLocalProductUserId(ProductUserId localProductUserId)
		{
		}

		[Token(Token = "0x6000156")]
		[Address(RVA = "0x1BDFC88", Offset = "0x1BDBC88", Length = "0x58")]
		public ProductUserId GetProductUserId()
		{
			return null;
		}

		[Token(Token = "0x6000157")]
		[Address(RVA = "0x1BDFCE0", Offset = "0x1BDBCE0", Length = "0x9C")]
		public string GetProductId()
		{
			return null;
		}

		[Token(Token = "0x6000158")]
		[Address(RVA = "0x1BDFD7C", Offset = "0x1BDBD7C", Length = "0x5C")]
		public string GetSandboxId()
		{
			return null;
		}

		[Token(Token = "0x6000159")]
		[Address(RVA = "0x1BE005C", Offset = "0x1BDC05C", Length = "0x84")]
		public string GetDeploymentID()
		{
			return null;
		}

		[Token(Token = "0x600015A")]
		[Address(RVA = "0x1BE00E0", Offset = "0x1BDC0E0", Length = "0x60")]
		public bool IsEncryptionKeyValid()
		{
			return false;
		}

		[Token(Token = "0x600015B")]
		[Address(RVA = "0x1BE0198", Offset = "0x1BDC198", Length = "0x60")]
		private bool HasShutdown()
		{
			return false;
		}

		[Token(Token = "0x600015C")]
		[Address(RVA = "0x1BE01F8", Offset = "0x1BDC1F8", Length = "0x60")]
		public bool HasLoggedInWithConnect()
		{
			return false;
		}

		[Token(Token = "0x600015D")]
		[Address(RVA = "0x1BE0258", Offset = "0x1BDC258", Length = "0xA8")]
		public bool ShouldOverlayReceiveInput()
		{
			return false;
		}

		[Token(Token = "0x600015E")]
		[Address(RVA = "0x1BE0300", Offset = "0x1BDC300", Length = "0x70")]
		public bool IsOverlayOpenWithExclusiveInput()
		{
			return false;
		}

		[Conditional("ENABLE_DEBUG_EOSMANAGER")]
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x1BE0370", Offset = "0x1BDC370", Length = "0xC4")]
		internal static void Log(string toPrint, LogType type = LogType.Log)
		{
		}

		[Token(Token = "0x6000160")]
		[Address(RVA = "0x1BD4AA4", Offset = "0x1BD0AA4", Length = "0xF4")]
		public void AddConnectLoginListener(IEOSOnConnectLogin connectLogin)
		{
		}

		[Token(Token = "0x6000161")]
		[Address(RVA = "0x1BD48BC", Offset = "0x1BD08BC", Length = "0xF4")]
		public void AddAuthLoginListener(IEOSOnAuthLogin authLogin)
		{
		}

		[Token(Token = "0x6000162")]
		[Address(RVA = "0x1BD4B98", Offset = "0x1BD0B98", Length = "0xF4")]
		public void AddConnectLogoutListener(IEOSOnConnectLogout connectLogout)
		{
		}

		[Token(Token = "0x6000163")]
		[Address(RVA = "0x1BD49B0", Offset = "0x1BD09B0", Length = "0xF4")]
		public void AddAuthLogoutListener(IEOSOnAuthLogout authLogout)
		{
		}

		[Token(Token = "0x6000164")]
		[Address(RVA = "0x1BE0434", Offset = "0x1BDC434", Length = "0xDC")]
		public void AddApplicationCloseListener(Action listener)
		{
		}

		[Token(Token = "0x6000165")]
		[Address(RVA = "0x1BD506C", Offset = "0x1BD106C", Length = "0xF4")]
		public void RemoveConnectLoginListener(IEOSOnConnectLogin connectLogin)
		{
		}

		[Token(Token = "0x6000166")]
		[Address(RVA = "0x1BD4E84", Offset = "0x1BD0E84", Length = "0xF4")]
		public void RemoveAuthLoginListener(IEOSOnAuthLogin authLogin)
		{
		}

		[Token(Token = "0x6000167")]
		[Address(RVA = "0x1BD5160", Offset = "0x1BD1160", Length = "0xF4")]
		public void RemoveConnectLogoutListener(IEOSOnConnectLogout connectLogout)
		{
		}

		[Token(Token = "0x6000168")]
		[Address(RVA = "0x1BD4F78", Offset = "0x1BD0F78", Length = "0xF4")]
		public void RemoveAuthLogoutListener(IEOSOnAuthLogout authLogout)
		{
		}

		[Token(Token = "0x6000169")]
		[Address(RVA = "0x207FFB0", Offset = "0x207BFB0", Length = "0x448")]
		public T GetOrCreateManager<T>() where T : new()
		{
			return default;
		}

		[Token(Token = "0x600016A")]
		[Address(RVA = "0x2080974", Offset = "0x207C974", Length = "0x274")]
		public void RemoveManager<T>()
		{
		}

		[Token(Token = "0x600016B")]
		[Address(RVA = "0x1BE0510", Offset = "0x1BDC510", Length = "0x60")]
		private Result InitializePlatformInterface()
		{
			return Result.Success;
		}

		[Token(Token = "0x600016C")]
		[Address(RVA = "0x1BE08E0", Offset = "0x1BDC8E0", Length = "0x7C")]
		private PlatformInterface CreatePlatformInterface()
		{
			return null;
		}

		[Token(Token = "0x600016D")]
		[Address(RVA = "0x1BE0E80", Offset = "0x1BDCE80", Length = "0xD8")]
		private void InitializeNetworkChecks(IEOSCoroutineOwner coroutineOwner)
		{
		}

		[Token(Token = "0x600016E")]
		[Address(RVA = "0x1BE0F58", Offset = "0x1BDCF58", Length = "0x270")]
		private void InitializeOverlay(IEOSCoroutineOwner coroutineOwner)
		{
		}

		[Token(Token = "0x600016F")]
		[Address(RVA = "0x1BE1228", Offset = "0x1BDD228", Length = "0x6E8")]
		private void ApplyCommandLineArguments()
		{
		}

		[Token(Token = "0x6000170")]
		[Address(RVA = "0x1BDDA2C", Offset = "0x1BD9A2C", Length = "0x2E0")]
		public void Init(IEOSCoroutineOwner coroutineOwner, string configFileName = null)
		{
		}

		[Token(Token = "0x6000171")]
		[Address(RVA = "0x1BE0814", Offset = "0x1BDC814", Length = "0xCC")]
		public void RegisterForPlatformNotifications()
		{
		}

		[MonoPInvokeCallback(typeof(string))]
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x1BDF9F0", Offset = "0x1BDB9F0", Length = "0xF0")]
		private static void SimplePrintStringCallback(string str)
		{
		}

		[MonoPInvokeCallback(typeof(LogMessageFunc))]
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x1BE1F04", Offset = "0x1BDDF04", Length = "0x288")]
		private static void SimplePrintCallback(ref LogMessage message)
		{
		}

		[Token(Token = "0x6000174")]
		[Address(RVA = "0x1BE218C", Offset = "0x1BDE18C", Length = "0x434")]
		public void SetLogLevel(LogCategory Category, LogLevel Level)
		{
		}

		[Token(Token = "0x6000175")]
		[Address(RVA = "0x1BE1D80", Offset = "0x1BDDD80", Length = "0xC")]
		private void InitializeLogLevels()
		{
		}

		[Token(Token = "0x6000176")]
		[Address(RVA = "0x1BE25C0", Offset = "0x1BDE5C0", Length = "0x408")]
		public LogLevel GetLogLevel(LogCategory Category)
		{
			return LogLevel.Off;
		}

		[MonoPInvokeCallback(typeof(LogMessageFunc))]
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x1BE29C8", Offset = "0x1BDE9C8", Length = "0x98")]
		private static void SimplePrintCallbackWithCallstack(LogMessage message)
		{
		}

		[Token(Token = "0x6000178")]
		[Address(RVA = "0x1BE2A60", Offset = "0x1BDEA60", Length = "0x16C")]
		private static Epic.OnlineServices.Auth.LoginOptions MakeLoginOptions(LoginCredentialType loginType, ExternalCredentialType externalCredentialType, string id, string token)
		{
			return default;
		}

		[Token(Token = "0x6000179")]
		[Address(RVA = "0x1BE2BCC", Offset = "0x1BDEBCC", Length = "0xB8")]
		public Token? GetUserAuthTokenForAccountId(EpicAccountId accountId)
		{
			return null;
		}

		[Token(Token = "0x600017A")]
		[Address(RVA = "0x1BE1910", Offset = "0x1BDD910", Length = "0x470")]
		public static EpicLauncherArgs GetCommandLineArgsFromEpicLauncher()
		{
			return default;
		}

		[Token(Token = "0x600017B")]
		[Address(RVA = "0x1BE2CEC", Offset = "0x1BDECEC", Length = "0x158")]
		public void CreateConnectUserWithContinuanceToken(ContinuanceToken token, OnCreateConnectUserCallback onCreateUserCallback)
		{
		}

		[Token(Token = "0x600017C")]
		[Address(RVA = "0x1BE2E4C", Offset = "0x1BDEE4C", Length = "0x1F8")]
		public void AuthLinkExternalAccountWithContinuanceToken(ContinuanceToken token, LinkAccountFlags linkAccountFlags, OnAuthLinkExternalAccountCallback callback)
		{
		}

		[Token(Token = "0x600017D")]
		[Address(RVA = "0x1BE304C", Offset = "0x1BDF04C", Length = "0x1BC")]
		public void ConnectLinkExternalAccountWithContinuanceToken(ContinuanceToken token, OnConnectLinkExternalAccountCallback callback)
		{
		}

		[AsyncStateMachine(typeof(_003CStartConnectLoginWithEpicAccount_003Ed__55))]
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x1BE3210", Offset = "0x1BDF210", Length = "0xB8")]
		public void StartConnectLoginWithEpicAccount(EpicAccountId epicAccountId, OnConnectLoginCallback onConnectLoginCallback)
		{
		}

		[Token(Token = "0x600017F")]
		[Address(RVA = "0x1BE32C8", Offset = "0x1BDF2C8", Length = "0x208")]
		public void StartConnectLoginWithOptions(ExternalCredentialType externalCredentialType, string token, string displayname = null, string nsaIdToken = null, OnConnectLoginCallback onloginCallback = null)
		{
		}

		[Token(Token = "0x6000180")]
		[Address(RVA = "0x1BE3630", Offset = "0x1BDF630", Length = "0xC")]
		public void StartConnectLoginWithOptions(ExternalCredentialType externalCredentialType, string token, string displayname, OnConnectLoginCallback onloginCallback)
		{
		}

		[Token(Token = "0x6000181")]
		[Address(RVA = "0x1BE34D0", Offset = "0x1BDF4D0", Length = "0x160")]
		public void StartConnectLoginWithOptions(Epic.OnlineServices.Connect.LoginOptions connectLoginOptions, OnConnectLoginCallback onloginCallback)
		{
		}

		[Token(Token = "0x6000182")]
		[Address(RVA = "0x1BE3644", Offset = "0x1BDF644", Length = "0x184")]
		public void StartConnectLoginWithDeviceToken(string displayName, OnConnectLoginCallback onLoginCallback)
		{
		}

		[Token(Token = "0x6000183")]
		[Address(RVA = "0x1BE37C8", Offset = "0x1BDF7C8", Length = "0x14C")]
		public void ConnectTransferDeviceIDAccount(TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate = null)
		{
		}

		[Token(Token = "0x6000184")]
		[Address(RVA = "0x1BE391C", Offset = "0x1BDF91C", Length = "0xCC")]
		public void StartPersistentLogin(OnAuthLoginCallback onLoginCallback)
		{
		}

		[Token(Token = "0x6000185")]
		[Address(RVA = "0x1BE39F0", Offset = "0x1BDF9F0", Length = "0x11C")]
		public void StartLoginWithLoginTypeAndToken(LoginCredentialType loginType, string id, string token, OnAuthLoginCallback onLoginCallback)
		{
		}

		[Token(Token = "0x6000186")]
		[Address(RVA = "0x1BE3B0C", Offset = "0x1BDFB0C", Length = "0xB8")]
		public void StartLoginWithLoginTypeAndToken(LoginCredentialType loginType, ExternalCredentialType externalCredentialType, string id, string token, OnAuthLoginCallback onLoginCallback)
		{
		}

		[Token(Token = "0x6000187")]
		[Address(RVA = "0x1BE3DB8", Offset = "0x1BDFDB8", Length = "0x204")]
		private void ConfigureAuthStatusCallback()
		{
		}

		[Token(Token = "0x6000188")]
		[Address(RVA = "0x1BE40F0", Offset = "0x1BE00F0", Length = "0x168")]
		private void ConfigureConnectStatusCallback()
		{
		}

		[Token(Token = "0x6000189")]
		[Address(RVA = "0x1BE42B8", Offset = "0x1BE02B8", Length = "0x1C4")]
		private void ConfigureConnectExpirationCallback(Epic.OnlineServices.Connect.LoginOptions connectLoginOptions)
		{
		}

		[Token(Token = "0x600018A")]
		[Address(RVA = "0x1BE3BC4", Offset = "0x1BDFBC4", Length = "0x1F4")]
		public void StartLoginWithLoginOptions(Epic.OnlineServices.Auth.LoginOptions loginOptions, OnAuthLoginCallback onLoginCallback)
		{
		}

		[Token(Token = "0x600018B")]
		[Address(RVA = "0x1BE448C", Offset = "0x1BE048C", Length = "0x1E8")]
		public void SetPresenceRichTextForUser(EpicAccountId accountId, string richText)
		{
		}

		[Obsolete("StartLogout is deprecated and only logs out via the Auth interface. Use StartAuthLogout and/or StartConnectLogout instead.")]
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x1BE46D4", Offset = "0x1BE06D4", Length = "0x4")]
		public void StartLogout(EpicAccountId accountId, Epic.OnlineServices.Auth.OnLogoutCallback onLogoutCallback)
		{
		}

		[Token(Token = "0x600018D")]
		[Address(RVA = "0x1BE46D8", Offset = "0x1BE06D8", Length = "0x160")]
		public void StartAuthLogout(EpicAccountId accountId, Epic.OnlineServices.Auth.OnLogoutCallback onLogoutCallback)
		{
		}

		[Token(Token = "0x600018E")]
		[Address(RVA = "0x1BE4840", Offset = "0x1BE0840", Length = "0x14C")]
		public void StartConnectLogout(ProductUserId productUserId, OnConnectLogoutCallback OnLogoutCallback)
		{
		}

		[Token(Token = "0x600018F")]
		[Address(RVA = "0x1BE4994", Offset = "0x1BE0994", Length = "0x16C")]
		public void RemovePersistentToken()
		{
		}

		[Token(Token = "0x6000190")]
		[Address(RVA = "0x1BDDD64", Offset = "0x1BD9D64", Length = "0x194")]
		public void Tick()
		{
		}

		[Token(Token = "0x6000191")]
		[Address(RVA = "0x1BDE34C", Offset = "0x1BDA34C", Length = "0x3A0")]
		public void OnShutdown()
		{
		}

		[Token(Token = "0x6000192")]
		[Address(RVA = "0x1BE4D40", Offset = "0x1BE0D40", Length = "0x134")]
		public void OnApplicationShutdown()
		{
		}

		[Token(Token = "0x6000193")]
		[Address(RVA = "0x1BE4E74", Offset = "0x1BE0E74", Length = "0x94")]
		private void ShutdownPlatformInterface()
		{
		}

		[Token(Token = "0x6000194")]
		[Address(RVA = "0x1BE4F08", Offset = "0x1BE0F08", Length = "0x5C")]
		public ApplicationStatus GetEOSApplicationStatus()
		{
			return ApplicationStatus.BackgroundConstrained;
		}

		[Token(Token = "0x6000195")]
		[Address(RVA = "0x1BE4F64", Offset = "0x1BE0F64", Length = "0x84")]
		private void SetEOSApplicationStatus(ApplicationStatus newStatus)
		{
		}

		[Token(Token = "0x6000196")]
		[Address(RVA = "0x1BE1E40", Offset = "0x1BDDE40", Length = "0xC4")]
		private void UpdateEOSApplicationStatus()
		{
		}

		[Token(Token = "0x6000197")]
		[Address(RVA = "0x1BDE134", Offset = "0x1BDA134", Length = "0x60")]
		public void OnApplicationPause(bool isPaused)
		{
		}

		[Token(Token = "0x6000198")]
		[Address(RVA = "0x1BDDFF4", Offset = "0x1BD9FF4", Length = "0x60")]
		public void OnApplicationFocus(bool hasFocus)
		{
		}

		[Token(Token = "0x6000199")]
		[Address(RVA = "0x1BE4FE8", Offset = "0x1BE0FE8", Length = "0x84")]
		public void OnApplicationConstrained(bool isConstrained, bool shouldUpdateEOSAppStatus)
		{
		}

		[Token(Token = "0x600019A")]
		[Address(RVA = "0x1BE4B00", Offset = "0x1BE0B00", Length = "0x174")]
		private void UpdateApplicationConstrainedState()
		{
		}

		[Token(Token = "0x600019B")]
		[Address(RVA = "0x1BE4C74", Offset = "0x1BE0C74", Length = "0xCC")]
		private static void UpdateNetworkStatus()
		{
		}

		[Token(Token = "0x600019C")]
		[Address(RVA = "0x1BE506C", Offset = "0x1BE106C", Length = "0x58")]
		public PlatformInterface GetEOSPlatformInterface()
		{
			return null;
		}

		[Token(Token = "0x600019D")]
		[Address(RVA = "0x1BE1D90", Offset = "0x1BDDD90", Length = "0xB0")]
		private void SetEOSPlatformInterface(PlatformInterface platformInterface)
		{
		}

		[Token(Token = "0x600019E")]
		[Address(RVA = "0x1BE50C4", Offset = "0x1BE10C4", Length = "0x100")]
		private static void AddAllAssembliesInCurrentDomain(List<Assembly> list)
		{
		}

		[Token(Token = "0x600019F")]
		[Address(RVA = "0x1BE51C4", Offset = "0x1BE11C4", Length = "0x108")]
		public static DLLHandle LoadDynamicLibrary(string libraryName)
		{
			return null;
		}

		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x1BE52CC", Offset = "0x1BE12CC", Length = "0x1F8")]
		public static void UnloadAllLibraries()
		{
		}

		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x1BE54C4", Offset = "0x1BE14C4", Length = "0x4")]
		public static void LoadDelegatesWithEOSBindingAPI()
		{
		}

		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x1BE54C8", Offset = "0x1BE14C8", Length = "0x4")]
		private static void ForceUnloadEOSLibrary()
		{
		}

		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x1BE1D8C", Offset = "0x1BDDD8C", Length = "0x4")]
		public static void LoadEOSLibraries()
		{
		}

		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x1BE54CC", Offset = "0x1BE14CC", Length = "0x60")]
		public AuthInterface GetEOSAuthInterface()
		{
			return null;
		}

		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x1BE552C", Offset = "0x1BE152C", Length = "0x60")]
		public AchievementsInterface GetEOSAchievementInterface()
		{
			return null;
		}

		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x1BE4258", Offset = "0x1BE0258", Length = "0x60")]
		public ConnectInterface GetEOSConnectInterface()
		{
			return null;
		}

		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x1BE558C", Offset = "0x1BE158C", Length = "0x60")]
		public EcomInterface GetEOSEcomInterface()
		{
			return null;
		}

		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x1BE55EC", Offset = "0x1BE15EC", Length = "0x60")]
		public FriendsInterface GetEOSFriendsInterface()
		{
			return null;
		}

		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x1BE564C", Offset = "0x1BE164C", Length = "0x60")]
		public LeaderboardsInterface GetEOSLeaderboardsInterface()
		{
			return null;
		}

		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x1BE56AC", Offset = "0x1BE16AC", Length = "0x60")]
		public LobbyInterface GetEOSLobbyInterface()
		{
			return null;
		}

		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x1BE570C", Offset = "0x1BE170C", Length = "0x60")]
		public MetricsInterface GetEOSMetricsInterface()
		{
			return null;
		}

		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x1BE576C", Offset = "0x1BE176C", Length = "0x60")]
		public ModsInterface GetEOSModsInterface()
		{
			return null;
		}

		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x1BE57CC", Offset = "0x1BE17CC", Length = "0x60")]
		public P2PInterface GetEOSP2PInterface()
		{
			return null;
		}

		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x1BE582C", Offset = "0x1BE182C", Length = "0xC0")]
		public PlayerDataStorageInterface GetPlayerDataStorageInterface()
		{
			return null;
		}

		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x1BE4674", Offset = "0x1BE0674", Length = "0x60")]
		public PresenceInterface GetEOSPresenceInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x1BE58EC", Offset = "0x1BE18EC", Length = "0x60")]
		public RTCInterface GetEOSRTCInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x1BE594C", Offset = "0x1BE194C", Length = "0x60")]
		public SessionsInterface GetEOSSessionsInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x1BE59AC", Offset = "0x1BE19AC", Length = "0x60")]
		public StatsInterface GetEOSStatsInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x1BE5A0C", Offset = "0x1BE1A0C", Length = "0x60")]
		public TitleStorageInterface GetEOSTitleStorageInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x1BE11C8", Offset = "0x1BDD1C8", Length = "0x60")]
		public UIInterface GetEOSUIInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x1BE5A6C", Offset = "0x1BE1A6C", Length = "0x60")]
		public UserInfoInterface GetEOSUserInfoInterface()
		{
			return null;
		}

		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x1BDD92C", Offset = "0x1BD992C", Length = "0x8")]
		public EOSSingleton()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000060")]
	private sealed class _003CRestoreOverlayAfterDelay_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400011B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400011C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x17000022")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60001DF")]
			[Address(RVA = "0x1BE6F4C", Offset = "0x1BE2F4C", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000023")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60001E1")]
			[Address(RVA = "0x1BE6F8C", Offset = "0x1BE2F8C", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x1BDE0AC", Offset = "0x1BDA0AC", Length = "0x28")]
		public _003CRestoreOverlayAfterDelay_003Ed__54(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x1BE6E0C", Offset = "0x1BE2E0C", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x1BE6E10", Offset = "0x1BE2E10", Length = "0x13C")]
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
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x1BE6F54", Offset = "0x1BE2F54", Length = "0x38")]
		void IEnumerator.Reset()
		{
		}
	}

	[Token(Token = "0x40000C4")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	public bool ShouldShutdownOnApplicationQuit;

	[CompilerGenerated]
	[Token(Token = "0x40000C5")]
	private static OnOverlayOccludedChangedDelegate m_OnOverlayOccludedChanged;

	[CompilerGenerated]
	[Token(Token = "0x40000C6")]
	private static OnAuthLoginCallback m_OnAuthLogin;

	[CompilerGenerated]
	[Token(Token = "0x40000C7")]
	private static OnAuthLogoutCallback m_OnAuthLogout;

	[CompilerGenerated]
	[Token(Token = "0x40000C8")]
	private static OnConnectLoginCallback m_OnConnectLogin;

	[CompilerGenerated]
	[Token(Token = "0x40000C9")]
	private static OnConnectLogoutCallback m_OnConnectLogout;

	[Token(Token = "0x40000CA")]
	public static Func<Task<UserLoginInfo>> GetUserLoginInfo;

	[Token(Token = "0x40000CB")]
	private static List<EpicAccountId> loggedInAccountIDs;

	[Token(Token = "0x40000CC")]
	private static Dictionary<Type, IEOSSubManager> s_subManagers;

	[Token(Token = "0x40000CD")]
	private static List<Action> s_onApplicationShutdownCallbacks;

	[Token(Token = "0x40000CE")]
	private static bool s_isOverlayVisible;

	[Token(Token = "0x40000CF")]
	private static bool s_isOverlayOccluded;

	[Token(Token = "0x40000D0")]
	private static bool s_DoesOverlayHaveExcusiveInput;

	[Token(Token = "0x40000D1")]
	private static Coroutine s_restoreOverlayCoroutine;

	[Token(Token = "0x40000D2")]
	private static Dictionary<LogCategory, LogLevel> logLevels;

	[Token(Token = "0x40000D3")]
	private static EOSManager s_EOSManagerInstance;

	[Token(Token = "0x40000D4")]
	private static EOSState s_state;

	[Token(Token = "0x40000D5")]
	private static bool s_isPaused;

	[Token(Token = "0x40000D6")]
	private static bool s_hasFocus;

	[Token(Token = "0x40000D7")]
	private static bool s_isConstrained;

	[Token(Token = "0x40000D8")]
	private static EOSSingleton s_instance;

	[Token(Token = "0x40000D9")]
	private static List<Action> s_enqueuedTasks;

	[Token(Token = "0x40000DA")]
	private static object s_enqueuedTasksLock;

	[Token(Token = "0x1700001E")]
	public static bool ApplicationIsPaused
	{
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x1BDD824", Offset = "0x1BD9824", Length = "0x58")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700001F")]
	public static bool ApplicationHasFocus
	{
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x1BDD87C", Offset = "0x1BD987C", Length = "0x58")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000020")]
	public static bool ApplicationIsConstrained
	{
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x1BDD8D4", Offset = "0x1BD98D4", Length = "0x58")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000021")]
	public static EOSSingleton Instance
	{
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x1BD4810", Offset = "0x1BD0810", Length = "0xAC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000005")]
	public static event OnOverlayOccludedChangedDelegate OnOverlayOccludedChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x1BDCF14", Offset = "0x1BD8F14", Length = "0xE8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x1BDCFFC", Offset = "0x1BD8FFC", Length = "0xE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000006")]
	private static event OnAuthLoginCallback OnAuthLogin
	{
		[CompilerGenerated]
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x1BDD0E4", Offset = "0x1BD90E4", Length = "0xE8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x1BDD1CC", Offset = "0x1BD91CC", Length = "0xE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000007")]
	private static event OnAuthLogoutCallback OnAuthLogout
	{
		[CompilerGenerated]
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x1BDD2B4", Offset = "0x1BD92B4", Length = "0xE8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x1BDD39C", Offset = "0x1BD939C", Length = "0xE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000008")]
	private static event OnConnectLoginCallback OnConnectLogin
	{
		[CompilerGenerated]
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x1BDD484", Offset = "0x1BD9484", Length = "0xE8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x1BDD56C", Offset = "0x1BD956C", Length = "0xE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000009")]
	private static event OnConnectLogoutCallback OnConnectLogout
	{
		[CompilerGenerated]
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x1BDD654", Offset = "0x1BD9654", Length = "0xE8")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x1BDD73C", Offset = "0x1BD973C", Length = "0xE8")]
		remove
		{
		}
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1BDD934", Offset = "0x1BD9934", Length = "0xF8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1BDDD0C", Offset = "0x1BD9D0C", Length = "0x58")]
	private void Update()
	{
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1BDDEF8", Offset = "0x1BD9EF8", Length = "0xFC")]
	private void OnApplicationFocus(bool hasFocus)
	{
	}

	[IteratorStateMachine(typeof(_003CRestoreOverlayAfterDelay_003Ed__54))]
	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1BDE054", Offset = "0x1BDA054", Length = "0x58")]
	private IEnumerator RestoreOverlayAfterDelay()
	{
		return null;
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1BDE0D4", Offset = "0x1BDA0D4", Length = "0x60")]
	private void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1BDE194", Offset = "0x1BDA194", Length = "0xA4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1BDE238", Offset = "0x1BDA238", Length = "0xA4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x1BDE2DC", Offset = "0x1BDA2DC", Length = "0x70")]
	private void OnApplicationQuitting()
	{
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x1BDE6EC", Offset = "0x1BDA6EC", Length = "0x14")]
	void IEOSCoroutineOwner.StartCoroutine(IEnumerator routine)
	{
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1BDE700", Offset = "0x1BDA700", Length = "0x21C")]
	public static void DispatchAsync(Action action)
	{
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x1BDE91C", Offset = "0x1BDA91C", Length = "0x24C")]
	private static void ExecuteQueuedMainThreadTasks()
	{
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x1BDEB68", Offset = "0x1BDAB68", Length = "0x10")]
	public EOSManager()
	{
	}
}
