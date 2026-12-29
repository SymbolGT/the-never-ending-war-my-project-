using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000025")]
public class ProductionEnvironmentsFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000046")]
	public const string NoValidDeploymentMessage = "At least one complete deployment must be configured.";

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x1BD665C", Offset = "0x1BD265C", Length = "0xF8")]
	public override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		configurationProblemMessage = null;
		return false;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x1BD6890", Offset = "0x1BD2890", Length = "0x8")]
	public ProductionEnvironmentsFieldValidatorAttribute()
	{
	}
}
