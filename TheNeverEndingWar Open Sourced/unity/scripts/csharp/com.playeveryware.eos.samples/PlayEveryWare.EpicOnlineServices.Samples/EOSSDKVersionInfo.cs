using Cpp2ILInjected;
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
	}

	[Token(Token = "0x6000570")]
	[Address(RVA = "0x1C547E0", Offset = "0x1C507E0", Length = "0x8")]
	public EOSSDKVersionInfo()
	{
	}
}
