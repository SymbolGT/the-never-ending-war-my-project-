using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000117")]
public class ApplicationInvite
{
	[JsonProperty("destination")]
	[Preserve]
	[Token(Token = "0x17000082")]
	[field: Token(Token = "0x400034D")]
	[field: FieldOffset(Offset = "0x10")]
	public Destination DestinationOptional
	{
		[Token(Token = "0x6000498")]
		[Address(RVA = "0x2F95180", Offset = "0x2F91180", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000499")]
		[Address(RVA = "0x2F95188", Offset = "0x2F91188", Length = "0x8")]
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
	[Token(Token = "0x17000083")]
	[field: Token(Token = "0x400034E")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong ID
	{
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x2F95190", Offset = "0x2F91190", Length = "0x8")]
		get;
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x2F95198", Offset = "0x2F91198", Length = "0x8")]
		set;
	}

	[JsonProperty("is_active")]
	[Preserve]
	[Token(Token = "0x17000084")]
	[field: Token(Token = "0x400034F")]
	[field: FieldOffset(Offset = "0x20")]
	public bool IsActive
	{
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x2F951A0", Offset = "0x2F911A0", Length = "0x8")]
		get;
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x2F951A8", Offset = "0x2F911A8", Length = "0x8")]
		set;
	}

	[JsonProperty("lobby_session_id")]
	[Preserve]
	[Token(Token = "0x17000085")]
	[field: Token(Token = "0x4000350")]
	[field: FieldOffset(Offset = "0x28")]
	public string LobbySessionId
	{
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x2F951B0", Offset = "0x2F911B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x2F951B8", Offset = "0x2F911B8", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("match_session_id")]
	[Preserve]
	[Token(Token = "0x17000086")]
	[field: Token(Token = "0x4000351")]
	[field: FieldOffset(Offset = "0x30")]
	public string MatchSessionId
	{
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x2F951C0", Offset = "0x2F911C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x2F951C8", Offset = "0x2F911C8", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("recipient")]
	[Preserve]
	[Token(Token = "0x17000087")]
	[field: Token(Token = "0x4000352")]
	[field: FieldOffset(Offset = "0x38")]
	public User RecipientOptional
	{
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0x2F951D0", Offset = "0x2F911D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x2F951D8", Offset = "0x2F911D8", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x2F951E0", Offset = "0x2F911E0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x2F9523C", Offset = "0x2F9123C", Length = "0x8")]
	public ApplicationInvite()
	{
	}
}
