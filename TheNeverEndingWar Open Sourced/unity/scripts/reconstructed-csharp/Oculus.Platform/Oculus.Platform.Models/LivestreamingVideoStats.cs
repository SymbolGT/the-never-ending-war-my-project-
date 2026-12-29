using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200013F")]
public class LivestreamingVideoStats
{
	[JsonProperty("comment_count")]
	[Preserve]
	[Token(Token = "0x170000F2")]
	[field: Token(Token = "0x40003C1")]
	[field: FieldOffset(Offset = "0x10")]
	public int CommentCount
	{
		[Token(Token = "0x60005C2")]
		[Address(RVA = "0x2F96900", Offset = "0x2F92900", Length = "0x8")]
		get;
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x2F96908", Offset = "0x2F92908", Length = "0x8")]
		set;
	}

	[JsonProperty("reaction_count")]
	[Preserve]
	[Token(Token = "0x170000F3")]
	[field: Token(Token = "0x40003C2")]
	[field: FieldOffset(Offset = "0x14")]
	public int ReactionCount
	{
		[Token(Token = "0x60005C4")]
		[Address(RVA = "0x2F96910", Offset = "0x2F92910", Length = "0x8")]
		get;
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x2F96918", Offset = "0x2F92918", Length = "0x8")]
		set;
	}

	[JsonProperty("total_views")]
	[Preserve]
	[Token(Token = "0x170000F4")]
	[field: Token(Token = "0x40003C3")]
	[field: FieldOffset(Offset = "0x18")]
	public string TotalViews
	{
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x2F96920", Offset = "0x2F92920", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x2F96928", Offset = "0x2F92928", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005C8")]
	[Address(RVA = "0x2F96930", Offset = "0x2F92930", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005C9")]
	[Address(RVA = "0x2F9698C", Offset = "0x2F9298C", Length = "0x8")]
	public LivestreamingVideoStats()
	{
	}
}
