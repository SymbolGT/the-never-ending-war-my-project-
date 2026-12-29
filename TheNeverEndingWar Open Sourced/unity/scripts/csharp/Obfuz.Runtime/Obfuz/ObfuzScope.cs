using System;
using Cpp2ILInjected;

namespace Obfuz;

[Flags]
[Token(Token = "0x2000011")]
public enum ObfuzScope
{
	[Token(Token = "0x4000009")]
	None = 0,
	[Token(Token = "0x400000A")]
	TypeName = 1,
	[Token(Token = "0x400000B")]
	Field = 2,
	[Token(Token = "0x400000C")]
	MethodName = 4,
	[Token(Token = "0x400000D")]
	MethodParameter = 8,
	[Token(Token = "0x400000E")]
	MethodBody = 0x10,
	[Token(Token = "0x400000F")]
	Method = MethodName | MethodParameter | MethodBody,
	[Token(Token = "0x4000010")]
	PropertyName = 0x20,
	[Token(Token = "0x4000011")]
	PropertyGetterSetterName = 0x40,
	[Token(Token = "0x4000012")]
	Property = PropertyName | PropertyGetterSetterName,
	[Token(Token = "0x4000013")]
	EventName = 0x100,
	[Token(Token = "0x4000014")]
	EventAddRemoveFireName = 0x200,
	[Token(Token = "0x4000015")]
	Event = PropertyGetterSetterName | EventName,
	[Token(Token = "0x4000016")]
	Module = 0x1000,
	[Token(Token = "0x4000017")]
	All = Method | Property | TypeName | Field | EventName
}
