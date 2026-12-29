using Cpp2ILInjected;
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
	}
}
