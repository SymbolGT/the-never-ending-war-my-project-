using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000100")]
public class AchievementProgress
{
	[JsonProperty("bitfield_progress")]
	[Preserve]
	[Token(Token = "0x1700002F")]
	[field: Token(Token = "0x40002FA")]
	[field: FieldOffset(Offset = "0x10")]
	public string Bitfield
	{
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x2F943E0", Offset = "0x2F903E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x2F943E8", Offset = "0x2F903E8", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("count_progress")]
	[Preserve]
	[Token(Token = "0x17000030")]
	[field: Token(Token = "0x40002FB")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong Count
	{
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x2F943F0", Offset = "0x2F903F0", Length = "0x8")]
		get;
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x2F943F8", Offset = "0x2F903F8", Length = "0x8")]
		set;
	}

	[JsonProperty("is_unlocked")]
	[Preserve]
	[Token(Token = "0x17000031")]
	[field: Token(Token = "0x40002FC")]
	[field: FieldOffset(Offset = "0x20")]
	public bool IsUnlocked
	{
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x2F94400", Offset = "0x2F90400", Length = "0x8")]
		get;
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x2F94408", Offset = "0x2F90408", Length = "0x8")]
		set;
	}

	[JsonProperty("api_name")]
	[Preserve]
	[Token(Token = "0x17000032")]
	[field: Token(Token = "0x40002FD")]
	[field: FieldOffset(Offset = "0x28")]
	public string Name
	{
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x2F94410", Offset = "0x2F90410", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x2F94418", Offset = "0x2F90418", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("unlock_time")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x17000033")]
	[field: Token(Token = "0x40002FE")]
	[field: FieldOffset(Offset = "0x30")]
	public DateTime UnlockTime
	{
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x2F94420", Offset = "0x2F90420", Length = "0x8")]
		get;
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x2F94428", Offset = "0x2F90428", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x2F94430", Offset = "0x2F90430", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x2F9448C", Offset = "0x2F9048C", Length = "0x8")]
	public AchievementProgress()
	{
	}
}
