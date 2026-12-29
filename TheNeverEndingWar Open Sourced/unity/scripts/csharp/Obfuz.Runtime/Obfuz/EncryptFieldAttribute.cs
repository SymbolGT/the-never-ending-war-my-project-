using System;
using Cpp2ILInjected;

namespace Obfuz;

[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
[Token(Token = "0x2000004")]
public class EncryptFieldAttribute : Attribute
{
	[Token(Token = "0x600000F")]
	[Address(RVA = "0x2F5D240", Offset = "0x2F59240", Length = "0x8")]
	public EncryptFieldAttribute()
	{
	}
}
