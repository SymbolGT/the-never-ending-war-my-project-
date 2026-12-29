using System;
using Newtonsoft.Json;

namespace Oculus.Platform.Models;

[Token(Token = "0x20000FA")]
public class Error
{
	[Token(Token = "0x40002E4")]
	private static readonly JsonSerializerSettings ErrorDeserializationSettings;

	[Token(Token = "0x40002E5")]
	[FieldOffset(Offset = "0x10")]
	public readonly int Code;

	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0x14")]
	public readonly int HttpCode;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0x18")]
	public readonly string Message;

	[Token(Token = "0x60003B2")]
	[Address(RVA = "0x2F93FE4", Offset = "0x2F8FFE4", Length = "0x48")]
	public Error(int code, string message, int httpCode = -1)
	{
		object obj = this + 24;
		obj = message;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x2F9402C", Offset = "0x2F9002C", Length = "0x188")]
	public static Error FromStatus(HorizonStatus status)
	{
		string text;
		object obj7;
		if (status != null)
		{
			// not recovered: Unmanaged memory load: [3CF1B68]
			object obj = 0;
			text = status.context;
			bool flag = string.IsNullOrEmpty(status.context);
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				object obj3 = obj;
				// not recovered: Unmanaged memory load: [v119 @ X0_v29+98]
				object settings = 0;
				// not recovered: Unmanaged memory load: [3D0A778]
				object obj4 = 0;
				object obj5 = obj4;
				System.__Canon _Canon = JsonConvert.DeserializeObject<System.__Canon>(status.context, (JsonSerializerSettings?)settings);
				if (_Canon != null)
				{
					// not recovered: Unmanaged memory load: [v105 @ X0_v32 (System.__Canon)+10]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v105 @ X0_v32 (System.__Canon)+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v113 @ X8_v14+14]
						obj7 = 0;
						goto IL_0268;
					}
				}
			}
			goto IL_01a2;
		}
		NullReferenceException ex = new NullReferenceException();
		nint num = default;
		bool flag3 = num != 1;
		NullReferenceException ex2 = ex;
		if (!flag3)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @18338E0
			object obj9 = default;
			object obj8 = obj9;
			// not recovered: Method not found @1834088
			object obj11 = default;
			object obj10 = obj11 & 1;
			if (obj10 != null)
			{
				// not recovered: Method not found @3AE3D80
				text = (string)66670592;
				goto IL_01a2;
			}
			// not recovered: Method not found @3AE3E10
			object obj12 = obj9;
			num = 61776440;
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex3 = default;
			ex2 = ex3;
			object obj5 = 0;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		Error result = default;
		return result;
		IL_0268:
		object obj13 = new object();
		object obj14 = obj13 + 24;
		obj14 = text;
		// not recovered: Method not found @1833880
		_ = status.code;
		return (Error)obj13;
		IL_01a2:
		obj7 = 4294967295L;
		goto IL_0268;
	}

	[Token(Token = "0x60003B4")]
	[Address(RVA = "0x2F941B4", Offset = "0x2F901B4", Length = "0xA4")]
	static Error()
	{
		// not recovered: Unmanaged memory load: [3CE1E78]
		object obj = 0;
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		// not recovered: Unmanaged memory load: [3CF1B68]
		object obj2 = 0;
		jsonSerializerSettings.MissingMemberHandling = MissingMemberHandling.Ignore;
		jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v52 @ X8_v3+98]
		object obj4 = 0;
		obj4 = jsonSerializerSettings;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
