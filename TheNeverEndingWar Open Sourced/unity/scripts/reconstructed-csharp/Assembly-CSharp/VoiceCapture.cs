using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000100")]
public class VoiceCapture : MonoBehaviour
{
	[Token(Token = "0x40008B1")]
	public const int _0024ZpYtMT = 16000;

	[Token(Token = "0x40008B2")]
	public const int _0024LjWGrx = 640;

	[Token(Token = "0x40008B3")]
	[FieldOffset(Offset = "0x20")]
	public GorillaBodyRig rig;

	[Token(Token = "0x40008B4")]
	[FieldOffset(Offset = "0x28")]
	public float threshold;

	[Token(Token = "0x40008B5")]
	[FieldOffset(Offset = "0x2C")]
	public float hangover;

	[Token(Token = "0x40008B6")]
	[FieldOffset(Offset = "0x30")]
	public int maxQueued;

	[Token(Token = "0x40008B7")]
	[FieldOffset(Offset = "0x34")]
	public float loudness;

	[Token(Token = "0x40008B8")]
	[FieldOffset(Offset = "0x38")]
	public float mostGain;

	[Token(Token = "0x40008B9")]
	[FieldOffset(Offset = "0x3C")]
	private float _0024juDyiX;

	[Token(Token = "0x40008BA")]
	[FieldOffset(Offset = "0x40")]
	public bool muted;

	[CompilerGenerated]
	[Token(Token = "0x40008BB")]
	[FieldOffset(Offset = "0x41")]
	private bool _0024loHSNe;

	[Token(Token = "0x40008BC")]
	[FieldOffset(Offset = "0x48")]
	private readonly Queue<byte[]> _0024UtVmpV;

	[Token(Token = "0x40008BD")]
	[FieldOffset(Offset = "0x50")]
	private readonly float[] _0024QzREXj;

	[Token(Token = "0x40008BE")]
	[FieldOffset(Offset = "0x58")]
	private float[] _0024ASpCKe;

	[Token(Token = "0x40008BF")]
	[FieldOffset(Offset = "0x60")]
	private int _0024MyeRkG;

	[Token(Token = "0x40008C0")]
	[FieldOffset(Offset = "0x64")]
	private int _0024KBiAkr;

	[Token(Token = "0x40008C1")]
	[FieldOffset(Offset = "0x68")]
	private float _0024zjbSvB;

