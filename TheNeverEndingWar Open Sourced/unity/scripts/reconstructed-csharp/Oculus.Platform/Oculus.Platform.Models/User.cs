using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200015A")]
public class User
{
	[JsonProperty("display_name")]
	[Preserve]
	[Token(Token = "0x1700012D")]
	[field: Token(Token = "0x40003FC")]
	[field: FieldOffset(Offset = "0x10")]
	public string DisplayName
	{
		[Token(Token = "0x6000669")]
		[Address(RVA = "0x2F976B0", Offset = "0x2F936B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600066A")]
		[Address(RVA = "0x2F976B8", Offset = "0x2F936B8", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700012E")]
	[field: Token(Token = "0x40003FD")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong ID
	{
		[Token(Token = "0x600066B")]
		[Address(RVA = "0x2F976C0", Offset = "0x2F936C0", Length = "0x8")]
		get;
		[Token(Token = "0x600066C")]
		[Address(RVA = "0x2F976C8", Offset = "0x2F936C8", Length = "0x8")]
		set;
	}

	[JsonProperty("profile_url")]
	[Preserve]
	[Token(Token = "0x1700012F")]
	[field: Token(Token = "0x40003FE")]
	[field: FieldOffset(Offset = "0x20")]
	public string ImageURL
	{
		[Token(Token = "0x600066D")]
		[Address(RVA = "0x2F976D0", Offset = "0x2F936D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600066E")]
		[Address(RVA = "0x2F976D8", Offset = "0x2F936D8", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("managed_info")]
	[Preserve]
	[Token(Token = "0x17000130")]
	[field: Token(Token = "0x40003FF")]
	[field: FieldOffset(Offset = "0x28")]
	public ManagedInfo ManagedInfoOptional
	{
		[Token(Token = "0x600066F")]
		[Address(RVA = "0x2F976E0", Offset = "0x2F936E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000670")]
		[Address(RVA = "0x2F976E8", Offset = "0x2F936E8", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("alias")]
	[Preserve]
	[Token(Token = "0x17000131")]
	[field: Token(Token = "0x4000400")]
	[field: FieldOffset(Offset = "0x30")]
	public string OculusID
	{
		[Token(Token = "0x6000671")]
		[Address(RVA = "0x2F976F0", Offset = "0x2F936F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000672")]
		[Address(RVA = "0x2F976F8", Offset = "0x2F936F8", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("presence")]
	[Preserve]
	[Token(Token = "0x17000132")]
	[field: Token(Token = "0x4000401")]
	[field: FieldOffset(Offset = "0x38")]
	public string Presence
	{
		[Token(Token = "0x6000673")]
		[Address(RVA = "0x2F97700", Offset = "0x2F93700", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000674")]
		[Address(RVA = "0x2F97708", Offset = "0x2F93708", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("presence_deeplink_message")]
	[Preserve]
	[Token(Token = "0x17000133")]
	[field: Token(Token = "0x4000402")]
	[field: FieldOffset(Offset = "0x40")]
	public string PresenceDeeplinkMessage
	{
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x2F97710", Offset = "0x2F93710", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x2F97718", Offset = "0x2F93718", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("presence_destination_api_name")]
	[Preserve]
	[Token(Token = "0x17000134")]
	[field: Token(Token = "0x4000403")]
	[field: FieldOffset(Offset = "0x48")]
	public string PresenceDestinationApiName
	{
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x2F97720", Offset = "0x2F93720", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000678")]
		[Address(RVA = "0x2F97728", Offset = "0x2F93728", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("presence_lobby_session_id")]
	[Preserve]
	[Token(Token = "0x17000135")]
	[field: Token(Token = "0x4000404")]
	[field: FieldOffset(Offset = "0x50")]
	public string PresenceLobbySessionId
	{
		[Token(Token = "0x6000679")]
		[Address(RVA = "0x2F97730", Offset = "0x2F93730", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600067A")]
		[Address(RVA = "0x2F97738", Offset = "0x2F93738", Length = "0x8")]
		set
		{
			object obj = this + 80;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("presence_match_session_id")]
	[Preserve]
	[Token(Token = "0x17000136")]
	[field: Token(Token = "0x4000405")]
	[field: FieldOffset(Offset = "0x58")]
	public string PresenceMatchSessionId
	{
		[Token(Token = "0x600067B")]
		[Address(RVA = "0x2F97740", Offset = "0x2F93740", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600067C")]
		[Address(RVA = "0x2F97748", Offset = "0x2F93748", Length = "0x8")]
		set
		{
			object obj = this + 88;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("presence_status")]
	[Preserve]
	[Token(Token = "0x17000137")]
	[field: Token(Token = "0x4000406")]
	[field: FieldOffset(Offset = "0x60")]
	public UserPresenceStatus PresenceStatus
	{
		[Token(Token = "0x600067D")]
		[Address(RVA = "0x2F97750", Offset = "0x2F93750", Length = "0x8")]
		get;
		[Token(Token = "0x600067E")]
		[Address(RVA = "0x2F97758", Offset = "0x2F93758", Length = "0x8")]
		set;
	}

	[JsonProperty("profile_url_small")]
	[Preserve]
	[Token(Token = "0x17000138")]
	[field: Token(Token = "0x4000407")]
	[field: FieldOffset(Offset = "0x68")]
	public string SmallImageUrl
	{
		[Token(Token = "0x600067F")]
		[Address(RVA = "0x2F97760", Offset = "0x2F93760", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000680")]
		[Address(RVA = "0x2F97768", Offset = "0x2F93768", Length = "0x8")]
		set
		{
			object obj = this + 104;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000681")]
	[Address(RVA = "0x2F97770", Offset = "0x2F93770", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000682")]
	[Address(RVA = "0x2F977CC", Offset = "0x2F937CC", Length = "0x8")]
	public User()
	{
	}
}
