using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x200009D")]
public class ChallengeOptions
{
	[JsonProperty("description")]
	[Preserve]
	[Token(Token = "0x400016D")]
	[FieldOffset(Offset = "0x10")]
	public string Description;

	[JsonProperty("end_date")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0x18")]
	public DateTime? EndDate;

	[JsonProperty("include_active_challenges")]
	[Preserve]
	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x28")]
	public bool IncludeActiveChallenges;

	[JsonProperty("include_future_challenges")]
	[Preserve]
	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x29")]
	public bool IncludeFutureChallenges;

	[JsonProperty("include_past_challenges")]
	[Preserve]
	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x2A")]
	public bool IncludePastChallenges;

	[JsonProperty("leaderboard_name")]
	[Preserve]
	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x30")]
	public string LeaderboardName;

	[JsonProperty("start_date")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0x38")]
	public DateTime? StartDate;

	[JsonProperty("title")]
	[Preserve]
	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0x48")]
	public string Title;

	[JsonProperty("viewer_filter")]
	[JsonConverter(typeof(EnumDescriptionConverter<ChallengeViewerFilter>))]
	[Preserve]
	[Token(Token = "0x4000175")]
	[FieldOffset(Offset = "0x50")]
	public ChallengeViewerFilter ViewerFilter;

	[JsonProperty("visibility")]
	[JsonConverter(typeof(EnumDescriptionConverter<ChallengeVisibility>))]
	[Preserve]
	[Token(Token = "0x4000176")]
	[FieldOffset(Offset = "0x54")]
	public ChallengeVisibility Visibility;

	[Token(Token = "0x600020E")]
	[Address(RVA = "0x2F7341C", Offset = "0x2F6F41C", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x600020F")]
	[Address(RVA = "0x2F73478", Offset = "0x2F6F478", Length = "0x80")]
	public ChallengeOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x6000210")]
	[Address(RVA = "0x2F734F8", Offset = "0x2F6F4F8", Length = "0x8")]
	public void SetDescription(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000211")]
	[Address(RVA = "0x2F73500", Offset = "0x2F6F500", Length = "0x8")]
	public void SetEndDate(DateTime? value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000212")]
	[Address(RVA = "0x2F73508", Offset = "0x2F6F508", Length = "0x8")]
	public void SetIncludeActiveChallenges(bool value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000213")]
	[Address(RVA = "0x2F73510", Offset = "0x2F6F510", Length = "0x8")]
	public void SetIncludeFutureChallenges(bool value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000214")]
	[Address(RVA = "0x2F73518", Offset = "0x2F6F518", Length = "0x8")]
	public void SetIncludePastChallenges(bool value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000215")]
	[Address(RVA = "0x2F73520", Offset = "0x2F6F520", Length = "0x8")]
	public void SetLeaderboardName(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000216")]
	[Address(RVA = "0x2F73528", Offset = "0x2F6F528", Length = "0x8")]
	public void SetStartDate(DateTime? value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000217")]
	[Address(RVA = "0x2F73530", Offset = "0x2F6F530", Length = "0x8")]
	public void SetTitle(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000218")]
	[Address(RVA = "0x2F73538", Offset = "0x2F6F538", Length = "0x8")]
	public void SetViewerFilter(ChallengeViewerFilter value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000219")]
	[Address(RVA = "0x2F73540", Offset = "0x2F6F540", Length = "0x8")]
	public void SetVisibility(ChallengeVisibility value)
	{
	}

	[Token(Token = "0x600021A")]
	[Address(RVA = "0x2F73548", Offset = "0x2F6F548", Length = "0x14")]
	~ChallengeOptions()
	{
	}
}
