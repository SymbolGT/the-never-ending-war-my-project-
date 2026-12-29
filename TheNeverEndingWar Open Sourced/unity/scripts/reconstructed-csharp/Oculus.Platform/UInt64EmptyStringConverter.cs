using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Token(Token = "0x200000E")]
public class UInt64EmptyStringConverter : JsonConverter<ulong>
{
	[Preserve]
	[Token(Token = "0x600002A")]
	[Address(RVA = "0x2F5FDB4", Offset = "0x2F5BDB4", Length = "0x8")]
	public UInt64EmptyStringConverter()
	{
		// not recovered: Method not found @29D8228
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x2F5FDBC", Offset = "0x2F5BDBC", Length = "0x28")]
	public override void WriteJson(JsonWriter writer, ulong value, JsonSerializer serializer)
	{
		nint num = (nint)writer;
		// not recovered: Unmanaged memory load: [v2 @ X9_v1 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+6D8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v2 @ X9_v1 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+6D0]
		object obj2 = 0;
		// not recovered: Indirect jump: v7 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x2F5FDE4", Offset = "0x2F5BDE4", Length = "0x218")]
	public override ulong ReadJson(JsonReader reader, Type objectType, ulong existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		JsonReader jsonReader = default;
		nint num = (nint)jsonReader;
		// not recovered: Indirect call: [v36 @ X8_v7 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
		nint num2 = (nint)jsonReader;
		object obj = default;
		ulong result;
		string message;
		if ((nint)obj == 9)
		{
			// not recovered: Indirect call: [v41 @ X8_v8 (Il2CppClass<Newtonsoft.Json.JsonReader>)+240] (should have been resolved before IL gen)
			string text = default;
			if (text != null)
			{
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj2 = 0;
				bool flag = text != obj2;
				JsonReader jsonReader2 = jsonReader;
				if (flag)
				{
					JsonReader jsonReader3 = jsonReader;
					throw new InvalidCastException();
				}
			}
			bool flag2 = string.IsNullOrEmpty(text);
			bool flag3 = !flag2;
			object obj3 = !flag3;
			result = 0uL;
			if (obj3 == null)
			{
				if (!ulong.TryParse(text, out var result2))
				{
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					string text2 = default;
					string text3 = default;
					message = text2 + text + text3;
					string text4 = text3;
					string text5 = text;
					goto IL_0276;
				}
				result = result2;
			}
		}
		else
		{
			// not recovered: Indirect call: [v41 @ X8_v8 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
			nint num3 = (nint)jsonReader;
			object obj4 = default;
			if ((nint)obj4 == 7)
			{
				// not recovered: Indirect call: [v63 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonReader>)+240] (should have been resolved before IL gen)
				object value = default;
				return Convert.ToUInt64(value);
			}
			// not recovered: Unmanaged memory load: [v63 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonReader>)+238]
			JsonReader jsonReader3 = (JsonReader)0;
			// not recovered: Indirect call: [v63 @ X8_v10 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
			object obj5 = default;
			bool flag4 = (nint)obj5 != 11;
			JsonReader jsonReader2 = jsonReader;
			if (flag4)
			{
				// not recovered: Method not found @16023F8
				nint num4 = (nint)jsonReader2;
				// not recovered: Indirect call: [v186 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @1833988
				// not recovered: Method not found @18338E0
				string format = default;
				object obj6 = default;
				message = string.Format(format, obj6);
				string text4 = null;
				string text5 = (string)obj6;
				goto IL_0276;
			}
			result = 0uL;
		}
		return result;
		IL_0276:
		// not recovered: Method not found @18338E0
		JsonSerializationException ex = new JsonSerializationException(message);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (ulong)(long)ex2;
	}
}
