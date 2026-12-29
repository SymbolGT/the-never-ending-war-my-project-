using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000102")]
public class AchievementUpdate
{
	[JsonProperty("just_unlocked")]
	[Preserve]
	[Token(Token = "0x17000034")]
	[field: Token(Token = "0x40002FF")]
	[field: FieldOffset(Offset = "0x10")]
	public bool JustUnlocked
	{
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0x2F944DC", Offset = "0x2F904DC", Length = "0x8")]
		get;
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x2F944E4", Offset = "0x2F904E4", Length = "0x8")]
		set;
	}

	[JsonProperty("api_name")]
	[Preserve]
	[Token(Token = "0x17000035")]
	[field: Token(Token = "0x4000300")]
	[field: FieldOffset(Offset = "0x18")]
	public string Name
	{
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0x2F944EC", Offset = "0x2F904EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0x2F944F4", Offset = "0x2F904F4", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x2F944FC", Offset = "0x2F904FC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x2F94558", Offset = "0x2F90558", Length = "0x8")]
	public AchievementUpdate()
	{
	}
}
