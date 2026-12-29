using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009B")]
public static class JsonUtility
{
	[Token(Token = "0x400017E")]
	private static readonly JsonSerializerSettings s_serializerSettings;

	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x1F17A18", Offset = "0x1F13A18", Length = "0x260")]
	private unsafe static bool TryFromJson<T>(string json, out T obj)
	{
		// not recovered: Unmanaged memory load: [3CE1100]
		object obj2 = 0;
		ref T reference = ref *(T*)null;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X0_v3+98]
		object settings = 0;
		System.__Canon _Canon = JsonConvert.DeserializeObject<System.__Canon>(json, (JsonSerializerSettings?)settings);
		reference = ref *(T*)_Canon;
		T val = JsonConvert.DeserializeObject<T>((string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj), (JsonSerializerSettings?)(object)_Canon);
		return true;
	}

	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x1BEC814", Offset = "0x1BE8814", Length = "0xA0")]
	public static string ToJson(object obj, bool pretty = false)
	{
		// not recovered: Unmanaged memory load: [3CE1100]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X0_v3+98]
		object settings = 0;
		return JsonConvert.SerializeObject(obj, pretty ? Formatting.Indented : Formatting.None, (JsonSerializerSettings?)settings);
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x1F16EB4", Offset = "0x1F12EB4", Length = "0x74")]
	public static T FromJson<T>(string json)
	{
		bool flag = TryFromJson<T>(json, out var obj);
		return obj;
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x1F172F8", Offset = "0x1F132F8", Length = "0x100")]
	public unsafe static T FromJsonFile<T>(string filepath)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v21 @ X2+38]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v21 @ X2+38]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [v21 @ X2+38]
			obj3 = 0;
			// not recovered: Unmanaged memory load: [v21 @ X2+38]
			bool flag2 = (nint)0 == 0;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				throw new ArgumentNullException();
			}
		}
		// not recovered: Unmanaged memory load: [v50 @ X8_v3+8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+F4]
		object obj7 = (nint)0 + (nint)15;
		object obj8 = obj7 & 0x1FFFFFFF0L;
		object obj10 = default;
		object obj9 = (ref *(byte*)(&obj10)) - (ref *(byte*)obj8);
		string text = FileSystemUtility.ReadAllText(filepath);
		// not recovered: Unmanaged memory load: [v21 @ X2+38]
		object obj11 = 0;
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 24));
		object obj13 = obj11;
		// not recovered: Indirect call: [v80 @ X1_v2+10] (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3D60
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		T result = default;
		if (num == 0)
		{
			return result;
		}
		// not recovered: Method not found @3AE3E30
		T result2 = default;
		return result2;
	}

	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x1F173F8", Offset = "0x1F133F8", Length = "0x288")]
	public static void FromJsonOverwrite<T>(string json, T obj)
	{
		if (obj != (T)(object)0)
		{
			// not recovered: Unmanaged memory load: [3CE1100]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v56 @ X0_v68+98]
			object settings = 0;
			JsonConvert.PopulateObject(json, obj, (JsonSerializerSettings?)settings);
			return;
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		IntPtr intPtr = default;
		bool flag = intPtr != (IntPtr)1;
		object obj4 = 0;
		nint num = intPtr;
		ArgumentNullException ex3 = ex2;
		if (!flag)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj5 = 0;
			string[] array = default;
			nint num2 = (nint)array;
			object obj6 = num2;
			// not recovered: Method not found @1834088
			object obj8 = default;
			object obj7 = obj8 & 1;
			bool flag2 = obj7 == null;
			object obj9 = 0;
			string[] array2 = array;
			if (!flag2)
			{
				nint num3 = (nint)array;
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @18338E0
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array3 = default;
				bool flag3 = array3 == null;
				obj9 = 0;
				obj6 = 5;
				array2 = array;
				if (!flag3)
				{
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @15D4AC4
					Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
					bool flag4 = (object)typeFromHandle == null;
					object obj10 = default;
					obj9 = obj10;
					obj6 = 0;
					array2 = array3;
					if (!flag4)
					{
						nint num4 = (nint)typeFromHandle;
						// not recovered: Indirect call: [v219 @ X8_v12 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
						// not recovered: Method not found @15D4AC4
						// not recovered: Method not found @18338E0
						// not recovered: Method not found @15D4AC4
						bool flag5 = array == null;
						object obj11 = default;
						obj9 = obj11;
						obj6 = 2;
						array2 = array3;
						if (!flag5)
						{
							object obj12 = num3;
							// not recovered: Indirect call: [v241 @ X8_v13+180] (should have been resolved before IL gen)
							// not recovered: Method not found @15D4AC4
							// not recovered: Method not found @18338E0
							// not recovered: Method not found @15D4AC4
							string message = string.Concat(array3);
							// not recovered: Method not found @18338E0
							Debug.LogError(message);
							return;
						}
					}
				}
				throw new NullReferenceException();
			}
			// not recovered: Method not found @3AE3E10
			object obj13 = array2;
			num = 61776440;
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			obj4 = 0;
			ArgumentNullException ex4 = default;
			ex3 = ex4;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x1BEC8B4", Offset = "0x1BE88B4", Length = "0x1E8")]
	static JsonUtility()
	{
		// not recovered: Unmanaged memory load: [3CE1E78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1E80]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1E88]
		object obj3 = 0;
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		// not recovered: Unknown call target operand: "SzArrayNew"
		JsonConverter jsonConverter = new JsonConverter();
		object obj4 = default;
		bool flag = obj4 == null;
		VersionConverter versionConverter = null;
		NullReferenceException ex = default;
		if (!flag)
		{
			bool flag2 = jsonConverter == null;
			VersionConverter versionConverter2 = null;
			if (!flag2)
			{
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v128 @ X8_v18+40]
				versionConverter2 = (VersionConverter)0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v128 @ X8_v18+40]
				versionConverter = (VersionConverter)0;
				if (flag3)
				{
					goto IL_03cf;
				}
			}
			// not recovered: Unmanaged memory load: [v56 @ X0_v5+18]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CE1E90]
				object obj6 = 0;
				object obj7 = obj4 + 32;
				obj7 = jsonConverter;
				// not recovered: Method not found @1833880
				StringEnumConverter stringEnumConverter = new StringEnumConverter();
				bool flag4 = stringEnumConverter == null;
				versionConverter2 = null;
				if (!flag4)
				{
					object obj8 = obj4;
					// not recovered: Unmanaged memory load: [v162 @ X8_v17+40]
					versionConverter2 = (VersionConverter)0;
					// not recovered: Method not found @1833984
					bool flag5 = ex == null;
					// not recovered: Unmanaged memory load: [v162 @ X8_v17+40]
					versionConverter = (VersionConverter)0;
					if (flag5)
					{
						goto IL_03cf;
					}
				}
				// not recovered: Unmanaged memory load: [v56 @ X0_v5+18]
				object obj9 = 0 & 0xFFFFFFFEL;
				if (obj9 != null)
				{
					// not recovered: Unmanaged memory load: [3CE1E98]
					object obj10 = 0;
					object obj11 = obj4 + 40;
					obj11 = stringEnumConverter;
					// not recovered: Method not found @1833880
					VersionConverter versionConverter3 = new VersionConverter();
					bool flag6 = versionConverter3 == null;
					versionConverter2 = null;
					if (!flag6)
					{
						object obj12 = obj4;
						// not recovered: Unmanaged memory load: [v163 @ X8_v16+40]
						versionConverter2 = (VersionConverter)0;
						// not recovered: Method not found @1833984
						bool flag7 = ex == null;
						// not recovered: Unmanaged memory load: [v163 @ X8_v16+40]
						versionConverter = (VersionConverter)0;
						if (flag7)
						{
							goto IL_03cf;
						}
					}
					// not recovered: Unmanaged memory load: [v56 @ X0_v5+18]
					bool flag8 = (nint)0 < (nint)2;
					object obj13 = !flag8;
					// not recovered: Unmanaged memory load: [v56 @ X0_v5+18]
					object obj14 = -2;
					bool flag9 = obj14 == null;
					object obj15 = ~obj13;
					object obj16 = obj15 | flag9;
					if (obj16 == null)
					{
						object obj17 = obj4 + 48;
						obj17 = versionConverter3;
						// not recovered: Method not found @1833880
						bool flag10 = jsonSerializerSettings == null;
						versionConverter = versionConverter3;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [3CE1100]
							object obj18 = 0;
							object obj19 = jsonSerializerSettings + 216;
							obj19 = obj4;
							// not recovered: Method not found @1833880
							object obj20 = obj18;
							// not recovered: Unmanaged memory load: [v238 @ X8_v13+98]
							object obj21 = 0;
							obj21 = jsonSerializerSettings;
							object obj22 = obj18;
							// not recovered: Method not found @1833880
							return;
						}
						goto IL_03c1;
					}
				}
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			versionConverter = versionConverter2;
		}
		goto IL_03c1;
		IL_03c1:
		ex = new NullReferenceException();
		goto IL_03cf;
		IL_03cf:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}
}
