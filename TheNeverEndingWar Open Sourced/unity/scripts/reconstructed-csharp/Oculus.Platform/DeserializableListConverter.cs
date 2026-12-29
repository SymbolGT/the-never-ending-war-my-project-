using System;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

[Token(Token = "0x2000009")]
public class DeserializableListConverter : JsonConverter
{
	[Preserve]
	[Token(Token = "0x6000017")]
	[Address(RVA = "0x2F5F224", Offset = "0x2F5B224", Length = "0x8")]
	public DeserializableListConverter()
	{
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x2F5F22C", Offset = "0x2F5B22C", Length = "0xEC")]
	public override bool CanConvert(Type objectType)
	{
		// not recovered: Unmanaged memory load: [3CE8E18]
		object obj = 0;
		Type type = objectType;
		object obj2 = 0;
		Type type2 = objectType;
		object obj4 = default;
		Type type3 = default;
		Type type4 = default;
		while (true)
		{
			bool flag = type2 != null;
			if (flag)
			{
				if ((object)type2 == null)
				{
					break;
				}
				nint num = (nint)type2;
				// not recovered: Indirect call: [v105 @ X8_v3 (Il2CppClass<System.Type>)+3C0] (should have been resolved before IL gen)
				object obj3 = obj4 & 1;
				bool flag2 = obj3 == null;
				object obj5 = 0;
				if (!flag2)
				{
					nint num2 = (nint)type2;
					// not recovered: Indirect call: [v126 @ X8_v6 (Il2CppClass<System.Type>)+440] (should have been resolved before IL gen)
					Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
					bool flag3 = type3 == typeFromHandle;
					bool flag4 = !flag3;
					object obj6 = !flag4;
					obj5 = 0;
					if (obj6 != null)
					{
						goto IL_0162;
					}
				}
				nint num3 = (nint)type2;
				// not recovered: Indirect call: [v37 @ X8_v5 (Il2CppClass<System.Type>)+860] (should have been resolved before IL gen)
				bool flag5 = obj2 == null;
				object obj7 = !flag5;
				type2 = type4;
				if (obj7 == null)
				{
					type = type4;
					obj2 = 1;
					type2 = type;
				}
				continue;
			}
			goto IL_0162;
			IL_0162:
			return flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x2F5F318", Offset = "0x2F5B318", Length = "0x434")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JToken jToken = JToken.Load(reader);
		object obj = Activator.CreateInstance(objectType);
		if ((object)objectType != null)
		{
			// not recovered: Unmanaged memory load: [3CE83A0]
			object name = 0;
			// not recovered: Unmanaged memory load: [3D24200]
			object name2 = 0;
			// not recovered: Unmanaged memory load: [3D261A8]
			object name3 = 0;
			PropertyInfo property = objectType.GetProperty((string)name);
			PropertyInfo property2 = objectType.GetProperty((string)name2);
			PropertyInfo property3 = objectType.GetProperty((string)name3);
			if (jToken != null)
			{
				nint num = (nint)jToken;
				// not recovered: Indirect call: [v176 @ X8_v7 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
				object obj2 = default;
				if ((nint)obj2 != 2)
				{
					nint num2 = (nint)jToken;
					// not recovered: Indirect call: [v268 @ X8_v9 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
					object obj3 = default;
					if ((nint)obj3 == 1)
					{
						// not recovered: Unmanaged memory load: [3CE7D60]
						object obj4 = 0;
						nint num3 = (nint)jToken;
						// not recovered: Indirect call: [v289 @ X9_v5 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+240] (should have been resolved before IL gen)
						// not recovered: Unmanaged memory load: [3D2F920]
						object obj5 = 0;
						nint num4 = (nint)jToken;
						// not recovered: Indirect call: [v297 @ X9_v6 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+240] (should have been resolved before IL gen)
						// not recovered: Unmanaged memory load: [3D30DB0]
						object obj6 = 0;
						nint num5 = (nint)jToken;
						// not recovered: Indirect call: [v135 @ X9_v7 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+240] (should have been resolved before IL gen)
						bool flag = property != null;
						JToken jToken2 = default;
						if (jToken2 != null && flag)
						{
							if ((object)property == null)
							{
								goto IL_0588;
							}
							nint num6 = (nint)property;
							// not recovered: Indirect call: [v370 @ X8_v30 (Il2CppClass<System.Reflection.PropertyInfo>)+240] (should have been resolved before IL gen)
							Type objectType2 = default;
							object value = jToken2.ToObject(objectType2, serializer);
							property.SetValue(obj, value);
							object obj7 = null;
						}
						bool flag2 = property2 != null;
						object obj8 = default;
						if (obj8 != null && flag2)
						{
							// not recovered: Unmanaged memory load: [3D0A550]
							object obj9 = 0;
							// not recovered: Method not found @1F13E84
							if ((object)property2 == null)
							{
								goto IL_0588;
							}
							object value2 = default;
							property2.SetValue(obj, value2);
							object obj7 = null;
						}
						bool flag3 = property3 != null;
						object obj10 = default;
						if (obj10 != null && flag3)
						{
							// not recovered: Unmanaged memory load: [3D0A558]
							object obj11 = 0;
							// not recovered: Method not found @1F13E84
							if ((object)property3 == null)
							{
								goto IL_0588;
							}
							object obj12 = default;
							property3.SetValue(obj, obj12);
							object obj7 = null;
							object obj13 = obj12;
						}
						else
						{
							bool flag4 = obj10 == null;
							object obj13 = null;
							if (flag4)
							{
								goto IL_059b;
							}
						}
						// not recovered: Unmanaged memory load: [3CF2B90]
						object obj14 = 0;
						// not recovered: Method not found @1833984
						object obj15 = default;
						if (obj15 != null)
						{
							object obj16 = obj15;
							// not recovered: Unmanaged memory load: [v416 @ X8_v22+126]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v416 @ X8_v22+126]
							if ((nint)0 == 0)
							{
								goto IL_0559;
							}
							// not recovered: Unmanaged memory load: [v416 @ X8_v22+90]
							object obj18 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v449 @ X10_v6-8]
								if (0 == (nint)obj14)
								{
									break;
								}
								obj17--;
								obj18 += 16;
								if ((nint)obj17 != 1)
								{
									continue;
								}
								goto IL_0559;
							}
							object obj19 = obj16 + obj18;
							object obj20 = obj19 + 304;
							goto IL_05c4;
						}
					}
					goto IL_059b;
				}
				if ((object)property != null)
				{
					nint num7 = (nint)property;
					// not recovered: Indirect call: [v277 @ X8_v31 (Il2CppClass<System.Reflection.PropertyInfo>)+240] (should have been resolved before IL gen)
					Type objectType3 = default;
					object value3 = jToken.ToObject(objectType3, serializer);
					property.SetValue(obj, value3);
					// not recovered: Unmanaged memory load: [3CE7D98]
					object obj21 = 0;
					object value4 = new object();
					if ((object)property2 != null)
					{
						property2.SetValue(obj, value4);
						// not recovered: Unmanaged memory load: [3CE7DA0]
						object obj22 = 0;
						object value5 = new object();
						if ((object)property3 != null)
						{
							property3.SetValue(obj, value5);
							goto IL_059b;
						}
					}
				}
			}
		}
		goto IL_0588;
		IL_059b:
		return obj;
		IL_05c4:
		// not recovered: Indirect call: [v474 @ X0_v39] (should have been resolved before IL gen)
		goto IL_059b;
		IL_0559:
		// not recovered: Method not found @186D9C8
		goto IL_05c4;
		IL_0588:
		return new NullReferenceException();
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x2F5F75C", Offset = "0x2F5B75C", Length = "0x204")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		// not recovered: Method not found @1833738
		// not recovered: Unmanaged memory load: [3CE83A0]
		object name = 0;
		// not recovered: Unmanaged memory load: [3D24200]
		object name2 = 0;
		// not recovered: Unmanaged memory load: [3D261A8]
		object name3 = 0;
		Type type = default;
		PropertyInfo property = type.GetProperty((string)name);
		PropertyInfo property2 = type.GetProperty((string)name2);
		PropertyInfo property3 = type.GetProperty((string)name3);
		object value2 = property.GetValue(value);
		object value3 = property2.GetValue(value);
		object value4 = property3.GetValue(value);
		nint num = (nint)writer;
		// not recovered: Unmanaged memory load: [3CE7D60]
		object obj = 0;
		// not recovered: Indirect call: [v154 @ X8_v6 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+570] (should have been resolved before IL gen)
		nint num2 = (nint)writer;
		// not recovered: Indirect call: [v92 @ X8_v7 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+5D0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3D2F920]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3D30DB0]
		object obj3 = 0;
		serializer.Serialize(writer, value2);
		nint num3 = (nint)writer;
		// not recovered: Indirect call: [v169 @ X8_v8 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+5D0] (should have been resolved before IL gen)
		serializer.Serialize(writer, value3);
		nint num4 = (nint)writer;
		// not recovered: Indirect call: [v179 @ X8_v9 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+5D0] (should have been resolved before IL gen)
		serializer.Serialize(writer, value4);
		nint num5 = (nint)writer;
		// not recovered: Unmanaged memory load: [v134 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+588]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v134 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+580]
		object obj5 = 0;
		// not recovered: Indirect jump: v123 @ X2_v14 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}
}
