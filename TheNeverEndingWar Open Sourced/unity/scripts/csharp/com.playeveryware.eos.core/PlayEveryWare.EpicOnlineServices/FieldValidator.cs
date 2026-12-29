using System.Collections.Generic;
using System.Reflection;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200001F")]
public class FieldValidator
{
	[Token(Token = "0x600005E")]
	[Address(RVA = "0x1BD5A0C", Offset = "0x1BD1A0C", Length = "0x4F0")]
	public static List<FieldValidatorFailure> GetFailingValidatorAttributeOnObject(FieldInfo fieldInfo, object singularValue)
	{
		return null;
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x1BD6020", Offset = "0x1BD2020", Length = "0x2E4")]
	public static List<FieldValidatorFailure> GetFailingValidatorAttributeOnField(FieldInfo fieldInfo, object fieldValue)
	{
		return null;
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x1BD5EFC", Offset = "0x1BD1EFC", Length = "0x124")]
	public static List<FieldValidatorFailure> GetFailingValidatorAttributeOnClass(object target)
	{
		return null;
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1BD6304", Offset = "0x1BD2304", Length = "0xD0")]
	public static bool TryGetFailingValidatorAttributes(object target, out List<FieldValidatorFailure> failingValidatorAttributes)
	{
		failingValidatorAttributes = null;
		return false;
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x1BD63D4", Offset = "0x1BD23D4", Length = "0x8")]
	public FieldValidator()
	{
	}
}
