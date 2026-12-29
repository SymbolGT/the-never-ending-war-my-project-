using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BD")]
public class UIPeer2PeerParticleController : MonoBehaviour
{
	[Token(Token = "0x40003C9")]
	[FieldOffset(Offset = "0x20")]
	public GameObject clickParticles;

	[Token(Token = "0x40003CA")]
	[FieldOffset(Offset = "0x28")]
	public Canvas rootCanvas;

	[Token(Token = "0x40003CB")]
	[FieldOffset(Offset = "0x30")]
	private RectTransform canvasRect;

	[Token(Token = "0x600050D")]
	[Address(RVA = "0x1C4EE78", Offset = "0x1C4AE78", Length = "0x60")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CE4200]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 48;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600050E")]
	[Address(RVA = "0x1C4EED8", Offset = "0x1C4AED8", Length = "0x19C")]
	public void SpawnParticles(float xPos, float yPos)
	{
		int width = Screen.width;
		int height = Screen.height;
		Camera cam;
		if (rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
		{
			Camera worldCamera = rootCanvas.worldCamera;
			cam = worldCamera;
		}
		else
		{
			cam = null;
		}
		float num = (float)width * xPos;
		// not recovered: Unmanaged memory load: [3CD5EF8]
		object obj = 0;
		bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, (Vector2)num, cam, out var localPoint);
		// not recovered: Method not found @1F3AE00
		// not recovered: Unmanaged memory load: [3CE5118]
		object obj2 = 0;
		// not recovered: Method not found @1E8AD04
		RectTransform rectTransform = default;
		rectTransform.anchoredPosition = localPoint;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v177 @ X8_v13+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v134 @ X8_v14+C]
		rectTransform.localScale = (Vector3)0;
	}

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x1C4F074", Offset = "0x1C4B074", Length = "0x8")]
	public UIPeer2PeerParticleController()
	{
	}
}
