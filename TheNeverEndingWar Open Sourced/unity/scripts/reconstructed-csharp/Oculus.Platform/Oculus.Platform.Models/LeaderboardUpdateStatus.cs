using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200013A")]
public class LeaderboardUpdateStatus
{
	[JsonProperty("did_update")]
	[Preserve]
	[Token(Token = "0x170000E7")]
	[field: Token(Token = "0x40003B6")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DidUpdate
	{
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x2F9665C", Offset = "0x2F9265C", Length = "0x8")]
		get;
		[Token(Token = "0x60005A3")]
		[Address(RVA = "0x2F96664", Offset = "0x2F92664", Length = "0x8")]
		set;
	}

	[JsonProperty("updated_challenge_ids")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x170000E8")]
	[field: Token(Token = "0x40003B7")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong[] UpdatedChallengeIds
	{
		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x2F9666C", Offset = "0x2F9266C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x2F96674", Offset = "0x2F92674", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005A6")]
	[Address(RVA = "0x2F9667C", Offset = "0x2F9267C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005A7")]
	[Address(RVA = "0x2F966D8", Offset = "0x2F926D8", Length = "0x8")]
	public LeaderboardUpdateStatus()
	{
	}
}
