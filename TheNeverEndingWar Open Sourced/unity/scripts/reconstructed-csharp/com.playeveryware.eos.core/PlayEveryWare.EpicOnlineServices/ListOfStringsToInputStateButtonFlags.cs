using System;
using System.Collections.Generic;
using Epic.OnlineServices.UI;
using Newtonsoft.Json.Linq;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000032")]
internal class ListOfStringsToInputStateButtonFlags : ListOfStringsToEnumConverter<InputStateButtonFlags>
{
	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1BD8B38", Offset = "0x1BD4B38", Length = "0x5C")]
	protected override InputStateButtonFlags FromStringArray(JArray array)
	{
		if (this != null)
		{
			return (InputStateButtonFlags)FromStringArrayWithCustomMapping(array, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)null);
		}
		NullReferenceException ex = new NullReferenceException();
		return (InputStateButtonFlags)ex;
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1BD8B94", Offset = "0x1BD4B94", Length = "0x48")]
	public ListOfStringsToInputStateButtonFlags()
	{
		((ListOfStringsToEnumConverter<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)this)._002Ector();
	}
}
