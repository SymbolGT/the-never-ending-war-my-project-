using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000123")]
public class BillingPlanList : DeserializableList<BillingPlan>
{
	[Token(Token = "0x60004E2")]
	[Address(RVA = "0x2F95798", Offset = "0x2F91798", Length = "0x48")]
	public BillingPlanList()
	{
		// not recovered: Unmanaged memory load: [3CFB9C0]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
