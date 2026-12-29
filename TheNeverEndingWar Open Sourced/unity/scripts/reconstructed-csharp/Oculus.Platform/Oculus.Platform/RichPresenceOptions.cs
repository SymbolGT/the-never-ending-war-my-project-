using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000D5")]
public class RichPresenceOptions
{
	[JsonProperty("api_name")]
	[Preserve]
	[Token(Token = "0x400026C")]
	[FieldOffset(Offset = "0x10")]
	public string ApiName;

	[JsonProperty("deeplink_message_override")]
	[Preserve]
	[Token(Token = "0x400026D")]
	[FieldOffset(Offset = "0x18")]
	public string DeeplinkMessageOverride;

	[JsonProperty("is_joinable")]
	[Preserve]
	[Token(Token = "0x400026E")]
	[FieldOffset(Offset = "0x20")]
	public bool IsJoinable;

	[Token(Token = "0x6000302")]
	[Address(RVA = "0x2F881A0", Offset = "0x2F841A0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000303")]
	[Address(RVA = "0x2F881FC", Offset = "0x2F841FC", Length = "0x68")]
	public RichPresenceOptions()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 24;
		obj3 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x6000304")]
	[Address(RVA = "0x2F88264", Offset = "0x2F84264", Length = "0x8")]
	public void SetApiName(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000305")]
	[Address(RVA = "0x2F8826C", Offset = "0x2F8426C", Length = "0x8")]
	public void SetDeeplinkMessageOverride(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000306")]
	[Address(RVA = "0x2F88274", Offset = "0x2F84274", Length = "0x8")]
	public void SetIsJoinable(bool value)
	{
		IsJoinable = value;
	}

	[Token(Token = "0x6000307")]
	[Address(RVA = "0x2F8827C", Offset = "0x2F8427C", Length = "0x14")]
	~RichPresenceOptions()
	{
		base.Finalize();
	}
}
