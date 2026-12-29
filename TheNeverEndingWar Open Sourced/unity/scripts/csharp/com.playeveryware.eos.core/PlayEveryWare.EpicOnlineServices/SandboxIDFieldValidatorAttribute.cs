using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000026")]
public class SandboxIDFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000047")]
	private const string InvalidSandboxIdMessage = "SandboxId is invalid or empty.";

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x1BD6898", Offset = "0x1BD2898", Length = "0xE8")]
	public override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		configurationProblemMessage = null;
		return false;
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x1BD6ADC", Offset = "0x1BD2ADC", Length = "0x8")]
	public SandboxIDFieldValidatorAttribute()
	{
	}
}
