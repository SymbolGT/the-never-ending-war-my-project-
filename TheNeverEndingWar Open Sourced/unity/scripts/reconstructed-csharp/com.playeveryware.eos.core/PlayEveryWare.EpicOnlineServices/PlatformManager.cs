using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000078")]
public static class PlatformManager
{
	[Flags]
	[Token(Token = "0x2000079")]
	public enum Platform
	{
		[Token(Token = "0x400013A")]
		Unknown = 0,
		[Token(Token = "0x400013B")]
		Windows = 1,
		[Token(Token = "0x400013C")]
		Android = 2,
		[Token(Token = "0x400013D")]
		XboxOne = 4,
		[Token(Token = "0x400013E")]
		XboxSeriesX = 8,
		[Token(Token = "0x400013F")]
		iOS = 0x10,
		[Token(Token = "0x4000140")]
		Linux = 0x20,
		[Token(Token = "0x4000141")]
		macOS = 0x40,
		[Token(Token = "0x4000142")]
		PS4 = 0x80,
		[Token(Token = "0x4000143")]
		PS5 = 0x100,
		[Token(Token = "0x4000144")]
		Switch = 0x200,
		[Token(Token = "0x4000145")]
		Steam = 0x400,
		[Token(Token = "0x4000146")]
		Switch2 = 0x800,
		[Token(Token = "0x4000147")]
		Console = XboxOne | XboxSeriesX | PS4 | PS5 | Switch | Switch2,
		[Token(Token = "0x4000148")]
		Any = Console | Windows | Android | iOS | Linux | macOS | Steam
	}

