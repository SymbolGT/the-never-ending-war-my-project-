using System;
using PlayEveryWare.Common;

namespace PlayEveryWare.EpicOnlineServices;

[AttributeUsage(AttributeTargets.Field)]
[Token(Token = "0x2000025")]
public class ProductionEnvironmentsFieldValidatorAttribute : FieldValidatorAttribute
{
	[Token(Token = "0x4000046")]
	public const string NoValidDeploymentMessage = "At least one complete deployment must be configured.";

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x1BD665C", Offset = "0x1BD265C", Length = "0xF8")]
	public unsafe override bool FieldValueIsValid(object toValidate, out string configurationProblemMessage)
	{
		object obj9;
		ref string reference;
		if (toValidate != null)
		{
			// not recovered: Unmanaged memory load: [3CE1098]
			object obj = 0;
			nint num = (nint)toValidate;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X9_v4 (Il2CppClass<System.Object>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v46 @ X8_v10+128]
			bool flag = num2 < 0;
			object obj3 = !flag;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v45 @ X9_v4 (Il2CppClass<System.Object>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v46 @ X8_v10+128]
				object obj5 = num3 + 0;
				// not recovered: Unmanaged memory load: [v98 @ X9_v6-8]
				if (0 == (nint)obj2)
				{
					if (((ProductionEnvironments)toValidate).TryGetFirstDefinedNamedDeployment(out Named<Deployment> _))
					{
						// not recovered: Unmanaged memory load: [3CE0FF0]
						object obj6 = 0;
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [v152 @ X8_v15+98]
						object obj8 = 0;
						reference = ref *(string*)obj8;
						// not recovered: Method not found @1833880
						return true;
					}
					// not recovered: Unmanaged memory load: [3CE10A0]
					obj9 = 0;
					goto IL_0168;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CE10A8]
		obj9 = 0;
		goto IL_0168;
		IL_0168:
		reference = ref *(string*)obj9;
		// not recovered: Method not found @1833880
		return false;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x1BD6890", Offset = "0x1BD2890", Length = "0x8")]
	public ProductionEnvironmentsFieldValidatorAttribute()
	{
	}
}
