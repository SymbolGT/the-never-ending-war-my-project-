using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.UI;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("EOS Config", new string[] { "Product Information", "Deployment", "Client Authentication", "Flags", "Thread Affinity & Tick Budgets", "Overlay Options" }, false)]
[Obsolete("EOSConfig is obsolete. It has been replaced by PlatformConfig and ProductConfig. It remains here for migration purposes.")]
[Token(Token = "0x200002E")]
public class EOSConfig : Config
{
	[ConfigField("Product Name", ConfigFieldType.Text, "Product name defined in the Development Portal.", 0, null)]
	[NonEmptyStringFieldValidator]
	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x38")]
	public string productName;

	[ConfigField("Product Version", ConfigFieldType.Text, "Version of the product.", 0, null)]
	[NonEmptyStringFieldValidator]
	[Token(Token = "0x4000067")]
	[FieldOffset(Offset = "0x40")]
	public string productVersion;

	[ConfigField("Product Id", ConfigFieldType.Text, "Product Id defined in the Development Portal.", 0, null)]
	[GUIDFieldValidator]
	[Token(Token = "0x4000068")]
	[FieldOffset(Offset = "0x48")]
	public string productID;

	[ConfigField("Sandbox Id", ConfigFieldType.Text, "Sandbox Id to use.", 1, null)]
	[SandboxIDFieldValidator]
	[Token(Token = "0x4000069")]
	[FieldOffset(Offset = "0x50")]
	public string sandboxID;

	[ConfigField("Deployment Id", ConfigFieldType.Text, "Deployment Id to use.", 1, null)]
	[GUIDFieldValidator]
	[Token(Token = "0x400006A")]
	[FieldOffset(Offset = "0x58")]
	public string deploymentID;

	[ConfigField("Sandbox Deployment Overrides", ConfigFieldType.TextList, "Deployment Id to use.", 1, null)]
	[ExpandField]
	[Token(Token = "0x400006B")]
	[FieldOffset(Offset = "0x60")]
	public List<SandboxDeploymentOverride> sandboxDeploymentOverrides;

	[ConfigField("Is Server", ConfigFieldType.Flag, "Indicates whether the application is a dedicated game server.", 1, null)]
	[Token(Token = "0x400006C")]
	[FieldOffset(Offset = "0x68")]
	public bool isServer;

	[ConfigField("Client Secret", ConfigFieldType.Text, "Client Secret defined in the Development Portal.", 2, null)]
	[Token(Token = "0x400006D")]
	[FieldOffset(Offset = "0x70")]
	public string clientSecret;

	[ConfigField("Client Id", ConfigFieldType.Text, "Client Id defined in the Development Portal.", 2, null)]
	[Token(Token = "0x400006E")]
	[FieldOffset(Offset = "0x78")]
	public string clientID;

	[ConfigField("Encryption Key", ConfigFieldType.Text, "Encryption key to use for client authentication.", 2, null)]
	[Token(Token = "0x400006F")]
	[FieldOffset(Offset = "0x80")]
	public string encryptionKey;

	[ConfigField("Generate Key", ConfigFieldType.Button, "Click to generate an encryption key.", 2, null)]
	[Token(Token = "0x4000070")]
	[FieldOffset(Offset = "0x88")]
	private Action GenerateKeyButtonAction;

	[ConfigField("Platform Options", ConfigFieldType.TextList, "Platform option flags", 3, null)]
	[JsonConverter(typeof(ListOfStringsToPlatformFlags))]
	[Token(Token = "0x4000071")]
	[FieldOffset(Offset = "0x90")]
	public WrappedPlatformFlags platformOptionsFlags;

	[ConfigField("Auth Scope Options", ConfigFieldType.TextList, "Platform option flags", 3, null)]
	[JsonConverter(typeof(ListOfStringsToAuthScopeFlags))]
	[Token(Token = "0x4000072")]
	[FieldOffset(Offset = "0x94")]
	public AuthScopeFlags authScopeOptionsFlags;

	[ConfigField("Tick Budget (ms)", ConfigFieldType.Uint, "Used to define the maximum amount of execution time the EOS SDK can use each frame.", 3, null)]
	[Token(Token = "0x4000073")]
	[FieldOffset(Offset = "0x98")]
	public uint tickBudgetInMilliseconds;

	[ConfigField("Network Timeout Seconds", ConfigFieldType.Double, "Indicates the maximum number of seconds that EOS SDK will allow network calls to run before failing with EOS_TimedOut.", 3, null)]
	[Token(Token = "0x4000074")]
	[FieldOffset(Offset = "0xA0")]
	public double taskNetworkTimeoutSeconds;

