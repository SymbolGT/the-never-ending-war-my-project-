using System;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000026")]
public class SandboxIDFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000047")]
	private const string InvalidSandboxIdMessage = "SandboxId is invalid or empty.";

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x1BD6898", Offset = "0x1BD2898", Length = "0xE8")]
	public unsafe override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		object obj5;
		object obj6;
		if (toValidate != null)
		{
			// not recovered: Unmanaged memory load: [3CE10B0]
			object obj = 0;
			if (toValidate == obj)
			{
				SandboxId sandboxId = default;
				bool flag = sandboxId.IsValid();
				bool flag2 = !flag;
				object obj2 = !flag2;
				if (obj2 != null || sandboxId.IsEmpty)
				{
					// not recovered: Unmanaged memory load: [3CE0FF0]
					object obj3 = 0;
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v117 @ X8_v13+98]
					obj5 = 0;
					obj6 = 1;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE10B8]
					obj5 = 0;
					obj6 = null;
				}
				goto IL_012a;
			}
			obj6 = null;
		}
		else
		{
			obj6 = toValidate;
		}
		// not recovered: Unmanaged memory load: [3CE10C0]
		obj5 = 0;
		goto IL_012a;
		IL_012a:
		ref string reference = ref *(string*)obj5;
		// not recovered: Method not found @1833880
		return (byte)(int)obj6 != 0;
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x1BD6ADC", Offset = "0x1BD2ADC", Length = "0x8")]
	public SandboxIDFieldValidatorAttribute()
	{
	}
}
