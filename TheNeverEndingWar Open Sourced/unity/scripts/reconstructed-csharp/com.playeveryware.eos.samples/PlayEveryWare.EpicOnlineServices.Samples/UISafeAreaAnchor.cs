using System;
using Unity.IL2CPP.Metadata;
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
		// not recovered: Unmanaged memory load: [3CE4490]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4498]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE44A0]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v3+98]
		object obj5 = 0;
		Action<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> b = new Action<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(this, (IntPtr)obj3);
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+8]
		Delegate obj6 = Delegate.Combine((Delegate)0, b);
		object obj10;
		object obj12;
		if ((object)obj6 != null)
		{
			// not recovered: Method not found @1833984
			object obj7 = default;
			if (obj7 != null)
			{
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v8+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v84 @ X8_v8+98]
				obj10 = 0;
				// not recovered: Method not found @1833984
				object obj11 = default;
				if (obj11 != null)
				{
					obj12 = obj11;
					goto IL_0162;
				}
			}
			throw new InvalidCastException();
		}
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6+98]
		object obj14 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6+98]
		obj10 = 0;
		obj12 = 0;
		goto IL_0162;
		IL_0162:
		object obj15 = obj10 + 8;
		// not recovered: Method not found @1833880
		UpdateAnchors();
	}

	[Token(Token = "0x6000379")]
	[Address(RVA = "0x1C34188", Offset = "0x1C30188", Length = "0x110")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CE4490]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4498]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE44A0]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v3+98]
		object obj5 = 0;
		Action<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> value = new Action<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(this, (IntPtr)obj3);
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+8]
		Delegate obj6 = Delegate.Remove((Delegate)0, value);
		object obj10;
		object obj12;
		if ((object)obj6 != null)
		{
			// not recovered: Method not found @1833984
			object obj7 = default;
			if (obj7 != null)
			{
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v85 @ X8_v8+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v85 @ X8_v8+98]
				obj10 = 0;
				// not recovered: Method not found @1833984
				object obj11 = default;
				if (obj11 != null)
				{
					obj12 = obj11;
					goto IL_0162;
				}
			}
			throw new InvalidCastException();
		}
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6+98]
		object obj14 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6+98]
		obj10 = 0;
		obj12 = 0;
		goto IL_0162;
		IL_0162:
		object obj15 = obj10 + 8;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600037A")]
	[Address(RVA = "0x1C34298", Offset = "0x1C30298", Length = "0x4")]
	private void OnScreenRotated(DeviceOrientation newOrientation)
	{
		UpdateAnchors();
	}

	[Token(Token = "0x600037B")]
	[Address(RVA = "0x1C3429C", Offset = "0x1C3029C", Length = "0x4C")]
	private void SetAnchorX(ref Vector2 anchor, AnchorX anchorPoint, ref Vector2 safeAreaMin, ref Vector2 safeAreaMax)
	{
		float x;
		switch (anchorPoint)
		{
		case AnchorX.SafeAreaLeft:
			x = safeAreaMin.x;
			break;
		case AnchorX.ScreenRight:
			x = 1f;
			break;
		case AnchorX.ScreenLeft:
			x = 0f;
			break;
		case AnchorX.SafeAreaRight:
			x = safeAreaMax.x;
			break;
		default:
			return;
		}
		anchor.x = x;
	}

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x1C342E8", Offset = "0x1C302E8", Length = "0x4C")]
	private void SetAnchorY(ref Vector2 anchor, AnchorY anchorPoint, ref Vector2 safeAreaMin, ref Vector2 safeAreaMax)
	{
		float y;
		switch (anchorPoint)
		{
		case AnchorY.SafeAreaBottom:
			y = safeAreaMin.y;
			break;
		case AnchorY.ScreenTop:
			y = 1f;
			break;
		case AnchorY.ScreenBottom:
			y = 0f;
			break;
		case AnchorY.SafeAreaTop:
			y = safeAreaMax.y;
			break;
		default:
			return;
		}
		anchor.y = y;
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x1C33EFC", Offset = "0x1C2FEFC", Length = "0x28C")]
	private void UpdateAnchors()
	{
		Rect safeArea = Screen.safeArea;
		Transform transform = base.transform;
		int width = Screen.width;
		int height = Screen.height;
		int width2 = Screen.width;
		int height2 = Screen.height;
		// not recovered: Unmanaged memory load: [3CE4348]
		object obj = 0;
		if (transform == obj)
		{
			object obj2 = default;
			int num = obj2 / width;
			object obj3 = default;
			int num2 = (int)(obj2 + obj3);
			int num3 = num2 / width2;
			Vector2 anchorMin = ((RectTransform)transform).anchorMin;
			int num4;
			if (LeftAnchor <= AnchorX.SafeAreaLeft)
			{
				if (LeftAnchor != AnchorX.ScreenLeft)
				{
					bool flag = LeftAnchor != AnchorX.SafeAreaLeft;
					num4 = num2;
					if (!flag)
					{
						num4 = num;
					}
				}
				else
				{
					num4 = 0;
				}
			}
			else
			{
				bool flag2 = LeftAnchor == AnchorX.SafeAreaRight;
				num4 = num3;
				if (!flag2)
				{
					bool flag3 = LeftAnchor != AnchorX.ScreenRight;
					num4 = num2;
					if (!flag3)
					{
						num4 = 1;
					}
				}
			}
			if (BottomAnchor <= AnchorY.SafeAreaBottom)
			{
				if (BottomAnchor != AnchorY.ScreenBottom && BottomAnchor != AnchorY.SafeAreaBottom)
				{
				}
			}
			else if (BottomAnchor != AnchorY.SafeAreaTop && BottomAnchor != AnchorY.ScreenTop)
			{
			}
			Vector2 anchorMax = ((RectTransform)transform).anchorMax;
			if (RightAnchor <= AnchorX.SafeAreaLeft)
			{
				if (RightAnchor != AnchorX.ScreenLeft)
				{
					bool flag4 = RightAnchor != AnchorX.SafeAreaLeft;
					num3 = num2;
					if (!flag4)
					{
						num3 = num;
					}
				}
				else
				{
					num3 = 0;
				}
			}
			else if (RightAnchor != AnchorX.SafeAreaRight)
			{
				bool flag5 = RightAnchor != AnchorX.ScreenRight;
				num3 = num2;
				if (!flag5)
				{
					num3 = 1;
				}
			}
			if (TopAnchor <= AnchorY.SafeAreaBottom)
			{
				if (TopAnchor != AnchorY.ScreenBottom && TopAnchor != AnchorY.SafeAreaBottom)
				{
				}
			}
			else if (TopAnchor != AnchorY.SafeAreaTop && TopAnchor != AnchorY.ScreenTop)
			{
			}
			((RectTransform)transform).anchorMin = (Vector2)num4;
			((RectTransform)transform).anchorMax = (Vector2)num3;
			return;
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600037E")]
	[Address(RVA = "0x1C34334", Offset = "0x1C30334", Length = "0x8")]
	public UISafeAreaAnchor()
	{
	}
}
