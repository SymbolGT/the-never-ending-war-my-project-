using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000088")]
public class UINativeLibVersion : MonoBehaviour
{
	[Token(Token = "0x6000372")]
	[Address(RVA = "0x1C33B7C", Offset = "0x1C2FB7C", Length = "0xCC")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CE4460]
		object obj = 0;
		// not recovered: Method not found @1E45870
		Object obj2 = default;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CE4488]
			object obj3 = 0;
			nint num = (nint)obj2;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v79 @ X9_v3 (Il2CppClass<UnityEngine.Object>)+5E8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X9_v3 (Il2CppClass<UnityEngine.Object>)+5E0]
			object obj6 = 0;
			// not recovered: Indirect jump: v75 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x1C33C48", Offset = "0x1C2FC48", Length = "0x8")]
	public UINativeLibVersion()
	{
	}
}
