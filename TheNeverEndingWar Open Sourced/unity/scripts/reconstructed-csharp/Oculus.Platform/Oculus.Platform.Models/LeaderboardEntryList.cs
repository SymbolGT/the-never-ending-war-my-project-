using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000137")]
public class LeaderboardEntryList : DeserializableList<LeaderboardEntry>, ISummaryFieldsReader
{
	[Preserve]
	[Token(Token = "0x170000E5")]
	[field: Token(Token = "0x40003B2")]
	[field: FieldOffset(Offset = "0x28")]
	public LeaderboardEntrySummary LeaderboardEntrySummary
	{
		[Token(Token = "0x6000597")]
		[Address(RVA = "0x2F96374", Offset = "0x2F92374", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000598")]
		[Address(RVA = "0x2F9637C", Offset = "0x2F9237C", Length = "0x8")]
		private set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000599")]
	[Address(RVA = "0x2F96384", Offset = "0x2F92384", Length = "0x184")]
	void ISummaryFieldsReader.ReadSummaryFields(JToken summary, JsonSerializer serializer)
	{
		nint num = (nint)summary;
		// not recovered: Indirect call: [v48 @ X8_v4 (Il2CppClass<Newtonsoft.Json.Linq.JToken>)+220] (should have been resolved before IL gen)
		object obj = default;
		if ((nint)obj == 1)
		{
			// not recovered: Unmanaged memory load: [3CE1E78]
			object obj2 = 0;
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			// not recovered: Unmanaged memory load: [3CF8658]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v175 @ X0_v12+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v177 @ X8_v9+8]
			EventHandler<System.__Canon> eventHandler = (EventHandler<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v177 @ X8_v9+8]
			bool flag = (nint)0 == 0;
			object obj6 = !flag;
			JsonSerializer jsonSerializer = default;
			nint num2 = (nint)jsonSerializer;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [3CEBE40]
				object obj7 = 0;
				object obj8 = default;
				EventHandler<System.__Canon> eventHandler2 = new EventHandler<System.__Canon>(obj5, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3D145E0]
				obj8 = 0;
				num2 = (nint)obj8;
				object obj9 = obj3;
				// not recovered: Unmanaged memory load: [v199 @ X8_v15+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v199 @ X8_v15+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				eventHandler = eventHandler2;
			}
			object obj12 = jsonSerializerSettings + 264;
			jsonSerializerSettings.Error__BackingField = (EventHandler<ErrorEventArgs>?)(object)eventHandler;
			// not recovered: Method not found @1833880
			JsonSerializer jsonSerializer2 = JsonSerializer.CreateDefault(jsonSerializerSettings);
			// not recovered: Unmanaged memory load: [3D0A548]
			object obj13 = 0;
			// not recovered: Method not found @1F13E84
			object obj14 = this + 40;
			object obj15 = default;
			obj14 = obj15;
			object obj16 = obj15;
			object obj17 = obj14;
		}
		else
		{
			object obj18 = this + 40;
			obj18 = 0;
			object obj16 = 0;
			object obj17 = obj18;
		}
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x2F96508", Offset = "0x2F92508", Length = "0x48")]
	public LeaderboardEntryList()
	{
		// not recovered: Unmanaged memory load: [3CFB9F8]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
