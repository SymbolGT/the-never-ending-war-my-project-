using Epic.OnlineServices;
using Epic.OnlineServices.Version;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000D2")]
public class EOSSDKVersionInfo : MonoBehaviour
{
	[Token(Token = "0x400040B")]
	[FieldOffset(Offset = "0x20")]
	public Text pluginVersion;

	[Token(Token = "0x600056F")]
	[Address(RVA = "0x1C54730", Offset = "0x1C50730", Length = "0xB0")]
	private void Start()
	{
		while (true)
		{
			Text text = pluginVersion;
			Utf8String version = VersionInterface.GetVersion();
			string text2 = version;
			nint num = (nint)text;
			// not recovered: Unmanaged memory load: [v64 @ X8_v5 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v64 @ X8_v5 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			object obj2 = 0;
			// not recovered: Indirect jump: v70 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000570")]
	[Address(RVA = "0x1C547E0", Offset = "0x1C507E0", Length = "0x8")]
	public EOSSDKVersionInfo()
	{
	}
}
