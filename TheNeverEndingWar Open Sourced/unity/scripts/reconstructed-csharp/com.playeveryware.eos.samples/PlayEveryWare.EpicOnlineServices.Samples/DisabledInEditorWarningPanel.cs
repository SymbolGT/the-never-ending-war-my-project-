using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000076")]
public class DisabledInEditorWarningPanel : MonoBehaviour
{
	[Token(Token = "0x4000209")]
	[FieldOffset(Offset = "0x20")]
	public GameObject VisualComponent;

	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x1C2F8E4", Offset = "0x1C2B8E4", Length = "0x1C")]
	public void OnEnable()
	{
		VisualComponent.SetActive(value: false);
	}

	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x1C2F900", Offset = "0x1C2B900", Length = "0x8")]
	public DisabledInEditorWarningPanel()
	{
	}
}
