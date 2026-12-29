using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200010B")]
public class AssetFileDeleteResult
{
	[JsonProperty("asset_file_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000056")]
	[field: Token(Token = "0x4000321")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong AssetFileId
	{
		[Token(Token = "0x600042A")]
		[Address(RVA = "0x2F94A48", Offset = "0x2F90A48", Length = "0x8")]
		get;
		[Token(Token = "0x600042B")]
		[Address(RVA = "0x2F94A50", Offset = "0x2F90A50", Length = "0x8")]
		set;
	}

	[JsonProperty("asset_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000057")]
	[field: Token(Token = "0x4000322")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong AssetId
	{
		[Token(Token = "0x600042C")]
		[Address(RVA = "0x2F94A58", Offset = "0x2F90A58", Length = "0x8")]
		get;
		[Token(Token = "0x600042D")]
		[Address(RVA = "0x2F94A60", Offset = "0x2F90A60", Length = "0x8")]
		set;
	}

	[JsonProperty("filepath")]
	[Preserve]
	[Token(Token = "0x17000058")]
	[field: Token(Token = "0x4000323")]
	[field: FieldOffset(Offset = "0x20")]
	public string Filepath
	{
		[Token(Token = "0x600042E")]
		[Address(RVA = "0x2F94A68", Offset = "0x2F90A68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600042F")]
		[Address(RVA = "0x2F94A70", Offset = "0x2F90A70", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("success")]
	[Preserve]
	[Token(Token = "0x17000059")]
	[field: Token(Token = "0x4000324")]
	[field: FieldOffset(Offset = "0x28")]
	public bool Success
	{
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x2F94A78", Offset = "0x2F90A78", Length = "0x8")]
		get;
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x2F94A80", Offset = "0x2F90A80", Length = "0x8")]
		set;
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x1700005A")]
	[field: Token(Token = "0x4000325")]
	[field: FieldOffset(Offset = "0x30")]
	public string Name
	{
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x2F94A88", Offset = "0x2F90A88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x2F94A90", Offset = "0x2F90A90", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000434")]
	[Address(RVA = "0x2F94A98", Offset = "0x2F90A98", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000435")]
	[Address(RVA = "0x2F94AF4", Offset = "0x2F90AF4", Length = "0x8")]
	public AssetFileDeleteResult()
	{
	}
}
