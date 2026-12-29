using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000084")]
public class UIEOSVersion : MonoBehaviour
{
	[Token(Token = "0x600035D")]
	[Address(RVA = "0x1C32FD4", Offset = "0x1C2EFD4", Length = "0x7C")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CE4460]
		object obj = 0;
		// not recovered: Method not found @1E45870
		// not recovered: Unmanaged memory load: [3CE4468]
		object obj2 = 0;
		object obj4 = default;
		object obj3 = obj4;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+5E8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+5E0]
		object obj7 = 0;
		// not recovered: Indirect jump: v56 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x1C33050", Offset = "0x1C2F050", Length = "0x8")]
	public UIEOSVersion()
	{
	}
}
