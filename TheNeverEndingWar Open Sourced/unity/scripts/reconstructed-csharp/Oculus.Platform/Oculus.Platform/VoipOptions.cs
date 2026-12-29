using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000E9")]
public class VoipOptions
{
	[JsonProperty("bitrate_for_new_connections")]
	[JsonConverter(typeof(EnumDescriptionConverter<VoipBitrate>))]
	[Preserve]
	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x10")]
	public VoipBitrate BitrateForNewConnections;

	[JsonProperty("create_new_connection_use_dtx")]
	[JsonConverter(typeof(EnumDescriptionConverter<VoipDtxState>))]
	[Preserve]
	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x14")]
	public VoipDtxState CreateNewConnectionUseDtx;

	[Token(Token = "0x6000341")]
	[Address(RVA = "0x2F8E788", Offset = "0x2F8A788", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000342")]
	[Address(RVA = "0x2F8E7E4", Offset = "0x2F8A7E4", Length = "0x14")]
	public VoipOptions()
	{
		// not recovered: Unmanaged memory load: [A1CE40]
		BitrateForNewConnections = VoipBitrate.Unknown;
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x6000343")]
	[Address(RVA = "0x2F8E7F8", Offset = "0x2F8A7F8", Length = "0x8")]
	public void SetBitrateForNewConnections(VoipBitrate value)
	{
		BitrateForNewConnections = value;
	}

	[Preserve]
	[Token(Token = "0x6000344")]
	[Address(RVA = "0x2F8E800", Offset = "0x2F8A800", Length = "0x8")]
	public void SetCreateNewConnectionUseDtx(VoipDtxState value)
	{
		CreateNewConnectionUseDtx = value;
	}

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x2F8E808", Offset = "0x2F8A808", Length = "0x14")]
	~VoipOptions()
	{
		base.Finalize();
	}
}
