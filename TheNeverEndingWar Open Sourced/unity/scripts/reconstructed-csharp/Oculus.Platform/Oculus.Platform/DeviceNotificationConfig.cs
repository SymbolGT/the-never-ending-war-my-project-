using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000D0")]
public class DeviceNotificationConfig
{
	[JsonProperty("title")]
	[Preserve]
	[Token(Token = "0x4000257")]
	[FieldOffset(Offset = "0x10")]
	public string Title;

	[JsonProperty("message")]
	[Preserve]
	[Token(Token = "0x4000258")]
	[FieldOffset(Offset = "0x18")]
	public string Message;

	[JsonProperty("media_attachment_uri")]
	[Preserve]
	[Token(Token = "0x4000259")]
	[FieldOffset(Offset = "0x20")]
	public string MediaAttachmentUri;

	[JsonProperty("ndid")]
	[Preserve]
	[Token(Token = "0x400025A")]
	[FieldOffset(Offset = "0x28")]
	public string Ndid;

	[JsonProperty("is_toast_only")]
	[Preserve]
	[Token(Token = "0x400025B")]
	[FieldOffset(Offset = "0x30")]
	public bool IsToastOnly;

	[JsonProperty("app_package_name_for_app_icon")]
	[Preserve]
	[Token(Token = "0x400025C")]
	[FieldOffset(Offset = "0x38")]
	public string AppPackageNameForAppIcon;

	[JsonProperty("action_display_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<ActionDisplayType>))]
	[Preserve]
	[Token(Token = "0x400025D")]
	[FieldOffset(Offset = "0x40")]
	public ActionDisplayType ActionDisplayType;

	[JsonProperty("action_title")]
	[Preserve]
	[Token(Token = "0x400025E")]
	[FieldOffset(Offset = "0x48")]
	public string ActionTitle;

	[JsonProperty("action_icon")]
	[JsonConverter(typeof(EnumDescriptionConverter<ActionIcon>))]
	[Preserve]
	[Token(Token = "0x400025F")]
	[FieldOffset(Offset = "0x50")]
	public ActionIcon ActionIcon;

	[JsonProperty("action_app_id")]
	[Preserve]
	[Token(Token = "0x4000260")]
	[FieldOffset(Offset = "0x58")]
	public string ActionAppId;

	[JsonProperty("action_package_name")]
	[Preserve]
	[Token(Token = "0x4000261")]
	[FieldOffset(Offset = "0x60")]
	public string ActionPackageName;

	[JsonProperty("action_intent_data")]
	[Preserve]
	[Token(Token = "0x4000262")]
	[FieldOffset(Offset = "0x68")]
	public string ActionIntentData;

	[JsonProperty("action_intent_extras")]
	[Preserve]
	[Token(Token = "0x4000263")]
	[FieldOffset(Offset = "0x70")]
	public string ActionIntentExtras;

	[JsonProperty("body_click_intent_data")]
	[Preserve]
	[Token(Token = "0x4000264")]
	[FieldOffset(Offset = "0x78")]
	public string BodyClickIntentData;

	[JsonProperty("display_duration")]
	[JsonConverter(typeof(EnumDescriptionConverter<NotificationDisplayDuration>))]
	[Preserve]
	[Token(Token = "0x4000265")]
	[FieldOffset(Offset = "0x80")]
	public NotificationDisplayDuration DisplayDuration;

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x2F858EC", Offset = "0x2F818EC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x2F85948", Offset = "0x2F81948", Length = "0x68")]
	public DeviceNotificationConfig()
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
	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x2F859B0", Offset = "0x2F819B0", Length = "0x8")]
	public void SetTitle(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x2F859B8", Offset = "0x2F819B8", Length = "0x8")]
	public void SetMessage(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x2F859C0", Offset = "0x2F819C0", Length = "0x8")]
	public void SetMediaAttachmentUri(string value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x2F859C8", Offset = "0x2F819C8", Length = "0x8")]
	public void SetNdid(string value)
	{
		object obj = this + 40;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x2F859D0", Offset = "0x2F819D0", Length = "0x8")]
	public void SetIsToastOnly(bool value)
	{
		IsToastOnly = value;
	}

	[Preserve]
	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x2F859D8", Offset = "0x2F819D8", Length = "0x8")]
	public void SetAppPackageNameForAppIcon(string value)
	{
		object obj = this + 56;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x2F859E0", Offset = "0x2F819E0", Length = "0x8")]
	public void SetActionDisplayType(ActionDisplayType value)
	{
		ActionDisplayType = value;
	}

	[Preserve]
	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x2F859E8", Offset = "0x2F819E8", Length = "0x8")]
	public void SetActionTitle(string value)
	{
		object obj = this + 72;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x2F859F0", Offset = "0x2F819F0", Length = "0x8")]
	public void SetActionIcon(ActionIcon value)
	{
		ActionIcon = value;
	}

	[Preserve]
	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x2F859F8", Offset = "0x2F819F8", Length = "0x8")]
	public void SetActionAppId(string value)
	{
		object obj = this + 88;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x2F85A00", Offset = "0x2F81A00", Length = "0x8")]
	public void SetActionPackageName(string value)
	{
		object obj = this + 96;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x2F85A08", Offset = "0x2F81A08", Length = "0x8")]
	public void SetActionIntentData(string value)
	{
		object obj = this + 104;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x2F85A10", Offset = "0x2F81A10", Length = "0x8")]
	public void SetActionIntentExtras(string value)
	{
		object obj = this + 112;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x2F85A18", Offset = "0x2F81A18", Length = "0x8")]
	public void SetBodyClickIntentData(string value)
	{
		object obj = this + 120;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x2F85A20", Offset = "0x2F81A20", Length = "0x8")]
	public void SetDisplayDuration(NotificationDisplayDuration value)
	{
		DisplayDuration = value;
	}

	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x2F85A28", Offset = "0x2F81A28", Length = "0x14")]
	~DeviceNotificationConfig()
	{
		base.Finalize();
	}
}
