using System;
using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.UI;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200003A")]
public abstract class PlatformConfig : Config
{
	[Token(Token = "0x200003B")]
	protected sealed class NonOverrideableConfigValues : Config
	{
		[Token(Token = "0x4000097")]
		[FieldOffset(Offset = "0x38")]
		public string deploymentID;

		[Token(Token = "0x4000098")]
		[FieldOffset(Offset = "0x40")]
		public string clientID;

		[Token(Token = "0x4000099")]
		[FieldOffset(Offset = "0x48")]
		public uint tickBudgetInMilliseconds;

		[Token(Token = "0x400009A")]
		[FieldOffset(Offset = "0x50")]
		public double taskNetworkTimeoutSeconds;

		[JsonConverter(typeof(ListOfStringsToPlatformFlags))]
		[Token(Token = "0x400009B")]
		[FieldOffset(Offset = "0x58")]
		public WrappedPlatformFlags platformOptionsFlags;

		[JsonConverter(typeof(ListOfStringsToAuthScopeFlags))]
		[Token(Token = "0x400009C")]
		[FieldOffset(Offset = "0x5C")]
		public AuthScopeFlags authScopeOptionsFlags;

		[JsonConverter(typeof(ListOfStringsToIntegratedPlatformManagementFlags))]
		[Token(Token = "0x400009D")]
		[FieldOffset(Offset = "0x60")]
		public IntegratedPlatformManagementFlags integratedPlatformManagementFlags;

		[Token(Token = "0x400009E")]
		[FieldOffset(Offset = "0x64")]
		public bool alwaysSendInputToOverlay;

		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x1BDA714", Offset = "0x1BD6714", Length = "0xEC")]
		static NonOverrideableConfigValues()
		{
		}

		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x1BDA800", Offset = "0x1BD6800", Length = "0x70")]
		internal NonOverrideableConfigValues()
			: base(null)
		{
		}
	}

	[Token(Token = "0x200003D")]
	internal sealed class OverrideableConfigValues : Config
	{
		[JsonConverter(typeof(ListOfStringsToPlatformFlags))]
		[Token(Token = "0x40000A0")]
		[FieldOffset(Offset = "0x38")]
		public WrappedPlatformFlags platformOptionsFlags;

		[JsonConverter(typeof(StringToTypeConverter<float>))]
		[Token(Token = "0x40000A1")]
		[FieldOffset(Offset = "0x3C")]
		public float? initialButtonDelayForOverlay;

		[JsonConverter(typeof(StringToTypeConverter<float>))]
		[Token(Token = "0x40000A2")]
		[FieldOffset(Offset = "0x44")]
		public float? repeatButtonDelayForOverlay;

		[JsonConverter(typeof(StringToTypeConverter<ulong>))]
		[Token(Token = "0x40000A3")]
		[FieldOffset(Offset = "0x50")]
		public ulong? ThreadAffinity_networkWork;

		[JsonConverter(typeof(StringToTypeConverter<ulong>))]
		[Token(Token = "0x40000A4")]
		[FieldOffset(Offset = "0x60")]
		public ulong? ThreadAffinity_storageIO;

		[JsonConverter(typeof(StringToTypeConverter<ulong>))]
		[Token(Token = "0x40000A5")]
		[FieldOffset(Offset = "0x70")]
		public ulong? ThreadAffinity_webSocketIO;

		[JsonConverter(typeof(StringToTypeConverter<ulong>))]
		[Token(Token = "0x40000A6")]
		[FieldOffset(Offset = "0x80")]
		public ulong? ThreadAffinity_P2PIO;

		[JsonConverter(typeof(StringToTypeConverter<ulong>))]
		[Token(Token = "0x40000A7")]
		[FieldOffset(Offset = "0x90")]
		public ulong? ThreadAffinity_HTTPRequestIO;

		[JsonConverter(typeof(StringToTypeConverter<ulong>))]
		[Token(Token = "0x40000A8")]
		[FieldOffset(Offset = "0xA0")]
		public ulong? ThreadAffinity_RTCIO;

		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x1BDA930", Offset = "0x1BD6930", Length = "0xEC")]
		static OverrideableConfigValues()
		{
		}

		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x1BDAA1C", Offset = "0x1BD6A1C", Length = "0x70")]
		internal OverrideableConfigValues()
			: base(null)
		{
		}
	}

