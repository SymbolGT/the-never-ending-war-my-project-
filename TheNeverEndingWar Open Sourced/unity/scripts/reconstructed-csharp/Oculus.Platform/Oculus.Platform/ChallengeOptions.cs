using System;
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
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x600020F")]
	[Address(RVA = "0x2F73478", Offset = "0x2F6F478", Length = "0x80")]
	public ChallengeOptions()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		IncludeActiveChallenges = true;
		object obj3 = this + 48;
		obj3 = obj;
		// not recovered: Method not found @1833880
		object obj4 = this + 72;
		obj4 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x6000210")]
	[Address(RVA = "0x2F734F8", Offset = "0x2F6F4F8", Length = "0x8")]
	public void SetDescription(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000211")]
	[Address(RVA = "0x2F73500", Offset = "0x2F6F500", Length = "0x8")]
	public void SetEndDate(DateTime? value)
	{
		EndDate = value;
	}

	[Preserve]
	[Token(Token = "0x6000212")]
	[Address(RVA = "0x2F73508", Offset = "0x2F6F508", Length = "0x8")]
	public void SetIncludeActiveChallenges(bool value)
	{
		IncludeActiveChallenges = value;
	}

	[Preserve]
	[Token(Token = "0x6000213")]
	[Address(RVA = "0x2F73510", Offset = "0x2F6F510", Length = "0x8")]
	public void SetIncludeFutureChallenges(bool value)
	{
		IncludeFutureChallenges = value;
	}

	[Preserve]
	[Token(Token = "0x6000214")]
	[Address(RVA = "0x2F73518", Offset = "0x2F6F518", Length = "0x8")]
	public void SetIncludePastChallenges(bool value)
	{
		IncludePastChallenges = value;
	}

	[Preserve]
	[Token(Token = "0x6000215")]
	[Address(RVA = "0x2F73520", Offset = "0x2F6F520", Length = "0x8")]
	public void SetLeaderboardName(string value)
	{
		object obj = this + 48;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000216")]
	[Address(RVA = "0x2F73528", Offset = "0x2F6F528", Length = "0x8")]
	public void SetStartDate(DateTime? value)
	{
		StartDate = value;
	}

	[Preserve]
	[Token(Token = "0x6000217")]
	[Address(RVA = "0x2F73530", Offset = "0x2F6F530", Length = "0x8")]
	public void SetTitle(string value)
	{
		object obj = this + 72;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000218")]
	[Address(RVA = "0x2F73538", Offset = "0x2F6F538", Length = "0x8")]
	public void SetViewerFilter(ChallengeViewerFilter value)
	{
		ViewerFilter = value;
	}

	[Preserve]
	[Token(Token = "0x6000219")]
	[Address(RVA = "0x2F73540", Offset = "0x2F6F540", Length = "0x8")]
	public void SetVisibility(ChallengeVisibility value)
	{
		Visibility = value;
	}

	[Token(Token = "0x600021A")]
	[Address(RVA = "0x2F73548", Offset = "0x2F6F548", Length = "0x14")]
	~ChallengeOptions()
	{
		base.Finalize();
	}
}
