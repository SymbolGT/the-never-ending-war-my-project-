using System;
using System.ComponentModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000036")]
public class StringToTypeConverter<T> : JsonConverter
{
	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _targetType;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x0")]
	private readonly Type _underlyingType;

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x2358FF0", Offset = "0x2354FF0", Length = "0x20")]
	public override bool CanConvert(Type objectType)
	{
		Type targetType = _targetType;
		if ((object)_targetType != null)
		{
			nint num = (nint)targetType;
			// not recovered: Indirect jump: [v3 @ X8_v1 (Il2CppClass<System.Type>)+2A0] (should have been resolved before IL gen)
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x23585C0", Offset = "0x23545C0", Length = "0x1BC")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JToken jToken = JToken.Load(reader);
		object result = default;
		if (jToken != null)
		{
			nint num = (nint)jToken;
			// not recovered: Indirect call: [v57 @ X8_v8 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
			object obj = default;
			if ((nint)obj == 10)
			{
				Type nullableType = default;
				Type underlyingType = Nullable.GetUnderlyingType(nullableType);
				bool flag = underlyingType != null;
				bool flag2 = !flag;
				object obj2 = !flag2;
				result = null;
				if (obj2 != null)
				{
					goto IL_00c3;
				}
			}
			nint num2 = 0;
			// not recovered: Method not found @235877C
			goto IL_00c3;
		}
		NullReferenceException ex = new NullReferenceException();
		object obj3 = 0;
		NullReferenceException ex2 = ex;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		object result2 = default;
		return result2;
		IL_00c3:
		return result;
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x235877C", Offset = "0x235477C", Length = "0x2BC")]
	private static object ConvertToken(JToken token, Type targetType)
	{
		System.__Canon _Canon = token.Value<System.__Canon>();
		bool flag = string.IsNullOrEmpty((string)(object)_Canon);
		bool flag2 = !flag;
		Type type = null;
		string text = (string)(object)_Canon;
		if (!flag2)
		{
			float num = default;
			string text2 = num.ToString();
			type = null;
			text = text2;
		}
		if (token != null)
		{
			nint num2 = (nint)token;
			// not recovered: Unmanaged memory load: [v69 @ X8_v6 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+228]
			type = (Type)0;
			// not recovered: Indirect call: [v69 @ X8_v6 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
			object obj2 = default;
			object obj = obj2 - 6;
			bool flag3 = (nint)obj < 2;
			object obj3 = !flag3;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				if ((nint)obj2 != 15)
				{
					if ((nint)obj2 == 8)
					{
						if ((object)targetType != null)
						{
							nint num3 = (nint)targetType;
							// not recovered: Indirect call: [v246 @ X8_v19 (Il2CppClass<System.Type>)+590] (should have been resolved before IL gen)
							object obj6 = default;
							object obj5 = obj6 & 1;
							if (obj5 != null)
							{
								return Enum.Parse(targetType, text);
							}
							// not recovered: Unmanaged memory load: [3CE1210]
							object obj7 = 0;
							Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj7);
							if (targetType == typeFromHandle)
							{
								Guid guid = Guid.Parse(text);
								nint num4 = unchecked((nint)null);
								goto IL_01d4;
							}
							TypeConverter converter = TypeDescriptor.GetConverter(targetType);
							bool flag4 = converter == null;
							nint num5 = unchecked((nint)null);
							type = null;
							if (!flag4)
							{
								return converter.ConvertFromInvariantString(text);
							}
						}
						goto IL_02b3;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE1210]
					object obj8 = 0;
					Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj8);
					bool flag5 = targetType == typeFromHandle2;
					bool flag6 = !flag5;
					nint num5 = unchecked((nint)null);
					type = typeFromHandle2;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [3CE7380]
						object obj9 = 0;
						// not recovered: Method not found @1F13D04
						nint num4 = unchecked((nint)null);
						goto IL_01d4;
					}
				}
				// not recovered: Method not found @16023F8
				nint num6 = (nint)token;
				// not recovered: Indirect call: [v175 @ X8_v4 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @1833988
				// not recovered: Method not found @18338E0
				string format = default;
				object arg = default;
				string message = string.Format(format, arg, targetType);
				// not recovered: Method not found @18338E0
				JsonSerializationException ex = new JsonSerializationException(message);
				return new ArgumentNullException();
			}
			return token.ToObject(targetType);
		}
		goto IL_02b3;
		IL_01d4:
		// not recovered: Unmanaged memory load: [3CE1080]
		object obj10 = 0;
		// not recovered: Method not found @1833988
		object result = default;
		return result;
		IL_02b3:
		throw new NullReferenceException();
	}

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x2359568", Offset = "0x2355568", Length = "0x18")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, value);
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x2358A38", Offset = "0x2354A38", Length = "0xA0")]
	public StringToTypeConverter()
	{
		nint num = 0;
		// not recovered: Unmanaged memory load: [v14 @ X9_v1 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.StringToTypeConverter`1::.ctor>)+18]
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		object obj = this + 16;
		obj = typeFromHandle;
		// not recovered: Method not found @1833880
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v44 @ X8_v4 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.StringToTypeConverter`1::.ctor>)+18]
		Type underlyingType = Nullable.GetUnderlyingType(Type.GetTypeFromHandle((RuntimeTypeHandle)0));
		object obj2 = (object)underlyingType != null;
		Type type = underlyingType;
		if (obj2 == null)
		{
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v6 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.StringToTypeConverter`1::.ctor>)+18]
			type = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		}
		object obj3 = this + 24;
		obj3 = type;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
