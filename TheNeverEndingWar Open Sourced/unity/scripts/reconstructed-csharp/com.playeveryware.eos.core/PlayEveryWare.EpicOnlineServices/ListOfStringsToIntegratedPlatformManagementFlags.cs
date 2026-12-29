using System;
using System.Collections.Generic;
using Epic.OnlineServices.IntegratedPlatform;
using Newtonsoft.Json.Linq;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000031")]
internal class ListOfStringsToIntegratedPlatformManagementFlags : ListOfStringsToEnumConverter<IntegratedPlatformManagementFlags>
{
	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x1BD8A30", Offset = "0x1BD4A30", Length = "0xC0")]
	protected override IntegratedPlatformManagementFlags FromStringArray(JArray array)
	{
		// not recovered: Unmanaged memory load: [3CE1218]
		object obj = 0;
		object obj2 = obj;
		if (this != null)
		{
			// not recovered: Unmanaged memory load: [v65 @ X0_v6+98]
			object customMappings = 0;
			return (IntegratedPlatformManagementFlags)FromStringArrayWithCustomMapping(array, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)customMappings);
		}
		NullReferenceException ex = new NullReferenceException();
		return (IntegratedPlatformManagementFlags)ex;
	}

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x1BD8AF0", Offset = "0x1BD4AF0", Length = "0x48")]
	public ListOfStringsToIntegratedPlatformManagementFlags()
	{
		((ListOfStringsToEnumConverter<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)this)._002Ector();
	}
}
