using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000161")]
public class SystemVoipState
{
	[JsonProperty("microphone_muted")]
	[JsonConverter(typeof(EnumDescriptionConverter<VoipMuteState>))]
	[Preserve]
	[Token(Token = "0x17000141")]
	[field: Token(Token = "0x4000410")]
	[field: FieldOffset(Offset = "0x10")]
	public VoipMuteState MicrophoneMuted
	{
		[Token(Token = "0x600069D")]
		[Address(RVA = "0x2F97A74", Offset = "0x2F93A74", Length = "0x8")]
		get;
		[Token(Token = "0x600069E")]
		[Address(RVA = "0x2F97A7C", Offset = "0x2F93A7C", Length = "0x8")]
		set;
	}

	[JsonProperty("passthrough")]
	[Preserve]
	[Token(Token = "0x17000142")]
	[field: Token(Token = "0x4000411")]
	[field: FieldOffset(Offset = "0x14")]
	public bool Passthrough
	{
		[Token(Token = "0x600069F")]
		[Address(RVA = "0x2F97A84", Offset = "0x2F93A84", Length = "0x8")]
		get;
		[Token(Token = "0x60006A0")]
		[Address(RVA = "0x2F97A8C", Offset = "0x2F93A8C", Length = "0x8")]
		set;
	}

	[JsonProperty("shared_memory_handle")]
	[Preserve]
	[Token(Token = "0x17000143")]
	[field: Token(Token = "0x4000412")]
	[field: FieldOffset(Offset = "0x18")]
	public int SharedMemoryHandle
	{
		[Token(Token = "0x60006A1")]
		[Address(RVA = "0x2F97A94", Offset = "0x2F93A94", Length = "0x8")]
		get;
		[Token(Token = "0x60006A2")]
		[Address(RVA = "0x2F97A9C", Offset = "0x2F93A9C", Length = "0x8")]
		set;
	}

	[JsonProperty("status")]
	[JsonConverter(typeof(EnumDescriptionConverter<SystemVoipStatus>))]
	[Preserve]
	[Token(Token = "0x17000144")]
	[field: Token(Token = "0x4000413")]
	[field: FieldOffset(Offset = "0x1C")]
	public SystemVoipStatus Status
	{
		[Token(Token = "0x60006A3")]
		[Address(RVA = "0x2F97AA4", Offset = "0x2F93AA4", Length = "0x8")]
		get;
		[Token(Token = "0x60006A4")]
		[Address(RVA = "0x2F97AAC", Offset = "0x2F93AAC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x2F97AB4", Offset = "0x2F93AB4", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x2F97B10", Offset = "0x2F93B10", Length = "0x8")]
	public SystemVoipState()
	{
	}
}
