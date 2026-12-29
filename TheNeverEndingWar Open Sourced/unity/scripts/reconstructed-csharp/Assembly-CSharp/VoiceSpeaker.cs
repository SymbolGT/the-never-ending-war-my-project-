using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

[Token(Token = "0x2000103")]
public class VoiceSpeaker : MonoBehaviour
{
	[Token(Token = "0x40008CC")]
	private const int _0024sbWjta = 16000;

	[Token(Token = "0x40008CD")]
	private const int _0024zTbegf = 960;

	[Token(Token = "0x40008CE")]
	private const int _0024uSdARk = 8000;

	[Token(Token = "0x40008CF")]
	private static AudioClip _0024bTSnpj;

	[Range(0f, 1f)]
	[Token(Token = "0x40008D0")]
	[FieldOffset(Offset = "0x20")]
	public float drive;

	[Token(Token = "0x40008D1")]
	[FieldOffset(Offset = "0x24")]
	public bool radio;

	[Token(Token = "0x40008D2")]
	[FieldOffset(Offset = "0x28")]
	private float _0024XmTXDV;

	[Token(Token = "0x40008D3")]
	[FieldOffset(Offset = "0x2C")]
	private bool _0024BLcBKu;

	[Token(Token = "0x40008D4")]
	[FieldOffset(Offset = "0x30")]
	private readonly object _0024dFEOyr;

	[Token(Token = "0x40008D5")]
	[FieldOffset(Offset = "0x38")]
	private readonly float[] _0024mxjuMH;

	[Token(Token = "0x40008D6")]
	[FieldOffset(Offset = "0x40")]
	private int _0024wVoxrl;

	[Token(Token = "0x40008D7")]
	[FieldOffset(Offset = "0x44")]
	private int _0024IAXkoH;

	[Token(Token = "0x40008D8")]
	[FieldOffset(Offset = "0x48")]
	private int _0024bvBIZo;

