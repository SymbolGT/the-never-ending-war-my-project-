using System;
using System.Runtime.CompilerServices;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
[Token(Token = "0x2000019")]
public class ConfigFieldAttribute : Attribute
{
	[Token(Token = "0x17000005")]
	[field: Token(Token = "0x4000020")]
	[field: FieldOffset(Offset = "0x10")]
	public string Label
	{
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x1BD5894", Offset = "0x1BD1894", Length = "0x8")]
		get;
	}

	[Token(Token = "0x17000006")]
	[field: Token(Token = "0x4000021")]
	[field: FieldOffset(Offset = "0x18")]
	public string ToolTip
	{
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x1BD589C", Offset = "0x1BD189C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x1BD58A4", Offset = "0x1BD18A4", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000007")]
	[field: Token(Token = "0x4000022")]
	[field: FieldOffset(Offset = "0x20")]
	public int Group
	{
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x1BD58AC", Offset = "0x1BD18AC", Length = "0x8")]
		get;
	}

	[Token(Token = "0x17000008")]
	[field: Token(Token = "0x4000023")]
	[field: FieldOffset(Offset = "0x28")]
	public string HelpURL
	{
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x1BD58B4", Offset = "0x1BD18B4", Length = "0x8")]
		get;
	}

	[Token(Token = "0x17000009")]
	[field: Token(Token = "0x4000024")]
	[field: FieldOffset(Offset = "0x30")]
	public ConfigFieldType FieldType
	{
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x1BD58BC", Offset = "0x1BD18BC", Length = "0x8")]
		get;
	}

	[Token(Token = "0x1700000A")]
	[field: Token(Token = "0x4000025")]
	[field: FieldOffset(Offset = "0x34")]
	public PlatformManager.Platform PlatformsEnabledOn
	{
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x1BD58C4", Offset = "0x1BD18C4", Length = "0x8")]
		get;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1BD58CC", Offset = "0x1BD18CC", Length = "0x38")]
	public ConfigFieldAttribute(PlatformManager.Platform enabledOn, string label, ConfigFieldType type, string tooltip = null, int group = -1, string helpUrl = null)
		: this(label, type, tooltip, group, helpUrl)
	{
		PlatformsEnabledOn = enabledOn;
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1BD55CC", Offset = "0x1BD15CC", Length = "0x84")]
	public ConfigFieldAttribute(string label, ConfigFieldType type, string tooltip = null, int group = -1, string helpUrl = null)
	{
		PlatformsEnabledOn = PlatformManager.Platform.Any;
		object obj = this + 40;
		obj = helpUrl;
		// not recovered: Method not found @1833880
		object obj2 = this + 16;
		obj2 = label;
		// not recovered: Method not found @1833880
		object obj3 = this + 24;
		obj3 = tooltip;
		// not recovered: Method not found @1833880
	}
}
