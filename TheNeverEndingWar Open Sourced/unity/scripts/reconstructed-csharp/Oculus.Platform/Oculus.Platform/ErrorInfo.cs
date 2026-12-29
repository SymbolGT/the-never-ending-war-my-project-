using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000023")]
internal class ErrorInfo
{
	[JsonProperty("is_graph_api_error")]
	[Preserve]
	[Token(Token = "0x1700000F")]
	[field: Token(Token = "0x400003B")]
	[field: FieldOffset(Offset = "0x10")]
	public bool IsGraphApiError
	{
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x2F655F4", Offset = "0x2F615F4", Length = "0x8")]
		get;
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x2F655FC", Offset = "0x2F615FC", Length = "0x8")]
		set;
	}

	[JsonProperty("http_code")]
	[Preserve]
	[Token(Token = "0x17000010")]
	[field: Token(Token = "0x400003C")]
	[field: FieldOffset(Offset = "0x14")]
	public int HttpCode
	{
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x2F65604", Offset = "0x2F61604", Length = "0x8")]
		get;
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x2F6560C", Offset = "0x2F6160C", Length = "0x8")]
		set;
	} = -1;

	[JsonProperty("message")]
	[Preserve]
	[Token(Token = "0x17000011")]
	[field: Token(Token = "0x400003D")]
	[field: FieldOffset(Offset = "0x18")]
	public string Message
	{
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x2F65614", Offset = "0x2F61614", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x2F6561C", Offset = "0x2F6161C", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("type")]
	[Preserve]
	[Token(Token = "0x17000012")]
	[field: Token(Token = "0x400003E")]
	[field: FieldOffset(Offset = "0x20")]
	public string Type
	{
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x2F65624", Offset = "0x2F61624", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x2F6562C", Offset = "0x2F6162C", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("code")]
	[Preserve]
	[Token(Token = "0x17000013")]
	[field: Token(Token = "0x400003F")]
	[field: FieldOffset(Offset = "0x28")]
	public int Code
	{
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x2F65634", Offset = "0x2F61634", Length = "0x8")]
		get;
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x2F6563C", Offset = "0x2F6163C", Length = "0x8")]
		set;
	}

	[JsonProperty("error_subcode")]
	[Preserve]
	[Token(Token = "0x17000014")]
	[field: Token(Token = "0x4000040")]
	[field: FieldOffset(Offset = "0x2C")]
	public int ErrorSubcode
	{
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x2F65644", Offset = "0x2F61644", Length = "0x8")]
		get;
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x2F6564C", Offset = "0x2F6164C", Length = "0x8")]
		set;
	}

	[JsonProperty("is_transient")]
	[Preserve]
	[Token(Token = "0x17000015")]
	[field: Token(Token = "0x4000041")]
	[field: FieldOffset(Offset = "0x30")]
	public bool IsTransient
	{
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x2F65654", Offset = "0x2F61654", Length = "0x8")]
		get;
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x2F6565C", Offset = "0x2F6165C", Length = "0x8")]
		set;
	}

	[JsonProperty("error_user_title")]
	[Preserve]
	[Token(Token = "0x17000016")]
	[field: Token(Token = "0x4000042")]
	[field: FieldOffset(Offset = "0x38")]
	public string ErrorUserTitle
	{
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x2F65664", Offset = "0x2F61664", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x2F6566C", Offset = "0x2F6166C", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("error_user_msg")]
	[Preserve]
	[Token(Token = "0x17000017")]
	[field: Token(Token = "0x4000043")]
	[field: FieldOffset(Offset = "0x40")]
	public string ErrorUserMsg
	{
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x2F65674", Offset = "0x2F61674", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x2F6567C", Offset = "0x2F6167C", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("fbtrace_id")]
	[Preserve]
	[Token(Token = "0x17000018")]
	[field: Token(Token = "0x4000044")]
	[field: FieldOffset(Offset = "0x48")]
	public string FbtraceId
	{
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x2F65684", Offset = "0x2F61684", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x2F6568C", Offset = "0x2F6168C", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x2F65694", Offset = "0x2F61694", Length = "0x10")]
	public ErrorInfo()
	{
	}
}
