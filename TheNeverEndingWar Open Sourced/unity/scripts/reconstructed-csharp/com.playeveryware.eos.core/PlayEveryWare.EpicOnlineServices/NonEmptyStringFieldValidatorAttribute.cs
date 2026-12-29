using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000023")]
public class NonEmptyStringFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000041")]
	public const string FieldIsEmptyMessage = "The field value is an empty string.";

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x1BD651C", Offset = "0x1BD251C", Length = "0xBC")]
	public unsafe override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		object obj2;
		object obj3;
		if (toValidate != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			if (toValidate == obj)
			{
				if (string.IsNullOrEmpty((string)toValidate))
				{
					// not recovered: Unmanaged memory load: [3CE1090]
					obj2 = 0;
					obj3 = null;
				}
				else
				{
					object obj4 = obj;
					// not recovered: Unmanaged memory load: [v107 @ X8_v8+98]
					obj2 = 0;
					obj3 = 1;
				}
				goto IL_00e4;
			}
			obj3 = null;
		}
		else
		{
			obj3 = toValidate;
		}
		// not recovered: Unmanaged memory load: [3CE1088]
		obj2 = 0;
		goto IL_00e4;
		IL_00e4:
		ref string reference = ref *(string*)obj2;
		// not recovered: Method not found @1833880
		return (byte)(int)obj3 != 0;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x1BD65D8", Offset = "0x1BD25D8", Length = "0x8")]
	public NonEmptyStringFieldValidatorAttribute()
	{
	}
}
