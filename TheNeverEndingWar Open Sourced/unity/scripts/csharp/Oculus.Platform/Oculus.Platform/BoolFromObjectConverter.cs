using System;
using Cpp2ILInjected;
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
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x2F68DA4", Offset = "0x2F64DA4", Length = "0x1E0")]
	public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return false;
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x2F6903C", Offset = "0x2F6503C", Length = "0x28")]
	public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x2F68F84", Offset = "0x2F64F84", Length = "0xB8")]
	private static bool IsLeaderboardUpdateStatusResponse(JObject jsonObject)
	{
		return false;
	}
}