	[Token(Token = "0x4000087")]
	private const PlatformManager.Platform OVERLAY_COMPATIBLE_PLATFORMS = ~(PlatformManager.Platform.Android | PlatformManager.Platform.iOS | PlatformManager.Platform.Linux | PlatformManager.Platform.macOS);

	[JsonProperty]
	[JsonIgnore]
	[Obsolete]
	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x40")]
	public EOSConfig overrideValues;

	[ConfigField("Deployment", ConfigFieldType.Deployment, "Select the deployment to use.", 1, null)]
	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x48")]
	public Deployment deployment;

	[ConfigField("Client Credentials", ConfigFieldType.ClientCredentials, "Select client credentials to use.", 1, null)]
	[Token(Token = "0x400008B")]
	[FieldOffset(Offset = "0x60")]
	public EOSClientCredentials clientCredentials;

	[ConfigField("Is Server", ConfigFieldType.Flag, "Check this if your game is a dedicated game server.", 1, null)]
	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x68")]
	public bool isServer;

	[ConfigField("Platform Flags", ConfigFieldType.Enum, "Platform option flags", 2, "https://dev.epicgames.com/docs/epic-online-services/eos-get-started/working-with-the-eos-sdk/eos-overlay-overview#eos-platform-flags-for-the-eos-overlay")]
	[JsonConverter(typeof(ListOfStringsToPlatformFlags))]
	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x6C")]
	public WrappedPlatformFlags platformOptionsFlags;

	[ConfigField("Auth Scope Flags", ConfigFieldType.Enum, "Platform option flags", 2, "https://dev.epicgames.com/docs/api-ref/enums/eos-e-auth-scope-flags?lang=en-US")]
	[JsonConverter(typeof(ListOfStringsToAuthScopeFlags))]
	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x70")]
	public AuthScopeFlags authScopeOptionsFlags;

	[ConfigField("Integrated Platform Management Flags", ConfigFieldType.Enum, "Integrated Platform Management Flags for platform specific options.", 2, "https://dev.epicgames.com/docs/api-ref/enums/eos-e-integrated-platform-management-flags")]
	[JsonConverter(typeof(ListOfStringsToIntegratedPlatformManagementFlags))]
	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x74")]
	public IntegratedPlatformManagementFlags integratedPlatformManagementFlags;

	[ConfigField("Tick Budget (ms)", ConfigFieldType.Uint, "Used to define the maximum amount of execution time the EOS SDK can use each frame.", 3, null)]
	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x78")]
	public uint tickBudgetInMilliseconds;

	[ConfigField("Network Timeout Seconds", ConfigFieldType.Double, "Indicates the maximum number of seconds that (before first coming online) the EOS SDK will allow network calls to run before failing with EOS_TimedOut. This value does not apply after the EOS SDK has been initialized.", 3, null)]
	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x80")]
	public double taskNetworkTimeoutSeconds;

	[ConfigField("Thread Affinity Options", ConfigFieldType.WrappedInitializeThreadAffinity, "Defines the thread affinity for threads started by the EOS SDK. Leave values at zero to use default platform settings.", 3, "https://dev.epicgames.com/docs/api-ref/structs/eos-initialize-thread-affinity")]
	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x88")]
	public WrappedInitializeThreadAffinity threadAffinity;

	[ConfigField(~(PlatformManager.Platform.Android | PlatformManager.Platform.iOS | PlatformManager.Platform.Linux | PlatformManager.Platform.macOS), "Always Send Input to Overlay", ConfigFieldType.Flag, "If true, the plugin will always send input to the overlay from the C# side to native, and handle showing the overlay. This doesn't always mean input makes it to the EOS SDK.", 4, null)]
	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x90")]
	public bool alwaysSendInputToOverlay;

	[ConfigField(~(PlatformManager.Platform.Android | PlatformManager.Platform.iOS | PlatformManager.Platform.Linux | PlatformManager.Platform.macOS), "Initial Button Delay", ConfigFieldType.Float, "Initial Button Delay (if not set, whatever the default is will be used).", 4, null)]
	[JsonConverter(typeof(StringToTypeConverter<float>))]
	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x94")]
	public float initialButtonDelayForOverlay;

