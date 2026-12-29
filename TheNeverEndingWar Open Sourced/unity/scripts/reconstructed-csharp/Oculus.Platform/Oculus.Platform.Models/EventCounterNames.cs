using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200012F")]
public class EventCounterNames
{
	[JsonProperty("names")]
	[Preserve]
	[Token(Token = "0x170000C2")]
	[field: Token(Token = "0x400038F")]
	[field: FieldOffset(Offset = "0x10")]
	public string[] Names
	{
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x2F95E40", Offset = "0x2F91E40", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x2F95E48", Offset = "0x2F91E48", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x2F95E50", Offset = "0x2F91E50", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x2F95EAC", Offset = "0x2F91EAC", Length = "0x8")]
	public EventCounterNames()
	{
	}
}
