using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000109")]
public class AssetDetails
{
	[JsonProperty("asset_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700004E")]
	[field: Token(Token = "0x4000319")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong AssetId
	{
		[Token(Token = "0x6000417")]
		[Address(RVA = "0x2F9491C", Offset = "0x2F9091C", Length = "0x8")]
		get;
		[Token(Token = "0x6000418")]
		[Address(RVA = "0x2F94924", Offset = "0x2F90924", Length = "0x8")]
		set;
	}

	[JsonProperty("asset_type")]
	[Preserve]
	[Token(Token = "0x1700004F")]
	[field: Token(Token = "0x400031A")]
	[field: FieldOffset(Offset = "0x18")]
	public string AssetType
	{
		[Token(Token = "0x6000419")]
		[Address(RVA = "0x2F9492C", Offset = "0x2F9092C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600041A")]
		[Address(RVA = "0x2F94934", Offset = "0x2F90934", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("download_status")]
	[Preserve]
	[Token(Token = "0x17000050")]
	[field: Token(Token = "0x400031B")]
	[field: FieldOffset(Offset = "0x20")]
	public string DownloadStatus
	{
		[Token(Token = "0x600041B")]
		[Address(RVA = "0x2F9493C", Offset = "0x2F9093C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600041C")]
		[Address(RVA = "0x2F94944", Offset = "0x2F90944", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("filepath")]
	[Preserve]
	[Token(Token = "0x17000051")]
	[field: Token(Token = "0x400031C")]
	[field: FieldOffset(Offset = "0x28")]
	public string Filepath
	{
		[Token(Token = "0x600041D")]
		[Address(RVA = "0x2F9494C", Offset = "0x2F9094C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600041E")]
		[Address(RVA = "0x2F94954", Offset = "0x2F90954", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("iap_status")]
	[Preserve]
	[Token(Token = "0x17000052")]
	[field: Token(Token = "0x400031D")]
	[field: FieldOffset(Offset = "0x30")]
	public string IapStatus
	{
		[Token(Token = "0x600041F")]
		[Address(RVA = "0x2F9495C", Offset = "0x2F9095C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000420")]
		[Address(RVA = "0x2F94964", Offset = "0x2F90964", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("language")]
	[Preserve]
	[Token(Token = "0x17000053")]
	[field: Token(Token = "0x400031E")]
	[field: FieldOffset(Offset = "0x38")]
	public LanguagePackInfo LanguageOptional
	{
		[Token(Token = "0x6000421")]
		[Address(RVA = "0x2F9496C", Offset = "0x2F9096C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000422")]
		[Address(RVA = "0x2F94974", Offset = "0x2F90974", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("metadata")]
	[Preserve]
	[Token(Token = "0x17000054")]
	[field: Token(Token = "0x400031F")]
	[field: FieldOffset(Offset = "0x40")]
	public string Metadata
	{
		[Token(Token = "0x6000423")]
		[Address(RVA = "0x2F9497C", Offset = "0x2F9097C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000424")]
		[Address(RVA = "0x2F94984", Offset = "0x2F90984", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x17000055")]
	[field: Token(Token = "0x4000320")]
	[field: FieldOffset(Offset = "0x48")]
	public string Name
	{
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x2F9498C", Offset = "0x2F9098C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x2F94994", Offset = "0x2F90994", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000427")]
	[Address(RVA = "0x2F9499C", Offset = "0x2F9099C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000428")]
	[Address(RVA = "0x2F949F8", Offset = "0x2F909F8", Length = "0x8")]
	public AssetDetails()
	{
	}
}
