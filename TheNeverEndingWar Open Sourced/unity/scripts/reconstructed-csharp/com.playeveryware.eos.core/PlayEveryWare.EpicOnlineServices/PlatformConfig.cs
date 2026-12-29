using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.UI;
using Newtonsoft.Json;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;
using UnityEngine;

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
			// not recovered: Unmanaged memory load: [3CE13A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CE13B8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE13C0]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE13B0]
			object obj6 = 0;
			Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
			// not recovered: Method not found @1E4C6BC
		}

		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x1BDA800", Offset = "0x1BD6800", Length = "0x70")]
		internal NonOverrideableConfigValues()
		{
			// not recovered: Unmanaged memory load: [3CE11C0]
			object filename = 0;
			base._002Ector((string)filename);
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
			// not recovered: Unmanaged memory load: [3CE13D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CE13E0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE13E8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE13D8]
			object obj6 = 0;
			Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
			// not recovered: Method not found @1E4C6BC
		}

		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x1BDAA1C", Offset = "0x1BD6A1C", Length = "0x70")]
		internal OverrideableConfigValues()
		{
			// not recovered: Unmanaged memory load: [3CE11C0]
			object filename = 0;
			base._002Ector((string)filename);
		}
	}

	[Token(Token = "0x4000087")]
	private const PlatformManager.Platform OVERLAY_COMPATIBLE_PLATFORMS = ~(PlatformManager.Platform.Android | PlatformManager.Platform.iOS | PlatformManager.Platform.Linux | PlatformManager.Platform.macOS);

	[CompilerGenerated]
	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x38")]
	private readonly PlatformManager.Platform Platform__BackingField;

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
	public InputStateButtonFlags toggleFriendsButtonCombination = InputStateButtonFlags.SpecialLeft;

	[JsonIgnore]
	[Token(Token = "0x17000017")]
	public PlatformManager.Platform Platform
	{
		[CompilerGenerated]
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x1BD91A8", Offset = "0x1BD51A8", Length = "0x8")]
		get
		{
			return Platform__BackingField;
		}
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
			return integratedPlatformManagementFlags;
		}
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x1BD91B8", Offset = "0x1BD51B8", Length = "0x8")]
		set
		{
			integratedPlatformManagementFlags = value;
		}
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1BD3488", Offset = "0x1BCF488", Length = "0xAC")]
	protected PlatformConfig(PlatformManager.Platform platform)
		: base(PlatformManager.GetConfigFileName(platform))
	{
		Platform__BackingField = platform;
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x1BD92A4", Offset = "0x1BD52A4", Length = "0x308")]
	protected unsafe override void OnReadCompleted()
	{
		Deployment deployment = (Deployment)(this + 72);
		if (((Deployment*)deployment)->IsComplete && clientCredentials != null)
		{
			bool isComplete = clientCredentials.IsComplete;
			bool flag = !isComplete;
			object obj = !flag;
			if (obj != null)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CE12C0]
		object obj2 = 0;
		// not recovered: Method not found @1E47F74
		Deployment deployment2 = (Deployment)(this + 72);
		bool isComplete2 = ((Deployment*)deployment2)->IsComplete;
		bool flag2 = !isComplete2;
		object obj3 = !flag2;
		ProductConfig productConfig = default;
		object obj6;
		if (obj3 == null && productConfig.Environments.TryGetFirstDefinedNamedDeployment(out var arg))
		{
			object obj4 = this + 72;
			// not recovered: Unmanaged memory load: [v64 @ stack_-28_v6 (PlayEveryWare.Common.Named`1<PlayEveryWare.EpicOnlineServices.Deployment>)+30]
			_ = 0;
			// not recovered: Unmanaged memory load: [v64 @ stack_-28_v6 (PlayEveryWare.Common.Named`1<PlayEveryWare.EpicOnlineServices.Deployment>)+20]
			this.deployment = (Deployment)0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE12C8]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE12F8]
			object format = 0;
			object arg2 = default;
			string text = string.Format((string)format, arg2);
			// not recovered: Unmanaged memory load: [3CE12E8]
			object format2 = 0;
			string text2 = string.Format((string)format2, arg);
			string message = text + text2;
			Debug.Log(message);
			obj6 = 0;
			string text3 = null;
			PlatformManager.Platform platform = Platform__BackingField;
		}
		else
		{
			obj6 = 1;
		}
		object obj7 = this + 96;
		if (obj7 != null)
		{
			bool isComplete3 = ((EOSClientCredentials)obj7).IsComplete;
			bool flag3 = !isComplete3;
			object obj8 = !flag3;
			if (obj8 != null)
			{
				goto IL_034c;
			}
		}
		if (productConfig.TryGetFirstCompleteNamedClientCredentials(out var credentials))
		{
			clientCredentials = credentials.Value;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE12C8]
			object obj9 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE12E0]
			object format3 = 0;
			object arg3 = default;
			string text4 = string.Format((string)format3, arg3);
			// not recovered: Unmanaged memory load: [3CE12F0]
			object format4 = 0;
			string text5 = string.Format((string)format4, credentials);
			// not recovered: Unmanaged memory load: [3CE12D8]
			object obj10 = 0;
			string message2 = text4 + (string)obj10 + text5;
			if (obj6 != null)
			{
			}
			Debug.Log(message2);
			string text3 = text5;
		}
		goto IL_034c;
		IL_034c:
		object obj11 = this + 136;
		bool flag4 = obj11 == null;
		object obj12 = !flag4;
		if (obj12 == null)
		{
			// not recovered: Unmanaged memory load: [3CE12D0]
			object obj13 = 0;
			object obj14 = null;
			// not recovered: Method not found @24DCAD0
			obj11 = obj14;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x1F821F0", Offset = "0x1F7E1F0", Length = "0x48")]
	private static TK SelectValue<TK>(TK overrideValuesFromFieldMember, TK mainConfigValue)
	{
		ulong? num = default;
		bool flag = num.Equals(null);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		IntPtr intPtr = default;
		TK result = ((obj2 != null) ? ((TK)num) : ((TK)(nint)intPtr));
		object obj3 = !flag2;
		object obj4 = ~obj3;
		if (obj4 == null)
		{
		}
		return result;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1BD9708", Offset = "0x1BD5708", Length = "0x54")]
	private void MigrateButtonDelays(EOSConfig overrideValuesFromFieldMember, OverrideableConfigValues mainOverrideableConfig)
	{
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+110]
		nint num = 0;
		// not recovered: Unmanaged memory load: [mainOverrideableConfig @ X2 (PlayEveryWare.EpicOnlineServices.PlatformConfig+OverrideableConfigValues)+40]
		float num2 = SelectValue(num, 0f);
		initialButtonDelayForOverlay = num2;
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+118]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [mainOverrideableConfig @ X2 (PlayEveryWare.EpicOnlineServices.PlatformConfig+OverrideableConfigValues)+48]
		float num4 = SelectValue(num3, 0f);
		repeatButtonDelayForOverlay = num4;
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x1BD975C", Offset = "0x1BD575C", Length = "0x144")]
	private void MigrateThreadAffinity(EOSConfig overrideValuesFromFieldMember, OverrideableConfigValues mainOverrideableConfig)
	{
		object obj = this + 136;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CE12D0]
			object obj3 = 0;
			object obj4 = null;
			// not recovered: Method not found @24DCAD0
			obj = obj4;
			// not recovered: Method not found @1833880
			object obj5 = obj;
		}
		// not recovered: Method not found @1F821F0
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+B0]
		_ = 0;
		object obj6 = obj;
		// not recovered: Method not found @1F821F0
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+C0]
		_ = 0;
		object obj7 = obj;
		// not recovered: Method not found @1F821F0
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+D0]
		_ = 0;
		object obj8 = obj;
		// not recovered: Method not found @1F821F0
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+E0]
		_ = 0;
		object obj9 = obj;
		// not recovered: Method not found @1F821F0
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+F0]
		_ = 0;
		object obj10 = obj;
		// not recovered: Method not found @1F821F0
		// not recovered: Unmanaged memory load: [overrideValuesFromFieldMember @ X1 (PlayEveryWare.EpicOnlineServices.EOSConfig)+100]
		_ = 0;
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x1BD98D0", Offset = "0x1BD58D0", Length = "0x48")]
	private void MigrateOverrideableConfigValues(EOSConfig overrideValuesFromFieldMember, OverrideableConfigValues mainOverrideableConfig)
	{
		WrappedPlatformFlags wrappedPlatformFlags = overrideValuesFromFieldMember.platformOptionsFlags | platformOptionsFlags;
		platformOptionsFlags = wrappedPlatformFlags;
		MigrateButtonDelays(overrideValuesFromFieldMember, mainOverrideableConfig);
		MigrateThreadAffinity(overrideValuesFromFieldMember, mainOverrideableConfig);
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1BD9918", Offset = "0x1BD5918", Length = "0x8A4")]
	protected unsafe virtual void MigrateNonOverrideableConfigValues(EOSConfig overrideValuesFromFieldMember, NonOverrideableConfigValues mainNonOverrideableConfig)
	{
		bool flag = (object)mainNonOverrideableConfig == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		Deployment? deployment = (Deployment?)(object)0;
		List<System.__Canon>.Enumerator enumerator3 = (List<System.__Canon>.Enumerator)0;
		NonOverrideableConfigValues nonOverrideableConfigValues = mainNonOverrideableConfig;
		int num = (int)overrideValuesFromFieldMember;
		PlatformConfig platformConfig = this;
		EOSConfig eOSConfig = overrideValuesFromFieldMember;
		NonOverrideableConfigValues nonOverrideableConfigValues2 = mainNonOverrideableConfig;
		string text = (string)66658304;
		object message;
		string text3;
		Deployment? deployment2 = default;
		EOSConfig eOSConfig3 = default;
		object obj12 = default;
		object obj13 = default;
		IndexOutOfRangeException ex4 = default;
		EOSConfig eOSConfig4;
		object obj14;
		IndexOutOfRangeException ex5;
		nint num3;
		if (!flag)
		{
			nint num2 = (nint)this;
			AuthScopeFlags authScopeFlags = mainNonOverrideableConfig.authScopeOptionsFlags | (AuthScopeFlags.BasicProfile | AuthScopeFlags.FriendsList | AuthScopeFlags.Presence);
			authScopeOptionsFlags = authScopeFlags;
			tickBudgetInMilliseconds = mainNonOverrideableConfig.tickBudgetInMilliseconds;
			taskNetworkTimeoutSeconds = mainNonOverrideableConfig.taskNetworkTimeoutSeconds;
			alwaysSendInputToOverlay = mainNonOverrideableConfig.alwaysSendInputToOverlay;
			// not recovered: Unmanaged memory load: [v59 @ X9_v23 (Il2CppClass<PlayEveryWare.EpicOnlineServices.PlatformConfig>)+1D8]
			num3 = 0;
			// not recovered: Indirect call: [v59 @ X9_v23 (Il2CppClass<PlayEveryWare.EpicOnlineServices.PlatformConfig>)+1D0] (should have been resolved before IL gen)
			IntegratedPlatformManagementFlags integratedPlatformManagementFlags = mainNonOverrideableConfig.integratedPlatformManagementFlags;
			bool flag2 = mainNonOverrideableConfig.integratedPlatformManagementFlags < IntegratedPlatformManagementFlags.Disabled;
			object obj = !flag2;
			object obj2 = mainNonOverrideableConfig.integratedPlatformManagementFlags - 1;
			bool flag3 = obj2 == null;
			object obj3 = !flag3;
			object obj4 = obj & obj3;
			if (obj4 == null)
			{
				nint num4 = (nint)this;
				// not recovered: Indirect call: [v290 @ X8_v98 (Il2CppClass<PlayEveryWare.EpicOnlineServices.PlatformConfig>)+1E0] (should have been resolved before IL gen)
			}
			this.integratedPlatformManagementFlags = integratedPlatformManagementFlags;
			// not recovered: Unmanaged memory load: [3CE12C0]
			object obj5 = 0;
			// not recovered: Method not found @1E47F74
			if (mainNonOverrideableConfig.deploymentID != null)
			{
				string text2 = mainNonOverrideableConfig.deploymentID.ToLower();
				text = text2;
			}
			else
			{
				text = null;
			}
			EOSConfig eOSConfig2 = default;
			if (string.IsNullOrEmpty(text))
			{
				bool flag4 = (object)eOSConfig2 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				deployment = (Deployment?)(object)0;
				enumerator3 = (List<System.__Canon>.Enumerator)mainNonOverrideableConfig.taskNetworkTimeoutSeconds;
				nonOverrideableConfigValues = mainNonOverrideableConfig;
				num = 0;
				platformConfig = this;
				eOSConfig = eOSConfig2;
				nonOverrideableConfigValues2 = mainNonOverrideableConfig;
				if (!flag4)
				{
					bool flag5 = eOSConfig2.isServer;
					bool flag6 = (byte)(~(eOSConfig2.isServer ? 1u : 0u)) != 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					deployment = (Deployment?)(object)0;
					enumerator3 = (List<System.__Canon>.Enumerator)mainNonOverrideableConfig.taskNetworkTimeoutSeconds;
					nonOverrideableConfigValues = mainNonOverrideableConfig;
					num = 0;
					platformConfig = this;
					eOSConfig = eOSConfig2;
					nonOverrideableConfigValues2 = mainNonOverrideableConfig;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v267 @ X8_v78 (System.Boolean)+10]
						List<System.__Canon> list = (List<System.__Canon>)0;
						// not recovered: Unmanaged memory load: [v267 @ X8_v78 (System.Boolean)+10]
						bool flag7 = (nint)0 == 0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						enumerator2 = (List<System.__Canon>.Enumerator)0;
						deployment = (Deployment?)(object)0;
						enumerator3 = (List<System.__Canon>.Enumerator)mainNonOverrideableConfig.taskNetworkTimeoutSeconds;
						nonOverrideableConfigValues = mainNonOverrideableConfig;
						num = 0;
						platformConfig = this;
						eOSConfig = eOSConfig2;
						nonOverrideableConfigValues2 = mainNonOverrideableConfig;
						if (!flag7)
						{
							if (list._size != 1)
							{
								// not recovered: Unmanaged memory load: [3CE1310]
								object obj6 = 0;
								message = obj6;
								enumerator = (List<System.__Canon>.Enumerator)0;
								enumerator2 = (List<System.__Canon>.Enumerator)0;
								deployment = (Deployment?)(object)0;
								enumerator3 = (List<System.__Canon>.Enumerator)mainNonOverrideableConfig.taskNetworkTimeoutSeconds;
								text3 = (string)(object)mainNonOverrideableConfig;
								platformConfig = this;
								eOSConfig = eOSConfig2;
								nonOverrideableConfigValues2 = mainNonOverrideableConfig;
								goto IL_162b;
							}
							// not recovered: Unmanaged memory load: [v267 @ X8_v78 (System.Boolean)+10]
							System.__Canon _Canon = ((List<System.__Canon>)0)[0];
							bool flag8 = _Canon == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							enumerator2 = (List<System.__Canon>.Enumerator)0;
							deployment = (Deployment?)(object)0;
							enumerator3 = (List<System.__Canon>.Enumerator)mainNonOverrideableConfig.taskNetworkTimeoutSeconds;
							nonOverrideableConfigValues = null;
							num = 0;
							platformConfig = this;
							eOSConfig = eOSConfig2;
							nonOverrideableConfigValues2 = mainNonOverrideableConfig;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v227 @ X0_v136 (System.__Canon)+20]
								enumerator3 = (List<System.__Canon>.Enumerator)0;
								object obj7 = this + 72;
								// not recovered: Unmanaged memory load: [v227 @ X0_v136 (System.__Canon)+30]
								_ = 0;
								// not recovered: Unmanaged memory load: [v227 @ X0_v136 (System.__Canon)+20]
								this.deployment = (Deployment)0;
								// not recovered: Method not found @1833880
								bool flag9 = eOSConfig2.isServer;
								bool flag10 = (byte)(~(eOSConfig2.isServer ? 1u : 0u)) != 0;
								enumerator = (List<System.__Canon>.Enumerator)0;
								enumerator2 = (List<System.__Canon>.Enumerator)0;
								deployment = (Deployment?)(object)0;
								nonOverrideableConfigValues = null;
								num = 0;
								platformConfig = this;
								eOSConfig = eOSConfig2;
								nonOverrideableConfigValues2 = mainNonOverrideableConfig;
								if (!flag10)
								{
									// not recovered: Unmanaged memory load: [v269 @ X8_v86 (System.Boolean)+10]
									bool flag11 = (nint)0 == 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									enumerator2 = (List<System.__Canon>.Enumerator)0;
									deployment = (Deployment?)(object)0;
									nonOverrideableConfigValues = null;
									num = 0;
									platformConfig = this;
									eOSConfig = eOSConfig2;
									nonOverrideableConfigValues2 = mainNonOverrideableConfig;
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [v269 @ X8_v86 (System.Boolean)+10]
										System.__Canon _Canon2 = ((List<System.__Canon>)0)[0];
										bool flag12 = _Canon2 == null;
										enumerator = (List<System.__Canon>.Enumerator)0;
										enumerator2 = (List<System.__Canon>.Enumerator)0;
										deployment = (Deployment?)(object)0;
										nonOverrideableConfigValues = null;
										num = 0;
										platformConfig = this;
										eOSConfig = eOSConfig2;
										nonOverrideableConfigValues2 = mainNonOverrideableConfig;
										if (!flag12)
										{
											// not recovered: Unmanaged memory load: [3CE1080]
											object obj8 = 0;
											// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.PlatformConfig)+50]
											enumerator3 = (List<System.__Canon>.Enumerator)0;
											// not recovered: Method not found @1833988
											// not recovered: Unmanaged memory load: [3CE1350]
											object format = 0;
											object arg = default;
											string text4 = string.Format((string)format, arg);
											// not recovered: Unmanaged memory load: [3CE1318]
											object obj9 = 0;
											// not recovered: Unmanaged memory load: [3CE1328]
											object obj10 = 0;
											text3 = (string)obj10;
											// not recovered: Unmanaged memory load: [v230 @ X0_v140 (System.__Canon)+18]
											string message2 = (string)obj9 + (string)0 + (string)obj10 + text4;
											Debug.Log(message2);
											enumerator = (List<System.__Canon>.Enumerator)0;
											enumerator2 = (List<System.__Canon>.Enumerator)0;
											deployment = (Deployment?)(object)0;
											// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.PlatformConfig)+50]
											deployment2 = (Deployment?)(object)0;
											num3 = (nint)text4;
											platformConfig = this;
											eOSConfig = eOSConfig2;
											nonOverrideableConfigValues2 = mainNonOverrideableConfig;
											goto IL_09df;
										}
									}
								}
							}
						}
					}
				}
			}
			else
			{
				bool flag13 = (object)eOSConfig2 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				deployment = (Deployment?)(object)0;
				enumerator3 = (List<System.__Canon>.Enumerator)0;
				nonOverrideableConfigValues = mainNonOverrideableConfig;
				num = 0;
				platformConfig = this;
				eOSConfig = eOSConfig2;
				nonOverrideableConfigValues2 = mainNonOverrideableConfig;
				if (!flag13)
				{
					bool flag14 = eOSConfig2.isServer;
					bool flag15 = (byte)(~(eOSConfig2.isServer ? 1u : 0u)) != 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					deployment = (Deployment?)(object)0;
					enumerator3 = (List<System.__Canon>.Enumerator)0;
					nonOverrideableConfigValues = mainNonOverrideableConfig;
					num = 0;
					platformConfig = this;
					eOSConfig = eOSConfig2;
					nonOverrideableConfigValues2 = mainNonOverrideableConfig;
					if (!flag15)
					{
						// not recovered: Unmanaged memory load: [v270 @ X8_v72 (System.Boolean)+10]
						bool flag16 = (nint)0 == 0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						enumerator2 = (List<System.__Canon>.Enumerator)0;
						deployment = (Deployment?)(object)0;
						enumerator3 = (List<System.__Canon>.Enumerator)0;
						nonOverrideableConfigValues = mainNonOverrideableConfig;
						num = 0;
						platformConfig = this;
						eOSConfig = eOSConfig2;
						nonOverrideableConfigValues2 = mainNonOverrideableConfig;
						if (!flag16)
						{
							// not recovered: Unmanaged memory load: [v270 @ X8_v72 (System.Boolean)+10]
							List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)0).GetEnumerator();
							// not recovered: Unmanaged memory load: [3CD75F8]
							object obj11 = 0;
							nonOverrideableConfigValues = mainNonOverrideableConfig;
							string text8 = default;
							while (true)
							{
								bool flag17 = enumerator2.MoveNext();
								bool flag18 = !flag17;
								List<System.__Canon>.Enumerator enumerator5 = (List<System.__Canon>.Enumerator)eOSConfig3;
								List<System.__Canon>.Enumerator enumerator6 = (List<System.__Canon>.Enumerator)0;
								enumerator3 = (List<System.__Canon>.Enumerator)deployment2;
								if (!flag18)
								{
									bool flag19 = (object)eOSConfig3 == null;
									string text5 = null;
									if (!flag19)
									{
										Guid guid = (Guid)(eOSConfig3 + 40);
										string text6 = ((Guid*)guid)->ToString((string)obj11);
										bool flag20 = text6 == null;
										nonOverrideableConfigValues = null;
										num = (int)obj11;
										if (flag20)
										{
											goto IL_12ae;
										}
										string text7 = text6.ToLowerInvariant();
										if (text != null)
										{
											bool flag21 = text.Equals(text7);
											bool flag22 = !flag21;
											nonOverrideableConfigValues = null;
											if (flag22)
											{
												continue;
											}
											deployment2 = (Deployment)(&text8);
											enumerator5 = (List<System.__Canon>.Enumerator)0;
											enumerator6 = (List<System.__Canon>.Enumerator)deployment2;
											enumerator3 = (List<System.__Canon>.Enumerator)deployment2;
											nonOverrideableConfigValues = null;
											goto IL_154b;
										}
										NullReferenceException ex = new NullReferenceException();
										nonOverrideableConfigValues = null;
										text5 = text7;
									}
									NullReferenceException ex2 = new NullReferenceException();
									num = (int)text5;
									goto IL_12ae;
								}
								goto IL_154b;
								IL_12ae:
								NullReferenceException ex3 = new NullReferenceException();
								enumerator = (List<System.__Canon>.Enumerator)0;
								obj12 = 0;
								enumerator2 = (List<System.__Canon>.Enumerator)deployment2;
								obj13 = 0;
								ex4 = (IndexOutOfRangeException)(&enumerator2);
								deployment = (Deployment?)(object)0;
								enumerator3 = (List<System.__Canon>.Enumerator)deployment2;
								platformConfig = this;
								eOSConfig = eOSConfig2;
								nonOverrideableConfigValues2 = mainNonOverrideableConfig;
								break;
								IL_154b:
								// not recovered: Method not found @277284C
								enumerator = (List<System.__Canon>.Enumerator)0;
								eOSConfig4 = (EOSConfig)enumerator5;
								obj12 = 0;
								enumerator2 = (List<System.__Canon>.Enumerator)deployment2;
								obj13 = 0;
								ex4 = (IndexOutOfRangeException)(&enumerator2);
								deployment = (Deployment?)enumerator6;
								num = 0;
								ex5 = (IndexOutOfRangeException)(&enumerator2);
								platformConfig = this;
								obj14 = 10;
								eOSConfig = eOSConfig2;
								nonOverrideableConfigValues2 = mainNonOverrideableConfig;
								goto IL_1701;
							}
						}
					}
				}
			}
		}
		goto IL_130f;
		IL_131d:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_132b;
		IL_162b:
		Debug.LogWarning(message);
		goto IL_09df;
		IL_16de:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1355:
		ex5 = new IndexOutOfRangeException();
		goto IL_1363;
		IL_1347:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_1355;
		IL_130f:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_131d;
		IL_1363:
		// not recovered: Method not found @186C100
		object obj15;
		OutOfMemoryException ex9;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj12 = 1;
			obj15 = obj13;
		}
		else
		{
			bool flag23 = num != 1;
			OutOfMemoryException ex10 = default;
			ex9 = ex10;
			if (flag23)
			{
				goto IL_16de;
			}
			// not recovered: Method not found @3AE3D70
			object obj16 = default;
			obj15 = obj16;
			// not recovered: Method not found @3AE3D80
			obj13 = obj16;
		}
		// not recovered: Method not found @277284C
		bool flag24 = obj15 == null;
		object obj17 = !flag24;
		if (obj17 == null)
		{
			eOSConfig4 = eOSConfig3;
			num = 0;
			ex5 = ex4;
			obj14 = 0;
			goto IL_1701;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		ex9 = ex11;
		num = 0;
		goto IL_16de;
		IL_1339:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_1347;
		IL_09df:
		eOSConfig4 = eOSConfig3;
		nonOverrideableConfigValues = (NonOverrideableConfigValues)(object)text3;
		text = null;
		goto IL_1609;
		IL_1609:
		if (nonOverrideableConfigValues2.clientID != null)
		{
			string text9 = nonOverrideableConfigValues2.clientID.ToLowerInvariant();
			nonOverrideableConfigValues2 = (NonOverrideableConfigValues)(object)text9;
		}
		else
		{
			nonOverrideableConfigValues2 = null;
		}
		if (string.IsNullOrEmpty((string)(object)nonOverrideableConfigValues2))
		{
			bool flag25 = (object)eOSConfig == null;
			eOSConfig3 = eOSConfig4;
			num = 0;
			if (!flag25)
			{
				List<System.__Canon> sandboxDeploymentOverrides = (List<System.__Canon>)(object)eOSConfig.sandboxDeploymentOverrides;
				bool flag26 = eOSConfig.sandboxDeploymentOverrides == null;
				eOSConfig3 = eOSConfig4;
				num = 0;
				if (!flag26)
				{
					if (sandboxDeploymentOverrides._size != 1)
					{
						if (text != null)
						{
						}
						// not recovered: Unmanaged memory load: [3CE1330]
						object obj18 = 0;
						object message3 = obj18;
						Debug.LogWarning(message3);
						return;
					}
					System.__Canon _Canon3 = ((List<System.__Canon>)(object)eOSConfig.sandboxDeploymentOverrides)[0];
					bool flag27 = _Canon3 == null;
					eOSConfig3 = eOSConfig4;
					nonOverrideableConfigValues = null;
					num = 0;
					if (!flag27)
					{
						platformConfig = (PlatformConfig)(platformConfig + 96);
						// not recovered: Unmanaged memory load: [v234 @ X0_v44 (System.__Canon)+20]
						platformConfig = (PlatformConfig)0;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD4B68]
						object obj19 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						NonOverrideableConfigValues nonOverrideableConfigValues3 = default;
						bool flag28 = (object)nonOverrideableConfigValues3 == null;
						eOSConfig3 = eOSConfig4;
						nonOverrideableConfigValues = null;
						num = 5;
						if (!flag28)
						{
							bool flag29 = ((Config)nonOverrideableConfigValues3).Directory == null;
							eOSConfig3 = eOSConfig4;
							nonOverrideableConfigValues = null;
							num = 5;
							nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
							if (flag29)
							{
								goto IL_1355;
							}
							// not recovered: Unmanaged memory load: [3CE1338]
							object obj20 = 0;
							num = (int)obj20;
							object obj21 = nonOverrideableConfigValues3 + 32;
							obj21 = obj20;
							// not recovered: Method not found @1833880
							bool flag30 = eOSConfig.sandboxDeploymentOverrides == null;
							eOSConfig3 = eOSConfig4;
							nonOverrideableConfigValues = null;
							nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
							if (!flag30)
							{
								System.__Canon _Canon4 = ((List<System.__Canon>)(object)eOSConfig.sandboxDeploymentOverrides)[0];
								bool flag31 = _Canon4 == null;
								eOSConfig3 = eOSConfig4;
								nonOverrideableConfigValues = null;
								num = 0;
								nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
								if (!flag31)
								{
									object obj22 = ((Config)nonOverrideableConfigValues3).Directory & 0xFFFFFFFEL;
									bool flag32 = obj22 == null;
									eOSConfig3 = eOSConfig4;
									nonOverrideableConfigValues = null;
									num = 0;
									nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
									if (!flag32)
									{
										// not recovered: Unmanaged memory load: [v237 @ X0_v53 (System.__Canon)+18]
										num = 0;
										eOSConfig = (EOSConfig)(nonOverrideableConfigValues3 + 40);
										// not recovered: Unmanaged memory load: [v237 @ X0_v53 (System.__Canon)+18]
										eOSConfig = (EOSConfig)0;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v278 @ X21_v4 (PlayEveryWare.EpicOnlineServices.EOSConfig)-10]
										bool flag33 = (nint)0 < (nint)2;
										object obj23 = !flag33;
										// not recovered: Unmanaged memory load: [v278 @ X21_v4 (PlayEveryWare.EpicOnlineServices.EOSConfig)-10]
										object obj24 = -2;
										bool flag34 = obj24 == null;
										object obj25 = ~obj23;
										object obj26 = obj25 | flag34;
										eOSConfig3 = eOSConfig4;
										nonOverrideableConfigValues = null;
										nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
										if (obj26 == null)
										{
											// not recovered: Unmanaged memory load: [3CE1320]
											object obj27 = 0;
											num = (int)obj27;
											object obj28 = nonOverrideableConfigValues3 + 48;
											obj28 = obj27;
											// not recovered: Method not found @1833880
											nint num5 = (nint)platformConfig;
											bool flag35 = (object)platformConfig == null;
											eOSConfig3 = eOSConfig4;
											nonOverrideableConfigValues = null;
											nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
											if (flag35)
											{
												goto IL_130f;
											}
											object obj29 = ((Config)nonOverrideableConfigValues3).Directory & 0xFFFFFFFCL;
											bool flag36 = obj29 == null;
											eOSConfig3 = eOSConfig4;
											nonOverrideableConfigValues = null;
											nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
											if (!flag36)
											{
												// not recovered: Unmanaged memory load: [v275 @ X8_v43 (Il2CppClass<PlayEveryWare.EpicOnlineServices.PlatformConfig>)+10]
												num = 0;
												platformConfig = (PlatformConfig)(nonOverrideableConfigValues3 + 56);
												// not recovered: Unmanaged memory load: [v275 @ X8_v43 (Il2CppClass<PlayEveryWare.EpicOnlineServices.PlatformConfig>)+10]
												platformConfig = (PlatformConfig)0;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v262 @ X19_v4 (PlayEveryWare.EpicOnlineServices.PlatformConfig)-20]
												bool flag37 = (nint)0 < (nint)4;
												object obj30 = !flag37;
												// not recovered: Unmanaged memory load: [v262 @ X19_v4 (PlayEveryWare.EpicOnlineServices.PlatformConfig)-20]
												object obj31 = -4;
												bool flag38 = obj31 == null;
												object obj32 = ~obj30;
												object obj33 = obj32 | flag38;
												eOSConfig3 = eOSConfig4;
												nonOverrideableConfigValues = null;
												nonOverrideableConfigValues2 = nonOverrideableConfigValues3;
												if (obj33 == null)
												{
													// not recovered: Unmanaged memory load: [3CE1340]
													object obj34 = 0;
													object obj35 = nonOverrideableConfigValues3 + 64;
													obj35 = obj34;
													// not recovered: Method not found @1833880
													string message4 = string.Concat((string[])(object)nonOverrideableConfigValues3);
													if (text != null)
													{
													}
													Debug.Log(message4);
													return;
												}
											}
										}
									}
									goto IL_1355;
								}
							}
						}
					}
				}
			}
		}
		else
		{
			bool flag39 = (object)eOSConfig == null;
			eOSConfig3 = eOSConfig4;
			num = 0;
			if (!flag39)
			{
				bool flag40 = eOSConfig.sandboxDeploymentOverrides == null;
				eOSConfig3 = eOSConfig4;
				num = 0;
				if (!flag40)
				{
					List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)(object)eOSConfig.sandboxDeploymentOverrides).GetEnumerator();
					List<System.__Canon>.Enumerator enumerator8 = default;
					while (true)
					{
						if (enumerator.MoveNext())
						{
							bool flag41 = (object)eOSConfig4 == null;
							enumerator = enumerator8;
							eOSConfig3 = null;
							deployment2 = (Deployment?)(object)(&enumerator);
							enumerator3 = enumerator8;
							num = 0;
							eOSConfig = eOSConfig4;
							if (flag41)
							{
								break;
							}
							string lastReadJsonString = ((Config)eOSConfig4)._lastReadJsonString;
							bool flag42 = ((Config)eOSConfig4)._lastReadJsonString == null;
							enumerator = enumerator8;
							eOSConfig3 = null;
							deployment2 = (Deployment?)(object)(&enumerator);
							enumerator3 = enumerator8;
							num = 0;
							eOSConfig = eOSConfig4;
							if (flag42)
							{
								goto IL_1347;
							}
							bool flag43 = lastReadJsonString._stringLength == 0;
							enumerator = enumerator8;
							eOSConfig3 = null;
							deployment2 = (Deployment?)(object)(&enumerator);
							enumerator3 = enumerator8;
							num = 0;
							eOSConfig = eOSConfig4;
							if (flag43)
							{
								goto IL_131d;
							}
							string text10 = ((string)lastReadJsonString._stringLength).ToLowerInvariant();
							bool flag44 = (object)nonOverrideableConfigValues2 == null;
							enumerator = enumerator8;
							eOSConfig3 = null;
							deployment2 = (Deployment?)(object)(&enumerator);
							enumerator3 = enumerator8;
							num = (int)text10;
							eOSConfig = eOSConfig4;
							if (flag44)
							{
								goto IL_132b;
							}
							bool flag45 = ((string)(object)nonOverrideableConfigValues2).Equals(text10);
							bool flag46 = !flag45;
							nonOverrideableConfigValues = null;
							if (flag46)
							{
								continue;
							}
							eOSConfig = (EOSConfig)(object)((Config)eOSConfig4)._lastReadJsonString;
							nonOverrideableConfigValues = null;
						}
						else
						{
							eOSConfig = null;
						}
						// not recovered: Method not found @277284C
						enumerator = enumerator8;
						eOSConfig3 = null;
						deployment2 = (Deployment?)(object)(&enumerator);
						enumerator3 = enumerator8;
						num = 0;
						ex5 = (IndexOutOfRangeException)(&enumerator);
						goto IL_1363;
					}
					goto IL_1339;
				}
			}
		}
		goto IL_130f;
		IL_132b:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_1339;
		IL_1701:
		bool flag47 = obj12 == null;
		object obj36 = !flag47;
		eOSConfig3 = eOSConfig4;
		if (obj36 != null)
		{
			goto IL_1363;
		}
		if ((nint)obj14 != 10)
		{
			bool flag48 = obj14 == null;
			object obj37 = !flag48;
			if (obj37 != null)
			{
				return;
			}
		}
		if ((Deployment)deployment != (Deployment)(object)0)
		{
			Deployment value = deployment.Value;
			object obj38 = platformConfig + 72;
			platformConfig.deployment = (Deployment)deployment2;
			// not recovered: Method not found @1833880
			enumerator3 = (List<System.__Canon>.Enumerator)deployment2;
			text = (string)1;
			goto IL_1609;
		}
		// not recovered: Unmanaged memory load: [3CE1308]
		object obj39 = 0;
		// not recovered: Unmanaged memory load: [3CE1348]
		object obj40 = 0;
		text3 = (string)obj40;
		string text11 = (string)obj39 + text + (string)obj40;
		eOSConfig3 = eOSConfig4;
		num3 = unchecked((nint)null);
		message = text11;
		goto IL_162b;
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x1BDA1BC", Offset = "0x1BD61BC", Length = "0x3FC")]
	protected unsafe virtual void MigratePlatformFlags(EOSConfig overrideValuesFromFieldMember, NonOverrideableConfigValues mainNonOverrideableConfig)
	{
		NonOverrideableConfigValues nonOverrideableConfigValues = default;
		bool flag = (object)nonOverrideableConfigValues == null;
		Config config = overrideValuesFromFieldMember;
		object obj4 = default;
		object obj2;
		if (!flag)
		{
			bool flag2 = overrideValuesFromFieldMember != null;
			bool flag3 = !flag2;
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum bitFlag = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)nonOverrideableConfigValues.platformOptionsFlags;
			if (!flag3)
			{
				bool flag4 = (object)overrideValuesFromFieldMember == null;
				config = null;
				if (flag4)
				{
					goto IL_06f0;
				}
				bitFlag = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)(overrideValuesFromFieldMember.platformOptionsFlags | nonOverrideableConfigValues.platformOptionsFlags);
			}
			// not recovered: Unmanaged memory load: [3CE1360]
			object obj = 0;
			config = (Config)obj;
			IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> enumerator = EnumUtility<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>.GetEnumerator(bitFlag);
			if (enumerator != null)
			{
				nint num = (nint)enumerator;
				// not recovered: Unmanaged memory load: [3CE1368]
				obj2 = 0;
				// not recovered: Unmanaged memory load: [v351 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>>)+126]
				PlatformManager.Platform platform = PlatformManager.Platform.Unknown;
				// not recovered: Unmanaged memory load: [v351 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0134;
				}
				// not recovered: Unmanaged memory load: [v351 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>>)+90]
				object obj3 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v466 @ X10_v35-8]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v466 @ X10_v35-8]
					if (0 == (nint)obj2)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v351 @ X8_v26 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>>)+126]
					platform = (PlatformManager.Platform)(-1);
					obj2 = obj3 + 16;
					bool flag5 = platform != PlatformManager.Platform.Windows;
					obj3 = obj2;
					if (flag5)
					{
						continue;
					}
					goto IL_0134;
				}
				platform = (PlatformManager.Platform)obj3;
				object obj5 = num + obj3;
				object obj6 = obj5 + 304;
				obj2 = obj3;
				goto IL_085b;
			}
		}
		goto IL_06f0;
		IL_085b:
		// not recovered: Unmanaged memory load: [v513 @ X0_v39+8]
		config = (Config)0;
		// not recovered: Indirect call: [v513 @ X0_v39] (should have been resolved before IL gen)
		object obj7 = default;
		bool flag6 = obj7 == null;
		object obj9 = default;
		object obj8 = (object)(&obj9);
		OutOfMemoryException ex = null;
		object obj10 = 0;
		WrappedPlatformFlags wrappedPlatformFlags2;
		if (!flag6)
		{
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [3CE1370]
			object obj12 = 0;
			object obj13 = obj4;
			NonOverrideableConfigValues nonOverrideableConfigValues2 = nonOverrideableConfigValues;
			object obj14 = obj2;
			object obj15 = obj7;
			WrappedPlatformFlags wrappedPlatformFlags = WrappedPlatformFlags.None;
			Config config2 = default;
			object obj21 = default;
			object obj23 = default;
			while (true)
			{
				object obj16 = obj15;
				// not recovered: Unmanaged memory load: [v567 @ X8_v31+126]
				PlatformManager.Platform platform = PlatformManager.Platform.Unknown;
				// not recovered: Unmanaged memory load: [v567 @ X8_v31+126]
				if ((nint)0 == 0)
				{
					goto IL_022d;
				}
				// not recovered: Unmanaged memory load: [v567 @ X8_v31+90]
				object obj17 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v651 @ X10_v30-8]
					obj13 = 0;
					// not recovered: Unmanaged memory load: [v651 @ X10_v30-8]
					if (0 == (nint)obj11)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v567 @ X8_v31+126]
					platform = (PlatformManager.Platform)(-1);
					obj14 = obj17 + 16;
					bool flag7 = platform != PlatformManager.Platform.Windows;
					obj17 = obj14;
					if (flag7)
					{
						continue;
					}
					goto IL_022d;
				}
				platform = (PlatformManager.Platform)obj17;
				object obj18 = obj16 + obj17;
				object obj19 = obj18 + 304;
				nonOverrideableConfigValues = nonOverrideableConfigValues2;
				obj14 = obj17;
				goto IL_08dc;
				IL_068c:
				// not recovered: Method not found @18338E0
				ArgumentOutOfRangeException ex2 = new ArgumentOutOfRangeException();
				// not recovered: Method not found @18338E0
				ArgumentNullException ex3 = new ArgumentNullException();
				obj8 = (object)(&obj9);
				ex = null;
				obj10 = 0;
				nonOverrideableConfigValues = nonOverrideableConfigValues2;
				PlatformManager.Platform platform2;
				platform = platform2;
				config = config2;
				goto IL_06f0;
				IL_09bd:
				platform2 = Platform__BackingField;
				object obj20;
				if ((nint)Platform__BackingField != (nint)obj20)
				{
					obj21 = 0;
				}
				goto IL_09e8;
				IL_032d:
				// not recovered: Method not found @186D9C8
				nonOverrideableConfigValues2 = null;
				goto IL_0983;
				IL_022d:
				// not recovered: Method not found @186D9C8
				nonOverrideableConfigValues = null;
				goto IL_08dc;
				IL_08dc:
				// not recovered: Unmanaged memory load: [v670 @ X0_v43+8]
				config = (Config)0;
				// not recovered: Indirect call: [v670 @ X0_v43] (should have been resolved before IL gen)
				object obj22 = obj23 & 1;
				bool flag8 = obj22 == null;
				obj8 = (object)(&obj9);
				obj4 = obj13;
				ex = null;
				obj10 = 0;
				obj2 = obj14;
				wrappedPlatformFlags2 = wrappedPlatformFlags;
				if (flag8)
				{
					break;
				}
				object obj24 = obj7;
				// not recovered: Unmanaged memory load: [v676 @ X8_v35+126]
				platform2 = PlatformManager.Platform.Unknown;
				// not recovered: Unmanaged memory load: [v676 @ X8_v35+126]
				bool flag9 = (nint)0 == 0;
				obj4 = obj13;
				obj2 = obj14;
				if (flag9)
				{
					goto IL_032d;
				}
				// not recovered: Unmanaged memory load: [v676 @ X8_v35+90]
				object obj25 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v759 @ X10_v25-8]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v759 @ X10_v25-8]
					if (0 == (nint)obj12)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v676 @ X8_v35+126]
					platform2 = (PlatformManager.Platform)(-1);
					obj2 = obj25 + 16;
					bool flag10 = platform2 != PlatformManager.Platform.Windows;
					obj25 = obj2;
					if (flag10)
					{
						continue;
					}
					goto IL_032d;
				}
				platform2 = (PlatformManager.Platform)obj25;
				object obj26 = obj24 + obj25;
				object obj27 = obj26 + 304;
				nonOverrideableConfigValues2 = nonOverrideableConfigValues;
				obj2 = obj25;
				goto IL_0983;
				IL_0983:
				// not recovered: Unmanaged memory load: [v783 @ X0_v57+8]
				Config config3 = (Config)0;
				// not recovered: Indirect call: [v783 @ X0_v57] (should have been resolved before IL gen)
				if ((nint)obj21 > 16)
				{
					bool flag11 = (nint)obj21 == 32;
					obj20 = 1;
					if (!flag11)
					{
						if ((nint)obj21 != 128)
						{
							bool flag12 = (nint)obj21 == 64;
							obj20 = 1;
							if (!flag12)
							{
								nonOverrideableConfigValues2 = nonOverrideableConfigValues;
								platform2 = platform;
								obj2 = obj14;
								config3 = config;
								goto IL_068c;
							}
						}
						else
						{
							obj20 = 2956;
						}
					}
					goto IL_09bd;
				}
				bool flag13 = (nint)obj21 < 16;
				object obj28 = !flag13;
				object obj29 = obj21 - 16;
				bool flag14 = obj29 == null;
				object obj30 = !flag14;
				object obj31 = obj28 & obj30;
				if (obj31 == null)
				{
					object obj32 = 1 << (int)obj21;
					object obj33 = obj32 & 0x117;
					bool flag15 = obj33 == null;
					object obj34 = !flag15;
					if (obj34 != null)
					{
						goto IL_09e8;
					}
					if ((nint)obj21 == 16)
					{
						obj20 = 1;
						goto IL_09bd;
					}
				}
				goto IL_068c;
				IL_09e8:
				wrappedPlatformFlags2 = (WrappedPlatformFlags)(obj21 | wrappedPlatformFlags);
				bool flag16 = obj7 == null;
				object obj35 = !flag16;
				obj8 = (object)(&obj9);
				ex = null;
				obj10 = 0;
				nonOverrideableConfigValues = nonOverrideableConfigValues2;
				platform = platform2;
				config = config3;
				obj13 = obj4;
				obj14 = obj2;
				obj15 = obj7;
				wrappedPlatformFlags = wrappedPlatformFlags2;
				if (obj35 != null)
				{
					continue;
				}
				goto IL_04f7;
			}
			object obj36 = 13;
			object obj45 = default;
			while (true)
			{
				object obj37 = obj8;
				if (obj8 == null)
				{
					goto IL_0a6b;
				}
				object obj38 = obj37;
				// not recovered: Unmanaged memory load: [3CD4D08]
				obj2 = 0;
				// not recovered: Unmanaged memory load: [v357 @ X8_v15+126]
				PlatformManager.Platform platform = PlatformManager.Platform.Unknown;
				// not recovered: Unmanaged memory load: [v357 @ X8_v15+126]
				if ((nint)0 == 0)
				{
					goto IL_05c4;
				}
				// not recovered: Unmanaged memory load: [v357 @ X8_v15+90]
				object obj39 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v487 @ X10_v12-8]
					if (0 == (nint)obj2)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v357 @ X8_v15+126]
					platform = (PlatformManager.Platform)(-1);
					obj2 = obj39 + 16;
					bool flag17 = platform != PlatformManager.Platform.Windows;
					obj39 = obj2;
					if (flag17)
					{
						continue;
					}
					goto IL_05c4;
				}
				platform = (PlatformManager.Platform)obj39;
				object obj40 = obj38 + obj39;
				object obj41 = obj40 + 304;
				obj2 = obj39;
				goto IL_0ab7;
				IL_0a6b:
				bool flag18 = ex == null;
				object obj42 = !flag18;
				if (obj42 == null)
				{
					bool flag19 = obj10 == null;
					object obj43 = !flag19;
					OutOfMemoryException ex4 = ex;
					if (obj43 == null)
					{
						if ((nint)obj36 != 13)
						{
							bool flag20 = obj36 == null;
							object obj44 = !flag20;
							if (obj44 != null)
							{
								return;
							}
						}
						platformOptionsFlags = wrappedPlatformFlags2;
						return;
					}
				}
				else
				{
					OutOfMemoryException ex4 = new OutOfMemoryException();
				}
				// not recovered: Method not found @186C100
				if ((nint)config == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj10 = 1;
				}
				else
				{
					if ((nint)config != 1)
					{
						break;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					ex = (OutOfMemoryException)obj45;
				}
				obj36 = 0;
				continue;
				IL_05c4:
				// not recovered: Method not found @186D9C8
				nonOverrideableConfigValues = null;
				goto IL_0ab7;
				IL_0ab7:
				// not recovered: Unmanaged memory load: [v521 @ X0_v25+8]
				config = (Config)0;
				// not recovered: Indirect call: [v521 @ X0_v25] (should have been resolved before IL gen)
				goto IL_0a6b;
			}
			// not recovered: Method not found @15D4AE8
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		goto IL_06fe;
		IL_06f0:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_06fe;
		IL_06fe:
		wrappedPlatformFlags2 = WrappedPlatformFlags.None;
		goto IL_04f7;
		IL_04f7:
		throw new NullReferenceException();
		IL_0134:
		// not recovered: Method not found @186D9C8
		nonOverrideableConfigValues = null;
		goto IL_085b;
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x1BDA5B8", Offset = "0x1BD65B8", Length = "0x154")]
	protected override void MigrateConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1388]
		object obj = 0;
		if (null != overrideValues)
		{
			// not recovered: Unmanaged memory load: [3CE1390]
			object obj2 = 0;
			// not recovered: Method not found @1E47F74
			OverrideableConfigValues mainOverrideableConfig = default;
			MigrateOverrideableConfigValues(overrideValues, mainOverrideableConfig);
		}
		// not recovered: Method not found @1E47F74
		nint num = (nint)this;
		// not recovered: Indirect call: [v78 @ X8_v5 (Il2CppClass<PlayEveryWare.EpicOnlineServices.PlatformConfig>)+1C0] (should have been resolved before IL gen)
		// not recovered: Method not found @1833738
		// not recovered: Unmanaged memory load: [3CE1398]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE13A0]
		object obj4 = 0;
		object obj6 = default;
		object obj5 = obj6;
		// not recovered: Indirect call: [v95 @ X8_v6+1B0] (should have been resolved before IL gen)
		string text = default;
		string message = (string)obj3 + text + (string)obj4;
		Debug.LogWarning(message);
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x1BDA70C", Offset = "0x1BD670C", Length = "0x8")]
	public virtual IntegratedPlatformManagementFlags GetDefaultIntegratedPlatformManagementFlags()
	{
		return IntegratedPlatformManagementFlags.Disabled;
	}
}
