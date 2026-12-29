using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200015C")]
public class UserCapability
{
	[JsonProperty("description")]
	[Preserve]
	[Token(Token = "0x17000139")]
	[field: Token(Token = "0x4000408")]
	[field: FieldOffset(Offset = "0x10")]
	public string Description
	{
		[Token(Token = "0x6000684")]
		[Address(RVA = "0x2F9781C", Offset = "0x2F9381C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000685")]
		[Address(RVA = "0x2F97824", Offset = "0x2F93824", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("is_enabled")]
	[Preserve]
	[Token(Token = "0x1700013A")]
	[field: Token(Token = "0x4000409")]
	[field: FieldOffset(Offset = "0x18")]
	public bool IsEnabled
	{
		[Token(Token = "0x6000686")]
		[Address(RVA = "0x2F9782C", Offset = "0x2F9382C", Length = "0x8")]
		get;
		[Token(Token = "0x6000687")]
		[Address(RVA = "0x2F97834", Offset = "0x2F93834", Length = "0x8")]
		set;
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x1700013B")]
	[field: Token(Token = "0x400040A")]
	[field: FieldOffset(Offset = "0x20")]
	public string Name
	{
		[Token(Token = "0x6000688")]
		[Address(RVA = "0x2F9783C", Offset = "0x2F9383C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000689")]
		[Address(RVA = "0x2F97844", Offset = "0x2F93844", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("reason_code")]
	[Preserve]
	[Token(Token = "0x1700013C")]
	[field: Token(Token = "0x400040B")]
	[field: FieldOffset(Offset = "0x28")]
	public string ReasonCode
	{
		[Token(Token = "0x600068A")]
		[Address(RVA = "0x2F9784C", Offset = "0x2F9384C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600068B")]
		[Address(RVA = "0x2F97854", Offset = "0x2F93854", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600068C")]
	[Address(RVA = "0x2F9785C", Offset = "0x2F9385C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600068D")]
	[Address(RVA = "0x2F978B8", Offset = "0x2F938B8", Length = "0x8")]
	public UserCapability()
	{
	}
}
