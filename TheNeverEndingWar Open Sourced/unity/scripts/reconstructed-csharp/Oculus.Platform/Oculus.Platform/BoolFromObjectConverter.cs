using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Token(Token = "0x200007A")]
public class BoolFromObjectConverter : JsonConverter<bool>
{
	[Token(Token = "0x40000D5")]
	private const string DidUpdateField = "did_update";

	[Token(Token = "0x40000D6")]
	private const string UpdatedChallengeIdsField = "updated_challenge_ids";

	[Preserve]
	[Token(Token = "0x600017B")]
	[Address(RVA = "0x2F68D9C", Offset = "0x2F64D9C", Length = "0x8")]
	public BoolFromObjectConverter()
	{
		// not recovered: Method not found @29D8228
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x2F68DA4", Offset = "0x2F64DA4", Length = "0x1E0")]
	public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		bool flag = reader == null;
		JsonReader jsonReader = reader;
		JsonReader jsonReader2 = reader;
		if (!flag)
		{
			nint num = (nint)reader;
			// not recovered: Indirect call: [v38 @ X8_v8 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
			nint num2 = (nint)reader;
			object obj = default;
			if ((nint)obj == 10)
			{
				// not recovered: Unmanaged memory load: [v43 @ X8_v9 (Il2CppClass<Newtonsoft.Json.JsonReader>)+248]
				jsonReader = (JsonReader)0;
				// not recovered: Indirect call: [v43 @ X8_v9 (Il2CppClass<Newtonsoft.Json.JsonReader>)+240] (should have been resolved before IL gen)
				object obj2 = default;
				bool flag2 = obj2 == null;
				jsonReader2 = reader;
				if (flag2)
				{
					goto IL_01c9;
				}
				// not recovered: Unmanaged memory load: [3CDA688]
				object obj3 = 0;
				JsonReader jsonReader3 = (JsonReader)obj3;
				object obj4 = obj2;
				// not recovered: Unmanaged memory load: [v123 @ X8_v16+40]
				if (0 == (nint)jsonReader3._culture)
				{
					// not recovered: Unmanaged memory load: [v89 @ X0_v53+10]
					return false;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v43 @ X8_v9 (Il2CppClass<Newtonsoft.Json.JsonReader>)+238]
				jsonReader = (JsonReader)0;
				// not recovered: Indirect call: [v43 @ X8_v9 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
				object obj5 = default;
				bool flag3 = (nint)obj5 != 1;
				jsonReader2 = reader;
				JsonReader jsonReader3;
				if (!flag3)
				{
					JObject jObject = JObject.Load(reader);
					bool flag4 = IsLeaderboardUpdateStatusResponse(jObject);
					bool flag5 = !flag4;
					jsonReader3 = null;
					if (!flag5)
					{
						bool flag6 = jObject == null;
						jsonReader = null;
						jsonReader2 = (JsonReader)(object)jObject;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [3D2C5E0]
							object propertyName = 0;
							JToken jToken = jObject[(string)propertyName];
							// not recovered: Unmanaged memory load: [3D07ED0]
							object obj6 = 0;
							// not recovered: Method not found @1E88E98
							bool result = default;
							return result;
						}
						goto IL_01c9;
					}
					// not recovered: Method not found @18338E0
					string message = default;
					JsonSerializationException ex = new JsonSerializationException(message);
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					ArgumentNullException ex2 = new ArgumentNullException();
					return (byte)(int)ex2 != 0;
				}
				// not recovered: Method not found @16023F8
				nint num3 = (nint)jsonReader2;
				// not recovered: Indirect call: [v138 @ X8_v6 (Il2CppClass<Newtonsoft.Json.JsonReader>)+230] (should have been resolved before IL gen)
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @1833988
				// not recovered: Method not found @18338E0
				string format = default;
				object arg = default;
				string message2 = string.Format(format, arg);
				// not recovered: Method not found @18338E0
				JsonSerializationException ex3 = new JsonSerializationException(message2);
				// not recovered: Method not found @18338E0
				ArgumentNullException ex4 = new ArgumentNullException();
				JsonReader jsonReader4 = default;
				jsonReader3 = jsonReader4;
			}
			throw new InvalidCastException();
		}
		goto IL_01c9;
		IL_01c9:
		throw new NullReferenceException();
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x2F6903C", Offset = "0x2F6503C", Length = "0x28")]
	public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer)
	{
		nint num = (nint)writer;
		// not recovered: Unmanaged memory load: [v2 @ X9_v1 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+708]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v2 @ X9_v1 (Il2CppClass<Newtonsoft.Json.JsonWriter>)+700]
		object obj2 = 0;
		// not recovered: Indirect jump: v7 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x2F68F84", Offset = "0x2F64F84", Length = "0xB8")]
	private static bool IsLeaderboardUpdateStatusResponse(JObject jsonObject)
	{
		if (jsonObject != null)
		{
			// not recovered: Unmanaged memory load: [3D2C5E0]
			object propertyName = 0;
			if (jsonObject.ContainsKey((string)propertyName))
			{
				// not recovered: Unmanaged memory load: [3D31A50]
				object propertyName2 = 0;
				if (jsonObject.ContainsKey((string)propertyName2))
				{
					JToken jToken = jsonObject[(string)propertyName];
					if (jToken != null)
					{
						nint num = (nint)jToken;
						// not recovered: Indirect call: [v125 @ X8_v8 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
						object obj2 = default;
						object obj = obj2 - 9;
						return obj == null;
					}
					goto IL_00f9;
				}
			}
			return false;
		}
		goto IL_00f9;
		IL_00f9:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
