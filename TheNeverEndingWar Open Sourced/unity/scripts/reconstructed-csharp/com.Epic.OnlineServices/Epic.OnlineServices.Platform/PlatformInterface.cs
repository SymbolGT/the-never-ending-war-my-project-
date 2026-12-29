using System;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatServer;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.CustomInvites;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.KWS;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.ProgressionSnapshot;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAdmin;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.Sanctions;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x200079C")]
public sealed class PlatformInterface : Handle
{
	[Token(Token = "0x40014EA")]
	public const int ANDROID_INITIALIZEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x40014EB")]
	public static readonly Utf8String CHECKFORLAUNCHERANDRESTART_ENV_VAR;

	[Token(Token = "0x40014EC")]
	public const int CLIENTCREDENTIALS_CLIENTID_MAX_LENGTH = 64;

	[Token(Token = "0x40014ED")]
	public const int CLIENTCREDENTIALS_CLIENTSECRET_MAX_LENGTH = 64;

	[Token(Token = "0x40014EE")]
	public const int COUNTRYCODE_MAX_BUFFER_LEN = 5;

	[Token(Token = "0x40014EF")]
	public const int COUNTRYCODE_MAX_LENGTH = 4;

	[Token(Token = "0x40014F0")]
	public const int GETDESKTOPCROSSPLAYSTATUS_API_LATEST = 1;

	[Token(Token = "0x40014F1")]
	public const int INITIALIZEOPTIONS_PRODUCTNAME_MAX_LENGTH = 64;

	[Token(Token = "0x40014F2")]
	public const int INITIALIZEOPTIONS_PRODUCTVERSION_MAX_LENGTH = 64;

	[Token(Token = "0x40014F3")]
	public const int INITIALIZE_API_LATEST = 5;

	[Token(Token = "0x40014F4")]
	public const int INITIALIZE_THREADAFFINITY_API_LATEST = 4;

	[Token(Token = "0x40014F5")]
	public const int LOCALECODE_MAX_BUFFER_LEN = 10;

	[Token(Token = "0x40014F6")]
	public const int LOCALECODE_MAX_LENGTH = 9;

	[Token(Token = "0x40014F7")]
	public const int OPTIONS_API_LATEST = 15;

	[Token(Token = "0x40014F8")]
	public const int OPTIONS_DEPLOYMENTID_MAX_LENGTH = 64;

	[Token(Token = "0x40014F9")]
	public const int OPTIONS_ENCRYPTIONKEY_LENGTH = 64;

	[Token(Token = "0x40014FA")]
	public const int OPTIONS_PRODUCTID_MAX_LENGTH = 64;

	[Token(Token = "0x40014FB")]
	public const int OPTIONS_SANDBOXID_MAX_LENGTH = 64;

	[Token(Token = "0x40014FC")]
	public const int RTCOPTIONS_API_LATEST = 3;

	[Token(Token = "0x6001F86")]
	[Address(RVA = "0x1BBFD80", Offset = "0x1BBBD80", Length = "0x98")]
	public static Result Initialize(ref AndroidInitializeOptions options)
	{
		AndroidInitializeOptionsInternal options2 = default;
		options2.Set(ref options);
		Result result = AndroidBindings.EOS_Initialize_Android(ref options2);
		Helper.Dispose(ref options2);
		return result;
	}

	[Token(Token = "0x6001F87")]
	[Address(RVA = "0x1BBFE18", Offset = "0x1BBBE18", Length = "0x8")]
	public PlatformInterface()
	{
	}

	[Token(Token = "0x6001F88")]
	[Address(RVA = "0x1BBFE20", Offset = "0x1BBBE20", Length = "0x8")]
	public PlatformInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001F89")]
	[Address(RVA = "0x1BBFE28", Offset = "0x1BBBE28", Length = "0x84")]
	public static Utf8String ToString(ApplicationStatus applicationStatus)
	{
		IntPtr intPtr = Bindings.EOS_EApplicationStatus_ToString(applicationStatus);
		Helper.Get(intPtr, out Utf8String to);
		return to;
	}

	[Token(Token = "0x6001F8A")]
	[Address(RVA = "0x1BBFEAC", Offset = "0x1BBBEAC", Length = "0x84")]
	public static Utf8String ToString(NetworkStatus networkStatus)
	{
		IntPtr intPtr = Bindings.EOS_ENetworkStatus_ToString(networkStatus);
		Helper.Get(intPtr, out Utf8String to);
		return to;
	}

