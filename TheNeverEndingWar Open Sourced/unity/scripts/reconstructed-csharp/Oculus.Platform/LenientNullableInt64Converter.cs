using System;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

[Token(Token = "0x2000008")]
internal class LenientNullableInt64Converter : JsonConverter
{
	[Preserve]
	[Token(Token = "0x6000013")]
	[Address(RVA = "0x2F5EF34", Offset = "0x2F5AF34", Length = "0x8")]
	public LenientNullableInt64Converter()
	{
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x2F5EF3C", Offset = "0x2F5AF3C", Length = "0x54")]
	public override bool CanConvert(Type objectType)
	{
		// not recovered: Unmanaged memory load: [3CE86B8]
		object obj = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
		return objectType == typeFromHandle;
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x2F5EF90", Offset = "0x2F5AF90", Length = "0x27C")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JToken jToken = JToken.Load(reader);
		object result = default;
		if (jToken != null)
		{
			nint num = (nint)jToken;
			// not recovered: Indirect call: [v61 @ X8_v9 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
			object obj = default;
			if ((nint)obj != 8)
			{
				if ((nint)obj != 7)
				{
					if ((nint)obj == 6)
					{
						long num2 = jToken.Value<long>();
						// not recovered: Unmanaged memory load: [3CD8310]
						object obj2 = 0;
						// not recovered: Method not found @1833988
					}
					else
					{
						result = null;
					}
				}
				else
				{
					double num3 = jToken.Value<double>();
					double num4 = Math.Truncate(num3);
					bool flag = num3 < -4.332462841530417E+18;
					result = null;
					if (!flag)
					{
						bool flag2 = num4 != num3;
						result = null;
						if (!flag2)
						{
							bool flag3 = !(num3 < 4.890909195324359E+18);
							result = null;
							if (!flag3)
							{
								// not recovered: Unmanaged memory load: [3CD8310]
								object obj3 = 0;
								object obj4 = obj3;
								Type type = default;
								IFormatProvider formatProvider = (IFormatProvider)type;
								long num5 = (long)num3;
								goto IL_031b;
							}
						}
					}
				}
			}
			else
			{
				System.__Canon s = jToken.Value<System.__Canon>();
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				bool flag4 = long.TryParse((string)(object)s, NumberStyles.AllowLeadingSign, invariantCulture, out var result2);
				bool flag5 = !flag4;
				result = null;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CD8310]
					object obj5 = 0;
					object obj4 = obj5;
					IFormatProvider formatProvider = invariantCulture;
					long num5 = result2;
					goto IL_031b;
				}
			}
			goto IL_0316;
		}
		NullReferenceException ex = new NullReferenceException();
		object obj6 = 0;
		NullReferenceException ex2 = ex;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		object result3 = default;
		return result3;
		IL_0316:
		return result;
		IL_031b:
		// not recovered: Method not found @1833988
		goto IL_0316;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x2F5F20C", Offset = "0x2F5B20C", Length = "0x18")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, value);
	}
}
