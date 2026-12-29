using System;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000018")]
public class ClientCredentialsFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x400001F")]
	public const string NoValidClientCredentialsMessage = "At least one complete Client Credential must be configured.";

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1BD5650", Offset = "0x1BD1650", Length = "0x1F8")]
	public override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		configurationProblemMessage = null;
		return false;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1BD5884", Offset = "0x1BD1884", Length = "0x8")]
	public ClientCredentialsFieldValidatorAttribute()
	{
	}
}
