using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x20000FE")]
public class AchievementDefinition
{
	[JsonProperty("achievement_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AchievementType>))]
	[Preserve]
	[Token(Token = "0x1700002B")]
	[field: Token(Token = "0x40002F6")]
	[field: FieldOffset(Offset = "0x10")]
	public AchievementType Type
	{
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x2F942F4", Offset = "0x2F902F4", Length = "0x8")]
		get;
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x2F942FC", Offset = "0x2F902FC", Length = "0x8")]
		set;
	}

	[JsonProperty("api_name")]
	[Preserve]
	[Token(Token = "0x1700002C")]
	[field: Token(Token = "0x40002F7")]
	[field: FieldOffset(Offset = "0x18")]
	public string Name
	{
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x2F94304", Offset = "0x2F90304", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x2F9430C", Offset = "0x2F9030C", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("bitfield_length")]
	[Preserve]
	[Token(Token = "0x1700002D")]
	[field: Token(Token = "0x40002F8")]
	[field: FieldOffset(Offset = "0x20")]
	public uint BitfieldLength
	{
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x2F94314", Offset = "0x2F90314", Length = "0x8")]
		get;
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x2F9431C", Offset = "0x2F9031C", Length = "0x8")]
		set;
	}

	[JsonProperty("target")]
	[Preserve]
	[Token(Token = "0x1700002E")]
	[field: Token(Token = "0x40002F9")]
	[field: FieldOffset(Offset = "0x28")]
	public ulong Target
	{
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x2F94324", Offset = "0x2F90324", Length = "0x8")]
		get;
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x2F9432C", Offset = "0x2F9032C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003C6")]
	[Address(RVA = "0x2F94334", Offset = "0x2F90334", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003C7")]
	[Address(RVA = "0x2F94390", Offset = "0x2F90390", Length = "0x8")]
	public AchievementDefinition()
	{
	}
}
