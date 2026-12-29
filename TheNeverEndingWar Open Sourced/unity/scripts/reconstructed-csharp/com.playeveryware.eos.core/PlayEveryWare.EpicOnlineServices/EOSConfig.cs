using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.UI;
using Newtonsoft.Json;
using UnityEngine;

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
	public InputStateButtonFlags toggleFriendsButtonCombination = InputStateButtonFlags.SpecialLeft;

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1BD807C", Offset = "0x1BD407C", Length = "0xEC")]
	static EOSConfig()
	{
		// not recovered: Unmanaged memory load: [3CE11A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE11B0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE11B8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE11A8]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1BD8168", Offset = "0x1BD4168", Length = "0x78")]
	protected EOSConfig()
	{
		// not recovered: Unmanaged memory load: [3CE11C0]
		object filename = 0;
		base._002Ector((string)filename);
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
		// not recovered: Unmanaged memory load: [3CD7CF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v7+30]
		return (Task)0;
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x1BD8270", Offset = "0x1BD4270", Length = "0x1E8")]
	public unsafe void SetDeployment(string launcherSandboxId)
	{
		string text = default;
		string text2;
		string text3;
		if (TryGetDeployment(sandboxDeploymentOverrides, text, out var deploymentOverride))
		{
			bool flag = deploymentOverride == null;
			text2 = (string)(&deploymentOverride);
			text3 = text;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CE11D8]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CE11E0]
				object obj2 = 0;
				text2 = (string)obj2;
				string text4 = (string)obj + deploymentOverride.sandboxID + (string)obj2;
				Debug.Log(text4);
				bool flag2 = deploymentOverride == null;
				object obj3 = 0;
				text = null;
				text3 = text4;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CE11D0]
					object obj4 = 0;
					text2 = (string)obj2;
					string message = (string)obj4 + deploymentOverride.deploymentID + (string)obj2;
					Debug.Log(message);
					bool flag3 = deploymentOverride == null;
					obj3 = 0;
					text = null;
					text3 = text4;
					if (!flag3)
					{
						text = deploymentOverride.sandboxID;
						object obj5 = this + 80;
						obj5 = deploymentOverride.sandboxID;
						// not recovered: Method not found @1833880
						bool flag4 = deploymentOverride == null;
						obj3 = 0;
						text3 = text4;
						if (!flag4)
						{
							object obj6 = this + 88;
							obj6 = deploymentOverride.deploymentID;
							// not recovered: Method not found @1833880
							return;
						}
					}
				}
			}
			throw new NullReferenceException();
		}
		bool flag5 = sandboxID != text;
		bool flag6 = !flag5;
		object obj7 = !flag6;
		text2 = null;
		text3 = text;
		if (obj7 == null)
		{
			return;
		}
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		string text5 = default;
		string text6 = default;
		string message2 = text5 + text3 + text6;
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj8 = 0;
		Exception ex = new Exception(message2);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x1BD8458", Offset = "0x1BD4458", Length = "0x154")]
	private unsafe static bool TryGetDeployment(List<SandboxDeploymentOverride> deploymentOverrides, string sandboxId, out SandboxDeploymentOverride deploymentOverride)
	{
		ref SandboxDeploymentOverride reference = ref *(SandboxDeploymentOverride*)null;
		// not recovered: Method not found @1833880
		bool flag = deploymentOverrides == null;
		object obj = 0;
		ref SandboxDeploymentOverride reference2;
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		bool result;
		NullReferenceException ex2;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)deploymentOverrides).GetEnumerator();
			reference2 = ref reference;
			List<System.__Canon>.Enumerator enumerator2 = default;
			bool flag2 = enumerator2.MoveNext();
			if (!flag2)
			{
				// not recovered: Method not found @277284C
				obj2 = 0;
				obj3 = 0;
				ex = (NullReferenceException)(&enumerator2);
				obj = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				result = flag2;
				goto IL_0108;
			}
			object obj4 = 0;
			NullReferenceException ex3 = new NullReferenceException();
			reference = ref reference2;
			obj2 = 0;
			obj3 = 0;
			ex = (NullReferenceException)(&enumerator2);
			obj = 0;
		}
		ex2 = new NullReferenceException();
		goto IL_0185;
		IL_0185:
		// not recovered: Method not found @186C100
		object obj5;
		OutOfMemoryException ex4;
		if ((nint)obj == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj5 = obj3;
		}
		else
		{
			bool flag3 = (nint)obj != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag3)
			{
				goto IL_02e0;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @3AE3D80
			obj3 = obj6;
		}
		// not recovered: Method not found @277284C
		bool flag4 = obj5 == null;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			reference2 = ref reference;
			obj = 0;
			ex2 = ex;
			result = false;
			goto IL_0108;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		ex4 = ex6;
		obj = 0;
		goto IL_02e0;
		IL_02e0:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0108:
		bool flag5 = obj2 == null;
		object obj8 = !flag5;
		reference = ref reference2;
		if (obj8 == null)
		{
			return result;
		}
		goto IL_0185;
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x1BD85AC", Offset = "0x1BD45AC", Length = "0xA8")]
	public unsafe void ConfigureOverrideThreadAffinity(ref InitializeThreadAffinity affinity)
	{
		ulong? num = (ulong?)(object)(this + 232);
		if (num != (object)0)
		{
			ulong value = ((ulong?*)num)->Value;
			affinity.HttpRequestIo__BackingField = value;
		}
		ulong? num2 = (ulong?)(object)(this + 216);
		if (num2 != (object)0)
		{
			ulong value2 = ((ulong?*)num2)->Value;
			affinity.P2PIo__BackingField = value2;
		}
		ulong? num3 = (ulong?)(object)(this + 248);
		if (num3 != (object)0)
		{
			ulong value3 = ((ulong?*)num3)->Value;
			affinity.RTCIo__BackingField = value3;
		}
		ulong? num4 = (ulong?)(object)(this + 168);
		if (num4 != (object)0)
		{
			ulong value4 = ((ulong?*)num4)->Value;
			affinity.NetworkWork__BackingField = value4;
		}
		ulong? num5 = (ulong?)(object)(this + 184);
		if (num5 != (object)0)
		{
			ulong value5 = ((ulong?*)num5)->Value;
			affinity.StorageIo__BackingField = value5;
		}
		ulong? num6 = (ulong?)(object)(this + 200);
		if (num6 != (object)0)
		{
			ulong value6 = ((ulong?*)num6)->Value;
			affinity.WebSocketIo__BackingField = value6;
		}
	}
}
