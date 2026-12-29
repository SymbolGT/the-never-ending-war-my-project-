using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000106")]
public class InstalledApplication
{
	[JsonProperty("application_id")]
	[Preserve]
	[Token(Token = "0x17000041")]
	[field: Token(Token = "0x400030C")]
	[field: FieldOffset(Offset = "0x10")]
	public string ApplicationId
	{
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x2F9473C", Offset = "0x2F9073C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x2F94744", Offset = "0x2F90744", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("package_name")]
	[Preserve]
	[Token(Token = "0x17000042")]
	[field: Token(Token = "0x400030D")]
	[field: FieldOffset(Offset = "0x18")]
	public string PackageName
	{
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x2F9474C", Offset = "0x2F9074C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x2F94754", Offset = "0x2F90754", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("status")]
	[Preserve]
	[Token(Token = "0x17000043")]
	[field: Token(Token = "0x400030E")]
	[field: FieldOffset(Offset = "0x20")]
	public string Status
	{
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x2F9475C", Offset = "0x2F9075C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x2F94764", Offset = "0x2F90764", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("version_code")]
	[Preserve]
	[Token(Token = "0x17000044")]
	[field: Token(Token = "0x400030F")]
	[field: FieldOffset(Offset = "0x28")]
	public int VersionCode
	{
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x2F9476C", Offset = "0x2F9076C", Length = "0x8")]
		get;
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x2F94774", Offset = "0x2F90774", Length = "0x8")]
		set;
	}

	[JsonProperty("version_name")]
	[Preserve]
	[Token(Token = "0x17000045")]
	[field: Token(Token = "0x4000310")]
	[field: FieldOffset(Offset = "0x30")]
	public string VersionName
	{
		[Token(Token = "0x6000400")]
		[Address(RVA = "0x2F9477C", Offset = "0x2F9077C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x2F94784", Offset = "0x2F90784", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0x2F9478C", Offset = "0x2F9078C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000403")]
	[Address(RVA = "0x2F947E8", Offset = "0x2F907E8", Length = "0x8")]
	public InstalledApplication()
	{
	}
}
