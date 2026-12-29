using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
[Token(Token = "0x2000024")]
public class PlatformDependentConfigFieldAttribute : Attribute
{
	[Token(Token = "0x1700000F")]
	[field: Token(Token = "0x4000042")]
	[field: FieldOffset(Offset = "0x10")]
	public string Label
	{
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x1BD65E0", Offset = "0x1BD25E0", Length = "0x8")]
		get;
	}

	[Token(Token = "0x17000010")]
	[field: Token(Token = "0x4000043")]
	[field: FieldOffset(Offset = "0x18")]
	public string ToolTip
	{
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x1BD65E8", Offset = "0x1BD25E8", Length = "0x8")]
		get;
	}

	[Token(Token = "0x17000011")]
	[field: Token(Token = "0x4000044")]
	[field: FieldOffset(Offset = "0x20")]
	public int Group
	{
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x1BD65F0", Offset = "0x1BD25F0", Length = "0x8")]
		get;
	}

	[Token(Token = "0x17000012")]
	[field: Token(Token = "0x4000045")]
	[field: FieldOffset(Offset = "0x24")]
	public ConfigFieldType FieldType
	{
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x1BD65F8", Offset = "0x1BD25F8", Length = "0x8")]
		get;
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x1BD6600", Offset = "0x1BD2600", Length = "0x5C")]
	public PlatformDependentConfigFieldAttribute(PlatformManager.Platform supportedPlatforms, string label, ConfigFieldType type, string tooltip = null, int group = -1)
	{
		object obj = this + 16;
		obj = label;
		// not recovered: Method not found @1833880
		object obj2 = this + 24;
		obj2 = tooltip;
		// not recovered: Method not found @1833880
	}
}
