using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000154")]
public class LinkedAccount
{
	[JsonProperty("access_token")]
	[Preserve]
	[Token(Token = "0x1700011D")]
	[field: Token(Token = "0x40003EC")]
	[field: FieldOffset(Offset = "0x10")]
	public string AccessToken
	{
		[Token(Token = "0x600063F")]
		[Address(RVA = "0x2F97390", Offset = "0x2F93390", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000640")]
		[Address(RVA = "0x2F97398", Offset = "0x2F93398", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("service_provider")]
	[JsonConverter(typeof(EnumDescriptionConverter<ServiceProvider>))]
	[Preserve]
	[Token(Token = "0x1700011E")]
	[field: Token(Token = "0x40003ED")]
	[field: FieldOffset(Offset = "0x18")]
	public ServiceProvider ServiceProvider
	{
		[Token(Token = "0x6000641")]
		[Address(RVA = "0x2F973A0", Offset = "0x2F933A0", Length = "0x8")]
		get;
		[Token(Token = "0x6000642")]
		[Address(RVA = "0x2F973A8", Offset = "0x2F933A8", Length = "0x8")]
		set;
	}

	[JsonProperty("user_id")]
	[Preserve]
	[Token(Token = "0x1700011F")]
	[field: Token(Token = "0x40003EE")]
	[field: FieldOffset(Offset = "0x20")]
	public string UserId
	{
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x2F973B0", Offset = "0x2F933B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000644")]
		[Address(RVA = "0x2F973B8", Offset = "0x2F933B8", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000645")]
	[Address(RVA = "0x2F973C0", Offset = "0x2F933C0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000646")]
	[Address(RVA = "0x2F9741C", Offset = "0x2F9341C", Length = "0x8")]
	public LinkedAccount()
	{
	}
}
