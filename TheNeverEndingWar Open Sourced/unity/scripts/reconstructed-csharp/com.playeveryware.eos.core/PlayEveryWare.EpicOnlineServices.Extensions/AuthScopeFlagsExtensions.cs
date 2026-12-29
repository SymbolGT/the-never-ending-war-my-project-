using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.Auth;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices.Extensions;

[Token(Token = "0x200008C")]
public static class AuthScopeFlagsExtensions
{
	[Token(Token = "0x17000039")]
	public static Dictionary<string, AuthScopeFlags> CustomMappings
	{
		[CompilerGenerated]
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x1BE9C2C", Offset = "0x1BE5C2C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1240]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Dictionary<string, AuthScopeFlags>)0;
		}
	}

	[Token(Token = "0x6000294")]
	[Address(RVA = "0x1BE9C84", Offset = "0x1BE5C84", Length = "0x184")]
	public static string GetDescription(this AuthScopeFlags flags)
	{
		switch (flags)
		{
		case AuthScopeFlags.FriendsManagement:
			// not recovered: Unmanaged memory load: [3CE1B30]
			return (string)0;
		case AuthScopeFlags.FriendsList:
			// not recovered: Unmanaged memory load: [3CE1B50]
			return (string)0;
		case AuthScopeFlags.Country:
			// not recovered: Unmanaged memory load: [3CE1B40]
			return (string)0;
		case AuthScopeFlags.BasicProfile:
			// not recovered: Unmanaged memory load: [3CE1B60]
			return (string)0;
		case AuthScopeFlags.NoFlags:
			// not recovered: Unmanaged memory load: [3CE1B38]
			return (string)0;
		case AuthScopeFlags.Presence:
			// not recovered: Unmanaged memory load: [3CE1B48]
			return (string)0;
		case AuthScopeFlags.Email:
			// not recovered: Unmanaged memory load: [3CE1B58]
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

	[Token(Token = "0x6000295")]
	[Address(RVA = "0x1BE9E08", Offset = "0x1BE5E08", Length = "0xBC")]
	public static bool TryParse(IList<string> stringFlags, out AuthScopeFlags result)
	{
		// not recovered: Unmanaged memory load: [3CE1240]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object customMappings = 0;
		return EnumUtility<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>.TryParse(stringFlags, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)customMappings, out System.Runtime.CompilerServices.Unsafe.As<AuthScopeFlags, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(ref result), (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0);
	}

	[Token(Token = "0x6000296")]
	[Address(RVA = "0x1BE9EC4", Offset = "0x1BE5EC4", Length = "0x1DC")]
	static AuthScopeFlagsExtensions()
	{
		// not recovered: Unmanaged memory load: [3CE1B88]
		object obj = 0;
		Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary = new Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		// not recovered: Unmanaged memory load: [3CE1BB0]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CE1B98]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1BB8]
		object key2 = 0;
		// not recovered: Unmanaged memory load: [3CE1BA0]
		object key3 = 0;
		// not recovered: Unmanaged memory load: [3CE1BC0]
		object key4 = 0;
		// not recovered: Unmanaged memory load: [3CE1BC8]
		object key5 = 0;
		// not recovered: Unmanaged memory load: [3CE1BA8]
		object key6 = 0;
		// not recovered: Unmanaged memory load: [3CE1BD0]
		object key7 = 0;
		// not recovered: Unmanaged memory load: [3CE1240]
		object obj3 = 0;
		dictionary.Add((System.__Canon)key, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0);
		dictionary.Add((System.__Canon)key2, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1);
		dictionary.Add((System.__Canon)key3, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2);
		dictionary.Add((System.__Canon)key4, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)4);
		dictionary.Add((System.__Canon)key5, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)8);
		dictionary.Add((System.__Canon)key6, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)16);
		dictionary.Add((System.__Canon)key7, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)32);
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v161 @ X8_v5+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj3;
		// not recovered: Method not found @1833880
	}
}
