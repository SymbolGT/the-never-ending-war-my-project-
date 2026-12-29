using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Class)]
[Token(Token = "0x200001B")]
public class ConfigGroupAttribute : Attribute
{
	[Token(Token = "0x1700000B")]
	[field: Token(Token = "0x4000039")]
	[field: FieldOffset(Offset = "0x10")]
	public string Label
	{
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1BD5904", Offset = "0x1BD1904", Length = "0x8")]
		get;
	}

	[Token(Token = "0x1700000C")]
	[field: Token(Token = "0x400003A")]
	[field: FieldOffset(Offset = "0x18")]
	public bool Collapsible
	{
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x1BD590C", Offset = "0x1BD190C", Length = "0x8")]
		get;
	}

	[Token(Token = "0x1700000D")]
	[field: Token(Token = "0x400003B")]
	[field: FieldOffset(Offset = "0x20")]
	public string[] GroupLabels
	{
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x1BD5914", Offset = "0x1BD1914", Length = "0x8")]
		get;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1BD591C", Offset = "0x1BD191C", Length = "0x3C")]
	public ConfigGroupAttribute(string label, bool collapsible = true)
	{
		object obj = this + 16;
		obj = label;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1BD5958", Offset = "0x1BD1958", Length = "0x54")]
	public ConfigGroupAttribute(string label, string[] groupLabels, bool collapsible = true)
	{
		object obj = this + 16;
		obj = label;
		// not recovered: Method not found @1833880
		object obj2 = this + 32;
		obj2 = groupLabels;
		// not recovered: Method not found @1833880
	}
}
