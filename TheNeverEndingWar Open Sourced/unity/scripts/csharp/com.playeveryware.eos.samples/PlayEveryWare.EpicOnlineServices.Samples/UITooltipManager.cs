using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000093")]
public class UITooltipManager : MonoBehaviour
{
	[Token(Token = "0x2000094")]
	private struct PositionArea
	{
		[Token(Token = "0x4000292")]
		[FieldOffset(Offset = "0x0")]
		public UITooltipPosition position;

		[Token(Token = "0x4000293")]
		[FieldOffset(Offset = "0x4")]
		public float area;
	}

	[Token(Token = "0x4000287")]
	private static UITooltipManager s_instance;

	[Token(Token = "0x4000288")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform TooltipContainer;

	[Token(Token = "0x4000289")]
	[FieldOffset(Offset = "0x28")]
	public Image TooltipBackground;

	[Token(Token = "0x400028A")]
	[FieldOffset(Offset = "0x30")]
	public Text TooltipText;

	[Token(Token = "0x400028B")]
	[FieldOffset(Offset = "0x38")]
	public LayoutElement TooltipLayout;

	[Tooltip("Amount of time for tooltip to appear on mouse hover in seconds")]
	[Token(Token = "0x400028C")]
	[FieldOffset(Offset = "0x40")]
	public float HoverTime;

	[Token(Token = "0x400028D")]
	[FieldOffset(Offset = "0x48")]
	private Canvas ownerCanvas;

	[Token(Token = "0x400028E")]
	[FieldOffset(Offset = "0x50")]
	private float tooltipPaddingWidth;

	[Token(Token = "0x400028F")]
	[FieldOffset(Offset = "0x58")]
	private Vector3[] ttWorldCorners;

	[Token(Token = "0x4000290")]
	[FieldOffset(Offset = "0x60")]
	private UITooltip currentTooltip;

	[Token(Token = "0x4000291")]
	[FieldOffset(Offset = "0x68")]
	private UITooltipPosition currentTooltipPosition;

	[Token(Token = "0x17000024")]
	public static UITooltipManager Instance
	{
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x1C353A0", Offset = "0x1C313A0", Length = "0x48")]
		get
		{
			return null;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600039D")]
	[Address(RVA = "0x1C3534C", Offset = "0x1C3134C", Length = "0x54")]
	private static void InitOnPlayMode()
	{
	}

	[Token(Token = "0x600039F")]
	[Address(RVA = "0x1C353E8", Offset = "0x1C313E8", Length = "0x1DC")]
	public void Awake()
	{
	}

	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x1C355C4", Offset = "0x1C315C4", Length = "0x114")]
	public void Update()
	{
	}

	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x1C357E4", Offset = "0x1C317E4", Length = "0x4C")]
	private static Vector2 ScreenToCanvasPosition(Canvas canvas, Vector2 screenPosition)
	{
		return default;
	}

	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x1C35830", Offset = "0x1C31830", Length = "0x84")]
	private static Vector2 ViewportToCanvasPosition(Canvas canvas, Vector2 viewportPosition)
	{
		return default;
	}

	[Token(Token = "0x60003A3")]
	[Address(RVA = "0x1C358B4", Offset = "0x1C318B4", Length = "0x3B4")]
	private UITooltipPosition GetBestPosition()
	{
		return UITooltipPosition.Auto;
	}

	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x1C356D8", Offset = "0x1C316D8", Length = "0x10C")]
	public void ToggleTooltip(GameObject tooltipObject)
	{
	}

	[Token(Token = "0x60003A5")]
	[Address(RVA = "0x1C35D2C", Offset = "0x1C31D2C", Length = "0xB0")]
	public void ShowTooltip(GameObject tooltipObject)
	{
	}

	[Token(Token = "0x60003A6")]
	[Address(RVA = "0x1C35158", Offset = "0x1C31158", Length = "0x1AC")]
	public void ShowTooltip(UITooltip tooltipComp)
	{
	}

	[Token(Token = "0x60003A7")]
	[Address(RVA = "0x1C35DDC", Offset = "0x1C31DDC", Length = "0x238")]
	private void UpdateTooltipLayout()
	{
	}

	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x1C36014", Offset = "0x1C32014", Length = "0x324")]
	private void UpdateTooltipPosition()
	{
	}

	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x1C35C68", Offset = "0x1C31C68", Length = "0xC4")]
	public void HideTooltip(GameObject tooltipObject)
	{
	}

	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x1C34D74", Offset = "0x1C30D74", Length = "0xB8")]
	public void HideTooltip(UITooltip tooltipComp)
	{
	}

	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x1C36338", Offset = "0x1C32338", Length = "0x10")]
	public UITooltipManager()
	{
	}
}