	[Token(Token = "0x40008D9")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024EBsKtf;

	[Token(Token = "0x40008DA")]
	[FieldOffset(Offset = "0x50")]
	private bool _0024BFwJsB;

	[Token(Token = "0x40008DB")]
	[FieldOffset(Offset = "0x54")]
	private float _0024JaMQKF;

	[Token(Token = "0x40008DC")]
	[FieldOffset(Offset = "0x58")]
	private float _0024OkVLkG;

	[Token(Token = "0x40008DD")]
	[FieldOffset(Offset = "0x5C")]
	private float _0024JUHIrO;

	[Token(Token = "0x40008DE")]
	[FieldOffset(Offset = "0x60")]
	private int _0024pZRsDN;

	[Token(Token = "0x40008DF")]
	[FieldOffset(Offset = "0x64")]
	private float _0024zgaomM;

	[Token(Token = "0x40008E0")]
	[FieldOffset(Offset = "0x68")]
	private float _0024FqueKg;

	[Token(Token = "0x40008E1")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024WVAewR;

	[Token(Token = "0x40008E2")]
	[FieldOffset(Offset = "0x70")]
	private float _0024UYUuRX;

	[Token(Token = "0x40008E3")]
	[FieldOffset(Offset = "0x74")]
	private float _0024viGKRG;

	[Token(Token = "0x40008E4")]
	[FieldOffset(Offset = "0x78")]
	private float _0024hLRzML;

	[Token(Token = "0x40008E5")]
	[FieldOffset(Offset = "0x7C")]
	private float _0024MdGahy;

	[Token(Token = "0x40008E6")]
	[FieldOffset(Offset = "0x80")]
	private float _0024qiguJL;

	[Token(Token = "0x40008E7")]
	[FieldOffset(Offset = "0x84")]
	private float _0024guBqTB;

	[Token(Token = "0x40008E8")]
	[FieldOffset(Offset = "0x88")]
	private float _0024tMAzhJ;

	[Token(Token = "0x40008E9")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024XAUKMp;

	[Token(Token = "0x40008EA")]
	[FieldOffset(Offset = "0x90")]
	private float _0024etepaz;

	[Token(Token = "0x40008EB")]
	[FieldOffset(Offset = "0x94")]
	private float _0024TMDkee;

	[Token(Token = "0x40008EC")]
	[FieldOffset(Offset = "0x98")]
	private float _0024QfFnvh;

	[Token(Token = "0x40008ED")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024EUDAfR;

	[Token(Token = "0x40008EE")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024oPAAje;

	[Token(Token = "0x40008EF")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024ZkaxUk;

	[Token(Token = "0x40008F0")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024lTvhFr;

	[Token(Token = "0x40008F1")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024sLluzC;

	[Token(Token = "0x40008F2")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024PAWvZP;

	[CompilerGenerated]
	[Token(Token = "0x40008F3")]
	[FieldOffset(Offset = "0xB8")]
	private AudioSource _0024TENVPB;

	[Token(Token = "0x170000F8")]
	public AudioSource _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x1AECB3C", Offset = "0x1AE8B3C", Length = "0x8")]
		get
		{
			return _0024TENVPB;
		}
		[CompilerGenerated]
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x1AECB44", Offset = "0x1AE8B44", Length = "0x8")]
		private set
		{
			object obj = this + 184;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000F9")]
	public float _0024TuhcKq
	{
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x1AECB4C", Offset = "0x1AE8B4C", Length = "0x24")]
		set
		{
			// not recovered: Method not found @18338EC
			_0024XmTXDV = value;
		}
	}

	[Token(Token = "0x6000730")]
	[Address(RVA = "0x1AECB70", Offset = "0x1AE8B70", Length = "0x33C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CDA8B0]
		object obj = 0;
		int outputSampleRate = AudioSettings.outputSampleRate;
		object obj2 = obj;
		_0024pZRsDN = outputSampleRate;
		// not recovered: Unmanaged memory load: [v54 @ X8_v3+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CD67D8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD47E0]
			object obj6 = 0;
			AudioClip audioClip = AudioClip.Create((string)obj5, 4800, 1, _0024pZRsDN, stream: false);
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v146 @ X8_v20+98]
			object obj8 = 0;
			obj8 = audioClip;
			object obj9 = obj;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			float[] array = default;
			if (array.Length >= 1)
			{
				object obj10 = array.Length & 0xFFFFFFFFL;
				object obj11 = array + 32;
				object obj12 = 0;
				do
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
					object obj13 = !flag3;
					if (obj13 == null)
					{
						obj10 = array.Length;
						_ = 1065353216;
						obj12++;
						continue;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				while ((nint)obj12 < array.Length);
			}
			object obj14 = obj;
			// not recovered: Unmanaged memory load: [v257 @ X8_v24+98]
			object obj15 = 0;
			bool flag4 = ((AudioClip)obj15).SetData(array, 0);
		}
		// not recovered: Unmanaged memory load: [3CD76D8]
		object obj16 = 0;
		// not recovered: Method not found @1E45870
		object obj17 = this + 184;
		object obj18 = default;
		obj17 = obj18;
		// not recovered: Method not found @1833880
		bool flag5 = (UnityEngine.Object)obj17;
		bool flag6 = !flag5;
		object obj19 = !flag6;
		if (obj19 == null)
		{
			GameObject gameObject = base.gameObject;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj20 = 0;
			// not recovered: Method not found @1E8AC94
			object obj21 = default;
			obj17 = obj21;
			// not recovered: Method not found @1833880
		}
		object obj22 = obj;
		// not recovered: Unmanaged memory load: [v258 @ X8_v10+98]
		object clip = 0;
		((AudioSource)obj17).clip = (AudioClip)clip;
		((AudioSource)obj17).loop = true;
		((AudioSource)obj17).playOnAwake = false;
		((AudioSource)obj17).dopplerLevel = 0f;
		// not recovered: Unmanaged memory load: [A1DCBC]
		int num = (int)((nint)0 / (nint)_0024pZRsDN);
		// not recovered: Method not found @3AE3E00
		object obj23 = default;
		double num2 = (double)obj23 + 1.0;
		// not recovered: Unmanaged memory load: [A1DCE0]
		object obj25 = default;
		object obj24 = obj25 / 0;
		double num3 = num2 * 0.5;
		double num4 = (double)obj23 * -2.0;
		double num5 = (double)obj24 + 1.0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		double num6 = num3 / num4;
		double num7 = 1.0 - (double)obj24;
		double num8 = num7 / num5;
		_0024guBqTB = (float)num6;
		// not recovered: Unmanaged memory load: [A1D8A4]
		int num9 = (int)((nint)0 / (nint)_0024pZRsDN);
		_0024TMDkee = (float)num8;
		// not recovered: Method not found @3AE3E00
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [A1DB74]
		object obj27 = default;
		object obj26 = obj27 / 0;
		double num10 = 0.0 - num3;
		object obj29 = default;
		object obj28 = 192 * obj29;
		double num11 = 0.5 * num10;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		double num12 = (double)obj26 + 1.0;
		double num13 = 1.0 - (double)obj26;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		double num14 = num13 / num12;
		double num15 = (double)obj28 / num11;
		_0024lTvhFr = (float)num14;
		_0024QfFnvh = (float)num15;
	}

	[Token(Token = "0x6000731")]
	[Address(RVA = "0x1AECEAC", Offset = "0x1AE8EAC", Length = "0xDC")]
	private void _0024QLhrUN(float _1, float _2, bool _3, out float _4, out float _5, out float _6, out float _7, out float _8)
	{
		float num = _1;
		// not recovered: Unmanaged memory load: [A1D708]
		float num2 = num * 0f;
		float num3 = num2 / (float)_0024pZRsDN;
		// not recovered: Method not found @3AE3E00
		float num4 = _2 + _2;
		bool flag = !_3;
		object obj = default;
		float num5 = (float)obj / num4;
		object obj3 = default;
		object obj2 = 0 - obj3;
		object obj4 = !flag;
		object obj5 = ~obj4;
		if (obj5 == null)
		{
			obj2 = obj3;
		}
		double num6 = (double)obj2 + 1.0;
		double num7 = 0.0 - num6;
		double num8 = num6 * 0.5;
		float num9 = num5 + 1f;
		double num10 = 1.0 - (double)num5;
		object obj6 = !flag;
		object obj7 = ~obj6;
		if (obj7 == null)
		{
			num6 = num7;
		}
		double num11 = num8 / (double)num9;
		double num12 = (double)obj3 * -2.0;
		double num13 = num6 / (double)num9;
		_4.m_value = (float)num11;
		double num14 = num12 / (double)num9;
		_5.m_value = (float)num13;
		_6.m_value = _4.m_value;
		double num15 = num10 / (double)num9;
		_7.m_value = (float)num14;
		_8.m_value = (float)num15;
	}

	[Token(Token = "0x6000732")]
	[Address(RVA = "0x1AECF88", Offset = "0x1AE8F88", Length = "0x1BC")]
	public unsafe void _0024DhcSRI(float[] _1, int _2)
	{
		bool lockTaken = default;
		Monitor.Enter(_0024dFEOyr, ref lockTaken);
		bool flag = _2 < 1;
		object obj = (object)(&lockTaken);
		object obj2 = 0;
		OutOfMemoryException ex = null;
		if (!flag)
		{
			int num = _0024bvBIZo;
			float[] array = _0024mxjuMH;
			object obj3 = _1 + 32;
			object obj5 = default;
			object obj4 = obj5;
			int num3 = default;
			int num2 = num3;
			object obj6 = 0;
			while (true)
			{
				if (num >= 8000)
				{
					if (array == null)
					{
						goto IL_0386;
					}
					_0024bvBIZo = 960;
					object obj7 = num + _0024wVoxrl;
					object obj8 = obj7 - 960;
					num2 = obj8 / array.Length;
					object obj9 = num2 * array.Length;
					num = obj8 - obj9;
					_0024wVoxrl = num;
				}
				if (_1 != null)
				{
					num = _1.Length;
					bool flag2 = (nint)obj6 < _1.Length;
					object obj10 = !flag2;
					if (obj10 == null)
					{
						if (array == null)
						{
							goto IL_036a;
						}
						num = _0024IAXkoH;
						num2 = array.Length;
						bool flag3 = _0024IAXkoH < array.Length;
						object obj11 = !flag3;
						if (obj11 == null)
						{
							// not recovered: Unmanaged memory load: [v73 @ X10_v1+v156 @ X8_v13*4]
							obj4 = 0;
							object obj12 = array + _0024IAXkoH;
							// not recovered: Unmanaged memory load: [v73 @ X10_v1+v156 @ X8_v13*4]
							_ = 0;
							array = _0024mxjuMH;
							if (_0024mxjuMH != null)
							{
								obj6++;
								object obj13 = _0024IAXkoH + 1;
								object obj14 = obj13 / array.Length;
								object obj15 = obj14 * array.Length;
								num3 = obj13 - obj15;
								int num4 = _0024bvBIZo + 1;
								_0024IAXkoH = num3;
								_0024bvBIZo = num4;
								bool flag4 = _2 != (nint)obj6;
								// not recovered: Unmanaged memory load: [v73 @ X10_v1+v156 @ X8_v13*4]
								obj5 = 0;
								obj = (object)(&lockTaken);
								obj2 = 0;
								ex = null;
								num2 = num3;
								num = num4;
								if (!flag4)
								{
									break;
								}
								continue;
							}
							goto IL_0378;
						}
					}
					IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
				}
				NullReferenceException ex3 = new NullReferenceException();
				goto IL_036a;
				IL_0378:
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_0386;
				IL_036a:
				NullReferenceException ex5 = new NullReferenceException();
				goto IL_0378;
				IL_0386:
				NullReferenceException ex6 = new NullReferenceException();
				obj5 = obj4;
				obj = (object)(&lockTaken);
				obj2 = 0;
				ex = null;
				goto IL_03b4;
			}
		}
		goto IL_02ac;
		IL_02ac:
		object obj16 = (object)(&lockTaken);
		if (obj16 != null)
		{
			object obj17 = default;
			int num5 = (int)(&obj17);
			Monitor.Exit(((int*)num5)->m_value);
			obj = 0;
		}
		bool flag5 = ex == null;
		object obj18 = !flag5;
		if (obj18 != null)
		{
			goto IL_03b4;
		}
		bool flag6 = obj2 == null;
		object obj19 = !flag6;
		OutOfMemoryException ex7 = ex;
		if (obj19 == null)
		{
			return;
		}
		goto IL_03c2;
		IL_03b4:
		ex7 = new OutOfMemoryException();
		goto IL_03c2;
		IL_03c2:
		// not recovered: Method not found @186C100
		if ((nint)obj == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
		}
		else
		{
			if ((nint)obj != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj20 = default;
			ex = (OutOfMemoryException)obj20;
		}
		goto IL_02ac;
	}

	[Token(Token = "0x6000733")]
	[Address(RVA = "0x1AED144", Offset = "0x1AE9144", Length = "0x50")]
	private float _0024SyiXfl()
	{
		float[] array = _0024mxjuMH;
		if (_0024mxjuMH != null)
		{
			bool flag = _0024wVoxrl < array.Length;
			object obj = !flag;
			if (obj == null)
			{
				object obj2 = _0024wVoxrl + 1;
				object obj3 = _0024mxjuMH + _0024wVoxrl;
				object obj4 = obj2 / array.Length;
				object obj5 = obj4 * array.Length;
				int num = obj2 - obj5;
				int num2 = _0024bvBIZo - 1;
				_0024wVoxrl = num;
				_0024bvBIZo = num2;
				// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
				return 0f;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000734")]
	[Address(RVA = "0x1AED194", Offset = "0x1AE9194", Length = "0x3CC")]
	private unsafe void OnAudioFilterRead(float[] _1, int _2)
	{
		bool flag = _0024BLcBKu;
		// not recovered: Method not found @18338EC
		float[] array = default;
		object obj3 = default;
		OutOfMemoryException ex = default;
		object obj4 = default;
		object obj6 = default;
		float[] array2;
		int num7;
		int num27 = default;
		if (~(_0024BLcBKu ? 1u : 0u) == 0)
		{
			if (array != null)
			{
				Array.Clear(array, 0, array.Length);
				return;
			}
		}
		else
		{
			// not recovered: Method not found @18338EC
			flag = radio;
			// not recovered: Method not found @18338EC
			bool lockTaken = default;
			Monitor.Enter(_0024dFEOyr, ref lockTaken);
			bool flag2 = (byte)(~(_0024BFwJsB ? 1u : 0u)) != 0;
			object obj = !flag2;
			if (obj == null && _0024bvBIZo >= 960)
			{
				_0024EBsKtf = 0f;
				_0024BFwJsB = true;
				_0024JaMQKF = 0f;
				float num = _0024SyiXfl();
				_0024OkVLkG = num;
			}
			float num2 = _0024pZRsDN;
			object obj2 = _0024bvBIZo + 3300917248L;
			float num3 = (float)obj2 / 1.1824005E+09f;
			bool flag3 = !(num3 > 0f);
			float num4 = 1.1824005E+09f;
			float num5 = 0f;
			if (!flag3)
			{
				float num6 = num3;
				// not recovered: Unmanaged memory load: [A1D994]
				num4 = num6 * 0f;
				// not recovered: Unmanaged memory load: [A1E028]
				num5 = Math.Min(0f, num4);
			}
			bool flag4 = array == null;
			obj3 = 0;
			ex = null;
			object obj5 = default;
			obj4 = (object)(&obj5);
			obj6 = (object)(&lockTaken);
			obj5 = _0024dFEOyr;
			lockTaken = false;
			object obj7 = (object)(&obj5);
			array2 = (float[])(&lockTaken);
			num7 = 0;
			if (flag4)
			{
				goto IL_0729;
			}
			bool flag5 = array.Length < 1;
			obj3 = 0;
			ex = null;
			obj4 = (object)(&obj5);
			obj6 = (object)(&lockTaken);
			obj5 = _0024dFEOyr;
			lockTaken = false;
			obj7 = (object)(&obj5);
			array2 = (float[])(&lockTaken);
			num7 = 0;
			if (flag5)
			{
				goto IL_05eb;
			}
			object obj8 = array + 32;
			float num8 = 1.1824005E+09f / num2;
			float num9 = num5 + 1f;
			num2 = num8 * num9;
			object obj10 = default;
			object obj9 = obj10;
			object obj12 = default;
			object obj11 = obj12;
			int num11 = default;
			int num10 = num11;
			double num13 = default;
			double num12 = num13;
			object obj14 = default;
			object obj13 = obj14;
			object obj15 = 0;
			float num28;
			while (true)
			{
				bool flag6 = (byte)(~(_0024BFwJsB ? 1u : 0u)) != 0;
				double num14 = 0.0;
				float num15 = 0f;
				float num17;
				float num18;
				float num20;
				if (!flag6)
				{
					float num16 = num2 + _0024EBsKtf;
					num17 = _0024OkVLkG;
					_0024EBsKtf = num16;
					if ((double)num16 < 1.0)
					{
						num18 = _0024JaMQKF;
						float num19 = _0024OkVLkG - _0024JaMQKF;
						num20 = num19 * num16;
						num14 = 1.0;
						goto IL_08cf;
					}
					float num21;
					while (true)
					{
						num21 = num16 + -1f;
						_0024JaMQKF = num17;
						_0024EBsKtf = num21;
						if (_0024bvBIZo < 1)
						{
							break;
						}
						num17 = _0024SyiXfl();
						num16 = _0024EBsKtf;
						_0024OkVLkG = num17;
						if (!((double)_0024EBsKtf < 1.0))
						{
							continue;
						}
						goto IL_037e;
					}
					_0024BFwJsB = false;
					_0024OkVLkG = 0f;
					num12 = 0.0 - (double)_0024JaMQKF;
					float num22 = (float)num12 * num21;
					num15 = _0024JaMQKF + num22;
					num14 = 0.0;
				}
				goto IL_0853;
				IL_0853:
				double num23 = num14 - (double)_0024JUHIrO;
				double num24 = num23;
				// not recovered: Unmanaged memory load: [A1DBB4]
				double num25 = num24 * 0.0;
				num4 = _0024JUHIrO + (float)num25;
				float num26 = _0024XmTXDV * num4;
				_0024JUHIrO = num4;
				float _3 = num15 * num26;
				num5 = ((!flag) ? _0024SLVsOz(_3) : _0024JNIGap(_3));
				if (num27 >= 1)
				{
					obj7 = obj15 << 32;
					obj12 = obj15;
					num11 = num27;
					num28 = num4;
					while (true)
					{
						bool flag7 = (nint)obj12 < array.Length;
						object obj16 = !flag7;
						if (obj16 != null)
						{
							break;
						}
						obj9 = obj7 >> 30;
						num10 = num11 - 1;
						obj7 += 4294967296L;
						obj11 = obj12 + 1;
						float num29 = num5;
						// not recovered: Unmanaged memory load: [v251 @ X23_v5+v535 @ X12_v7]
						num4 = num29 * 0f;
						bool flag8 = num10 != 1;
						obj12 = obj11;
						num28 = num4;
						if (flag8)
						{
							continue;
						}
						goto IL_0550;
					}
					break;
				}
				goto IL_0550;
				IL_0550:
				obj7 = array.Length;
				object obj17 = obj15 + num27;
				bool flag9 = (nint)obj17 < array.Length;
				obj12 = obj11;
				num11 = num10;
				num13 = num12;
				obj3 = 0;
				ex = null;
				obj4 = (object)(&obj5);
				obj6 = (object)(&lockTaken);
				obj5 = _0024dFEOyr;
				lockTaken = false;
				array2 = (float[])(&lockTaken);
				num7 = 0;
				obj15 = obj17;
				if (flag9)
				{
					continue;
				}
				goto IL_05eb;
				IL_08cf:
				num15 = num18 + num20;
				goto IL_0853;
				IL_037e:
				num18 = _0024JaMQKF;
				float num30 = num17 - _0024JaMQKF;
				object obj18 = (_0024BFwJsB ? 1 : 0) & 0xFF;
				bool flag10 = obj18 == null;
				num20 = num30 * _0024EBsKtf;
				obj13 = !flag10;
				num14 = ((obj13 != null) ? 1.0 : 0.0);
				goto IL_08cf;
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			num13 = num12;
			num4 = num28;
			obj3 = 0;
			ex = null;
			obj4 = (object)(&obj5);
			obj6 = (object)(&lockTaken);
			lockTaken = false;
			array = (float[])(&lockTaken);
			num27 = 0;
		}
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_06fc;
		IL_070a:
		// not recovered: Method not found @186C100
		array2 = array;
		num7 = num27;
		goto IL_0729;
		IL_0729:
		NullReferenceException ex4 = new NullReferenceException();
		if ((nint)array2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
		}
		else
		{
			if ((nint)array2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj19 = default;
			ex = (OutOfMemoryException)obj19;
		}
		goto IL_05eb;
		IL_05eb:
		if (obj6 != null)
		{
			Monitor.Exit(obj4);
			array2 = null;
		}
		bool flag11 = ex == null;
		object obj20 = !flag11;
		array = array2;
		num27 = num7;
		if (obj20 != null)
		{
			goto IL_06fc;
		}
		bool flag12 = obj3 == null;
		object obj21 = !flag12;
		array = array2;
		num27 = num7;
		OutOfMemoryException ex5 = ex;
		if (obj21 == null)
		{
			return;
		}
		goto IL_070a;
		IL_06fc:
		ex5 = new OutOfMemoryException();
		goto IL_070a;
	}

	[Token(Token = "0x6000735")]
	[Address(RVA = "0x1AED614", Offset = "0x1AE9614", Length = "0x1D8")]
	private float _0024JNIGap(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj = 0;
		float num = _0024guBqTB * _1;
		float num2 = _0024tMAzhJ * _0024zgaomM;
		_0024zgaomM = _1;
		_0024FqueKg = _0024zgaomM;
		float num3 = num + num2;
		float num4 = _0024XAUKMp * _0024FqueKg;
		float num5 = num3 + num4;
		float num6 = _0024etepaz * _0024WVAewR;
		float num7 = num5 - num6;
		float num8 = _0024TMDkee * _0024UYUuRX;
		float num9 = num7 - num8;
		float num10 = num9 * 5.5f;
		_0024WVAewR = num9;
		_0024UYUuRX = _0024WVAewR;
		// not recovered: Method not found @3AE3E80
		int num11 = ++_0024PAWvZP;
		float num12 = drive * num10;
		float num13;
		if (num11 <= 5)
		{
			num13 = _0024sLluzC;
			goto IL_026e;
		}
		_0024PAWvZP = 0;
		float num14 = num12 * 1.1114906E+09f;
		// not recovered: Method not found @3AE3D50
		double num15;
		float num16;
		float num17 = default;
		if (num14 < 0f)
		{
			if ((double)num14 == -0.5)
			{
				num15 = -1.0;
				num16 = num17;
				goto IL_0366;
			}
			num16 = num14 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num14 == 0.5)
			{
				num15 = 1.0;
				num16 = num17;
				goto IL_0366;
			}
			num16 = num14 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_03b0;
		IL_026e:
		float num18 = num12;
		// not recovered: Unmanaged memory load: [A1DF18]
		float num19 = num18 * 0f;
		float num20 = num13;
		// not recovered: Unmanaged memory load: [A1DEB8]
		float num21 = num20 * 0f;
		float num22 = _0024EUDAfR * _0024viGKRG;
		float num23 = num19 + num21;
		float num24 = _0024QfFnvh * num23;
		_0024viGKRG = num23;
		_0024hLRzML = _0024viGKRG;
		float num25 = num24 + num22;
		object obj2 = default;
		float num26 = num25 + (float)obj2;
		float num27 = _0024ZkaxUk * _0024MdGahy;
		float num28 = num26 - num27;
		float num29 = (_0024MdGahy = num28 - (float)obj2);
		_0024qiguJL = _0024MdGahy;
		float num30 = num29;
		// not recovered: Unmanaged memory load: [A1DD48]
		return num30 * 0f;
		IL_0366:
		double num31 = (double)num16 + num15;
		object obj3 = num16 & 1;
		bool flag = obj3 == null;
		object obj4 = !flag;
		if (obj4 != null)
		{
			num16 = (float)num31;
		}
		goto IL_03b0;
		IL_03b0:
		num13 = (_0024sLluzC = num16 / 1.1114906E+09f);
		goto IL_026e;
	}

	[Token(Token = "0x6000736")]
	[Address(RVA = "0x1AED560", Offset = "0x1AE9560", Length = "0xB4")]
	private static float _0024SLVsOz(float _1)
	{
		float num = 0f - _1;
		if (!(_1 < 0f))
		{
			num = _1;
		}
		float num2 = num;
		// not recovered: Unmanaged memory load: [A1DF48]
		bool flag = num2 < 0f;
		object obj = !flag;
		float num3 = num;
		// not recovered: Unmanaged memory load: [A1DF48]
		float num4 = num3 - 0f;
		bool flag2 = num4 == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		float result = _1;
		if (obj3 == null)
		{
			float num5 = num;
			// not recovered: Unmanaged memory load: [A1DC40]
			float num6 = num5 + 0f;
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj4 = 0;
			float num7 = num6;
			// not recovered: Unmanaged memory load: [A1DE08]
			float num8 = num7 / 0f;
			// not recovered: Method not found @3AE3E80
			float num9 = num8;
			// not recovered: Unmanaged memory load: [A1DE08]
			float num10 = num9 * 0f;
			float num11 = num10;
			// not recovered: Unmanaged memory load: [A1DF48]
			float num12 = num11 + 0f;
			float num13 = 0f - num12;
			result = ((!(_1 < 0f)) ? num12 : num13);
		}
		return result;
	}

	[Token(Token = "0x6000737")]
	[Address(RVA = "0x1AED7EC", Offset = "0x1AE97EC", Length = "0x8C")]
	private void OnDestroy()
	{
		// not recovered: Method not found @18338EC
		_0024BLcBKu = true;
		if ((bool)_0024TENVPB)
		{
			_0024TENVPB.Stop();
		}
	}

	[Token(Token = "0x6000738")]
	[Address(RVA = "0x1AED878", Offset = "0x1AE9878", Length = "0xB0")]
	public VoiceSpeaker()
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		drive = 0.55f;
		// not recovered: Method not found @18338EC
		// not recovered: Unmanaged memory load: [3CDA8B8]
		object obj2 = 0;
		_0024XmTXDV = 1f;
		object obj3 = new object();
		object obj4 = this + 48;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj5 = this + 56;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		_0024pZRsDN = 48000;
		base._002Ector();
	}
}
