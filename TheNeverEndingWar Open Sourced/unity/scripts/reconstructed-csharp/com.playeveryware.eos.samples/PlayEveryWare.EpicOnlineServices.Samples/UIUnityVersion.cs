using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000096")]
public class UIUnityVersion : MonoBehaviour
{
	[Token(Token = "0x60003AF")]
	[Address(RVA = "0x1C363E4", Offset = "0x1C323E4", Length = "0x10C")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CE4460]
		object obj = 0;
		// not recovered: Method not found @1E45870
		Object obj2 = default;
		if (obj2 != null)
		{
			string unityVersion = Application.unityVersion;
			// not recovered: Unmanaged memory load: [3CE4550]
			object obj3 = 0;
			string text = (string)obj3 + unityVersion;
			nint num = (nint)obj2;
			// not recovered: Unmanaged memory load: [v93 @ X8_v13 (Il2CppClass<UnityEngine.Object>)+5E8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v93 @ X8_v13 (Il2CppClass<UnityEngine.Object>)+5E0]
			object obj5 = 0;
			// not recovered: Indirect jump: v82 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60003B0")]
	[Address(RVA = "0x1C364F0", Offset = "0x1C324F0", Length = "0x8")]
	public UIUnityVersion()
	{
	}
}