	[Token(Token = "0x200007A")]
	internal readonly struct PlatformInfo
	{
		[CompilerGenerated]
		[Token(Token = "0x4000149")]
		[FieldOffset(Offset = "0x0")]
		private readonly string FullName__BackingField;

		[CompilerGenerated]
		[Token(Token = "0x400014B")]
		[FieldOffset(Offset = "0x10")]
		private readonly string DynamicLibraryExtension__BackingField;

		[CompilerGenerated]
		[Token(Token = "0x400014D")]
		[FieldOffset(Offset = "0x20")]
		private readonly Func<PlatformConfig> GetConfigFunction__BackingField;

		[Token(Token = "0x17000031")]
		public string FullName
		{
			[CompilerGenerated]
			[Token(Token = "0x6000248")]
			[Address(RVA = "0x1BE8B78", Offset = "0x1BE4B78", Length = "0x8")]
			get
			{
				return FullName__BackingField;
			}
		}

		[Token(Token = "0x17000032")]
		[field: Token(Token = "0x400014A")]
		[field: FieldOffset(Offset = "0x8")]
		public string ConfigFileName
		{
			[Token(Token = "0x6000249")]
			[Address(RVA = "0x1BE8B80", Offset = "0x1BE4B80", Length = "0x8")]
			get;
		}

		[Token(Token = "0x17000033")]
		public string DynamicLibraryExtension
		{
			[CompilerGenerated]
			[Token(Token = "0x600024A")]
			[Address(RVA = "0x1BE8B88", Offset = "0x1BE4B88", Length = "0x8")]
			get
			{
				return DynamicLibraryExtension__BackingField;
			}
		}

		[Token(Token = "0x17000034")]
		[field: Token(Token = "0x400014C")]
		[field: FieldOffset(Offset = "0x18")]
		public string PlatformIconLabel
		{
			[Token(Token = "0x600024B")]
			[Address(RVA = "0x1BE8B90", Offset = "0x1BE4B90", Length = "0x8")]
			get;
		}

		[Token(Token = "0x17000035")]
		public Func<PlatformConfig> GetConfigFunction
		{
			[CompilerGenerated]
			[Token(Token = "0x600024C")]
			[Address(RVA = "0x1BE8B98", Offset = "0x1BE4B98", Length = "0x8")]
			get
			{
				return GetConfigFunction__BackingField;
			}
		}

		[Token(Token = "0x17000036")]
		[field: Token(Token = "0x400014E")]
		[field: FieldOffset(Offset = "0x28")]
		public Type ConfigType
		{
			[Token(Token = "0x600024D")]
			[Address(RVA = "0x1BE8BA0", Offset = "0x1BE4BA0", Length = "0x8")]
			get;
		}

		[Token(Token = "0x600024E")]
		[Address(RVA = "0x1BE8BA8", Offset = "0x1BE4BA8", Length = "0x94")]
		private unsafe PlatformInfo(Func<PlatformConfig> getConfigFunction, Type configType, string fullName, string configFileName, string dynamicLibraryExtension, string platformIconLabel)
		{
			FullName__BackingField = fullName;
			// not recovered: Method not found @1833880
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = configFileName;
			// not recovered: Method not found @1833880
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj2 = dynamicLibraryExtension;
			// not recovered: Method not found @1833880
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj3 = platformIconLabel;
			// not recovered: Method not found @1833880
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj4 = getConfigFunction;
			// not recovered: Method not found @1833880
			object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj5 = configType;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x600024F")]
		[Address(RVA = "0x20836E0", Offset = "0x207F6E0", Length = "0xE0")]
		public unsafe static PlatformInfo Create<T>(string fullName, string configFileName, string dynamicLibraryExtension, string platformIconLabel)
		{
			// not recovered: Unmanaged memory load: [3CE6A60]
			object obj = 0;
			Func<System.__Canon> getConfigFunction = Config.Get<T>;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			PlatformInfo platformInfo = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((PlatformInfo*)(nint)platformInfo)->FullName__BackingField, null);
			System.Runtime.CompilerServices.Unsafe.Write(&((PlatformInfo*)(nint)platformInfo)->DynamicLibraryExtension__BackingField, null);
			System.Runtime.CompilerServices.Unsafe.Write(&((PlatformInfo*)(nint)platformInfo)->GetConfigFunction__BackingField, null);
			System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)platformInfo, new PlatformInfo((Func<PlatformConfig>)(object)getConfigFunction, typeFromHandle, fullName, configFileName, dynamicLibraryExtension, platformIconLabel));
			return platformInfo;
		}
	}

	[Token(Token = "0x4000134")]
	internal static IDictionary<Platform, PlatformInfo> PlatformInformation;

	[Token(Token = "0x4000135")]
	private static Platform s_CurrentPlatform;

	[Token(Token = "0x4000136")]
	private static PlatformConfig s_platformConfig;

	[Token(Token = "0x4000137")]
	private static Platform s_CurrentTargetedPlatform;

	[Token(Token = "0x4000138")]
	private static readonly IDictionary<RuntimePlatform, Platform> RuntimeToPlatformsMap;

	[Token(Token = "0x1700002F")]
	public static IEnumerable<Platform> ConfigurablePlatforms
	{
		[Token(Token = "0x600023A")]
		[Address(RVA = "0x1BE791C", Offset = "0x1BE391C", Length = "0xCC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0E80]
			object obj = 0;
			object obj2 = obj;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
				object obj3 = 0;
				object obj4 = obj3;
				if (obj3 == null)
				{
					break;
				}
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [3CE12B8]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v49 @ X8_v5+126]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v49 @ X8_v5+126]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v49 @ X8_v5+90]
					object obj8 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v105 @ X10_v7-8]
						if (0 == (nint)obj6)
						{
							break;
						}
						obj7--;
						obj8 += 16;
						if ((nint)obj7 != 1)
						{
							continue;
						}
						goto IL_00b9;
					}
					object obj9 = obj8 + 2;
					object obj10 = obj5 + obj9;
					object obj11 = obj10 + 304;
					goto IL_0135;
				}
				goto IL_00b9;
				IL_00b9:
				// not recovered: Method not found @186D9C8
				goto IL_0135;
				IL_0135:
				// not recovered: Indirect jump: [v162 @ X0_v5] (should have been resolved before IL gen)
			}
			return (IEnumerable<Platform>)new NullReferenceException();
		}
	}

	[Token(Token = "0x17000030")]
	public static Platform CurrentPlatform
	{
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x1BE7B28", Offset = "0x1BE3B28", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0E80]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
			return Platform.Unknown;
		}
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x1BE7B80", Offset = "0x1BE3B80", Length = "0x138")]
		set
		{
			// not recovered: Unmanaged memory load: [3CE0E80]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD8B18]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v71 @ X9_v1+8]
			string fullName;
			string text;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CE19A0]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v71 @ X9_v1+8]
				fullName = GetFullName(Platform.Unknown);
				text = (string)obj5;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v84 @ X8_v10+8]
				fullName = GetFullName(Platform.Unknown);
				// not recovered: Unmanaged memory load: [3CE19A8]
				object obj7 = 0;
				text = (string)obj7;
			}
			string message = text + fullName + (string)obj4;
			Debug.Log(message);
		}
	}

	[Token(Token = "0x600023B")]
	[Address(RVA = "0x1BE79E8", Offset = "0x1BE39E8", Length = "0x140")]
	public unsafe static bool TryGetConfig(Platform platform, out PlatformConfig platformConfig)
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		ref PlatformConfig reference = ref *(PlatformConfig*)null;
		// not recovered: Method not found @1833880
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v5+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 == null)
		{
			goto IL_0138;
		}
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [3CE12B8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X8_v6+126]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X8_v6+126]
		if ((nint)0 == 0)
		{
			goto IL_00b9;
		}
		// not recovered: Unmanaged memory load: [v62 @ X8_v6+90]
		object obj8 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v158 @ X10_v8-8]
			if (0 == (nint)obj6)
			{
				break;
			}
			obj7--;
			obj8 += 16;
			if ((nint)obj7 != 1)
			{
				continue;
			}
			goto IL_00b9;
		}
		object obj9 = obj8 + 7;
		object obj10 = obj5 + obj9;
		object obj11 = obj10 + 304;
		goto IL_01bf;
		IL_01bf:
		// not recovered: Indirect call: [v207 @ X0_v8] (should have been resolved before IL gen)
		object obj13 = default;
		object obj12 = obj13 & 1;
		if (obj12 != null)
		{
			object obj14 = 0;
			goto IL_0138;
		}
		return (byte)(obj13 & 1) != 0;
		IL_0138:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00b9:
		// not recovered: Method not found @186D9C8
		goto IL_01bf;
	}

	[Token(Token = "0x600023E")]
	[Address(RVA = "0x1BE7DE4", Offset = "0x1BE3DE4", Length = "0x598")]
	private static void InitializePlatformConfigs()
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1A00]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE19D8]
		object configFileName = 0;
		// not recovered: Unmanaged memory load: [3CE19B0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v3+98]
		object obj5 = 0;
		object obj6 = obj5;
		PlatformInfo platformInfo = PlatformInfo.Create<T>((string)obj3, (string)configFileName, (string)null, (string)obj3);
		// not recovered: Unmanaged memory load: [3CE12B8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CE1A30]
		object fullName = 0;
		// not recovered: Unmanaged memory load: [3CE1A28]
		object configFileName2 = 0;
		// not recovered: Unmanaged memory load: [3CE1A18]
		object platformIconLabel = 0;
		object obj8 = obj6;
		// not recovered: Unmanaged memory load: [3CE19B8]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v7+126]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v7+126]
		if ((nint)0 == 0)
		{
			goto IL_00f9;
		}
		// not recovered: Unmanaged memory load: [v91 @ X8_v7+90]
		object obj11 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v360 @ X10_v30-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			obj10--;
			obj11 += 16;
			if ((nint)obj10 != 1)
			{
				continue;
			}
			goto IL_00f9;
		}
		object obj12 = obj11 + 5;
		object obj13 = obj8 + obj12;
		object obj14 = obj13 + 304;
		goto IL_05ab;
		IL_021a:
		// not recovered: Method not found @186D9C8
		goto IL_0614;
		IL_0614:
		// not recovered: Indirect call: [v570 @ X0_v13] (should have been resolved before IL gen)
		object obj15 = obj;
		// not recovered: Unmanaged memory load: [v578 @ X8_v16+98]
		object obj16 = 0;
		object obj17 = obj16;
		object fullName2;
		object configFileName3;
		object dynamicLibraryExtension;
		object platformIconLabel2;
		PlatformInfo platformInfo2 = PlatformInfo.Create<T>((string)fullName2, (string)configFileName3, (string)dynamicLibraryExtension, (string)platformIconLabel2);
		// not recovered: Unmanaged memory load: [3CE1A10]
		object fullName3 = 0;
		// not recovered: Unmanaged memory load: [3CE1A40]
		object configFileName4 = 0;
		// not recovered: Unmanaged memory load: [3CE1A38]
		object dynamicLibraryExtension2 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [3CE19C8]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v590 @ X8_v19+126]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v590 @ X8_v19+126]
		if ((nint)0 == 0)
		{
			goto IL_032b;
		}
		// not recovered: Unmanaged memory load: [v590 @ X8_v19+90]
		object obj21 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v645 @ X10_v20-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			obj20--;
			obj21 += 16;
			if ((nint)obj20 != 1)
			{
				continue;
			}
			goto IL_032b;
		}
		object obj22 = obj21 + 5;
		object obj23 = obj18 + obj22;
		object obj24 = obj23 + 304;
		goto IL_0680;
		IL_032b:
		// not recovered: Method not found @186D9C8
		goto IL_0680;
		IL_06ec:
		// not recovered: Indirect call: [v759 @ X0_v23] (should have been resolved before IL gen)
		object obj25 = obj;
		// not recovered: Unmanaged memory load: [v767 @ X8_v28+98]
		object obj26 = 0;
		object obj27 = obj26;
		object fullName4;
		object configFileName5;
		object dynamicLibraryExtension3;
		PlatformInfo platformInfo3 = PlatformInfo.Create<T>((string)fullName4, (string)configFileName5, (string)dynamicLibraryExtension3, (string)platformIconLabel2);
		object obj28 = obj27;
		// not recovered: Unmanaged memory load: [v770 @ X8_v31+126]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [v770 @ X8_v31+126]
		if ((nint)0 == 0)
		{
			goto IL_050d;
		}
		// not recovered: Unmanaged memory load: [v770 @ X8_v31+90]
		object obj30 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v817 @ X10_v10-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			obj29--;
			obj30 += 16;
			if ((nint)obj29 != 1)
			{
				continue;
			}
			goto IL_050d;
		}
		object obj31 = obj30 + 5;
		object obj32 = obj28 + obj31;
		object obj33 = obj32 + 304;
		goto IL_0758;
		IL_00f9:
		// not recovered: Method not found @186D9C8
		goto IL_05ab;
		IL_05ab:
		// not recovered: Indirect call: [v474 @ X0_v8] (should have been resolved before IL gen)
		object obj34 = obj;
		// not recovered: Unmanaged memory load: [v482 @ X8_v10+98]
		object obj35 = 0;
		object obj36 = obj35;
		PlatformInfo platformInfo4 = PlatformInfo.Create<T>((string)fullName, (string)configFileName2, (string)null, (string)platformIconLabel);
		// not recovered: Unmanaged memory load: [3CE19F0]
		fullName2 = 0;
		// not recovered: Unmanaged memory load: [3CE1A20]
		configFileName3 = 0;
		// not recovered: Unmanaged memory load: [3CE1A08]
		dynamicLibraryExtension = 0;
		// not recovered: Unmanaged memory load: [3CE19E8]
		platformIconLabel2 = 0;
		object obj37 = obj36;
		// not recovered: Unmanaged memory load: [3CE19C0]
		object obj38 = 0;
		// not recovered: Unmanaged memory load: [v495 @ X8_v13+126]
		object obj39 = 0;
		// not recovered: Unmanaged memory load: [v495 @ X8_v13+126]
		if ((nint)0 == 0)
		{
			goto IL_021a;
		}
		// not recovered: Unmanaged memory load: [v495 @ X8_v13+90]
		object obj40 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v550 @ X10_v25-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			obj39--;
			obj40 += 16;
			if ((nint)obj39 != 1)
			{
				continue;
			}
			goto IL_021a;
		}
		object obj41 = obj40 + 5;
		object obj42 = obj37 + obj41;
		object obj43 = obj42 + 304;
		goto IL_0614;
		IL_0680:
		// not recovered: Indirect call: [v665 @ X0_v18] (should have been resolved before IL gen)
		object obj44 = obj;
		// not recovered: Unmanaged memory load: [v673 @ X8_v22+98]
		object obj45 = 0;
		object obj46 = obj45;
		PlatformInfo platformInfo5 = PlatformInfo.Create<T>((string)fullName3, (string)configFileName4, (string)dynamicLibraryExtension2, (string)platformIconLabel2);
		// not recovered: Unmanaged memory load: [3CE19E0]
		fullName4 = 0;
		// not recovered: Unmanaged memory load: [3CE19F8]
		configFileName5 = 0;
		// not recovered: Unmanaged memory load: [3CE1528]
		dynamicLibraryExtension3 = 0;
		object obj47 = obj46;
		// not recovered: Unmanaged memory load: [3CE19D0]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v685 @ X8_v25+126]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v685 @ X8_v25+126]
		if ((nint)0 == 0)
		{
			goto IL_043c;
		}
		// not recovered: Unmanaged memory load: [v685 @ X8_v25+90]
		object obj50 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v740 @ X10_v15-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			obj49--;
			obj50 += 16;
			if ((nint)obj49 != 1)
			{
				continue;
			}
			goto IL_043c;
		}
		object obj51 = obj50 + 5;
		object obj52 = obj47 + obj51;
		object obj53 = obj52 + 304;
		goto IL_06ec;
		IL_050d:
		// not recovered: Method not found @186D9C8
		goto IL_0758;
		IL_0758:
		// not recovered: Indirect call: [v834 @ X0_v28] (should have been resolved before IL gen)
		return;
		IL_043c:
		// not recovered: Method not found @186D9C8
		goto IL_06ec;
	}

	[Token(Token = "0x600023F")]
	[Address(RVA = "0x1BE837C", Offset = "0x1BE437C", Length = "0x35C")]
	static PlatformManager()
	{
		// not recovered: Unmanaged memory load: [3CE1A48]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1A58]
		object obj3 = 0;
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlatformInfo> dictionary = new Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlatformInfo>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v63 @ X8_v3+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v72 @ X8_v6+98]
		object obj8 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary2 = new Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		// not recovered: Unmanaged memory load: [3CE1A68]
		object obj10 = 0;
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)11, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)8, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)16);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)25, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)128);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)38, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)256);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)37, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)4);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)27, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)4);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)512);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)51, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2048);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)36, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)8);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)13, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)16, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)41, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)42, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)43, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)44, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)7, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)64);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)64);
		dictionary2.Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)45, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)64);
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v210 @ X8_v8+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v210 @ X8_v8+98]
		object obj13 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		InitializePlatformConfigs();
		RuntimePlatform platform = Application.platform;
		if (TryGetPlatform(platform, out var platform2))
		{
			CurrentPlatform = platform2;
			return;
		}
		CurrentPlatform = Platform.Unknown;
		// not recovered: Unmanaged memory load: [3CE1A70]
		object message = 0;
		Debug.LogWarning(message);
	}

	[Token(Token = "0x6000240")]
	[Address(RVA = "0x1BDFDD8", Offset = "0x1BDBDD8", Length = "0x284")]
	public static PlatformConfig GetPlatformConfig()
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v57 @ X9_v1+10]
		bool flag = (Config)0 != null;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v192 @ X0_v10+98]
		object obj5 = 0;
		if (flag)
		{
			// not recovered: Unmanaged memory load: [v76 @ X9_v2+10]
			return (PlatformConfig)0;
		}
		object obj6 = obj5;
		if (obj5 != null)
		{
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v192 @ X0_v10+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE12B8]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v195 @ X8_v10+126]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v195 @ X8_v10+126]
			if ((nint)0 == 0)
			{
				goto IL_0136;
			}
			// not recovered: Unmanaged memory load: [v195 @ X8_v10+90]
			object obj11 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v239 @ X10_v8-8]
				if (0 == (nint)obj9)
				{
					break;
				}
				obj10--;
				obj11 += 16;
				if ((nint)obj10 != 1)
				{
					continue;
				}
				goto IL_0136;
			}
			object obj12 = obj11 + 7;
			object obj13 = obj7 + obj12;
			object obj14 = obj13 + 304;
			goto IL_0256;
		}
		return (PlatformConfig)(object)new NullReferenceException();
		IL_0136:
		// not recovered: Method not found @186D9C8
		goto IL_0256;
		IL_0256:
		// not recovered: Indirect call: [v258 @ X0_v12] (should have been resolved before IL gen)
		object obj16 = default;
		object obj15 = obj16 & 1;
		if (obj15 != null)
		{
			object obj17 = 0;
		}
		// not recovered: Unmanaged memory load: [3CE12C8]
		object obj18 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Unmanaged memory load: [3CE1620]
		object format = 0;
		object arg = default;
		string message = string.Format((string)format, arg);
		Debug.LogError(message);
		return null;
	}

	[Token(Token = "0x6000241")]
	[Address(RVA = "0x1BE86D8", Offset = "0x1BE46D8", Length = "0xE4")]
	public static bool TryGetPlatform(RuntimePlatform runtimePlatform, out Platform platform)
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v49 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v51 @ X8_v4+20]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v51 @ X8_v4+20]
			if ((nint)0 == 0)
			{
				break;
			}
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CE1A78]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v5+126]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v5+126]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v55 @ X8_v5+90]
				object obj8 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v111 @ X10_v7-8]
					if (0 == (nint)obj6)
					{
						break;
					}
					obj7--;
					obj8 += 16;
					if ((nint)obj7 != 1)
					{
						continue;
					}
					goto IL_00b9;
				}
				object obj9 = obj8 + 7;
				object obj10 = obj5 + obj9;
				object obj11 = obj10 + 304;
				goto IL_0135;
			}
			goto IL_00b9;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0135;
			IL_0135:
			// not recovered: Indirect jump: [v176 @ X0_v5] (should have been resolved before IL gen)
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000242")]
	[Address(RVA = "0x1BE87BC", Offset = "0x1BE47BC", Length = "0xE4")]
	public static string GetDynamicLibraryExtension(Platform platform)
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CE12B8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+126]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+90]
			object obj8 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v108 @ X10_v7-8]
				if (0 == (nint)obj6)
				{
					break;
				}
				obj7--;
				obj8 += 16;
				if ((nint)obj7 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj9 = obj5 + obj8;
			object obj10 = obj9 + 304;
			goto IL_0127;
		}
		return (string)(object)new NullReferenceException();
		IL_0127:
		// not recovered: Indirect call: [v167 @ X0_v5] (should have been resolved before IL gen)
		string result = default;
		return result;
		IL_00b9:
		// not recovered: Method not found @186D9C8
		goto IL_0127;
	}

	[Token(Token = "0x6000243")]
	[Address(RVA = "0x1BE88A0", Offset = "0x1BE48A0", Length = "0x88")]
	public static string GetConfigFilePath()
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v7+8]
		return GetConfigFilePath(Platform.Unknown);
	}

	[Token(Token = "0x6000244")]
	[Address(RVA = "0x1BE8928", Offset = "0x1BE4928", Length = "0x12C")]
	public static string GetConfigFilePath(Platform platform)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string streamingAssetsPath = Application.streamingAssetsPath;
		string[] array = default;
		if (array != null)
		{
			if (array.Length != 0)
			{
				object obj2 = array + 32;
				obj2 = streamingAssetsPath;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v107 @ X21_v5-8]
				object obj3 = 0 & 0xFFFFFFFEL;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [3CE10D8]
					object obj4 = 0;
					object obj5 = array + 40;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					string configFileName = GetConfigFileName(platform);
					bool flag = array.Length < 2;
					object obj6 = !flag;
					object obj7 = array.Length - 2;
					bool flag2 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag2;
					if (obj9 == null)
					{
						object obj10 = array + 48;
						obj10 = configFileName;
						// not recovered: Method not found @1833880
						return FileSystemUtility.CombinePaths(array);
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000245")]
	[Address(RVA = "0x1BE8A54", Offset = "0x1BE4A54", Length = "0x124")]
	public unsafe static bool TryGetConfigFilePath(Platform platform, out string configFilePath)
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CE12B8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v5+126]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v58 @ X8_v5+90]
			object obj8 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v114 @ X10_v7-8]
				if (0 == (nint)obj6)
				{
					break;
				}
				obj7--;
				obj8 += 16;
				if ((nint)obj7 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj9 = obj8 + 4;
			object obj10 = obj5 + obj9;
			object obj11 = obj10 + 304;
			goto IL_016c;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_016c:
		// not recovered: Indirect call: [v176 @ X0_v5] (should have been resolved before IL gen)
		object obj13 = default;
		object obj12 = obj13 & 1;
		string text;
		if (obj12 != null)
		{
			string configFilePath2 = GetConfigFilePath(platform);
			text = configFilePath2;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj14 = 0;
			text = (string)obj14;
		}
		ref string reference = ref *(string*)text;
		// not recovered: Method not found @1833880
		return (byte)(obj13 & 1) != 0;
		IL_00b9:
		// not recovered: Method not found @186D9C8
		goto IL_016c;
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1BD91C0", Offset = "0x1BD51C0", Length = "0xE4")]
	public static string GetConfigFileName(Platform platform)
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CE12B8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+126]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+90]
			object obj8 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v108 @ X10_v7-8]
				if (0 == (nint)obj6)
				{
					break;
				}
				obj7--;
				obj8 += 16;
				if ((nint)obj7 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj9 = obj5 + obj8;
			object obj10 = obj9 + 304;
			goto IL_0127;
		}
		return (string)(object)new NullReferenceException();
		IL_0127:
		// not recovered: Indirect call: [v167 @ X0_v5] (should have been resolved before IL gen)
		string result = default;
		return result;
		IL_00b9:
		// not recovered: Method not found @186D9C8
		goto IL_0127;
	}

	[Token(Token = "0x6000247")]
	[Address(RVA = "0x1BE7CB8", Offset = "0x1BE3CB8", Length = "0x12C")]
	public unsafe static string GetFullName(Platform platform)
	{
		// not recovered: Unmanaged memory load: [3CE0E80]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X0_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CE12B8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v59 @ X8_v5+126]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v59 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v59 @ X8_v5+90]
			object obj8 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v115 @ X10_v7-8]
				if (0 == (nint)obj6)
				{
					break;
				}
				obj7--;
				obj8 += 16;
				if ((nint)obj7 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj9 = obj8 + 7;
			object obj10 = obj5 + obj9;
			object obj11 = obj10 + 304;
			goto IL_0159;
		}
		return (string)(object)new NullReferenceException();
		IL_0159:
		// not recovered: Indirect call: [v189 @ X0_v5] (should have been resolved before IL gen)
		object obj13 = default;
		object obj12 = obj13 & 1;
		string result = default;
		if (obj12 != null)
		{
			return result;
		}
		object obj14 = default;
		return ((Enum)(&obj14)).ToString();
		IL_00b9:
		// not recovered: Method not found @186D9C8
		goto IL_0159;
	}
}
