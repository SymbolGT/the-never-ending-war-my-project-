using UnityEngine;

[Token(Token = "0x2000155")]
public class ViewDistance : MonoBehaviour
{
	[Token(Token = "0x4000CC8")]
	[FieldOffset(Offset = "0x20")]
	public float minFar;

	[Token(Token = "0x4000CC9")]
	[FieldOffset(Offset = "0x24")]
	public float maxFar;

	[Token(Token = "0x4000CCA")]
	[FieldOffset(Offset = "0x28")]
	public float fogCutoff;

	[Token(Token = "0x4000CCB")]
	[FieldOffset(Offset = "0x2C")]
	public float checkEvery;

	[Token(Token = "0x4000CCC")]
	[FieldOffset(Offset = "0x30")]
	private Camera _0024gAHjbU;

	[Token(Token = "0x4000CCD")]
	[FieldOffset(Offset = "0x38")]
	private float _0024qJELVR;

	[Token(Token = "0x6000A49")]
	[Address(RVA = "0x194B7E4", Offset = "0x19477E4", Length = "0x60")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5270]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 48;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000A4A")]
	[Address(RVA = "0x194B844", Offset = "0x1947844", Length = "0x1BC")]
	private void Update()
	{
		if (!_0024gAHjbU)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < _0024qJELVR)
		{
			return;
		}
		float unscaledTime2 = Time.unscaledTime;
		float farClipPlane = maxFar;
		float num = unscaledTime2 + checkEvery;
		_0024qJELVR = num;
		float num2;
		if (RenderSettings.fog)
		{
			FogMode fogMode = RenderSettings.fogMode;
			if (fogMode == FogMode.ExponentialSquared)
			{
				float fogDensity = RenderSettings.fogDensity;
				// not recovered: Unmanaged memory load: [A1DF14]
				if (fogDensity > 0f)
				{
					float fogDensity2 = RenderSettings.fogDensity;
					num2 = fogCutoff / fogDensity2;
					goto IL_02c9;
				}
			}
		}
		if (RenderSettings.fog)
		{
			FogMode fogMode2 = RenderSettings.fogMode;
			if (fogMode2 == FogMode.Exponential)
			{
				float fogDensity3 = RenderSettings.fogDensity;
				// not recovered: Unmanaged memory load: [A1DF14]
				if (fogDensity3 > 0f)
				{
					float fogDensity4 = RenderSettings.fogDensity;
					// not recovered: Unmanaged memory load: [A1DFE4]
					num2 = 0f / fogDensity4;
					goto IL_02c9;
				}
			}
		}
		if (RenderSettings.fog)
		{
			FogMode fogMode3 = RenderSettings.fogMode;
			if (fogMode3 == FogMode.Linear)
			{
				float fogEndDistance = RenderSettings.fogEndDistance;
				num2 = fogEndDistance + 5f;
				goto IL_02c9;
			}
		}
		goto IL_0276;
		IL_0276:
		float farClipPlane2 = _0024gAHjbU.farClipPlane;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		if ((double)farClipPlane2 > 1.0)
		{
			_0024gAHjbU.farClipPlane = farClipPlane;
		}
		return;
		IL_02c9:
		farClipPlane = minFar;
		if (!(num2 < minFar))
		{
			bool flag = !(num2 > maxFar);
			farClipPlane = num2;
			if (!flag)
			{
				farClipPlane = maxFar;
			}
		}
		goto IL_0276;
	}

	[Token(Token = "0x6000A4B")]
	[Address(RVA = "0x194BA00", Offset = "0x1947A00", Length = "0x14")]
	public ViewDistance()
	{
		// not recovered: Unmanaged memory load: [A20A50]
		minFar = 0f;
		base._002Ector();
	}
}
