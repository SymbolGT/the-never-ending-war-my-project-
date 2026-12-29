using System;
using System.Collections.Generic;
using Epic.OnlineServices.Auth;
using Newtonsoft.Json.Linq;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000033")]
internal class ListOfStringsToAuthScopeFlags : ListOfStringsToEnumConverter<AuthScopeFlags>
{
	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1BD8BDC", Offset = "0x1BD4BDC", Length = "0xC0")]
	protected override AuthScopeFlags FromStringArray(JArray array)
	{
		// not recovered: Unmanaged memory load: [3CE1240]
		object obj = 0;
		object obj2 = obj;
		if (this != null)
		{
			// not recovered: Unmanaged memory load: [v65 @ X0_v6+98]
			object customMappings = 0;
			return (AuthScopeFlags)FromStringArrayWithCustomMapping(array, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)customMappings);
		}
		NullReferenceException ex = new NullReferenceException();
		return (AuthScopeFlags)ex;
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x1BD8C9C", Offset = "0x1BD4C9C", Length = "0x48")]
	public ListOfStringsToAuthScopeFlags()
	{
		((ListOfStringsToEnumConverter<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)this)._002Ector();
	}
}
