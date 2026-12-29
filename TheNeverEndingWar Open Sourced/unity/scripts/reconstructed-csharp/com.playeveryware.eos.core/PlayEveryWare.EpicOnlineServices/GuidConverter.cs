using System;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000030")]
public class GuidConverter : JsonConverter
{
	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1BD8714", Offset = "0x1BD4714", Length = "0xD0")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (value != null)
		{
			// not recovered: Unmanaged memory load: [3CE1080]
			object obj = 0;
			if (value == obj)
			{
				goto IL_0063;
			}
		}
		nint num = (nint)writer;
		// not recovered: Unmanaged memory load: [v80 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+658]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v80 @ X8_v5 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+650]
		object obj3 = 0;
		// not recovered: Indirect jump: v87 @ X2_v2 (should have been resolved before IL gen)
		goto IL_0063;
		IL_0063:
		// not recovered: Unmanaged memory load: [3CD75F8]
		object obj4 = 0;
		Guid guid = default;
		string text = guid.ToString((string)obj4);
		string text2 = text.ToLowerInvariant();
		nint num2 = (nint)writer;
		// not recovered: Indirect call: [v131 @ X8_v11 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+690] (should have been resolved before IL gen)
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x1BD87E4", Offset = "0x1BD47E4", Length = "0x1B8")]
	public unsafe override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		if (reader != null)
		{
			nint num = (nint)reader;
			// not recovered: Indirect call: [v43 @ X8_v3 (Il2CppClass<Newtonsoft.Json.JsonReader>)+240] (should have been resolved before IL gen)
			object obj = default;
			string text;
			if (obj != null)
			{
				object obj2 = obj;
				// not recovered: Indirect call: [v50 @ X8_v25+160] (should have been resolved before IL gen)
				string text2 = default;
				text = text2;
			}
			else
			{
				text = null;
			}
			Guid guid = default;
			if (string.IsNullOrEmpty(text))
			{
				// not recovered: Unmanaged memory load: [3CE1208]
				object obj3 = 0;
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj3);
				Guid? guid2 = default;
				if (objectType == typeFromHandle)
				{
					guid = (Guid)0;
					object obj4 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE1080]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v177 @ X8_v22+98]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v178 @ X8_v23+8]
					object obj4 = 0;
					guid2 = (Guid)obj7;
					guid2 = (Guid?)(object)0;
					object obj8 = null;
					guid = (Guid)0;
				}
				// not recovered: Unmanaged memory load: [3CE1200]
				object obj9 = 0;
				object obj10 = obj9;
				Guid guid3 = guid;
				object obj11 = (object)(&guid2);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD75F8]
				object format = 0;
				object obj15 = default;
				if (Guid.TryParseExact(text, (string)format, out var result))
				{
					// not recovered: Unmanaged memory load: [3CE1080]
					object obj12 = 0;
					object obj10 = obj12;
					object obj4 = (object)(&result);
				}
				else
				{
					bool flag = Guid.TryParse(text, out result);
					// not recovered: Unmanaged memory load: [3CE1080]
					object obj13 = 0;
					object obj10 = obj13;
					bool flag2 = !flag;
					object obj14 = !flag2;
					object obj4 = 0;
					if (obj14 == null)
					{
						// not recovered: Unmanaged memory load: [v195 @ X0_v8+98]
						obj15 = 0;
						obj4 = 0;
					}
				}
				Guid guid3 = (Guid)obj15;
				object obj8 = null;
				object obj11 = (object)(&guid);
			}
			// not recovered: Method not found @1833988
			object result2 = default;
			return result2;
		}
		return new NullReferenceException();
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x1BD899C", Offset = "0x1BD499C", Length = "0x8C")]
	public override bool CanConvert(Type objectType)
	{
		// not recovered: Unmanaged memory load: [3CE1210]
		object obj = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
		if (objectType == typeFromHandle)
		{
			return true;
		}
		// not recovered: Unmanaged memory load: [3CE1208]
		object obj2 = 0;
		Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj2);
		return objectType == typeFromHandle2;
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x1BD8A28", Offset = "0x1BD4A28", Length = "0x8")]
	public GuidConverter()
	{
	}
}
