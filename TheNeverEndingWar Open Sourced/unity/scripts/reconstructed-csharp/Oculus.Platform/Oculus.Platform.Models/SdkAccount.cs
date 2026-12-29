using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000158")]
public class SdkAccount
{
	[JsonProperty("account_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<SdkAccountType>))]
	[Preserve]
	[Token(Token = "0x1700012B")]
	[field: Token(Token = "0x40003FA")]
	[field: FieldOffset(Offset = "0x10")]
	public SdkAccountType AccountType
	{
		[Token(Token = "0x6000662")]
		[Address(RVA = "0x2F975E4", Offset = "0x2F935E4", Length = "0x8")]
		get;
		[Token(Token = "0x6000663")]
		[Address(RVA = "0x2F975EC", Offset = "0x2F935EC", Length = "0x8")]
		set;
	}

	[JsonProperty("user_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700012C")]
	[field: Token(Token = "0x40003FB")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong UserId
	{
		[Token(Token = "0x6000664")]
		[Address(RVA = "0x2F975F4", Offset = "0x2F935F4", Length = "0x8")]
		get;
		[Token(Token = "0x6000665")]
		[Address(RVA = "0x2F975FC", Offset = "0x2F935FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000666")]
	[Address(RVA = "0x2F97604", Offset = "0x2F93604", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x2F97660", Offset = "0x2F93660", Length = "0x8")]
	public SdkAccount()
	{
	}
}
