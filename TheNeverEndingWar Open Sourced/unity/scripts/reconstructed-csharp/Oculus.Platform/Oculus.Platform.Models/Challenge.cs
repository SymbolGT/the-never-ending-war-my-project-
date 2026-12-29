using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000111")]
public class Challenge
{
	[JsonProperty("creation_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<ChallengeCreationType>))]
	[Preserve]
	[Token(Token = "0x1700006C")]
	[field: Token(Token = "0x4000337")]
	[field: FieldOffset(Offset = "0x10")]
	public ChallengeCreationType CreationType
	{
		[Token(Token = "0x6000462")]
		[Address(RVA = "0x2F94E00", Offset = "0x2F90E00", Length = "0x8")]
		get;
		[Token(Token = "0x6000463")]
		[Address(RVA = "0x2F94E08", Offset = "0x2F90E08", Length = "0x8")]
		set;
	}

	[JsonProperty("description")]
	[Preserve]
	[Token(Token = "0x1700006D")]
	[field: Token(Token = "0x4000338")]
	[field: FieldOffset(Offset = "0x18")]
	public string Description
	{
		[Token(Token = "0x6000464")]
		[Address(RVA = "0x2F94E10", Offset = "0x2F90E10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000465")]
		[Address(RVA = "0x2F94E18", Offset = "0x2F90E18", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("end_date")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x1700006E")]
	[field: Token(Token = "0x4000339")]
	[field: FieldOffset(Offset = "0x20")]
	public DateTime EndDate
	{
		[Token(Token = "0x6000466")]
		[Address(RVA = "0x2F94E20", Offset = "0x2F90E20", Length = "0x8")]
		get;
		[Token(Token = "0x6000467")]
		[Address(RVA = "0x2F94E28", Offset = "0x2F90E28", Length = "0x8")]
		set;
	}

	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700006F")]
	[field: Token(Token = "0x400033A")]
	[field: FieldOffset(Offset = "0x28")]
	public ulong ID
	{
		[Token(Token = "0x6000468")]
		[Address(RVA = "0x2F94E30", Offset = "0x2F90E30", Length = "0x8")]
		get;
		[Token(Token = "0x6000469")]
		[Address(RVA = "0x2F94E38", Offset = "0x2F90E38", Length = "0x8")]
		set;
	}

	[JsonProperty("invited_users")]
	[Preserve]
	[Token(Token = "0x17000070")]
	[field: Token(Token = "0x400033B")]
	[field: FieldOffset(Offset = "0x30")]
	public UserList InvitedUsersOptional
	{
		[Token(Token = "0x600046A")]
		[Address(RVA = "0x2F94E40", Offset = "0x2F90E40", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600046B")]
		[Address(RVA = "0x2F94E48", Offset = "0x2F90E48", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("leaderboard")]
	[Preserve]
	[Token(Token = "0x17000071")]
	[field: Token(Token = "0x400033C")]
	[field: FieldOffset(Offset = "0x38")]
	public Leaderboard Leaderboard
	{
		[Token(Token = "0x600046C")]
		[Address(RVA = "0x2F94E50", Offset = "0x2F90E50", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600046D")]
		[Address(RVA = "0x2F94E58", Offset = "0x2F90E58", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("participants")]
	[Preserve]
	[Token(Token = "0x17000072")]
	[field: Token(Token = "0x400033D")]
	[field: FieldOffset(Offset = "0x40")]
	public UserList ParticipantsOptional
	{
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x2F94E60", Offset = "0x2F90E60", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x2F94E68", Offset = "0x2F90E68", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("start_date")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x17000073")]
	[field: Token(Token = "0x400033E")]
	[field: FieldOffset(Offset = "0x48")]
	public DateTime StartDate
	{
		[Token(Token = "0x6000470")]
		[Address(RVA = "0x2F94E70", Offset = "0x2F90E70", Length = "0x8")]
		get;
		[Token(Token = "0x6000471")]
		[Address(RVA = "0x2F94E78", Offset = "0x2F90E78", Length = "0x8")]
		set;
	}

	[JsonProperty("title")]
	[Preserve]
	[Token(Token = "0x17000074")]
	[field: Token(Token = "0x400033F")]
	[field: FieldOffset(Offset = "0x50")]
	public string Title
	{
		[Token(Token = "0x6000472")]
		[Address(RVA = "0x2F94E80", Offset = "0x2F90E80", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x2F94E88", Offset = "0x2F90E88", Length = "0x8")]
		set
		{
			object obj = this + 80;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("visibility")]
	[JsonConverter(typeof(EnumDescriptionConverter<ChallengeVisibility>))]
	[Preserve]
	[Token(Token = "0x17000075")]
	[field: Token(Token = "0x4000340")]
	[field: FieldOffset(Offset = "0x58")]
	public ChallengeVisibility Visibility
	{
		[Token(Token = "0x6000474")]
		[Address(RVA = "0x2F94E90", Offset = "0x2F90E90", Length = "0x8")]
		get;
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x2F94E98", Offset = "0x2F90E98", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000476")]
	[Address(RVA = "0x2F94EA0", Offset = "0x2F90EA0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000477")]
	[Address(RVA = "0x2F94EFC", Offset = "0x2F90EFC", Length = "0x8")]
	public Challenge()
	{
	}
}
