using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000156")]
public class ManagedInfo
{
	[JsonProperty("department")]
	[Preserve]
	[Token(Token = "0x17000120")]
	[field: Token(Token = "0x40003EF")]
	[field: FieldOffset(Offset = "0x10")]
	public string Department
	{
		[Token(Token = "0x6000648")]
		[Address(RVA = "0x2F9746C", Offset = "0x2F9346C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000649")]
		[Address(RVA = "0x2F97474", Offset = "0x2F93474", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("email")]
	[Preserve]
	[Token(Token = "0x17000121")]
	[field: Token(Token = "0x40003F0")]
	[field: FieldOffset(Offset = "0x18")]
	public string Email
	{
		[Token(Token = "0x600064A")]
		[Address(RVA = "0x2F9747C", Offset = "0x2F9347C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600064B")]
		[Address(RVA = "0x2F97484", Offset = "0x2F93484", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("employee_number")]
	[Preserve]
	[Token(Token = "0x17000122")]
	[field: Token(Token = "0x40003F1")]
	[field: FieldOffset(Offset = "0x20")]
	public string EmployeeNumber
	{
		[Token(Token = "0x600064C")]
		[Address(RVA = "0x2F9748C", Offset = "0x2F9348C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600064D")]
		[Address(RVA = "0x2F97494", Offset = "0x2F93494", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("external_id")]
	[Preserve]
	[Token(Token = "0x17000123")]
	[field: Token(Token = "0x40003F2")]
	[field: FieldOffset(Offset = "0x28")]
	public string ExternalId
	{
		[Token(Token = "0x600064E")]
		[Address(RVA = "0x2F9749C", Offset = "0x2F9349C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600064F")]
		[Address(RVA = "0x2F974A4", Offset = "0x2F934A4", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("location")]
	[Preserve]
	[Token(Token = "0x17000124")]
	[field: Token(Token = "0x40003F3")]
	[field: FieldOffset(Offset = "0x30")]
	public string Location
	{
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x2F974AC", Offset = "0x2F934AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000651")]
		[Address(RVA = "0x2F974B4", Offset = "0x2F934B4", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("manager")]
	[Preserve]
	[Token(Token = "0x17000125")]
	[field: Token(Token = "0x40003F4")]
	[field: FieldOffset(Offset = "0x38")]
	public string Manager
	{
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x2F974BC", Offset = "0x2F934BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000653")]
		[Address(RVA = "0x2F974C4", Offset = "0x2F934C4", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x17000126")]
	[field: Token(Token = "0x40003F5")]
	[field: FieldOffset(Offset = "0x40")]
	public string Name
	{
		[Token(Token = "0x6000654")]
		[Address(RVA = "0x2F974CC", Offset = "0x2F934CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000655")]
		[Address(RVA = "0x2F974D4", Offset = "0x2F934D4", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("organization_id")]
	[Preserve]
	[Token(Token = "0x17000127")]
	[field: Token(Token = "0x40003F6")]
	[field: FieldOffset(Offset = "0x48")]
	public string OrganizationId
	{
		[Token(Token = "0x6000656")]
		[Address(RVA = "0x2F974DC", Offset = "0x2F934DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000657")]
		[Address(RVA = "0x2F974E4", Offset = "0x2F934E4", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("organization_name")]
	[Preserve]
	[Token(Token = "0x17000128")]
	[field: Token(Token = "0x40003F7")]
	[field: FieldOffset(Offset = "0x50")]
	public string OrganizationName
	{
		[Token(Token = "0x6000658")]
		[Address(RVA = "0x2F974EC", Offset = "0x2F934EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000659")]
		[Address(RVA = "0x2F974F4", Offset = "0x2F934F4", Length = "0x8")]
		set
		{
			object obj = this + 80;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x17000129")]
	[field: Token(Token = "0x40003F8")]
	[field: FieldOffset(Offset = "0x58")]
	public string Position
	{
		[Token(Token = "0x600065A")]
		[Address(RVA = "0x2F974FC", Offset = "0x2F934FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600065B")]
		[Address(RVA = "0x2F97504", Offset = "0x2F93504", Length = "0x8")]
		set
		{
			object obj = this + 88;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600065C")]
	[Address(RVA = "0x2F9750C", Offset = "0x2F9350C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600065D")]
	[Address(RVA = "0x2F97568", Offset = "0x2F93568", Length = "0x8")]
	public ManagedInfo()
	{
	}
}
