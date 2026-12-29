using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000020")]
public abstract class FieldValidatorAttribute : Attribute
{
	[Token(Token = "0x6000063")]
	public abstract bool FieldValueIsValid(object toValidate, out string configurationProblemMessage);

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x1BD588C", Offset = "0x1BD188C", Length = "0x8")]
	protected FieldValidatorAttribute()
	{
	}
}
