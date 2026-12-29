using System;

namespace Obfuz;

[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
[Token(Token = "0x2000010")]
public class ObfuzIgnoreAttribute : Attribute
{
	[Token(Token = "0x17000005")]
	[field: Token(Token = "0x4000005")]
	[field: FieldOffset(Offset = "0x10")]
	public ObfuzScope Scope
	{
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x2F5ED5C", Offset = "0x2F5AD5C", Length = "0x8")]
		get;
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x2F5ED64", Offset = "0x2F5AD64", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000006")]
	[field: Token(Token = "0x4000006")]
	[field: FieldOffset(Offset = "0x14")]
	public bool ApplyToNestedTypes
	{
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x2F5ED6C", Offset = "0x2F5AD6C", Length = "0x8")]
		get;
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x2F5ED74", Offset = "0x2F5AD74", Length = "0x8")]
		set;
	} = true;

	[Token(Token = "0x17000007")]
	[field: Token(Token = "0x4000007")]
	[field: FieldOffset(Offset = "0x15")]
	public bool ApplyToChildTypes
	{
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x2F5ED7C", Offset = "0x2F5AD7C", Length = "0x8")]
		get;
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x2F5ED84", Offset = "0x2F5AD84", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x2F5ED8C", Offset = "0x2F5AD8C", Length = "0x30")]
	public ObfuzIgnoreAttribute(ObfuzScope scope = ObfuzScope.All)
	{
		Scope = scope;
	}
}
