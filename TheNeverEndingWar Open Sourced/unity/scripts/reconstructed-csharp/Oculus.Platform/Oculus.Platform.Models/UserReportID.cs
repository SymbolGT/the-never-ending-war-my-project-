using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200015F")]
public class UserReportID
{
	[JsonProperty("did_cancel")]
	[Preserve]
	[Token(Token = "0x1700013E")]
	[field: Token(Token = "0x400040D")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DidCancel
	{
		[Token(Token = "0x6000693")]
		[Address(RVA = "0x2F9797C", Offset = "0x2F9397C", Length = "0x8")]
		get;
		[Token(Token = "0x6000694")]
		[Address(RVA = "0x2F97984", Offset = "0x2F93984", Length = "0x8")]
		set;
	}

	[JsonProperty("user_report_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700013F")]
	[field: Token(Token = "0x400040E")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong ID
	{
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x2F9798C", Offset = "0x2F9398C", Length = "0x8")]
		get;
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x2F97994", Offset = "0x2F93994", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000697")]
	[Address(RVA = "0x2F9799C", Offset = "0x2F9399C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000698")]
	[Address(RVA = "0x2F979F8", Offset = "0x2F939F8", Length = "0x8")]
	public UserReportID()
	{
	}
}
