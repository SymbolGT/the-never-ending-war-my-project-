using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000105")]
public class ApplicationVersion
{
	[JsonProperty("currentVersionCode")]
	[Preserve]
	[Token(Token = "0x1700003B")]
	[field: Token(Token = "0x4000306")]
	[field: FieldOffset(Offset = "0x10")]
	public int CurrentCode
	{
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x2F94678", Offset = "0x2F90678", Length = "0x8")]
		get;
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x2F94680", Offset = "0x2F90680", Length = "0x8")]
		set;
	}

	[JsonProperty("currentVersion")]
	[Preserve]
	[Token(Token = "0x1700003C")]
	[field: Token(Token = "0x4000307")]
	[field: FieldOffset(Offset = "0x18")]
	public string CurrentName
	{
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x2F94688", Offset = "0x2F90688", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x2F94690", Offset = "0x2F90690", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("latestVersionCode")]
	[Preserve]
	[Token(Token = "0x1700003D")]
	[field: Token(Token = "0x4000308")]
	[field: FieldOffset(Offset = "0x20")]
	public int LatestCode
	{
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x2F94698", Offset = "0x2F90698", Length = "0x8")]
		get;
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x2F946A0", Offset = "0x2F906A0", Length = "0x8")]
		set;
	}

	[JsonProperty("latestVersion")]
	[Preserve]
	[Token(Token = "0x1700003E")]
	[field: Token(Token = "0x4000309")]
	[field: FieldOffset(Offset = "0x28")]
	public string LatestName
	{
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x2F946A8", Offset = "0x2F906A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x2F946B0", Offset = "0x2F906B0", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("releaseDate")]
	[Preserve]
	[Token(Token = "0x1700003F")]
	[field: Token(Token = "0x400030A")]
	[field: FieldOffset(Offset = "0x30")]
	public long ReleaseDate
	{
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x2F946B8", Offset = "0x2F906B8", Length = "0x8")]
		get;
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x2F946C0", Offset = "0x2F906C0", Length = "0x8")]
		set;
	}

	[JsonProperty("size")]
	[Preserve]
	[Token(Token = "0x17000040")]
	[field: Token(Token = "0x400030B")]
	[field: FieldOffset(Offset = "0x38")]
	public string Size
	{
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x2F946C8", Offset = "0x2F906C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x2F946D0", Offset = "0x2F906D0", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60003F6")]
	[Address(RVA = "0x2F946D8", Offset = "0x2F906D8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003F7")]
	[Address(RVA = "0x2F94734", Offset = "0x2F90734", Length = "0x8")]
	public ApplicationVersion()
	{
	}
}
