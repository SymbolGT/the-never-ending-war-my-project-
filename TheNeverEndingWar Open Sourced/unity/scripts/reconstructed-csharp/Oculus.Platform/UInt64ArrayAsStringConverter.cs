using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

[Token(Token = "0x200000D")]
public class UInt64ArrayAsStringConverter : JsonConverter
{
	[Preserve]
	[Token(Token = "0x6000026")]
	[Address(RVA = "0x2F5FA90", Offset = "0x2F5BA90", Length = "0x8")]
	public UInt64ArrayAsStringConverter()
	{
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x2F5FA98", Offset = "0x2F5BA98", Length = "0x54")]
	public override bool CanConvert(Type objectType)
	{
		// not recovered: Unmanaged memory load: [3CE8880]
		object obj = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
		return objectType == typeFromHandle;
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x2F5FAEC", Offset = "0x2F5BAEC", Length = "0x19C")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		object result;
		if (reader != null)
		{
			nint num = (nint)reader;
			// not recovered: Indirect call: [v44 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
			object obj = default;
			if ((nint)obj == 11)
			{
				result = null;
				goto IL_0259;
			}
			JArray jArray = JArray.Load(reader);
			if (jArray != null)
			{
				int count = jArray.Count;
				// not recovered: Unmanaged memory load: [3CD7EB0]
				object obj2 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				int count2 = jArray.Count;
				bool flag = count2 < 1;
				object obj3 = default;
				result = obj3;
				if (flag)
				{
					goto IL_0259;
				}
				int num2 = 0;
				object obj4 = default;
				string s = default;
				object obj6 = default;
				while (true)
				{
					JToken jToken = jArray[num2];
					if (jToken == null)
					{
						break;
					}
					nint num3 = (nint)jToken;
					// not recovered: Indirect call: [v142 @ X8_v11 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
					JToken jToken2 = jArray[num2];
					if ((nint)obj4 == 8)
					{
						if (jToken2 == null)
						{
							break;
						}
						nint num4 = (nint)jToken2;
						// not recovered: Indirect call: [v143 @ X8_v17 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+160] (should have been resolved before IL gen)
						ulong num5 = ulong.Parse(s);
						bool flag2 = obj3 == null;
						object obj5 = !flag2;
						if (obj5 == null)
						{
							break;
						}
					}
					else
					{
						if (jToken2 == null)
						{
							break;
						}
						nint num6 = (nint)jToken2;
						// not recovered: Indirect call: [v144 @ X8_v16 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
						if ((nint)obj6 != 6)
						{
							goto IL_0297;
						}
						JToken value = jArray[num2];
						ulong num5 = value.Value<ulong>();
						if (obj3 == null)
						{
							break;
						}
					}
					int num7 = num2;
					// not recovered: Unmanaged memory load: [v270 @ X0_v14 (System.Object)+18]
					bool flag3 = (nint)num7 < (nint)0;
					object obj7 = !flag3;
					if (obj7 != null)
					{
						goto IL_026c;
					}
					object obj8 = obj3 + num2;
					goto IL_0297;
					IL_0297:
					num2++;
					int count3 = jArray.Count;
					bool flag4 = num2 < count3;
					result = obj3;
					if (flag4)
					{
						continue;
					}
					goto IL_0259;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_026c;
		IL_026c:
		return new IndexOutOfRangeException();
		IL_0259:
		return result;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x2F5FC88", Offset = "0x2F5BC88", Length = "0x12C")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		object obj = default;
		if (obj != null)
		{
			nint num = (nint)writer;
			// not recovered: Unmanaged memory load: [3CD7EB0]
			object obj2 = 0;
			// not recovered: Indirect call: [v43 @ X8_v6 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+590] (should have been resolved before IL gen)
			// not recovered: Method not found @1833984
			object obj3 = default;
			if (obj3 == null)
			{
				throw new InvalidCastException();
			}
			// not recovered: Unmanaged memory load: [v53 @ X0_v11+18]
			if ((nint)0 < (nint)1)
			{
				goto IL_0107;
			}
			// not recovered: Unmanaged memory load: [v53 @ X0_v11+18]
			object obj4 = 0 & 0xFFFFFFFFL;
			ulong num2 = 0uL;
			object obj5 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
				object obj6 = !flag;
				if (obj6 != null)
				{
					break;
				}
				string text = num2.ToString();
				nint num3 = (nint)writer;
				// not recovered: Indirect call: [v226 @ X8_v13 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+690] (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [v53 @ X0_v11+18]
				obj4 = 0;
				obj5++;
				object obj7 = obj5;
				// not recovered: Unmanaged memory load: [v53 @ X0_v11+18]
				if ((nint)obj7 < 0)
				{
					continue;
				}
				goto IL_0107;
			}
		}
		else
		{
			nint num4 = (nint)writer;
			// not recovered: Unmanaged memory load: [v103 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+658]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v103 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+650]
			object obj9 = 0;
			// not recovered: Indirect jump: v110 @ X2_v3 (should have been resolved before IL gen)
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0107:
		nint num5 = (nint)writer;
		// not recovered: Indirect call: [v168 @ X8_v9 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+5A0] (should have been resolved before IL gen)
	}
}
