using Cpp2ILInjected;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
		[Token(Token = "0x6000598")]
		[Address(RVA = "0x2F9637C", Offset = "0x2F9237C", Length = "0x8")]
		private set;
	}

	[Token(Token = "0x6000599")]
	[Address(RVA = "0x2F96384", Offset = "0x2F92384", Length = "0x184")]
	void ISummaryFieldsReader.ReadSummaryFields(JToken summary, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x2F96508", Offset = "0x2F92508", Length = "0x48")]
	public LeaderboardEntryList()
	{
	}
}
