using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x2000082")]
public class AdvancedAbuseReportOptions
{
	[JsonProperty("developer_defined_context")]
	[Preserve]
	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x10")]
	public Dictionary<string, string> DeveloperDefinedContext;

	[JsonProperty("object_type")]
	[Preserve]
	[Token(Token = "0x40000EB")]
	[FieldOffset(Offset = "0x18")]
	public string ObjectType;

	[JsonProperty("report_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AbuseReportType>))]
	[Preserve]
	[Token(Token = "0x40000EC")]
	[FieldOffset(Offset = "0x20")]
	public AbuseReportType ReportType;

	[JsonProperty("suggested_users")]
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[Preserve]
	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x28")]
	public ulong[] SuggestedUsers;

	[JsonProperty("video_mode")]
	[JsonConverter(typeof(EnumDescriptionConverter<AbuseReportVideoMode>))]
	[Preserve]
	[Token(Token = "0x40000EE")]
	[FieldOffset(Offset = "0x30")]
	public AbuseReportVideoMode VideoMode;

	[Token(Token = "0x600018C")]
	[Address(RVA = "0x2F697BC", Offset = "0x2F657BC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x600018D")]
	[Address(RVA = "0x2F69818", Offset = "0x2F65818", Length = "0x58")]
	public AdvancedAbuseReportOptions()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 24;
		obj2 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x600018E")]
	[Address(RVA = "0x2F69870", Offset = "0x2F65870", Length = "0x8")]
	public void SetDeveloperDefinedContext(Dictionary<string, string> value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x600018F")]
	[Address(RVA = "0x2F69878", Offset = "0x2F65878", Length = "0xBC")]
	public void SetDeveloperDefinedContext(string key, string value)
	{
		object obj = this + 16;
		Dictionary<System.__Canon, System.__Canon> dictionary = (Dictionary<System.__Canon, System.__Canon>)obj;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CE5470]
			object obj3 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
			obj = dictionary2;
			// not recovered: Method not found @1833880
			dictionary = (Dictionary<System.__Canon, System.__Canon>)obj;
		}
		dictionary[(System.__Canon)(object)key] = (System.__Canon)(object)value;
	}

	[Preserve]
	[Token(Token = "0x6000190")]
	[Address(RVA = "0x2F69934", Offset = "0x2F65934", Length = "0xC")]
	public void ClearDeveloperDefinedContext()
	{
		object obj = this + 16;
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000191")]
	[Address(RVA = "0x2F69940", Offset = "0x2F65940", Length = "0x8")]
	public void SetObjectType(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000192")]
	[Address(RVA = "0x2F69948", Offset = "0x2F65948", Length = "0x8")]
	public void SetReportType(AbuseReportType value)
	{
		ReportType = value;
	}

	[Preserve]
	[Token(Token = "0x6000193")]
	[Address(RVA = "0x2F69950", Offset = "0x2F65950", Length = "0x8")]
	public void SetSuggestedUsers(ulong[] value)
	{
		object obj = this + 40;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000194")]
	[Address(RVA = "0x2F69958", Offset = "0x2F65958", Length = "0x154")]
	public void AddSuggestedUser(ulong userID)
	{
		// not recovered: Unmanaged memory load: [3CDA330]
		object obj = 0;
		object obj2 = this + 40;
		List<ulong> list = new List<ulong>((IEnumerable<ulong>)obj2);
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3D003E8]
			object obj3 = 0;
			nint num = (nint)obj3;
			list._002Ector((IEnumerable<ulong>)obj2);
			bool flag = list == null;
			object obj4 = !flag;
			if (obj4 != null)
			{
				goto IL_008e;
			}
		}
		else
		{
			list._002Ector();
			if (list != null)
			{
				goto IL_008e;
			}
		}
		goto IL_01fe;
		IL_01fe:
		NullReferenceException ex = new NullReferenceException();
		goto IL_020c;
		IL_020c:
		throw new IndexOutOfRangeException();
		IL_008e:
		// not recovered: Unmanaged memory load: [3CDA2C8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+10]
		object obj6 = 0;
		object obj7 = obj5;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+1C]
		object obj8 = (nint)0 + (nint)1;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+10]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v6+18]
			bool flag2 = num2 < 0;
			object obj9 = !flag2;
			if (obj9 == null)
			{
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
				object obj10 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v79 @ X8_v6+18]
				bool flag3 = num3 < 0;
				object obj11 = !flag3;
				if (obj11 != null)
				{
					goto IL_020c;
				}
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+10]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Collections.Generic.List`1<System.UInt64>)+18]
				object obj12 = num4 + 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v80 @ X9_v5+38]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v141 @ X8_v10+58]
				nint num = 0;
				list.AddWithResize(userID);
			}
			ulong[] array = list.ToArray();
			obj2 = array;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_01fe;
	}

	[Preserve]
	[Token(Token = "0x6000195")]
	[Address(RVA = "0x2F69AAC", Offset = "0x2F65AAC", Length = "0xC")]
	public void ClearSuggestedUsers()
	{
		object obj = this + 40;
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000196")]
	[Address(RVA = "0x2F69AB8", Offset = "0x2F65AB8", Length = "0x8")]
	public void SetVideoMode(AbuseReportVideoMode value)
	{
		VideoMode = value;
	}

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x2F69AC0", Offset = "0x2F65AC0", Length = "0x14")]
	~AdvancedAbuseReportOptions()
	{
		base.Finalize();
	}
}
