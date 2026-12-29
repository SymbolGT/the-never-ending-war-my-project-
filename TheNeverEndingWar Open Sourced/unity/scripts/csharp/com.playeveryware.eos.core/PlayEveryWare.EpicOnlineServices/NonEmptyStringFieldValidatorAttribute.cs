using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000023")]
public class NonEmptyStringFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000041")]
	public const string FieldIsEmptyMessage = "The field value is an empty string.";

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x1BD651C", Offset = "0x1BD251C", Length = "0xBC")]
	public override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		configurationProblemMessage = null;
		return false;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x1BD65D8", Offset = "0x1BD25D8", Length = "0x8")]
	public NonEmptyStringFieldValidatorAttribute()
	{
	}
}
