using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200013E")]
public class LivestreamingStatus
{
	[JsonProperty("comments_visible")]
	[Preserve]
	[Token(Token = "0x170000ED")]
	[field: Token(Token = "0x40003BC")]
	[field: FieldOffset(Offset = "0x10")]
	public bool CommentsVisible
	{
		[Token(Token = "0x60005B6")]
		[Address(RVA = "0x2F9684C", Offset = "0x2F9284C", Length = "0x8")]
		get;
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0x2F96854", Offset = "0x2F92854", Length = "0x8")]
		set;
	}

	[JsonProperty("is_paused")]
	[Preserve]
	[Token(Token = "0x170000EE")]
	[field: Token(Token = "0x40003BD")]
	[field: FieldOffset(Offset = "0x11")]
	public bool IsPaused
	{
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x2F9685C", Offset = "0x2F9285C", Length = "0x8")]
		get;
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0x2F96864", Offset = "0x2F92864", Length = "0x8")]
		set;
	}

	[JsonProperty("livestreaming_enabled")]
	[Preserve]
	[Token(Token = "0x170000EF")]
	[field: Token(Token = "0x40003BE")]
	[field: FieldOffset(Offset = "0x12")]
	public bool LivestreamingEnabled
	{
		[Token(Token = "0x60005BA")]
		[Address(RVA = "0x2F9686C", Offset = "0x2F9286C", Length = "0x8")]
		get;
		[Token(Token = "0x60005BB")]
		[Address(RVA = "0x2F96874", Offset = "0x2F92874", Length = "0x8")]
		set;
	}

	[JsonProperty("livestreaming_type")]
	[Preserve]
	[Token(Token = "0x170000F0")]
	[field: Token(Token = "0x40003BF")]
	[field: FieldOffset(Offset = "0x14")]
	public int LivestreamingType
	{
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0x2F9687C", Offset = "0x2F9287C", Length = "0x8")]
		get;
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x2F96884", Offset = "0x2F92884", Length = "0x8")]
		set;
	}

	[JsonProperty("mic_enabled")]
	[Preserve]
	[Token(Token = "0x170000F1")]
	[field: Token(Token = "0x40003C0")]
	[field: FieldOffset(Offset = "0x18")]
	public bool MicEnabled
	{
		[Token(Token = "0x60005BE")]
		[Address(RVA = "0x2F9688C", Offset = "0x2F9288C", Length = "0x8")]
		get;
		[Token(Token = "0x60005BF")]
		[Address(RVA = "0x2F96894", Offset = "0x2F92894", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005C0")]
	[Address(RVA = "0x2F9689C", Offset = "0x2F9289C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005C1")]
	[Address(RVA = "0x2F968F8", Offset = "0x2F928F8", Length = "0x8")]
	public LivestreamingStatus()
	{
	}
}
