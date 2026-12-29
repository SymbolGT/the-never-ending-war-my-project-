using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Unity.IL2CPP.Metadata;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000034")]
internal class ListOfStringsToPlatformFlags : ListOfStringsToEnumConverter<WrappedPlatformFlags>
{
	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x1BD8CE4", Offset = "0x1BD4CE4", Length = "0x218")]
	protected unsafe override WrappedPlatformFlags FromStringArray(JArray array)
	{
		// not recovered: Unmanaged memory load: [3CE1258]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1260]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1268]
		object obj3 = 0;
		Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary = new Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		object obj4 = obj2;
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v90 @ X0_v8+98]
		object obj6 = 0;
		Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>.Enumerator enumerator2 = default;
		object obj8 = default;
		object obj9 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (obj6 != null)
		{
			// not recovered: Unmanaged memory load: [3CE1270]
			object obj7 = 0;
			Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>.Enumerator enumerator = ((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppUInt64Enum>)obj6).GetEnumerator();
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum value = default;
			while (enumerator2.MoveNext())
			{
				if (dictionary != null)
				{
					dictionary[null] = value;
					continue;
				}
				goto IL_0121;
			}
			// not recovered: Method not found @27AFA94
			obj8 = 0;
			obj9 = 0;
			ex = (NullReferenceException)(&enumerator2);
			obj4 = 0;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00c8;
		}
		goto IL_0153;
		IL_0153:
		ex2 = new NullReferenceException();
		goto IL_0161;
		IL_0161:
		// not recovered: Method not found @186C100
		object obj10;
		OutOfMemoryException ex3;
		if ((nint)obj4 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
			obj10 = obj9;
		}
		else
		{
			bool flag = (nint)obj4 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag)
			{
				goto IL_02bf;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj10 = obj11;
			// not recovered: Method not found @3AE3D80
			obj9 = obj11;
		}
		// not recovered: Method not found @27AFA94
		bool flag2 = obj10 == null;
		obj4 = 0;
		ex2 = ex;
		if (flag2)
		{
			goto IL_00c8;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj4 = 0;
		ex3 = ex5;
		goto IL_02bf;
		IL_00c8:
		bool flag3 = obj8 == null;
		object obj12 = !flag3;
		if (obj12 == null)
		{
			if (this != null)
			{
				return (WrappedPlatformFlags)FromStringArrayWithCustomMapping(array, (IDictionary<string, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)dictionary);
			}
			goto IL_0153;
		}
		goto IL_0161;
		IL_02bf:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		WrappedPlatformFlags result = default;
		return result;
		IL_0121:
		NullReferenceException ex6 = new NullReferenceException();
		obj8 = 0;
		obj9 = 0;
		ex = (NullReferenceException)(&enumerator2);
		obj4 = 0;
		goto IL_0153;
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x1BD8F00", Offset = "0x1BD4F00", Length = "0x48")]
	public ListOfStringsToPlatformFlags()
	{
		((ListOfStringsToEnumConverter<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)this)._002Ector();
	}
}
