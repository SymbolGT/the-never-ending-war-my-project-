using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.Platform;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices.Extensions;

[Token(Token = "0x200008E")]
public static class PlatformFlagsExtensions
{
	[Token(Token = "0x1700003B")]
	public static Dictionary<string, PlatformFlags> CustomMappings
	{
		[CompilerGenerated]
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x1BEA748", Offset = "0x1BE6748", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1268]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Dictionary<string, PlatformFlags>)0;
		}
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0x1BEA7A0", Offset = "0x1BE67A0", Length = "0x208")]
	public static string GetDescription(this PlatformFlags platformFlags)
	{
		bool flag = (long)platformFlags < 32L;
		object obj = !flag;
		object obj2 = platformFlags - 32;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null)
		{
			switch (platformFlags)
			{
			case PlatformFlags.EnableOverlayDebugLogging:
				// not recovered: Unmanaged memory load: [3CE1D18]
				return (string)0;
			case PlatformFlags.ConsoleEnableOverlayAutomaticUnloading:
				// not recovered: Unmanaged memory load: [3CE1D20]
				return (string)0;
			case PlatformFlags.WindowsEnableOverlayOpengl:
				// not recovered: Unmanaged memory load: [3CE1CE8]
				return (string)0;
			}
			goto IL_02fb;
		}
		bool flag3 = (long)platformFlags < 8L;
		object obj5 = !flag3;
		object obj6 = platformFlags - 8;
		bool flag4 = obj6 == null;
		object obj7 = ~obj5;
		object obj8 = obj7 | flag4;
		if (obj8 != null)
		{
			if ((long)platformFlags > 2L)
			{
				if ((long)platformFlags > 4L)
				{
					if (platformFlags == PlatformFlags.Reserved1)
					{
						// not recovered: Unmanaged memory load: [3CE1D28]
						return (string)0;
					}
					object obj9 = platformFlags - 5;
					bool flag5 = (nint)obj9 < 3;
					object obj10 = !flag5;
					if (obj10 != null)
					{
						goto IL_00cf;
					}
				}
				else
				{
					if (platformFlags == PlatformFlags.DisableSocialOverlay)
					{
						// not recovered: Unmanaged memory load: [3CE1CF0]
						return (string)0;
					}
					if (platformFlags != (PlatformFlags.LoadingInEditor | PlatformFlags.DisableOverlay))
					{
						goto IL_00cf;
					}
				}
				goto IL_02fb;
			}
			switch (platformFlags)
			{
			case PlatformFlags.DisableOverlay:
				// not recovered: Unmanaged memory load: [3CE1D00]
				return (string)0;
			case PlatformFlags.None:
				// not recovered: Unmanaged memory load: [3CE1B38]
				return (string)0;
			case PlatformFlags.LoadingInEditor:
				// not recovered: Unmanaged memory load: [3CE1D10]
				return (string)0;
			}
		}
		goto IL_00cf;
		IL_00cf:
		switch (platformFlags)
		{
		case PlatformFlags.WindowsEnableOverlayD3D10:
			// not recovered: Unmanaged memory load: [3CE1D08]
			return (string)0;
		case PlatformFlags.WindowsEnableOverlayD3D9:
			// not recovered: Unmanaged memory load: [3CE1CF8]
			return (string)0;
		}
		goto IL_02fb;
		IL_02fb:
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @1833988
		// not recovered: Method not found @18338E0
		string paramName = default;
		object actualValue = default;
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException(paramName, actualValue, null);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		return (string)(object)new ArgumentNullException();
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0x1BEA9A8", Offset = "0x1BE69A8", Length = "0xBC")]
	public static bool TryParse(IList<string> stringFlags, out PlatformFlags result)
	{
		// not recovered: Unmanaged memory load: [3CE1268]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object customMappings = 0;
		return EnumUtility<Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>.TryParse(stringFlags, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>)customMappings, out System.Runtime.CompilerServices.Unsafe.As<PlatformFlags, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>(ref result), (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)0uL);
	}

	[Token(Token = "0x600029E")]
	[Address(RVA = "0x1BD8EFC", Offset = "0x1BD4EFC", Length = "0x4")]
	public static WrappedPlatformFlags Wrap(this PlatformFlags internalFlags)
	{
		return (WrappedPlatformFlags)internalFlags;
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0x1BEAA64", Offset = "0x1BE6A64", Length = "0x8")]
	public static PlatformFlags Unwrap(this WrappedPlatformFlags wrappedFlags)
	{
		return (PlatformFlags)wrappedFlags;
	}

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x1BEAA6C", Offset = "0x1BE6A6C", Length = "0x25C")]
	static PlatformFlagsExtensions()
	{
		// not recovered: Unmanaged memory load: [3CE1D48]
		object obj = 0;
		Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum> dictionary = new Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>();
		// not recovered: Unmanaged memory load: [3CE1D70]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CE1D58]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1DA0]
		object key2 = 0;
		// not recovered: Unmanaged memory load: [3CE1DA8]
		object key3 = 0;
		// not recovered: Unmanaged memory load: [3CE1D90]
		object key4 = 0;
		// not recovered: Unmanaged memory load: [3CE1D80]
		object key5 = 0;
		// not recovered: Unmanaged memory load: [3CE1D78]
		object key6 = 0;
		// not recovered: Unmanaged memory load: [3CE1D68]
		object key7 = 0;
		// not recovered: Unmanaged memory load: [3CE1D98]
		object key8 = 0;
		// not recovered: Unmanaged memory load: [3CE1D60]
		object key9 = 0;
		// not recovered: Unmanaged memory load: [3CE1268]
		object obj3 = 0;
		dictionary.Add((System.__Canon)key, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)0uL);
		dictionary.Add((System.__Canon)key2, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)1uL);
		dictionary.Add((System.__Canon)key3, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)2uL);
		dictionary.Add((System.__Canon)key4, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)4uL);
		dictionary.Add((System.__Canon)key5, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)16uL);
		dictionary.Add((System.__Canon)key6, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)32uL);
		dictionary.Add((System.__Canon)key7, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)64uL);
		dictionary.Add((System.__Canon)key8, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)128uL);
		dictionary.Add((System.__Canon)key9, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)8uL);
		// not recovered: Unmanaged memory load: [3CE1D88]
		object key10 = 0;
		dictionary.Add((System.__Canon)key10, (Unity.IL2CPP.Metadata.__Il2CppUInt64Enum)256uL);
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v196 @ X8_v7+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj3;
		// not recovered: Method not found @1833880
	}
}
