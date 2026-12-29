using UnityEngine;

[Token(Token = "0x2000167")]
public class BladeClank : MonoBehaviour
{
	[Token(Token = "0x4000DB3")]
	[FieldOffset(Offset = "0x20")]
	private float _0024wALXnz;

	[Token(Token = "0x6000AFD")]
	[Address(RVA = "0x198CCC4", Offset = "0x1988CC4", Length = "0x1EC")]
	private void OnCollisionEnter(Collision _1)
	{
		Vector3 relativeVelocity = _1.relativeVelocity;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1D994]
		object obj = default;
		if ((nint)obj < 0)
		{
			return;
		}
		float time = Time.time;
		if (time < _0024wALXnz)
		{
			return;
		}
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [3CD52E8]
		object obj2 = 0;
		float num = time2;
		// not recovered: Unmanaged memory load: [A1DE08]
		float num2 = num + 0f;
		object obj3 = obj2;
		_0024wALXnz = num2;
		// not recovered: Unmanaged memory load: [v234 @ X0_v13+98]
		object obj4 = 0;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		double num3 = (double)obj / 6.0;
		bool flag = num3 < 0.25;
		double num4 = 0.25;
		if (!flag)
		{
			bool flag2 = !(num3 > 1.0);
			num4 = num3;
			if (!flag2)
			{
				num4 = 1.0;
			}
		}
		// not recovered: Unmanaged memory load: [A1D790]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [A1D998]
		float _2 = Random.Range(num5, 0f);
		// not recovered: Unmanaged memory load: [v97 @ X8_v12+8]
		nint num6 = 0;
		double num7 = num4;
		// not recovered: Unmanaged memory load: [A1D994]
		GunFX._0024kVGREa((AudioClip)num6, (Vector3)num2, (float)num7, _2, 0f, 22f);
	}

	[Token(Token = "0x6000AFE")]
	[Address(RVA = "0x198CEB0", Offset = "0x1988EB0", Length = "0x8")]
	public BladeClank()
	{
	}
}
