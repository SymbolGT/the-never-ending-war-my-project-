using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x200001D")]
public class ExpandFieldAttribute : Attribute
{
	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1BD59C0", Offset = "0x1BD19C0", Length = "0x8")]
	public ExpandFieldAttribute()
	{
	}
}
