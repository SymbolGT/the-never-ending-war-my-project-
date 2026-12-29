using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000022")]
public class GUIDFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000040")]
	public const string EmptyGuidMessage = "The field value is an empty Guid.";

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x1BD6418", Offset = "0x1BD2418", Length = "0xFC")]
	public unsafe override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		object obj4;
		ref string reference;
		ref string reference2;
		if (toValidate != null)
		{
			// not recovered: Unmanaged memory load: [3CE1080]
			object obj = 0;
			if (toValidate == obj)
			{
				// not recovered: Method not found @1833988
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v113 @ X0_v10+98]
				object obj3 = 0;
				// not recovered: Method not found @1833988
				object objA = default;
				object objB = default;
				if (object.Equals(objA, objB))
				{
					// not recovered: Unmanaged memory load: [3CE1070]
					obj4 = 0;
					reference = ref *(string*)null;
					goto IL_012c;
				}
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v150 @ X8_v12+98]
				object obj7 = 0;
				reference2 = ref *(string*)obj7;
				// not recovered: Method not found @1833880
				return true;
			}
		}
		// not recovered: Unmanaged memory load: [3CE1078]
		obj4 = 0;
		reference = ref configurationProblemMessage;
		goto IL_012c;
		IL_012c:
		reference2 = ref *(string*)obj4;
		// not recovered: Method not found @1833880
		return false;
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x1BD6514", Offset = "0x1BD2514", Length = "0x8")]
	public GUIDFieldValidatorAttribute()
	{
	}
}