	[ConfigField("Network Work", ConfigFieldType.Ulong, "Specifies affinity for threads that manage network tasks that are not IO related.", 3, null)]
	[JsonConverter(typeof(StringToTypeConverter<ulong>))]
	[Token(Token = "0x4000075")]
	[FieldOffset(Offset = "0xA8")]
	public ulong? ThreadAffinity_networkWork;

	[ConfigField("Storage IO", ConfigFieldType.Ulong, "Specifies affinity for threads that generate storage IO.", 3, null)]
	[JsonConverter(typeof(StringToTypeConverter<ulong>))]
	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0xB8")]
	public ulong? ThreadAffinity_storageIO;

	[ConfigField("Web Socket IO", ConfigFieldType.Ulong, "Specifies affinity for threads that generate web socket IO.", 3, null)]
	[JsonConverter(typeof(StringToTypeConverter<ulong>))]
	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0xC8")]
	public ulong? ThreadAffinity_webSocketIO;

	[ConfigField("P2P IO", ConfigFieldType.Ulong, "Specifies affinity for any thread that will generate IO related to P2P traffic and management.", 3, null)]
	[JsonConverter(typeof(StringToTypeConverter<ulong>))]
	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0xD8")]
	public ulong? ThreadAffinity_P2PIO;

	[ConfigField("HTTP Request IO", ConfigFieldType.Ulong, "Specifies the affinity for any thread that will generate HTTP request IO.", 3, null)]
	[JsonConverter(typeof(StringToTypeConverter<ulong>))]
	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0xE8")]
	public ulong? ThreadAffinity_HTTPRequestIO;

	[ConfigField("RTC IO", ConfigFieldType.Ulong, "Specifies the affinity for any thread that will generate IO related to RTC traffic and management.", 3, null)]
	[JsonConverter(typeof(StringToTypeConverter<ulong>))]
	[Token(Token = "0x400007A")]
	[FieldOffset(Offset = "0xF8")]
	public ulong? ThreadAffinity_RTCIO;

	[ConfigField("Always Send Input to Overlay", ConfigFieldType.Flag, "If true, the plugin will always send input to the overlay from the C# side to native, and handle showing the overlay. This doesn't always mean input makes it to the EOS SDK.", 4, null)]
	[Token(Token = "0x400007B")]
	[FieldOffset(Offset = "0x108")]
	public bool alwaysSendInputToOverlay;

	[ConfigField("Initial Button Delay", ConfigFieldType.Float, "Initial Button Delay (if not set, whatever the default is will be used).", 4, null)]
	[JsonConverter(typeof(StringToTypeConverter<float>))]
	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0x10C")]
	public float? initialButtonDelayForOverlay;

	[ConfigField("Repeat Button Delay", ConfigFieldType.Text, "Repeat button delay for the overlay. If not set, whatever the default is will be used.", 4, null)]
	[JsonConverter(typeof(StringToTypeConverter<float>))]
	[Token(Token = "0x400007D")]
	[FieldOffset(Offset = "0x114")]
	public float? repeatButtonDelayForOverlay;

	[JsonConverter(typeof(ListOfStringsToInputStateButtonFlags))]
	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0x11C")]
	public InputStateButtonFlags toggleFriendsButtonCombination;

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1BD807C", Offset = "0x1BD407C", Length = "0xEC")]
	static EOSConfig()
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1BD8168", Offset = "0x1BD4168", Length = "0x78")]
	protected EOSConfig()
		: base(null)
	{
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x1BD81E0", Offset = "0x1BD41E0", Length = "0x8")]
	protected override bool NeedsMigration()
	{
		return false;
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x1BD81E8", Offset = "0x1BD41E8", Length = "0x88")]
	protected override Task EnsureConfigFileExistsAsync()
	{
		return null;
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x1BD8270", Offset = "0x1BD4270", Length = "0x1E8")]
	public void SetDeployment(string launcherSandboxId)
	{
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x1BD8458", Offset = "0x1BD4458", Length = "0x154")]
	private static bool TryGetDeployment(List<SandboxDeploymentOverride> deploymentOverrides, string sandboxId, out SandboxDeploymentOverride deploymentOverride)
	{
		deploymentOverride = null;
		return false;
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x1BD85AC", Offset = "0x1BD45AC", Length = "0xA8")]
	public void ConfigureOverrideThreadAffinity(ref InitializeThreadAffinity affinity)
	{
	}
}