	[Token(Token = "0x6001F8B")]
	[Address(RVA = "0x1BBFF30", Offset = "0x1BBBF30", Length = "0x98")]
	public static Result Initialize(ref InitializeOptions options)
	{
		InitializeOptionsInternal options2 = default;
		options2.Set(ref options);
		Result result = Bindings.EOS_Initialize(ref options2);
		Helper.Dispose(ref options2);
		return result;
	}

	[Token(Token = "0x6001F8C")]
	[Address(RVA = "0x1BC0130", Offset = "0x1BBC130", Length = "0x18")]
	public Result CheckForLauncherAndRestart()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Platform_CheckForLauncherAndRestart(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001F8D")]
	[Address(RVA = "0x1BC0148", Offset = "0x1BBC148", Length = "0xC0")]
	public static PlatformInterface Create(ref Options options)
	{
		// not recovered: Unmanaged memory load: [3CE03D8]
		object obj = 0;
		// not recovered: Method not found @3AE3E90
		OptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Bindings.EOS_Platform_Create(ref options2);
		Helper.Dispose(ref options2);
		// not recovered: Method not found @1EA0CC8
		PlatformInterface result = default;
		return result;
	}

	[Token(Token = "0x6001F8E")]
	[Address(RVA = "0x1BC03BC", Offset = "0x1BBC3BC", Length = "0xA0")]
	public AchievementsInterface GetAchievementsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE03F0]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetAchievementsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			AchievementsInterface result = default;
			return result;
		}
		return (AchievementsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F8F")]
	[Address(RVA = "0x1BC045C", Offset = "0x1BBC45C", Length = "0xCC")]
	public Result GetActiveCountryCode(EpicAccountId localUserId, out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(5);
		if ((object)this != null && (object)localUserId != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Platform_GetActiveCountryCode(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001F90")]
	[Address(RVA = "0x1BC0528", Offset = "0x1BBC528", Length = "0xCC")]
	public Result GetActiveLocaleCode(EpicAccountId localUserId, out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(10);
		if ((object)this != null && (object)localUserId != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Platform_GetActiveLocaleCode(base.InnerHandle__BackingField, ((Handle)localUserId).InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001F91")]
	[Address(RVA = "0x1BC05F4", Offset = "0x1BBC5F4", Length = "0xA0")]
	public AntiCheatClientInterface GetAntiCheatClientInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE03F8]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetAntiCheatClientInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			AntiCheatClientInterface result = default;
			return result;
		}
		return (AntiCheatClientInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F92")]
	[Address(RVA = "0x1BC0694", Offset = "0x1BBC694", Length = "0xA0")]
	public AntiCheatServerInterface GetAntiCheatServerInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0400]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetAntiCheatServerInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			AntiCheatServerInterface result = default;
			return result;
		}
		return (AntiCheatServerInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F93")]
	[Address(RVA = "0x1BC0734", Offset = "0x1BBC734", Length = "0x18")]
	public ApplicationStatus GetApplicationStatus()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Platform_GetApplicationStatus(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (ApplicationStatus)ex;
	}

	[Token(Token = "0x6001F94")]
	[Address(RVA = "0x1BC074C", Offset = "0x1BBC74C", Length = "0xA0")]
	public AuthInterface GetAuthInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0408]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetAuthInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			AuthInterface result = default;
			return result;
		}
		return (AuthInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F95")]
	[Address(RVA = "0x1BC07EC", Offset = "0x1BBC7EC", Length = "0xA0")]
	public ConnectInterface GetConnectInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0410]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetConnectInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			ConnectInterface result = default;
			return result;
		}
		return (ConnectInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F96")]
	[Address(RVA = "0x1BC088C", Offset = "0x1BBC88C", Length = "0xA0")]
	public CustomInvitesInterface GetCustomInvitesInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0418]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetCustomInvitesInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			CustomInvitesInterface result = default;
			return result;
		}
		return (CustomInvitesInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F97")]
	[Address(RVA = "0x1BC092C", Offset = "0x1BBC92C", Length = "0xAC")]
	public Result GetDesktopCrossplayStatus(ref GetDesktopCrossplayStatusOptions options, out DesktopCrossplayStatusInfo outDesktopCrossplayStatusInfo)
	{
		if ((object)this != null)
		{
			GetDesktopCrossplayStatusOptionsInternal options2 = default;
			Result result = Bindings.EOS_Platform_GetDesktopCrossplayStatus(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA210C
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001F98")]
	[Address(RVA = "0x1BC09E4", Offset = "0x1BBC9E4", Length = "0xA0")]
	public EcomInterface GetEcomInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0420]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetEcomInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			EcomInterface result = default;
			return result;
		}
		return (EcomInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F99")]
	[Address(RVA = "0x1BC0A84", Offset = "0x1BBCA84", Length = "0xA0")]
	public FriendsInterface GetFriendsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0428]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetFriendsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			FriendsInterface result = default;
			return result;
		}
		return (FriendsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F9A")]
	[Address(RVA = "0x1BC0B24", Offset = "0x1BBCB24", Length = "0xA0")]
	public IntegratedPlatformInterface GetIntegratedPlatformInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0430]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetIntegratedPlatformInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			IntegratedPlatformInterface result = default;
			return result;
		}
		return (IntegratedPlatformInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F9B")]
	[Address(RVA = "0x1BC0BC4", Offset = "0x1BBCBC4", Length = "0xA0")]
	public KWSInterface GetKWSInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0438]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetKWSInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			KWSInterface result = default;
			return result;
		}
		return (KWSInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F9C")]
	[Address(RVA = "0x1BC0C64", Offset = "0x1BBCC64", Length = "0xA0")]
	public LeaderboardsInterface GetLeaderboardsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0440]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetLeaderboardsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			LeaderboardsInterface result = default;
			return result;
		}
		return (LeaderboardsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F9D")]
	[Address(RVA = "0x1BC0D04", Offset = "0x1BBCD04", Length = "0xA0")]
	public LobbyInterface GetLobbyInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0448]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetLobbyInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			LobbyInterface result = default;
			return result;
		}
		return (LobbyInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F9E")]
	[Address(RVA = "0x1BC0DA4", Offset = "0x1BBCDA4", Length = "0xA0")]
	public MetricsInterface GetMetricsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0450]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetMetricsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			MetricsInterface result = default;
			return result;
		}
		return (MetricsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001F9F")]
	[Address(RVA = "0x1BC0E44", Offset = "0x1BBCE44", Length = "0xA0")]
	public ModsInterface GetModsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0458]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetModsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			ModsInterface result = default;
			return result;
		}
		return (ModsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA0")]
	[Address(RVA = "0x1BC0EE4", Offset = "0x1BBCEE4", Length = "0x18")]
	public NetworkStatus GetNetworkStatus()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Platform_GetNetworkStatus(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (NetworkStatus)ex;
	}

	[Token(Token = "0x6001FA1")]
	[Address(RVA = "0x1BC0EFC", Offset = "0x1BBCEFC", Length = "0xC0")]
	public Result GetOverrideCountryCode(out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(5);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Platform_GetOverrideCountryCode(base.InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001FA2")]
	[Address(RVA = "0x1BC0FBC", Offset = "0x1BBCFBC", Length = "0xC0")]
	public Result GetOverrideLocaleCode(out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(10);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Platform_GetOverrideLocaleCode(base.InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001FA3")]
	[Address(RVA = "0x1BC107C", Offset = "0x1BBD07C", Length = "0xA0")]
	public P2PInterface GetP2PInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0460]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetP2PInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			P2PInterface result = default;
			return result;
		}
		return (P2PInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA4")]
	[Address(RVA = "0x1BC111C", Offset = "0x1BBD11C", Length = "0xA0")]
	public PlayerDataStorageInterface GetPlayerDataStorageInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0468]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetPlayerDataStorageInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			PlayerDataStorageInterface result = default;
			return result;
		}
		return (PlayerDataStorageInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA5")]
	[Address(RVA = "0x1BC11BC", Offset = "0x1BBD1BC", Length = "0xA0")]
	public PresenceInterface GetPresenceInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0470]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetPresenceInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			PresenceInterface result = default;
			return result;
		}
		return (PresenceInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA6")]
	[Address(RVA = "0x1BC125C", Offset = "0x1BBD25C", Length = "0xA0")]
	public ProgressionSnapshotInterface GetProgressionSnapshotInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0478]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetProgressionSnapshotInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			ProgressionSnapshotInterface result = default;
			return result;
		}
		return (ProgressionSnapshotInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA7")]
	[Address(RVA = "0x1BC12FC", Offset = "0x1BBD2FC", Length = "0xA0")]
	public RTCAdminInterface GetRTCAdminInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0480]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetRTCAdminInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			RTCAdminInterface result = default;
			return result;
		}
		return (RTCAdminInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA8")]
	[Address(RVA = "0x1BC139C", Offset = "0x1BBD39C", Length = "0xA0")]
	public RTCInterface GetRTCInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0488]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetRTCInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			RTCInterface result = default;
			return result;
		}
		return (RTCInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FA9")]
	[Address(RVA = "0x1BC143C", Offset = "0x1BBD43C", Length = "0xA0")]
	public ReportsInterface GetReportsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0490]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetReportsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			ReportsInterface result = default;
			return result;
		}
		return (ReportsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FAA")]
	[Address(RVA = "0x1BC14DC", Offset = "0x1BBD4DC", Length = "0xA0")]
	public SanctionsInterface GetSanctionsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE0498]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetSanctionsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			SanctionsInterface result = default;
			return result;
		}
		return (SanctionsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FAB")]
	[Address(RVA = "0x1BC157C", Offset = "0x1BBD57C", Length = "0xA0")]
	public SessionsInterface GetSessionsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE04A0]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetSessionsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			SessionsInterface result = default;
			return result;
		}
		return (SessionsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FAC")]
	[Address(RVA = "0x1BC161C", Offset = "0x1BBD61C", Length = "0xA0")]
	public StatsInterface GetStatsInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE04A8]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetStatsInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			StatsInterface result = default;
			return result;
		}
		return (StatsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FAD")]
	[Address(RVA = "0x1BC16BC", Offset = "0x1BBD6BC", Length = "0xA0")]
	public TitleStorageInterface GetTitleStorageInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE04B0]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetTitleStorageInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			TitleStorageInterface result = default;
			return result;
		}
		return (TitleStorageInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FAE")]
	[Address(RVA = "0x1BC175C", Offset = "0x1BBD75C", Length = "0xA0")]
	public UIInterface GetUIInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE04B8]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetUIInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			UIInterface result = default;
			return result;
		}
		return (UIInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FAF")]
	[Address(RVA = "0x1BC17FC", Offset = "0x1BBD7FC", Length = "0xA0")]
	public UserInfoInterface GetUserInfoInterface()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE04C0]
			object obj = 0;
			IntPtr intPtr = Bindings.EOS_Platform_GetUserInfoInterface(base.InnerHandle__BackingField);
			// not recovered: Method not found @1EA0CC8
			UserInfoInterface result = default;
			return result;
		}
		return (UserInfoInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001FB0")]
	[Address(RVA = "0x1BC189C", Offset = "0x1BBD89C", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_Platform_Release(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x6001FB1")]
	[Address(RVA = "0x1BC18B4", Offset = "0x1BBD8B4", Length = "0x18")]
	public Result SetApplicationStatus(ApplicationStatus newStatus)
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Platform_SetApplicationStatus(base.InnerHandle__BackingField, newStatus);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001FB2")]
	[Address(RVA = "0x1BC18CC", Offset = "0x1BBD8CC", Length = "0x18")]
	public Result SetNetworkStatus(NetworkStatus newStatus)
	{
		if ((object)this != null)
		{
			return Bindings.EOS_Platform_SetNetworkStatus(base.InnerHandle__BackingField, newStatus);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001FB3")]
	[Address(RVA = "0x1BC18E4", Offset = "0x1BBD8E4", Length = "0x9C")]
	public Result SetOverrideCountryCode(Utf8String newCountryCode)
	{
		IntPtr to = default;
		Helper.Set(newCountryCode, ref to);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Platform_SetOverrideCountryCode(base.InnerHandle__BackingField, to);
			Helper.Dispose(ref to);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001FB4")]
	[Address(RVA = "0x1BC1980", Offset = "0x1BBD980", Length = "0x9C")]
	public Result SetOverrideLocaleCode(Utf8String newLocaleCode)
	{
		IntPtr to = default;
		Helper.Set(newLocaleCode, ref to);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Platform_SetOverrideLocaleCode(base.InnerHandle__BackingField, to);
			Helper.Dispose(ref to);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001FB5")]
	[Address(RVA = "0x1BC1A1C", Offset = "0x1BBDA1C", Length = "0x18")]
	public void Tick()
	{
		Bindings.EOS_Platform_Tick(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x6001FB6")]
	[Address(RVA = "0x1BC1A34", Offset = "0x1BBDA34", Length = "0x8")]
	public static Result Shutdown()
	{
		return Bindings.EOS_Shutdown();
	}

	[Token(Token = "0x6001FB7")]
	[Address(RVA = "0x1BC1A3C", Offset = "0x1BBDA3C", Length = "0x98")]
	static PlatformInterface()
	{
		// not recovered: Unmanaged memory load: [3CE04D0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE04C8]
		object obj2 = 0;
		Utf8String utf8String = (string)obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v4+98]
		object obj4 = 0;
		obj4 = utf8String;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
