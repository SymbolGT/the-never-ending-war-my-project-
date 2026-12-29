using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000124")]
public class ContentRating
{
	[JsonProperty("descriptors")]
	[Preserve]
	[Token(Token = "0x4000369")]
	[FieldOffset(Offset = "0x20")]
	public readonly string[] Descriptors;

	[JsonProperty("interactive_elements")]
	[Preserve]
	[Token(Token = "0x400036A")]
	[FieldOffset(Offset = "0x28")]
	public readonly string[] InteractiveElements;

	[JsonProperty("age_rating_image_uri")]
	[Preserve]
	[Token(Token = "0x1700009C")]
	[field: Token(Token = "0x4000367")]
	[field: FieldOffset(Offset = "0x10")]
	public string AgeRatingImageUri
	{
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x2F957E0", Offset = "0x2F917E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x2F957E8", Offset = "0x2F917E8", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("age_rating_text")]
	[Preserve]
	[Token(Token = "0x1700009D")]
	[field: Token(Token = "0x4000368")]
	[field: FieldOffset(Offset = "0x18")]
	public string AgeRatingText
	{
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x2F957F0", Offset = "0x2F917F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x2F957F8", Offset = "0x2F917F8", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("rating_definition_uri")]
	[Preserve]
	[Token(Token = "0x1700009E")]
	[field: Token(Token = "0x400036B")]
	[field: FieldOffset(Offset = "0x30")]
	public string RatingDefinitionUri
	{
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x2F95800", Offset = "0x2F91800", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x2F95808", Offset = "0x2F91808", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x2F95810", Offset = "0x2F91810", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x2F9586C", Offset = "0x2F9186C", Length = "0x8")]
	public ContentRating()
	{
	}
}
