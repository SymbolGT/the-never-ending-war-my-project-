using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000085")]
public class ForceAspectRatio : MonoBehaviour
{
	[Tooltip("Aspect ratio to force window to")]
	[Token(Token = "0x4000249")]
	[FieldOffset(Offset = "0x20")]
	public float TargetAspectRatio;

	[Tooltip("Delay between window resize and aspect ratio adjustment, in seconds")]
	[Token(Token = "0x400024A")]
	[FieldOffset(Offset = "0x24")]
	public float AdjustmentDelay;

	[Token(Token = "0x400024B")]
	[FieldOffset(Offset = "0x28")]
	private int lastScreenWidth;

	[Token(Token = "0x400024C")]
	[FieldOffset(Offset = "0x2C")]
	private int lastScreenHeight;

	[Token(Token = "0x400024D")]
	[FieldOffset(Offset = "0x30")]
	private int lastCorrectedScreenWidth;

	[Token(Token = "0x400024E")]
	[FieldOffset(Offset = "0x34")]
	private int lastCorrectedScreenHeight;

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x1C33058", Offset = "0x1C2F058", Length = "0x28")]
	private void Start()
	{
		int width = Screen.width;
		lastScreenWidth = width;
		int height = Screen.height;
		lastScreenHeight = height;
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x1C33080", Offset = "0x1C2F080", Length = "0xA4")]
	private void Update()
	{
		int width = Screen.width;
		if (width == lastScreenWidth)
		{
			int height = Screen.height;
			if (height == lastScreenHeight)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CE4470]
		object methodName = 0;
		CancelInvoke((string)methodName);
		Invoke((string)methodName, AdjustmentDelay);
		int width2 = Screen.width;
		lastScreenWidth = width2;
		int height2 = Screen.height;
		lastScreenHeight = height2;
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x1C33124", Offset = "0x1C2F124", Length = "0x18C")]
	private void AdjustResolution()
	{
		int width = Screen.width;
		int height = Screen.height;
		double num2;
		double num3;
		double num4 = default;
		if (lastCorrectedScreenWidth == width)
		{
			if (lastCorrectedScreenHeight == height)
			{
				return;
			}
			float num = TargetAspectRatio * (float)height;
			// not recovered: Method not found @3AE3D50
			if (num < 0f)
			{
				if ((double)num == -0.5)
				{
					num2 = -1.0;
					num3 = num4;
					goto IL_0276;
				}
				num3 = (double)num + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			}
			else
			{
				if ((double)num == 0.5)
				{
					num2 = 1.0;
					num3 = num4;
					goto IL_0276;
				}
				num3 = (double)num + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			}
			goto IL_032b;
		}
		int num5 = (int)(width / TargetAspectRatio);
		// not recovered: Method not found @3AE3D50
		double num6;
		double num7;
		if (num5 < 0)
		{
			if ((double)num5 == -0.5)
			{
				num6 = -1.0;
				num7 = num4;
				goto IL_02bb;
			}
			num7 = (double)num5 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num5 == 0.5)
			{
				num6 = 1.0;
				num7 = num4;
				goto IL_02bb;
			}
			num7 = (double)num5 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_030a;
		IL_030a:
		Screen.SetResolution(width, (int)num7, fullscreen: false);
		lastCorrectedScreenHeight = (int)num7;
		return;
		IL_02bb:
		double num8 = num7 + num6;
		object obj = num7 & 1;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 != null)
		{
			num7 = num8;
		}
		goto IL_030a;
		IL_032b:
		Screen.SetResolution((int)num3, height, fullscreen: false);
		lastCorrectedScreenWidth = (int)num3;
		return;
		IL_0276:
		double num9 = num3 + num2;
		object obj3 = num3 & 1;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		if (obj4 != null)
		{
			num3 = num9;
		}
		goto IL_032b;
	}

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x1C332B0", Offset = "0x1C2F2B0", Length = "0x14")]
	public ForceAspectRatio()
	{
		// not recovered: Unmanaged memory load: [A1D2F0]
		TargetAspectRatio = 0f;
		base._002Ector();
	}
}
