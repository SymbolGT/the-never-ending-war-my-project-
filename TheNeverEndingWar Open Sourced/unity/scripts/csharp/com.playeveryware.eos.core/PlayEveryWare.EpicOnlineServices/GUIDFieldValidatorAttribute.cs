using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000022")]
public class GUIDFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000040")]
	public const string EmptyGuidMessage = "The field value is an empty Guid.";

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x1BD6418", Offset = "0x1BD2418", Length = "0xFC")]
	public override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		configurationProblemMessage = null;
		return false;
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x1BD6514", Offset = "0x1BD2514", Length = "0x8")]
	public GUIDFieldValidatorAttribute()
	{
	}
}
