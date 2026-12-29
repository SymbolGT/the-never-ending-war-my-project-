using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200012E")]
public class TrialOfferList : DeserializableList<TrialOffer>
{
	[Token(Token = "0x6000541")]
	[Address(RVA = "0x2F95DF8", Offset = "0x2F91DF8", Length = "0x48")]
	public TrialOfferList()
	{
		// not recovered: Unmanaged memory load: [3CFBA30]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
