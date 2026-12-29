using System;
using System.Collections.Generic;
using Cpp2ILInjected;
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
		[Token(Token = "0x17000031")]
		[field: Token(Token = "0x4000149")]
		[field: FieldOffset(Offset = "0x0")]
		public string FullName
		{
			[Token(Token = "0x6000248")]
			[Address(RVA = "0x1BE8B78", Offset = "0x1BE4B78", Length = "0x8")]
			get;
		} = null;

		[Token(Token = "0x17000032")]
		[field: Token(Token = "0x400014A")]
		[field: FieldOffset(Offset = "0x8")]
		public string ConfigFileName
		{
			[Token(Token = "0x6000249")]
			[Address(RVA = "0x1BE8B80", Offset = "0x1BE4B80", Length = "0x8")]
			get;
		} = null;

		[Token(Token = "0x17000033")]
		[field: Token(Token = "0x400014B")]
		[field: FieldOffset(Offset = "0x10")]
		public string DynamicLibraryExtension
		{
			[Token(Token = "0x600024A")]
			[Address(RVA = "0x1BE8B88", Offset = "0x1BE4B88", Length = "0x8")]
			get;
		} = null;

		[Token(Token = "0x17000034")]
		[field: Token(Token = "0x400014C")]
		[field: FieldOffset(Offset = "0x18")]
		public string PlatformIconLabel
		{
			[Token(Token = "0x600024B")]
			[Address(RVA = "0x1BE8B90", Offset = "0x1BE4B90", Length = "0x8")]
			get;
		} = null;

		[Token(Token = "0x17000035")]
		[field: Token(Token = "0x400014D")]
		[field: FieldOffset(Offset = "0x20")]
		public Func<PlatformConfig> GetConfigFunction
		{
			[Token(Token = "0x600024C")]
			[Address(RVA = "0x1BE8B98", Offset = "0x1BE4B98", Length = "0x8")]
			get;
		} = null;

		[Token(Token = "0x17000036")]
		[field: Token(Token = "0x400014E")]
		[field: FieldOffset(Offset = "0x28")]
		public Type ConfigType
		{
			[Token(Token = "0x600024D")]
			[Address(RVA = "0x1BE8BA0", Offset = "0x1BE4BA0", Length = "0x8")]
			get;
		} = null;

		[Token(Token = "0x600024E")]
		[Address(RVA = "0x1BE8BA8", Offset = "0x1BE4BA8", Length = "0x94")]
		private PlatformInfo(Func<PlatformConfig> getConfigFunction, Type configType, string fullName, string configFileName, string dynamicLibraryExtension, string platformIconLabel)
		{
		}

		[Token(Token = "0x600024F")]
		[Address(RVA = "0x20836E0", Offset = "0x207F6E0", Length = "0xE0")]
		public static PlatformInfo Create<T>(string fullName, string configFileName, string dynamicLibraryExtension, string platformIconLabel)
		{
			return default;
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
			return null;
		}
	}

	[Token(Token = "0x17000030")]
	public static Platform CurrentPlatform
	{
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x1BE7B28", Offset = "0x1BE3B28", Length = "0x58")]
		get
		{
			return Platform.Unknown;
		}
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x1BE7B80", Offset = "0x1BE3B80", Length = "0x138")]
		set
		{
		}
	}

	[Token(Token = "0x600023B")]
	[Address(RVA = "0x1BE79E8", Offset = "0x1BE39E8", Length = "0x140")]
	public static bool TryGetConfig(Platform platform, out PlatformConfig platformConfig)
	{
		platformConfig = null;
		return false;
	}

	[Token(Token = "0x600023E")]
	[Address(RVA = "0x1BE7DE4", Offset = "0x1BE3DE4", Length = "0x598")]
	private static void InitializePlatformConfigs()
	{
	}

	[Token(Token = "0x600023F")]
	[Address(RVA = "0x1BE837C", Offset = "0x1BE437C", Length = "0x35C")]
	static PlatformManager()
	{
	}

	[Token(Token = "0x6000240")]
	[Address(RVA = "0x1BDFDD8", Offset = "0x1BDBDD8", Length = "0x284")]
	public static PlatformConfig GetPlatformConfig()
	{
		return null;
	}

	[Token(Token = "0x6000241")]
	[Address(RVA = "0x1BE86D8", Offset = "0x1BE46D8", Length = "0xE4")]
	public static bool TryGetPlatform(RuntimePlatform runtimePlatform, out Platform platform)
	{
		platform = default;
		return false;
	}

	[Token(Token = "0x6000242")]
	[Address(RVA = "0x1BE87BC", Offset = "0x1BE47BC", Length = "0xE4")]
	public static string GetDynamicLibraryExtension(Platform platform)
	{
		return null;
	}

	[Token(Token = "0x6000243")]
	[Address(RVA = "0x1BE88A0", Offset = "0x1BE48A0", Length = "0x88")]
	public static string GetConfigFilePath()
	{
		return null;
	}

	[Token(Token = "0x6000244")]
	[Address(RVA = "0x1BE8928", Offset = "0x1BE4928", Length = "0x12C")]
	public static string GetConfigFilePath(Platform platform)
	{
		return null;
	}

	[Token(Token = "0x6000245")]
	[Address(RVA = "0x1BE8A54", Offset = "0x1BE4A54", Length = "0x124")]
	public static bool TryGetConfigFilePath(Platform platform, out string configFilePath)
	{
		configFilePath = null;
		return false;
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1BD91C0", Offset = "0x1BD51C0", Length = "0xE4")]
	public static string GetConfigFileName(Platform platform)
	{
		return null;
	}

	[Token(Token = "0x6000247")]
	[Address(RVA = "0x1BE7CB8", Offset = "0x1BE3CB8", Length = "0x12C")]
	public static string GetFullName(Platform platform)
	{
		return null;
	}
}
