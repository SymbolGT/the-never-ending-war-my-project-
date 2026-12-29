using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000C9")]
public class NetSyncOptions
{
	[JsonProperty("voip_group")]
	[Preserve]
	[Token(Token = "0x4000232")]
	[FieldOffset(Offset = "0x10")]
	public string VoipGroup;

	[JsonProperty("voip_stream_default")]
	[JsonConverter(typeof(EnumDescriptionConverter<NetSyncVoipStreamMode>))]
	[Preserve]
	[Token(Token = "0x4000233")]
	[FieldOffset(Offset = "0x18")]
	public NetSyncVoipStreamMode VoipStreamDefault;

	[JsonProperty("zone_id")]
	[Preserve]
	[Token(Token = "0x4000234")]
	[FieldOffset(Offset = "0x20")]
	public string ZoneId;

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x2F8513C", Offset = "0x2F8113C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x2F85198", Offset = "0x2F81198", Length = "0x70")]
	public NetSyncOptions()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		VoipStreamDefault = NetSyncVoipStreamMode.Ambisonic;
		object obj3 = this + 32;
		obj3 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x2F85208", Offset = "0x2F81208", Length = "0x8")]
	public void SetVoipGroup(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x2F85210", Offset = "0x2F81210", Length = "0x8")]
	public void SetVoipStreamDefault(NetSyncVoipStreamMode value)
	{
		VoipStreamDefault = value;
	}

	[Preserve]
	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x2F85218", Offset = "0x2F81218", Length = "0x8")]
	public void SetZoneId(string value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x2F85220", Offset = "0x2F81220", Length = "0x14")]
	~NetSyncOptions()
	{
		base.Finalize();
	}
}
