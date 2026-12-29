using System;
using UnityEngine;

[Token(Token = "0x2000002")]
public class CrashGlitch : MonoBehaviour
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x20")]
	public float loopSeconds;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x24")]
	public float buzzVolume;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x28")]
	private float[] m__0024ZMneaX;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x30")]
	private int _0024TuhcKq;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x34")]
	private int _0024RNniif;

	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x38")]
	private bool _0024rBVOZE;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x3C")]
	private int _0024RDPaOs;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x40")]
	private double _0024yOjqiO;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1928F14", Offset = "0x1924F14", Length = "0x10C")]
	public static CrashGlitch _0024ZMneaX()
	{
		// not recovered: Unmanaged memory load: [3CD47D8]
		object obj = 0;
		// not recovered: Method not found @1F3A69C
		UnityEngine.Object obj2 = default;
		bool flag = obj2;
		bool flag2 = !flag;
		CrashGlitch result = null;
		if (flag2)
		{
			goto IL_0133;
		}
		if ((object)obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD47C8]
			object obj3 = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj4 = default;
			bool flag3 = obj4;
			bool flag4 = !flag3;
			object obj5 = !flag4;
			UnityEngine.Object obj6 = obj4;
			if (obj5 == null)
			{
				GameObject gameObject = ((Component)obj2).gameObject;
				if ((object)gameObject == null)
				{
					goto IL_0138;
				}
				// not recovered: Unmanaged memory load: [3CD47D0]
				object obj7 = 0;
				// not recovered: Method not found @1E8AC94
				UnityEngine.Object obj8 = default;
				obj6 = obj8;
			}
			int outputSampleRate = AudioSettings.outputSampleRate;
			if ((object)obj6 != null)
			{
				_ = 0;
				((Behaviour)obj6).enabled = true;
				result = (CrashGlitch)obj6;
				goto IL_0133;
			}
		}
		goto IL_0138;
		IL_0138:
		throw flag;
		IL_0133:
		return result;
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1929020", Offset = "0x1925020", Length = "0x2C4")]
	private void OnAudioFilterRead(float[] _1, int _2)
	{
		int num = _0024RDPaOs;
		if (~(_0024rBVOZE ? 1u : 0u) == 0)
		{
			object obj = _0024RDPaOs - 1;
			bool flag = (nint)obj < 0;
			bool flag2 = obj == null;
			int num2 = _0024RDPaOs ^ 1;
			int num3 = _0024RDPaOs ^ obj;
			int num4 = num2 & num3;
			bool flag3 = num4 < 0;
			bool flag4 = flag == flag3;
			object obj2 = !flag2;
			object obj3 = flag4 & obj2;
			object obj4 = ~obj3;
			if (obj4 != null)
			{
				num = 1;
			}
			if (_1 == null)
			{
				goto IL_0580;
			}
			goto IL_090f;
		}
		float num5 = loopSeconds * (float)_0024RDPaOs;
		// not recovered: Method not found @3AE3D50
		double num6;
		double num8;
		double num9 = default;
		double num7;
		if (num5 < 0f)
		{
			if ((double)num5 != -0.5)
			{
				num6 = (double)num5 + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				num7 = -0.5;
				goto IL_01f4;
			}
			num8 = -1.0;
			num6 = num9;
		}
		else
		{
			if ((double)num5 != 0.5)
			{
				num6 = (double)num5 + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num7 = 0.5;
				goto IL_01f4;
			}
			num8 = 1.0;
			num6 = num9;
		}
		num7 = num6 + num8;
		object obj5 = num6 & 1;
		bool flag5 = obj5 == null;
		object obj6 = !flag5;
		if (obj6 != null)
		{
			num6 = num7;
		}
		goto IL_01f4;
		IL_06ec:
		Array array;
		int length;
		Array.Copy(_1, array, length);
		num = _0024RDPaOs;
		_0024RNniif = 0;
		_0024rBVOZE = true;
		object obj7 = _0024RDPaOs - 1;
		bool flag6 = (nint)obj7 < 0;
		bool flag7 = obj7 == null;
		int num10 = _0024RDPaOs ^ 1;
		int num11 = _0024RDPaOs ^ obj7;
		int num12 = num10 & num11;
		bool flag8 = num12 < 0;
		bool flag9 = flag6 == flag8;
		object obj8 = !flag7;
		object obj9 = flag9 & obj8;
		object obj10 = ~obj9;
		if (obj10 != null)
		{
			num = 1;
		}
		goto IL_090f;
		IL_0580:
		throw new NullReferenceException();
		IL_090f:
		if (_1.Length < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [A1D248]
		int num13 = (int)((nint)0 / (nint)num);
		object obj11 = 0;
		while (true)
		{
			double num14 = (double)num13 + _0024yOjqiO;
			double num15 = num14 + -1.0;
			double num16 = num14 - 1.0;
			bool flag10 = num16 < 0.0;
			object obj12 = num14 ^ 1.0;
			object obj13 = num14 ^ num16;
			object obj14 = obj12 & obj13;
			bool flag11 = (nint)obj14 < 0;
			bool flag12 = flag10 == flag11;
			object obj15 = !flag12;
			object obj16 = ~obj15;
			if (obj16 == null)
			{
				num15 = num14;
			}
			float num17 = buzzVolume;
			float num18 = 0f - buzzVolume;
			_0024yOjqiO = num15;
			if (!(num15 < 0.5))
			{
				num17 = num18;
			}
			if (_2 >= 1)
			{
				object obj17 = obj11 << 32;
				object obj18 = obj11;
				int num19 = _2;
				while (true)
				{
					float[] array2 = this.m__0024ZMneaX;
					bool flag13 = _0024RNniif < array2.Length;
					object obj19 = !flag13;
					if (obj19 != null)
					{
						break;
					}
					object obj20 = array2 + _0024RNniif;
					// not recovered: Unmanaged memory load: [v591 @ X14_v7+20]
					nint num20 = 0;
					// not recovered: Unmanaged memory load: [A1DE3C]
					object obj21 = num20 * 0;
					float num21 = num17 + (float)obj21;
					bool flag14 = (double)num21 < -1.0;
					double num22 = -1.0;
					if (!flag14)
					{
						bool flag15 = !((double)num21 > 1.0);
						num22 = num21;
						if (!flag15)
						{
							num22 = 1.0;
						}
					}
					bool flag16 = (nint)obj18 < _1.Length;
					object obj22 = !flag16;
					if (obj22 != null)
					{
						break;
					}
					object obj23 = (object)_1 + obj17;
					num19--;
					obj17 += 4294967296L;
					object obj24 = obj18 + 1;
					object obj25 = _0024RNniif + 1;
					int num23 = obj25 / _0024TuhcKq;
					bool flag17 = (byte)(num23 * _0024TuhcKq) != 0;
					int num24 = obj25 - flag17;
					_0024RNniif = num24;
					bool flag18 = num19 != 1;
					obj18 = obj24;
					if (flag18)
					{
						continue;
					}
					goto IL_0546;
				}
				break;
			}
			goto IL_0546;
			IL_0546:
			obj11 += _2;
			if ((nint)obj11 >= _1.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0580;
		IL_01f4:
		object obj26 = this + 40;
		array = (Array)obj26;
		double num25 = num6 * (double)_2;
		double num26 = (double)_2 - num25;
		bool flag19 = num26 < 0.0;
		bool flag20 = num26 == 0.0;
		int num27 = _2 ^ num25;
		int num28 = _2 ^ num26;
		int num29 = num27 & num28;
		bool flag21 = num29 < 0;
		bool flag22 = flag19 == flag21;
		object obj27 = !flag20;
		object obj28 = flag22 & obj27;
		object obj29 = ~obj28;
		if (obj29 == null)
		{
			num25 = _2;
		}
		double num30 = (double)_1.Length - num25;
		bool flag23 = num30 < 0.0;
		object obj30 = _1.Length ^ num25;
		object obj31 = _1.Length ^ num30;
		object obj32 = obj30 & obj31;
		bool flag24 = (nint)obj32 < 0;
		bool flag25 = flag23 == flag24;
		object obj33 = !flag25;
		object obj34 = ~obj33;
		if (obj34 == null)
		{
			num25 = _1.Length;
		}
		double num31 = num25 / (double)_2;
		double num32 = num31 * (double)_2;
		if (array != null)
		{
			// not recovered: Unmanaged memory load: [v97 @ X1_v4 (System.Array)+18]
			bool flag26 = !(num32 > 0.0);
			length = (int)num32;
			if (flag26)
			{
				goto IL_06ec;
			}
		}
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj35 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array3 = default;
		this.m__0024ZMneaX = array3;
		// not recovered: Method not found @1833880
		array = this.m__0024ZMneaX;
		length = _0024TuhcKq;
		goto IL_06ec;
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x19292E4", Offset = "0x19252E4", Length = "0x14")]
	public CrashGlitch()
	{
		// not recovered: Unmanaged memory load: [A1C8B0]
		loopSeconds = 0f;
		base._002Ector();
	}
}
