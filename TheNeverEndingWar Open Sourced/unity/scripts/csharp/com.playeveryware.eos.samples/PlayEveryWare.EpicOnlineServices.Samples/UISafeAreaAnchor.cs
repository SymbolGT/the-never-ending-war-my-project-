using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200008A")]
public class UISafeAreaAnchor : MonoBehaviour
{
	[Token(Token = "0x200008B")]
	public enum AnchorX
	{
		[Token(Token = "0x4000267")]
		Original,
		[Token(Token = "0x4000268")]
		ScreenLeft,
		[Token(Token = "0x4000269")]
		SafeAreaLeft,
		[Token(Token = "0x400026A")]
		SafeAreaRight,
		[Token(Token = "0x400026B")]
		ScreenRight
	}

	[Token(Token = "0x200008C")]
	public enum AnchorY
	{
		[Token(Token = "0x400026D")]
		Original,
		[Token(Token = "0x400026E")]
		ScreenBottom,
		[Token(Token = "0x400026F")]
		SafeAreaBottom,
		[Token(Token = "0x4000270")]
		SafeAreaTop,
		[Token(Token = "0x4000271")]
		ScreenTop
	}

	[Token(Token = "0x4000262")]
	[FieldOffset(Offset = "0x20")]
	public AnchorX LeftAnchor;

	[Token(Token = "0x4000263")]
	[FieldOffset(Offset = "0x24")]
	public AnchorY BottomAnchor;

	[Token(Token = "0x4000264")]
	[FieldOffset(Offset = "0x28")]
	public AnchorX RightAnchor;

	[Token(Token = "0x4000265")]
	[FieldOffset(Offset = "0x2C")]
	public AnchorY TopAnchor;

	[Token(Token = "0x6000378")]
	[Address(RVA = "0x1C33DE4", Offset = "0x1C2FDE4", Length = "0x118")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000379")]
	[Address(RVA = "0x1C34188", Offset = "0x1C30188", Length = "0x110")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600037A")]
	[Address(RVA = "0x1C34298", Offset = "0x1C30298", Length = "0x4")]
	private void OnScreenRotated(DeviceOrientation newOrientation)
	{
	}

	[Token(Token = "0x600037B")]
	[Address(RVA = "0x1C3429C", Offset = "0x1C3029C", Length = "0x4C")]
	private void SetAnchorX(ref Vector2 anchor, AnchorX anchorPoint, ref Vector2 safeAreaMin, ref Vector2 safeAreaMax)
	{
	}

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x1C342E8", Offset = "0x1C302E8", Length = "0x4C")]
	private void SetAnchorY(ref Vector2 anchor, AnchorY anchorPoint, ref Vector2 safeAreaMin, ref Vector2 safeAreaMax)
	{
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x1C33EFC", Offset = "0x1C2FEFC", Length = "0x28C")]
	private void UpdateAnchors()
	{
	}

	[Token(Token = "0x600037E")]
	[Address(RVA = "0x1C34334", Offset = "0x1C30334", Length = "0x8")]
	public UISafeAreaAnchor()
	{
	}
}
