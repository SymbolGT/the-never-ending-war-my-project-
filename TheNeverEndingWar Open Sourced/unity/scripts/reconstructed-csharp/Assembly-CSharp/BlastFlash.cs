using UnityEngine;

[Token(Token = "0x2000168")]
public class BlastFlash : MonoBehaviour
{
	[Token(Token = "0x4000DB4")]
	[FieldOffset(Offset = "0x20")]
	public float time = 0.9f;

	[Token(Token = "0x4000DB5")]
	[FieldOffset(Offset = "0x28")]
	private Light _0024zhHXlm;

	[Token(Token = "0x4000DB6")]
	[FieldOffset(Offset = "0x30")]
	private float _0024RZniUh;

	[Token(Token = "0x4000DB7")]
	[FieldOffset(Offset = "0x34")]
	private float _0024mguDJp;

	[Token(Token = "0x4000DB8")]
	[FieldOffset(Offset = "0x38")]
	private float _0024lnLHGe;

	[Token(Token = "0x4000DB9")]
	[FieldOffset(Offset = "0x3C")]
	private Color _0024PicdOJ;

	[Token(Token = "0x6000AFF")]
	[Address(RVA = "0x198CEB8", Offset = "0x1988EB8", Length = "0x124")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD5D48]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 40;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		float num = Time.time;
		bool flag = (Object)obj2;
		bool flag2 = !flag;
		float num2 = 1f;
		if (!flag2)
		{
			num2 = ((Light)obj2).intensity;
		}
		_0024mguDJp = num2;
		double num3;
		if ((bool)_0024zhHXlm)
		{
			Color color = ((Light)obj2).color;
			num3 = num2;
		}
		else
		{
			num3 = 1.0;
		}
		_0024PicdOJ = (Color)num3;
		_ = 1.0;
		_ = 1.0;
		_ = 1.0;
		float value = Random.value;
		float num4 = value * 1.1120148E+09f;
		_0024lnLHGe = num4;
	}

	[Token(Token = "0x6000B00")]
	[Address(RVA = "0x198CFDC", Offset = "0x1988FDC", Length = "0x1E4")]
	private void Update()
	{
		float num = Time.time;
		float num2 = num - _0024RZniUh;
		float num3 = num2 / time;
		if ((double)num3 < 1.0)
		{
			if (!_0024zhHXlm)
			{
				return;
			}
			float num4 = Time.time;
			float y = num4 * 18f;
			float num5 = Mathf.PerlinNoise(_0024lnLHGe, y);
			float num6 = num3 * 6f;
			bool flag = num6 < 0f;
			double num7 = 0.0;
			if (!flag)
			{
				bool flag2 = (double)num6 > 1.0;
				num7 = 1.0;
				if (!flag2)
				{
					num7 = num6;
				}
			}
			double num8 = 1.0 - (double)num3;
			float num9 = num5;
			// not recovered: Unmanaged memory load: [A1D790]
			float num10 = num9 * 0f;
			double num11 = num8 * num8;
			float num12 = num10;
			// not recovered: Unmanaged memory load: [A1DEB8]
			float num13 = num12 + 0f;
			float num14 = num13 + -1f;
			double num15 = num8 * num11;
			float num16 = num14 * (float)num7;
			double num17 = num15 * (double)_0024mguDJp;
			float num18 = num16 + 1f;
			float intensity = num18 * (float)num17;
			_0024zhHXlm.intensity = intensity;
			float num19 = num3;
			// not recovered: Unmanaged memory load: [A1DCE0]
			float num20 = num19 * 0f;
			if (num20 < 0f || (double)num20 > 1.0)
			{
			}
			// not recovered: Unmanaged memory load: [A21350]
			object obj = 0 - _0024PicdOJ;
			object obj3 = default;
			object obj2 = obj * obj3;
			Color color = _0024PicdOJ + obj2;
			_0024zhHXlm.color = color;
		}
		else
		{
			GameObject obj4 = gameObject;
			Object.Destroy(obj4);
		}
	}

	[Token(Token = "0x6000B01")]
	[Address(RVA = "0x198D1C0", Offset = "0x19891C0", Length = "0x14")]
	public BlastFlash()
	{
	}
}