	[ConfigField(~(PlatformManager.Platform.Android | PlatformManager.Platform.iOS | PlatformManager.Platform.Linux | PlatformManager.Platform.macOS), "Repeat Button Delay", ConfigFieldType.Float, "Repeat button delay for the overlay. If not set, whatever the default is will be used.", 4, null)]
	[JsonConverter(typeof(StringToTypeConverter<float>))]
	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x98")]
	public float repeatButtonDelayForOverlay;

	[JsonConverter(typeof(ListOfStringsToInputStateButtonFlags))]
	[ConfigField(~(PlatformManager.Platform.Android | PlatformManager.Platform.iOS | PlatformManager.Platform.Linux | PlatformManager.Platform.macOS), "Default Activate Overlay Button", ConfigFieldType.Enum, "Users can press the button's associated with this value to activate the Epic Social Overlay. Not all combinations are valid; the SDK will log an error at the start of runtime if an invalid combination is selected.", 4, null)]
	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x9C")]
	public InputStateButtonFlags toggleFriendsButtonCombination;

	[JsonIgnore]
	[Token(Token = "0x17000017")]
	[field: Token(Token = "0x4000088")]
	[field: FieldOffset(Offset = "0x38")]
	public PlatformManager.Platform Platform
	{
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x1BD91A8", Offset = "0x1BD51A8", Length = "0x8")]
		get;
	}

	[JsonProperty]
	[JsonIgnore]
	[Obsolete("This property is deprecated. Use the property integratedPlatformManagementFlags instead.")]
	[JsonConverter(typeof(ListOfStringsToIntegratedPlatformManagementFlags))]
	[Token(Token = "0x17000018")]
	public IntegratedPlatformManagementFlags flags
	{
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x1BD91B0", Offset = "0x1BD51B0", Length = "0x8")]
		get
		{
			return (IntegratedPlatformManagementFlags)0;
		}
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x1BD91B8", Offset = "0x1BD51B8", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1BD3488", Offset = "0x1BCF488", Length = "0xAC")]
	protected PlatformConfig(PlatformManager.Platform platform)
		: base(null)
	{
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x1BD92A4", Offset = "0x1BD52A4", Length = "0x308")]
	protected override void OnReadCompleted()
	{
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x1F821F0", Offset = "0x1F7E1F0", Length = "0x48")]
	private static TK SelectValue<TK>(TK overrideValuesFromFieldMember, TK mainConfigValue)
	{
		return default;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1BD9708", Offset = "0x1BD5708", Length = "0x54")]
	private void MigrateButtonDelays(EOSConfig overrideValuesFromFieldMember, OverrideableConfigValues mainOverrideableConfig)
	{
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x1BD975C", Offset = "0x1BD575C", Length = "0x144")]
	private void MigrateThreadAffinity(EOSConfig overrideValuesFromFieldMember, OverrideableConfigValues mainOverrideableConfig)
	{
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x1BD98D0", Offset = "0x1BD58D0", Length = "0x48")]
	private void MigrateOverrideableConfigValues(EOSConfig overrideValuesFromFieldMember, OverrideableConfigValues mainOverrideableConfig)
	{
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1BD9918", Offset = "0x1BD5918", Length = "0x8A4")]
	protected virtual void MigrateNonOverrideableConfigValues(EOSConfig overrideValuesFromFieldMember, NonOverrideableConfigValues mainNonOverrideableConfig)
	{
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x1BDA1BC", Offset = "0x1BD61BC", Length = "0x3FC")]
	protected virtual void MigratePlatformFlags(EOSConfig overrideValuesFromFieldMember, NonOverrideableConfigValues mainNonOverrideableConfig)
	{
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x1BDA5B8", Offset = "0x1BD65B8", Length = "0x154")]
	protected override void MigrateConfig()
	{
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x1BDA70C", Offset = "0x1BD670C", Length = "0x8")]
	public virtual IntegratedPlatformManagementFlags GetDefaultIntegratedPlatformManagementFlags()
	{
		return (IntegratedPlatformManagementFlags)0;
	}
}
