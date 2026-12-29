using System;
using Cpp2ILInjected;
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
		return Result.Success;
	}

	[Token(Token = "0x6001F87")]
	[Address(RVA = "0x1BBFE18", Offset = "0x1BBBE18", Length = "0x8")]
	public PlatformInterface()
	{
	}

	[Token(Token = "0x6001F88")]
	[Address(RVA = "0x1BBFE20", Offset = "0x1BBBE20", Length = "0x8")]
	public PlatformInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001F89")]
	[Address(RVA = "0x1BBFE28", Offset = "0x1BBBE28", Length = "0x84")]
	public static Utf8String ToString(ApplicationStatus applicationStatus)
	{
		return null;
	}

	[Token(Token = "0x6001F8A")]
	[Address(RVA = "0x1BBFEAC", Offset = "0x1BBBEAC", Length = "0x84")]
	public static Utf8String ToString(NetworkStatus networkStatus)
	{
		return null;
	}

	[Token(Token = "0x6001F8B")]
	[Address(RVA = "0x1BBFF30", Offset = "0x1BBBF30", Length = "0x98")]
	public static Result Initialize(ref InitializeOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001F8C")]
	[Address(RVA = "0x1BC0130", Offset = "0x1BBC130", Length = "0x18")]
	public Result CheckForLauncherAndRestart()
	{
		return Result.Success;
	}

	[Token(Token = "0x6001F8D")]
	[Address(RVA = "0x1BC0148", Offset = "0x1BBC148", Length = "0xC0")]
	public static PlatformInterface Create(ref Options options)
	{
		return null;
	}

	[Token(Token = "0x6001F8E")]
	[Address(RVA = "0x1BC03BC", Offset = "0x1BBC3BC", Length = "0xA0")]
	public AchievementsInterface GetAchievementsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F8F")]
	[Address(RVA = "0x1BC045C", Offset = "0x1BBC45C", Length = "0xCC")]
	public Result GetActiveCountryCode(EpicAccountId localUserId, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001F90")]
	[Address(RVA = "0x1BC0528", Offset = "0x1BBC528", Length = "0xCC")]
	public Result GetActiveLocaleCode(EpicAccountId localUserId, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001F91")]
	[Address(RVA = "0x1BC05F4", Offset = "0x1BBC5F4", Length = "0xA0")]
	public AntiCheatClientInterface GetAntiCheatClientInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F92")]
	[Address(RVA = "0x1BC0694", Offset = "0x1BBC694", Length = "0xA0")]
	public AntiCheatServerInterface GetAntiCheatServerInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F93")]
	[Address(RVA = "0x1BC0734", Offset = "0x1BBC734", Length = "0x18")]
	public ApplicationStatus GetApplicationStatus()
	{
		return ApplicationStatus.BackgroundConstrained;
	}

	[Token(Token = "0x6001F94")]
	[Address(RVA = "0x1BC074C", Offset = "0x1BBC74C", Length = "0xA0")]
	public AuthInterface GetAuthInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F95")]
	[Address(RVA = "0x1BC07EC", Offset = "0x1BBC7EC", Length = "0xA0")]
	public ConnectInterface GetConnectInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F96")]
	[Address(RVA = "0x1BC088C", Offset = "0x1BBC88C", Length = "0xA0")]
	public CustomInvitesInterface GetCustomInvitesInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F97")]
	[Address(RVA = "0x1BC092C", Offset = "0x1BBC92C", Length = "0xAC")]
	public Result GetDesktopCrossplayStatus(ref GetDesktopCrossplayStatusOptions options, out DesktopCrossplayStatusInfo outDesktopCrossplayStatusInfo)
	{
		outDesktopCrossplayStatusInfo = default;
		return Result.Success;
	}

	[Token(Token = "0x6001F98")]
	[Address(RVA = "0x1BC09E4", Offset = "0x1BBC9E4", Length = "0xA0")]
	public EcomInterface GetEcomInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F99")]
	[Address(RVA = "0x1BC0A84", Offset = "0x1BBCA84", Length = "0xA0")]
	public FriendsInterface GetFriendsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F9A")]
	[Address(RVA = "0x1BC0B24", Offset = "0x1BBCB24", Length = "0xA0")]
	public IntegratedPlatformInterface GetIntegratedPlatformInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F9B")]
	[Address(RVA = "0x1BC0BC4", Offset = "0x1BBCBC4", Length = "0xA0")]
	public KWSInterface GetKWSInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F9C")]
	[Address(RVA = "0x1BC0C64", Offset = "0x1BBCC64", Length = "0xA0")]
	public LeaderboardsInterface GetLeaderboardsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F9D")]
	[Address(RVA = "0x1BC0D04", Offset = "0x1BBCD04", Length = "0xA0")]
	public LobbyInterface GetLobbyInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F9E")]
	[Address(RVA = "0x1BC0DA4", Offset = "0x1BBCDA4", Length = "0xA0")]
	public MetricsInterface GetMetricsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001F9F")]
	[Address(RVA = "0x1BC0E44", Offset = "0x1BBCE44", Length = "0xA0")]
	public ModsInterface GetModsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA0")]
	[Address(RVA = "0x1BC0EE4", Offset = "0x1BBCEE4", Length = "0x18")]
	public NetworkStatus GetNetworkStatus()
	{
		return NetworkStatus.Disabled;
	}

	[Token(Token = "0x6001FA1")]
	[Address(RVA = "0x1BC0EFC", Offset = "0x1BBCEFC", Length = "0xC0")]
	public Result GetOverrideCountryCode(out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001FA2")]
	[Address(RVA = "0x1BC0FBC", Offset = "0x1BBCFBC", Length = "0xC0")]
	public Result GetOverrideLocaleCode(out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001FA3")]
	[Address(RVA = "0x1BC107C", Offset = "0x1BBD07C", Length = "0xA0")]
	public P2PInterface GetP2PInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA4")]
	[Address(RVA = "0x1BC111C", Offset = "0x1BBD11C", Length = "0xA0")]
	public PlayerDataStorageInterface GetPlayerDataStorageInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA5")]
	[Address(RVA = "0x1BC11BC", Offset = "0x1BBD1BC", Length = "0xA0")]
	public PresenceInterface GetPresenceInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA6")]
	[Address(RVA = "0x1BC125C", Offset = "0x1BBD25C", Length = "0xA0")]
	public ProgressionSnapshotInterface GetProgressionSnapshotInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA7")]
	[Address(RVA = "0x1BC12FC", Offset = "0x1BBD2FC", Length = "0xA0")]
	public RTCAdminInterface GetRTCAdminInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA8")]
	[Address(RVA = "0x1BC139C", Offset = "0x1BBD39C", Length = "0xA0")]
	public RTCInterface GetRTCInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FA9")]
	[Address(RVA = "0x1BC143C", Offset = "0x1BBD43C", Length = "0xA0")]
	public ReportsInterface GetReportsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FAA")]
	[Address(RVA = "0x1BC14DC", Offset = "0x1BBD4DC", Length = "0xA0")]
	public SanctionsInterface GetSanctionsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FAB")]
	[Address(RVA = "0x1BC157C", Offset = "0x1BBD57C", Length = "0xA0")]
	public SessionsInterface GetSessionsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FAC")]
	[Address(RVA = "0x1BC161C", Offset = "0x1BBD61C", Length = "0xA0")]
	public StatsInterface GetStatsInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FAD")]
	[Address(RVA = "0x1BC16BC", Offset = "0x1BBD6BC", Length = "0xA0")]
	public TitleStorageInterface GetTitleStorageInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FAE")]
	[Address(RVA = "0x1BC175C", Offset = "0x1BBD75C", Length = "0xA0")]
	public UIInterface GetUIInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FAF")]
	[Address(RVA = "0x1BC17FC", Offset = "0x1BBD7FC", Length = "0xA0")]
	public UserInfoInterface GetUserInfoInterface()
	{
		return null;
	}

	[Token(Token = "0x6001FB0")]
	[Address(RVA = "0x1BC189C", Offset = "0x1BBD89C", Length = "0x18")]
	public void Release()
	{
	}

	[Token(Token = "0x6001FB1")]
	[Address(RVA = "0x1BC18B4", Offset = "0x1BBD8B4", Length = "0x18")]
	public Result SetApplicationStatus(ApplicationStatus newStatus)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001FB2")]
	[Address(RVA = "0x1BC18CC", Offset = "0x1BBD8CC", Length = "0x18")]
	public Result SetNetworkStatus(NetworkStatus newStatus)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001FB3")]
	[Address(RVA = "0x1BC18E4", Offset = "0x1BBD8E4", Length = "0x9C")]
	public Result SetOverrideCountryCode(Utf8String newCountryCode)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001FB4")]
	[Address(RVA = "0x1BC1980", Offset = "0x1BBD980", Length = "0x9C")]
	public Result SetOverrideLocaleCode(Utf8String newLocaleCode)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001FB5")]
	[Address(RVA = "0x1BC1A1C", Offset = "0x1BBDA1C", Length = "0x18")]
	public void Tick()
	{
	}

	[Token(Token = "0x6001FB6")]
	[Address(RVA = "0x1BC1A34", Offset = "0x1BBDA34", Length = "0x8")]
	public static Result Shutdown()
	{
		return Result.Success;
	}
}
