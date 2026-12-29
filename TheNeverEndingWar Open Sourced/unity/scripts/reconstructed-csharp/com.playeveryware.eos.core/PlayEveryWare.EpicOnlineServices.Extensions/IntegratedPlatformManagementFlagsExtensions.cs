using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.IntegratedPlatform;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices.Extensions;

[Token(Token = "0x200008D")]
public static class IntegratedPlatformManagementFlagsExtensions
{
	[Token(Token = "0x1700003A")]
	public static Dictionary<string, IntegratedPlatformManagementFlags> CustomMappings
	{
		[CompilerGenerated]
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x1BEA0A0", Offset = "0x1BE60A0", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1218]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Dictionary<string, IntegratedPlatformManagementFlags>)0;
		}
	}

	[Token(Token = "0x6000298")]
	[Address(RVA = "0x1BEA0F8", Offset = "0x1BE60F8", Length = "0x1A8")]
	public static string GetDescription(this IntegratedPlatformManagementFlags flags)
	{
		switch (flags)
		{
		case IntegratedPlatformManagementFlags.ApplicationManagedIdentityLogin:
			// not recovered: Unmanaged memory load: [3CE1BE8]
			return (string)0;
		case IntegratedPlatformManagementFlags.DisableSDKManagedSessions:
			// not recovered: Unmanaged memory load: [3CE1BE0]
			return (string)0;
		case IntegratedPlatformManagementFlags.LibraryManagedByApplication:
			// not recovered: Unmanaged memory load: [3CE1C00]
			return (string)0;
		case IntegratedPlatformManagementFlags.PreferIntegratedIdentity:
			// not recovered: Unmanaged memory load: [3CE1BF8]
			return (string)0;
		case IntegratedPlatformManagementFlags.PreferEOSIdentity:
			// not recovered: Unmanaged memory load: [3CE1C10]
			return (string)0;
		case IntegratedPlatformManagementFlags.LibraryManagedBySDK:
			// not recovered: Unmanaged memory load: [3CE1BD8]
			return (string)0;
		case IntegratedPlatformManagementFlags.DisablePresenceMirroring:
			// not recovered: Unmanaged memory load: [3CE1C08]
			return (string)0;
		case IntegratedPlatformManagementFlags.Disabled:
			// not recovered: Unmanaged memory load: [3CE1BF0]
			return (string)0;
		default:
		{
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
		}
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0x1BEA2A0", Offset = "0x1BE62A0", Length = "0xBC")]
	public static bool TryParse(IList<string> stringFlags, out IntegratedPlatformManagementFlags flags)
	{
		// not recovered: Unmanaged memory load: [3CE1218]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object customMappings = 0;
		return EnumUtility<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>.TryParse(stringFlags, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)customMappings, out System.Runtime.CompilerServices.Unsafe.As<IntegratedPlatformManagementFlags, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(ref flags), (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0);
	}

	[Token(Token = "0x600029A")]
	[Address(RVA = "0x1BEA35C", Offset = "0x1BE635C", Length = "0x3EC")]
	static IntegratedPlatformManagementFlagsExtensions()
	{
		// not recovered: Unmanaged memory load: [3CE1C30]
		object obj = 0;
		Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary = new Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		// not recovered: Unmanaged memory load: [3CE1CA0]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CE1C40]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1C70]
		object key2 = 0;
		// not recovered: Unmanaged memory load: [3CE1C90]
		object key3 = 0;
		// not recovered: Unmanaged memory load: [3CE1CE0]
		object key4 = 0;
		// not recovered: Unmanaged memory load: [3CE1C80]
		object key5 = 0;
		// not recovered: Unmanaged memory load: [3CE1CB8]
		object key6 = 0;
		// not recovered: Unmanaged memory load: [3CE1CD0]
		object key7 = 0;
		// not recovered: Unmanaged memory load: [3CE1CB0]
		object key8 = 0;
		// not recovered: Unmanaged memory load: [3CE1C98]
		object key9 = 0;
		// not recovered: Unmanaged memory load: [3CE1C78]
		object key10 = 0;
		dictionary.Add((System.__Canon)key, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1);
		dictionary.Add((System.__Canon)key2, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1);
		dictionary.Add((System.__Canon)key3, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2);
		dictionary.Add((System.__Canon)key4, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2);
		dictionary.Add((System.__Canon)key5, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)4);
		dictionary.Add((System.__Canon)key6, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)4);
		dictionary.Add((System.__Canon)key7, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)4);
		dictionary.Add((System.__Canon)key8, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)8);
		dictionary.Add((System.__Canon)key9, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)8);
		dictionary.Add((System.__Canon)key10, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)8);
		// not recovered: Unmanaged memory load: [3CE1C50]
		object key11 = 0;
		dictionary.Add((System.__Canon)key11, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)16);
		// not recovered: Unmanaged memory load: [3CE1C48]
		object key12 = 0;
		dictionary.Add((System.__Canon)key12, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)16);
		// not recovered: Unmanaged memory load: [3CE1CC8]
		object key13 = 0;
		dictionary.Add((System.__Canon)key13, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)16);
		// not recovered: Unmanaged memory load: [3CE1CA8]
		object key14 = 0;
		dictionary.Add((System.__Canon)key14, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		// not recovered: Unmanaged memory load: [3CE1C68]
		object key15 = 0;
		dictionary.Add((System.__Canon)key15, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		// not recovered: Unmanaged memory load: [3CE1CD8]
		object key16 = 0;
		dictionary.Add((System.__Canon)key16, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		// not recovered: Unmanaged memory load: [3CE1C88]
		object key17 = 0;
		dictionary.Add((System.__Canon)key17, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)64);
		// not recovered: Unmanaged memory load: [3CE1C58]
		object key18 = 0;
		dictionary.Add((System.__Canon)key18, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)64);
		// not recovered: Unmanaged memory load: [3CE1C60]
		object key19 = 0;
		dictionary.Add((System.__Canon)key19, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)64);
		// not recovered: Unmanaged memory load: [3CE1CC0]
		object key20 = 0;
		dictionary.Add((System.__Canon)key20, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)128);
		// not recovered: Unmanaged memory load: [3CE1218]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v288 @ X8_v25+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj3;
		// not recovered: Method not found @1833880
	}
}
