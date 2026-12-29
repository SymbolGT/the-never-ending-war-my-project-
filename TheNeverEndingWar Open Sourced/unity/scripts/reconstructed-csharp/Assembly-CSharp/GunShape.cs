using System;
using UnityEngine;

[Token(Token = "0x20001B1")]
public class GunShape : ScriptableObject
{
	[Token(Token = "0x4001293")]
	public const float _0024vdFSZv = 0.02f;

	[Token(Token = "0x4001294")]
	[FieldOffset(Offset = "0x18")]
	public Vector3 low;

	[Token(Token = "0x4001295")]
	[FieldOffset(Offset = "0x24")]
	public float cell = 0.005f;

	[Token(Token = "0x4001296")]
	[FieldOffset(Offset = "0x28")]
	public int nx;

	[Token(Token = "0x4001297")]
	[FieldOffset(Offset = "0x2C")]
	public int ny;

	[Token(Token = "0x4001298")]
	[FieldOffset(Offset = "0x30")]
	public int nz;

	[HideInInspector]
	[Token(Token = "0x4001299")]
	[FieldOffset(Offset = "0x38")]
	public byte[] data;

	[Token(Token = "0x6000E8B")]
	[Address(RVA = "0x19E1978", Offset = "0x19DD978", Length = "0x80")]
	private float _0024GLanXt(int _1, int _2, int _3)
	{
		int num = _2 | _1;
		// not recovered: Unmanaged memory load: [A1DE4C]
		float result = 0f;
		int num2 = num | _3;
		int num3 = (int)(num2 & 0x80000000L);
		bool flag = num3 == 0;
		object obj = !flag;
		if (obj == null && nx > _1 && ny > _2 && nz > _3)
		{
			byte[] array = data;
			if (data != null)
			{
				object obj2 = ny * _3;
				object obj3 = _2 + obj2;
				object obj4 = obj3 * nx;
				object obj5 = _1 + obj4;
				bool flag2 = (nint)obj5 < array.Length;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					object obj7 = (object)data + obj5;
					// not recovered: Unmanaged memory load: [v138 @ X8_v7+20]
					float num4 = 0f;
					// not recovered: Unmanaged memory load: [A1E040]
					result = num4 * 0f;
					goto IL_019d;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			throw new IndexOutOfRangeException();
		}
		goto IL_019d;
		IL_019d:
		return result;
	}

	[Token(Token = "0x6000E8C")]
	[Address(RVA = "0x19E19F8", Offset = "0x19DD9F8", Length = "0x398")]
	public float _0024zmsMdS(Vector3 _1)
	{
		int num = (int)(_1 - low);
		// not recovered: Unmanaged memory load: [this @ X0 (GunShape)+1C]
		object obj2 = default;
		object obj = obj2 - 0;
		float num2 = (float)num / cell;
		float num3 = (float)obj / cell;
		// not recovered: Unmanaged memory load: [this @ X0 (GunShape)+20]
		object obj4 = default;
		object obj3 = obj4 - 0;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj5 = 0;
		float num4 = num2 + -0.5f;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v67 @ X0_v2+DC]
		int num5;
		if ((nint)0 != 0)
		{
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num5 = num;
		}
		else
		{
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num5 = num;
		}
		float num6 = (float)obj3 / cell;
		object obj7 = obj5;
		float num7 = num3 + -0.5f;
		// not recovered: Unmanaged memory load: [v85 @ X0_v4+DC]
		int num8;
		if ((nint)0 != 0)
		{
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num8 = num;
		}
		else
		{
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num8 = num;
		}
		float num9 = num6 + -0.5f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		// not recovered: Unmanaged memory load: [A1DE4C]
		float result = 0f;
		object obj8 = num + 1;
		bool flag = (nint)obj8 < 0;
		bool flag2 = !flag;
		object obj9 = !flag2;
		bool flag3;
		bool flag4;
		if (obj9 == null)
		{
			object obj10 = num5 - -1;
			flag3 = (nint)obj10 < 0;
			int num10 = num5 ^ -1;
			int num11 = num5 ^ obj10;
			int num12 = num10 & num11;
			flag4 = num12 < 0;
		}
		else
		{
			flag4 = false;
			flag3 = true;
		}
		bool flag5 = flag3 == flag4;
		object obj11 = !flag5;
		bool flag6;
		bool flag7;
		if (obj11 == null)
		{
			object obj12 = num8 - -1;
			flag6 = (nint)obj12 < 0;
			int num13 = num8 ^ -1;
			int num14 = num8 ^ obj12;
			int num15 = num13 & num14;
			flag7 = num15 < 0;
		}
		else
		{
			flag7 = false;
			flag6 = true;
		}
		bool flag8 = flag6 == flag7;
		object obj13 = !flag8;
		if (obj13 == null && num5 < nx && num8 < ny && num < nz)
		{
			float num16 = num4 - (float)num5;
			float num17 = _0024GLanXt(num5, num8, num);
			int _2 = num5 + 1;
			float num18 = _0024GLanXt(_2, num8, num);
			bool flag9 = num16 < 0f;
			double num19 = 0.0;
			if (!flag9)
			{
				bool flag10 = !((double)num16 > 1.0);
				num19 = num16;
				if (!flag10)
				{
					num19 = 1.0;
				}
			}
			int _3 = num8 + 1;
			float num20 = num7 - (float)num8;
			float num21 = num18 - num17;
			float num22 = _0024GLanXt(num5, _3, num);
			int _4 = num5 + 1;
			int _5 = num8 + 1;
			float num23 = _0024GLanXt(_4, _5, num);
			bool flag11 = num16 < 0f;
			double num24 = 0.0;
			if (!flag11)
			{
				bool flag12 = !((double)num16 > 1.0);
				num24 = num16;
				if (!flag12)
				{
					num24 = 1.0;
				}
			}
			float num25 = num23 - num22;
			float num26 = num21 * (float)num19;
			bool flag13 = num20 < 0f;
			float num27 = num25 * (float)num24;
			double num28 = 0.0;
			if (!flag13)
			{
				bool flag14 = !((double)num20 > 1.0);
				num28 = num20;
				if (!flag14)
				{
					num28 = 1.0;
				}
			}
			int _6 = num + 1;
			float num29 = num17 + num26;
			float num30 = num22 + num27;
			float num31 = _0024GLanXt(num5, num8, _6);
			int _7 = num5 + 1;
			int _8 = num + 1;
			float num32 = _0024GLanXt(_7, num8, _8);
			bool flag15 = num16 < 0f;
			double num33 = 0.0;
			if (!flag15)
			{
				bool flag16 = !((double)num16 > 1.0);
				num33 = num16;
				if (!flag16)
				{
					num33 = 1.0;
				}
			}
			float num34 = num32 - num31;
			int _9 = num8 + 1;
			int _10 = num + 1;
			float num35 = num30 - num29;
			float num36 = num34 * (float)num33;
			float num37 = _0024GLanXt(num5, _9, _10);
			int _11 = num5 + 1;
			int _12 = num8 + 1;
			int _13 = num + 1;
			float num38 = _0024GLanXt(_11, _12, _13);
			bool flag17 = num16 < 0f;
			double num39 = 0.0;
			if (!flag17)
			{
				bool flag18 = !((double)num16 > 1.0);
				num39 = num16;
				if (!flag18)
				{
					num39 = 1.0;
				}
			}
			float num40 = num38 - num37;
			float num41 = num31 + num36;
			bool flag19 = num20 < 0f;
			float num42 = num40 * (float)num39;
			float num43 = num35 * (float)num28;
			float num44 = num9 - (float)num;
			float num45 = num37 + num42;
			double num46 = 0.0;
			if (!flag19)
			{
				bool flag20 = !((double)num20 > 1.0);
				num46 = num20;
				if (!flag20)
				{
					num46 = 1.0;
				}
			}
			float num47 = num45 - num41;
			bool flag21 = num44 < 0f;
			float num48 = num47 * (float)num46;
			float num49 = num29 + num43;
			float num50 = num41 + num48;
			double num51 = 0.0;
			if (!flag21)
			{
				bool flag22 = !((double)num44 > 1.0);
				num51 = num44;
				if (!flag22)
				{
					num51 = 1.0;
				}
			}
			float num52 = num50 - num49;
			float num53 = num52 * (float)num51;
			result = num49 + num53;
		}
		return result;
	}

	[Token(Token = "0x6000E8D")]
	[Address(RVA = "0x19E1D90", Offset = "0x19DDD90", Length = "0x14")]
	public GunShape()
	{
	}
}