	[Token(Token = "0x40008C2")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024DmGBxu;

	[Token(Token = "0x40008C3")]
	[FieldOffset(Offset = "0x70")]
	private float _0024PzaZyA;

	[Token(Token = "0x40008C4")]
	[FieldOffset(Offset = "0x74")]
	private int _0024awgdRr;

	[Token(Token = "0x40008C5")]
	[FieldOffset(Offset = "0x78")]
	private int _0024BWvfPy;

	[Token(Token = "0x40008C6")]
	[FieldOffset(Offset = "0x80")]
	private AudioClip _0024NEAsBt;

	[Token(Token = "0x170000F7")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600071A")]
		[Address(RVA = "0x1AEB6A8", Offset = "0x1AE76A8", Length = "0x8")]
		get
		{
			return _0024loHSNe;
		}
		[CompilerGenerated]
		[Token(Token = "0x600071B")]
		[Address(RVA = "0x1AEB6B0", Offset = "0x1AE76B0", Length = "0x8")]
		private set
		{
			_0024loHSNe = value;
		}
	}

	[Token(Token = "0x600071C")]
	[Address(RVA = "0x1AEB6B8", Offset = "0x1AE76B8", Length = "0x88")]
	public unsafe bool _0024zuEXlq(out byte[] _1)
	{
		Queue<System.__Canon> queue = (Queue<System.__Canon>)(object)_0024UtVmpV;
		if (_0024UtVmpV != null)
		{
			System.__Canon _Canon2;
			if (queue._size >= 1)
			{
				System.__Canon _Canon = ((Queue<System.__Canon>)(object)_0024UtVmpV).Dequeue();
				_Canon2 = _Canon;
			}
			else
			{
				_Canon2 = null;
			}
			bool flag = queue._size < 0;
			bool flag2 = queue._size == 0;
			int num = queue._size ^ queue._size;
			int num2 = queue._size & num;
			bool flag3 = num2 < 0;
			ref byte[] reference = ref *(byte[]*)_Canon2;
			bool flag4 = flag == flag3;
			object obj = !flag2;
			bool result = (byte)((flag4 & obj) ? 1 : 0) != 0;
			// not recovered: Method not found @1833880
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600071D")]
	[Address(RVA = "0x1AEB740", Offset = "0x1AE7740", Length = "0x18")]
	public void _0024uiUpFs()
	{
		((Queue<System.__Canon>)(object)_0024UtVmpV).Clear();
	}

	[Token(Token = "0x600071E")]
	[Address(RVA = "0x1AEB758", Offset = "0x1AE7758", Length = "0x2EC")]
	private void Update()
	{
		if (!rig)
		{
			return;
		}
		GorillaBodyRig gorillaBodyRig = rig;
		if (!gorillaBodyRig._0024HzKbYQ)
		{
			return;
		}
		GorillaBodyRig gorillaBodyRig2 = rig;
		if (_0024NEAsBt != gorillaBodyRig2._0024HzKbYQ)
		{
			GorillaBodyRig gorillaBodyRig3 = rig;
			object obj = this + 128;
			_0024NEAsBt = gorillaBodyRig3._0024HzKbYQ;
			// not recovered: Method not found @1833880
			int samples = _0024NEAsBt.samples;
			object obj2 = samples * 3264175145L;
			object obj3 = 85899344 + obj2;
			object obj4 = obj3 >> 2;
			object obj5 = obj3 << 30;
			object obj6 = obj4 | obj5;
			bool flag = (nint)obj6 < 42949672;
			object obj7 = !flag;
			object obj8 = obj6 - 42949672;
			bool flag2 = obj8 == null;
			object obj9 = ~obj7;
			object obj10 = obj9 | flag2;
			if (obj10 == null)
			{
				object obj11 = 256;
			}
			else
			{
				int samples2 = _0024NEAsBt.samples;
				object obj12 = samples2 * 1374389535;
				object obj13 = obj12 >> 63;
				object obj14 = obj12 >> 37;
				object obj11 = obj14 + obj13;
			}
			// not recovered: Unmanaged memory load: [3CD47E0]
			object obj15 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj16 = this + 88;
			object obj17 = default;
			obj16 = obj17;
			// not recovered: Method not found @1833880
			long num15 = 4294967295L;
		}
		int samples3 = _0024NEAsBt.samples;
		GorillaBodyRig gorillaBodyRig4 = rig;
		int position = Microphone.GetPosition(gorillaBodyRig4._0024FPyBUP);
		int num = (int)(_0024KBiAkr & 0x80000000L);
		bool flag3 = num == 0;
		object obj18 = !flag3;
		if (obj18 == null)
		{
			int frequency = _0024NEAsBt.frequency;
			float[] array = _0024ASpCKe;
			object obj19 = position - _0024KBiAkr;
			object obj20 = array.Length;
			int num2 = samples3 & obj19;
			object obj21 = num2 + obj19;
			if ((nint)obj21 < array.Length)
			{
				return;
			}
			int num3 = frequency / 1182400512;
			do
			{
				int offsetSamples = _0024KBiAkr;
				object obj22 = _0024KBiAkr + obj20;
				if ((nint)obj22 > samples3)
				{
					_0024KBiAkr = 0;
					offsetSamples = 0;
				}
				bool data = _0024NEAsBt.GetData(array, offsetSamples);
				array = _0024ASpCKe;
				float num4 = _0024zjbSvB;
				object obj23 = _0024KBiAkr + array.Length;
				int num5 = obj23 / samples3;
				object obj24 = num5 * samples3;
				int num6 = obj23 - obj24;
				_0024KBiAkr = num6;
				obj21 -= array.Length;
				while (true)
				{
					object obj25 = array.Length - 1;
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
					object obj26 = !flag4;
					float num7 = num4 - (float)obj25;
					bool flag5 = num7 == 0f;
					object obj27 = !flag5;
					object obj28 = obj26 & obj27;
					if (obj28 != null)
					{
						break;
					}
					bool flag6 = num4 < (float)array.Length;
					object obj29 = !flag6;
					if (obj29 != null)
					{
						goto IL_04e6;
					}
					float num8 = (float)array + num4;
					num2 = (int)(num4 + 1);
					bool flag7 = num2 < array.Length;
					object obj30 = !flag7;
					bool flag8 = num2 >= array.Length;
					// not recovered: Unmanaged memory load: [v439 @ X10_v7 (System.Single)+20]
					object obj31 = 0;
					if (!flag8)
					{
						if (obj30 != null)
						{
							goto IL_04e6;
						}
						object obj32 = array + num2;
						// not recovered: Unmanaged memory load: [v452 @ X9_v13+20]
						obj31 = 0;
					}
					object obj33 = obj31;
					// not recovered: Unmanaged memory load: [v439 @ X10_v7 (System.Single)+20]
					object obj34 = obj33 - 0;
					float num9 = num4 - num4;
					float num10 = num9 * (float)obj34;
					// not recovered: Unmanaged memory load: [v439 @ X10_v7 (System.Single)+20]
					float _ = 0f + num10;
					if (muted)
					{
						_ = 0f;
					}
					_0024jmieAQ(_);
					array = _0024ASpCKe;
					float num11 = (_0024zjbSvB = (float)num3 + _0024zjbSvB);
					bool flag9 = _0024ASpCKe == null;
					object obj35 = !flag9;
					num4 = num11;
					if (obj35 != null)
					{
						continue;
					}
					goto IL_04f4;
					IL_04f4:
					throw new NullReferenceException();
					IL_04e6:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					goto IL_04f4;
				}
				float num12 = num4 - (float)array.Length;
				_0024zjbSvB = num12;
				obj20 = array.Length;
			}
			while ((nint)obj21 >= array.Length);
		}
		else
		{
			float[] array2 = _0024ASpCKe;
			int num13 = position / array2.Length;
			int num14 = num13 * array2.Length;
			_0024KBiAkr = num14;
		}
	}

	[Token(Token = "0x600071F")]
	[Address(RVA = "0x1AEBA44", Offset = "0x1AE7A44", Length = "0x3D4")]
	private unsafe void _0024jmieAQ(float _1)
	{
		float[] array = _0024QzREXj;
		int num = _0024MyeRkG + 1;
		_0024MyeRkG = num;
		bool flag = _0024MyeRkG < array.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = array + _0024MyeRkG;
			if (_0024MyeRkG < 640)
			{
				return;
			}
			float[] array2 = _0024QzREXj;
			_0024MyeRkG = 0;
			object obj3 = 32;
			object obj23 = default;
			byte[] array4 = default;
			while (true)
			{
				bool flag2 = array2.Length < 640;
				object obj4 = !flag2;
				object obj5 = ~obj4;
				if (obj5 != null)
				{
					break;
				}
				obj3 += 4;
				if ((nint)obj3 != 2592)
				{
					continue;
				}
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num5;
				if (_1 < _0024PzaZyA)
				{
					float num2 = _1 - _0024PzaZyA;
					float num3 = num2;
					// not recovered: Unmanaged memory load: [A1DE08]
					float num4 = num3 * 0f;
					num5 = _0024PzaZyA + num4;
				}
				else
				{
					float num6 = _0024PzaZyA;
					// not recovered: Unmanaged memory load: [A1DC00]
					float num7 = num6 * 0f;
					float num8 = num7;
					// not recovered: Unmanaged memory load: [A1DF8C]
					num5 = num8 + 0f;
					float num9 = num5;
					// not recovered: Unmanaged memory load: [A1DE4C]
					float num10 = num9 - 0f;
					bool flag3 = num10 < 0f;
					bool flag4 = num10 == 0f;
					float num11 = num5;
					// not recovered: Unmanaged memory load: [A1DE4C]
					object obj6 = num11 ^ 0;
					object obj7 = num5 ^ num10;
					object obj8 = obj6 & obj7;
					bool flag5 = (nint)obj8 < 0;
					bool flag6 = flag3 == flag5;
					object obj9 = !flag4;
					object obj10 = flag6 & obj9;
					object obj11 = ~obj10;
					if (obj11 == null)
					{
						// not recovered: Unmanaged memory load: [A1DE4C]
						num5 = 0f;
					}
				}
				float num12 = threshold;
				_0024PzaZyA = num5;
				float num13 = num5;
				// not recovered: Unmanaged memory load: [A1D7A4]
				float num14 = num13 * 0f;
				float num15 = threshold - num14;
				bool flag7 = num15 < 0f;
				bool flag8 = num15 == 0f;
				object obj12 = threshold ^ num14;
				object obj13 = threshold ^ num15;
				object obj14 = obj12 & obj13;
				bool flag9 = (nint)obj14 < 0;
				bool flag10 = flag7 == flag9;
				object obj15 = !flag8;
				object obj16 = flag10 & obj15;
				object obj17 = ~obj16;
				if (obj17 == null)
				{
					num14 = threshold;
				}
				if (_1 > num14)
				{
					float unscaledTime = Time.unscaledTime;
					float num16 = unscaledTime + hangover;
					_0024DmGBxu = num16;
				}
				float unscaledTime2 = Time.unscaledTime;
				float num17 = unscaledTime2 - _0024DmGBxu;
				bool flag11 = num17 < 0f;
				_0024loHSNe = flag11;
				if (!(unscaledTime2 < _0024DmGBxu))
				{
					return;
				}
				float num18 = _0024PzaZyA + _0024PzaZyA;
				if (_1 > num18)
				{
					float num19 = loudness / _1;
					// not recovered: Unmanaged memory load: [A1DF48]
					float num20 = 0f;
					// not recovered: Unmanaged memory load: [A1DF48]
					if (!(num19 < 0f))
					{
						bool flag12 = !(num19 > mostGain);
						num20 = num19;
						if (!flag12)
						{
							num20 = mostGain;
						}
					}
					object obj18 = 10604544 + 1416;
					float num21 = num20 - _0024juDyiX;
					bool flag13 = num21 < 0f;
					float num22 = num20 - _0024juDyiX;
					// not recovered: Unmanaged memory load: [v574 @ X9_v16+v590 @ N_v30 (System.Boolean)*4]
					num12 = 0f;
					float num23 = num22;
					// not recovered: Unmanaged memory load: [v574 @ X9_v16+v590 @ N_v30 (System.Boolean)*4]
					float num24 = num23 * 0f;
					float num25 = _0024juDyiX + num24;
					_0024juDyiX = num25;
				}
				object obj19 = 0;
				object obj20 = 0;
				while (true)
				{
					float[] array3 = _0024QzREXj;
					bool flag14 = (nint)obj20 < array3.Length;
					object obj21 = !flag14;
					if (obj21 != null)
					{
						break;
					}
					object obj22 = (object)array3 + obj20;
					float num26 = _0024juDyiX;
					// not recovered: Unmanaged memory load: [v110 @ X23_v5+20]
					double num27 = 0.0;
					// not recovered: Unmanaged memory load: [v110 @ X23_v5+20]
					float num28 = 0f * _0024juDyiX;
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.75))
					{
						bool flag15 = obj19 == null;
						object obj24 = !flag15;
						if (obj24 == null)
						{
							obj19 = 1;
						}
						double num29 = (double)obj23 + -0.75;
						double num30 = num29;
						// not recovered: Unmanaged memory load: [A1DE0C]
						double num31 = num30 / 0.0;
						// not recovered: Method not found @3AE3E80
						bool flag16 = num28 < 0f;
						object obj25 = num28 ^ num28;
						object obj26 = num28 & obj25;
						bool flag17 = (nint)obj26 < 0;
						double num32 = num31;
						// not recovered: Unmanaged memory load: [A1DE0C]
						double num33 = num32 * 0.0;
						num27 = num33 + 0.75;
						num26 = (float)(0.0 - num27);
						bool flag18 = flag16 == flag17;
						object obj27 = !flag18;
						obj17 = ~obj27;
						if (obj17 == null)
						{
							num28 = num26;
						}
						else
						{
							num28 = (float)num27;
						}
					}
					bool flag19 = (nint)obj20 < array3.Length;
					object obj28 = !flag19;
					if (obj28 != null)
					{
						break;
					}
					obj20++;
					if ((nint)obj20 == 640)
					{
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj29 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						if (array4.Length == 0)
						{
							break;
						}
						bool flag20 = array4.Length == 1;
						ref int reference = ref *(int*)(this + 116);
						array4[0] = (byte)reference.m_value;
						if (flag20)
						{
							break;
						}
						bool flag21 = array4.Length < 2;
						object obj30 = !flag21;
						object obj31 = array4.Length - 2;
						bool flag22 = obj31 == null;
						int num34 = _0024awgdRr >> 8;
						array4[1] = (byte)num34;
						object obj32 = ~obj30;
						object obj33 = obj32 | flag22;
						if (obj33 != null)
						{
							break;
						}
						bool flag23 = array4.Length == 3;
						array4[2] = (byte)_0024BWvfPy;
						if (flag23)
						{
							break;
						}
						bool flag24 = array4.Length < 4;
						object obj34 = !flag24;
						object obj35 = array4.Length - 4;
						bool flag25 = obj35 == null;
						array4[3] = 128;
						object obj36 = ~obj34;
						object obj37 = obj36 | flag25;
						if (obj37 != null)
						{
							break;
						}
						array4[4] = 2;
						int num35 = _0024XHkxNi._0024rrDXSc(_0024QzREXj, 640, array4, 5, ref reference, ref *(int*)(this + 120));
						Queue<System.__Canon> queue = (Queue<System.__Canon>)(object)_0024UtVmpV;
						bool flag26 = queue._size < maxQueued;
						Queue<System.__Canon> queue2 = queue;
						if (!flag26)
						{
							System.__Canon _Canon = queue.Dequeue();
							queue2 = (Queue<System.__Canon>)(object)_0024UtVmpV;
						}
						queue2.Enqueue((System.__Canon)(object)array4);
						return;
					}
				}
				break;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000720")]
	[Address(RVA = "0x1AEBF64", Offset = "0x1AE7F64", Length = "0xF4")]
	public VoiceCapture()
	{
		// not recovered: Unmanaged memory load: [3CDA870]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj2 = 0;
		maxQueued = 10;
		// not recovered: Unmanaged memory load: [A1C5F8]
		threshold = 0f;
		// not recovered: Unmanaged memory load: [A1C660]
		loudness = 0f;
		_0024juDyiX = 2f;
		Queue<System.__Canon> queue = new Queue<System.__Canon>();
		object obj3 = this + 72;
		obj3 = queue;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = this + 80;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		_0024KBiAkr = -1;
		_0024PzaZyA = 0.004f;
		base._002Ector();
	}
}
