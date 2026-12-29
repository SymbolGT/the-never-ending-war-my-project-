using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(AudioListener))]
[Token(Token = "0x2000156")]
public class Acoustics : MonoBehaviour
{
	[Token(Token = "0x2000157")]
	private struct _0024prsIKP
	{
		[Token(Token = "0x4000CE6")]
		[FieldOffset(Offset = "0x0")]
		public float _0024tdGbxF;

		[Token(Token = "0x4000CE7")]
		[FieldOffset(Offset = "0x4")]
		public float _0024UWUIcN;

		[Token(Token = "0x4000CE8")]
		[FieldOffset(Offset = "0x8")]
		public float _0024LMmINR;

		[Token(Token = "0x4000CE9")]
		[FieldOffset(Offset = "0xC")]
		public float _0024FvceXU;

		[Token(Token = "0x4000CEA")]
		[FieldOffset(Offset = "0x10")]
		public float _0024SeNvVP;

		[Token(Token = "0x4000CEB")]
		[FieldOffset(Offset = "0x14")]
		public float _0024JKlNCh;

		[Token(Token = "0x4000CEC")]
		[FieldOffset(Offset = "0x18")]
		public float _0024FlOPdp;

		[Token(Token = "0x4000CED")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024TBLdot;

		[Token(Token = "0x4000CEE")]
		[FieldOffset(Offset = "0x20")]
		public float _0024CZjpjO;

		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x194D090", Offset = "0x1949090", Length = "0xE4")]
		public unsafe static _0024prsIKP _0024NCNYIT(_0024prsIKP _1, _0024prsIKP _2, float _3)
		{
			float num2;
			float num4;
			float num10;
			float num11;
			float num12;
			float num13;
			double num14;
			if (_3 < 0f)
			{
				float num = _2._0024UWUIcN - _1._0024UWUIcN;
				num2 = _1._0024CZjpjO;
				float num3 = _2._0024JKlNCh - _1._0024JKlNCh;
				num4 = _2._0024CZjpjO;
				float num5 = _2._0024TBLdot - _1._0024TBLdot;
				float num6 = num * 0f;
				float num7 = num3 * 0f;
				float num8 = _2._0024tdGbxF - _1._0024tdGbxF;
				float num9 = num5 * 0f;
				num10 = _1._0024UWUIcN + num6;
				num11 = _1._0024JKlNCh + num7;
				num12 = _1._0024TBLdot + num9;
				num13 = num8 * 0f;
				num14 = 0.0;
			}
			else
			{
				float num15 = _2._0024tdGbxF - _1._0024tdGbxF;
				float num16 = _2._0024UWUIcN - _1._0024UWUIcN;
				num2 = _1._0024CZjpjO;
				float num17 = _3 - 1f;
				bool flag = num17 < 0f;
				bool flag2 = num17 == 0f;
				object obj = (double)_3 ^ 1.0;
				object obj2 = _3 ^ num17;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				float num18 = _2._0024JKlNCh - _1._0024JKlNCh;
				num4 = _2._0024CZjpjO;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				object obj5 = flag4 & obj4;
				object obj6 = ~obj5;
				float num19 = ((obj6 != null) ? _3 : 1f);
				float num20 = _2._0024TBLdot - _1._0024TBLdot;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj7 = default;
				float num21 = num16 * (float)obj7;
				object obj8 = default;
				float num22 = (float)obj8 * num18;
				float num23 = num19 * num20;
				num13 = num19 * num15;
				num10 = _1._0024UWUIcN + num21;
				num11 = _1._0024JKlNCh + num22;
				num12 = _1._0024TBLdot + num23;
				bool flag5 = (double)_3 > 1.0;
				num14 = 1.0;
				if (!flag5)
				{
					num14 = _3;
				}
			}
			float num24 = num4 - num2;
			float num25 = _1._0024tdGbxF + num13;
			_0024prsIKP obj9 = default;
			((_0024prsIKP*)(nint)obj9)->_0024UWUIcN = num10;
			((_0024prsIKP*)(nint)obj9)->_0024JKlNCh = num11;
			float num26 = num24 * (float)num14;
			((_0024prsIKP*)(nint)obj9)->_0024tdGbxF = num25;
			float num27 = num2 + num26;
			((_0024prsIKP*)(nint)obj9)->_0024TBLdot = num12;
			((_0024prsIKP*)(nint)obj9)->_0024CZjpjO = num27;
			return _1;
		}
	}

	[Token(Token = "0x2000158")]
	private class _0024DhjpAR
	{
		[Token(Token = "0x4000CEF")]
		[FieldOffset(Offset = "0x10")]
		public AudioSource _0024CULyLB;

		[Token(Token = "0x4000CF0")]
		[FieldOffset(Offset = "0x18")]
		public AudioLowPassFilter _0024IxGExq;

		[Token(Token = "0x4000CF1")]
		[FieldOffset(Offset = "0x20")]
		public float _0024kbONog;

		[Token(Token = "0x4000CF2")]
		[FieldOffset(Offset = "0x24")]
		public float _0024qYKfFe;

		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x194C554", Offset = "0x1948554", Length = "0x18")]
		public _0024DhjpAR()
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num = default;
			_0024kbONog = num;
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000CCE")]
	private static Acoustics _0024GeOpnp;

	[Token(Token = "0x4000CCF")]
	[FieldOffset(Offset = "0x20")]
	public LayerMask walls;

	[Token(Token = "0x4000CD0")]
	[FieldOffset(Offset = "0x24")]
	public float probeInterval;

	[Token(Token = "0x4000CD1")]
	[FieldOffset(Offset = "0x28")]
	public float probeRange;

	[Token(Token = "0x4000CD2")]
	[FieldOffset(Offset = "0x2C")]
	public float blendSpeed;

	[Token(Token = "0x4000CD3")]
	[FieldOffset(Offset = "0x30")]
	public float occludedCutoff;

	[Token(Token = "0x4000CD4")]
	[FieldOffset(Offset = "0x34")]
	public float farCutoff;

	[Token(Token = "0x4000CD5")]
	[FieldOffset(Offset = "0x38")]
	public float muffleDistance;

	[Token(Token = "0x4000CD6")]
	[FieldOffset(Offset = "0x3C")]
	public int checksPerFrame;

	[CompilerGenerated]
	[Token(Token = "0x4000CD7")]
	[FieldOffset(Offset = "0x40")]
	private string _0024XRKiGD;

	[Token(Token = "0x4000CD8")]
	private static readonly _0024prsIKP _0024dPwKnt;

	[Token(Token = "0x4000CD9")]
	private static readonly _0024prsIKP _0024iLuuaj;

	[Token(Token = "0x4000CDA")]
	private static readonly _0024prsIKP _0024aypSyc;

	[Token(Token = "0x4000CDB")]
	private static readonly _0024prsIKP _0024XEOENN;

	[Token(Token = "0x4000CDC")]
	private static readonly _0024prsIKP _0024DzaKYe;

	[Token(Token = "0x4000CDD")]
	private static readonly List<AudioSource> _0024KLnDxQ;

	[Token(Token = "0x4000CDE")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<_0024DhjpAR> _0024JwFlQA;

	[Token(Token = "0x4000CDF")]
	[FieldOffset(Offset = "0x50")]
	private readonly Vector3[] _0024iNGopb;

	[Token(Token = "0x4000CE0")]
	[FieldOffset(Offset = "0x58")]
	private readonly float[] _0024DaTuBy;

	[Token(Token = "0x4000CE1")]
	[FieldOffset(Offset = "0x60")]
	private AudioReverbFilter _0024KMLQpC;

	[Token(Token = "0x4000CE2")]
	[FieldOffset(Offset = "0x68")]
	private _0024prsIKP _0024pRHyLd;

	[Token(Token = "0x4000CE3")]
	[FieldOffset(Offset = "0x8C")]
	private _0024prsIKP _0024PDJidM;

	[Token(Token = "0x4000CE4")]
	[FieldOffset(Offset = "0xB0")]
	private float _0024JagUXk;

	[Token(Token = "0x4000CE5")]
	[FieldOffset(Offset = "0xB4")]
	private int _0024iJIUzs;

	[Token(Token = "0x17000154")]
	public static Acoustics _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0x194BA14", Offset = "0x1947A14", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5278]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Acoustics)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x194BA6C", Offset = "0x1947A6C", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5278]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000155")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A4E")]
		[Address(RVA = "0x194BAD4", Offset = "0x1947AD4", Length = "0x8")]
		get
		{
			return _0024XRKiGD;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A4F")]
		[Address(RVA = "0x194BADC", Offset = "0x1947ADC", Length = "0x8")]
		private set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0x194BAE4", Offset = "0x1947AE4", Length = "0x1B0")]
	public static void _0024ZYTqWZ(AudioSource _1)
	{
		if (!_1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5278]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v172 @ X0_v10+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v182 @ X8_v11+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v183 @ X8_v12+C0]
			List<System.__Canon> list = (List<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v183 @ X8_v12+C0]
			if ((nint)0 != 0)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag = list._size < items.Length;
					object obj6 = !flag;
					if (obj6 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag2 = list._size < items.Length;
						object obj7 = !flag2;
						if (obj7 == null)
						{
							object obj8 = list._items + list._size;
							object obj9 = obj8 + 32;
							obj9 = _1;
							// not recovered: Method not found @1833880
							return;
						}
						goto IL_01d4;
					}
					// not recovered: Unmanaged memory load: [v183 @ X8_v12+C0]
					((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)_1);
					return;
				}
			}
		}
		else
		{
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v206 @ X0_v23+98]
			object obj11 = 0;
			if (obj11 != null)
			{
				((Acoustics)obj11)._0024FyGboV(_1);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01d4;
		IL_01d4:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A51")]
	[Address(RVA = "0x194BFDC", Offset = "0x1947FDC", Length = "0x4A8")]
	private unsafe void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5278]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		bool flag = (object)this == null;
		Acoustics acoustics = this;
		object obj12;
		Quaternion quaternion;
		Vector3 euler = default;
		object obj19 = default;
		float num;
		object obj11;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD5290]
			object obj5 = 0;
			// not recovered: Method not found @1E45870
			object obj6 = this + 96;
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @1833880
			UnityEngine.Object obj8 = (UnityEngine.Object)obj6;
			bool flag2 = (UnityEngine.Object)obj6;
			bool flag3 = !flag2;
			object obj9 = !flag3;
			acoustics = null;
			if (obj9 == null)
			{
				GameObject gameObject = base.gameObject;
				bool flag4 = (object)gameObject == null;
				acoustics = null;
				if (flag4)
				{
					goto IL_0a8d;
				}
				// not recovered: Unmanaged memory load: [3CD5298]
				object obj10 = 0;
				// not recovered: Method not found @1E8AC94
				Acoustics acoustics2 = default;
				obj6 = acoustics2;
				// not recovered: Method not found @1833880
				acoustics = acoustics2;
			}
			if (obj6 != null)
			{
				((AudioReverbFilter)obj6).reverbPreset = AudioReverbPreset.User;
				bool flag5 = obj6 == null;
				obj11 = 0;
				acoustics = (Acoustics)27;
				if (!flag5)
				{
					((AudioReverbFilter)obj6).dryLevel = 0f;
					bool flag6 = obj6 == null;
					num = 0f;
					obj11 = 0;
					acoustics = null;
					if (!flag6)
					{
						((AudioReverbFilter)obj6).diffusion = 100f;
						// not recovered: Unmanaged memory load: [3CD4870]
						obj12 = 0;
						object obj13 = 0;
						obj8 = null;
						while (true)
						{
							Vector3[] array = _0024iNGopb;
							object obj14 = obj13 * 1110704128;
							// not recovered: Unmanaged memory load: [A1DFD0]
							quaternion = (Quaternion)(obj14 * 0);
							Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
							object obj15 = obj12;
							// not recovered: Unmanaged memory load: [v607 @ X8_v29+98]
							object obj16 = 0;
							// not recovered: Unmanaged memory load: [v298 @ X8_v30+48]
							Vector3 vector = (Vector3)0;
							// not recovered: Unmanaged memory load: [v298 @ X8_v30+4C]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v298 @ X8_v30+50]
							object obj18 = 0;
							// not recovered: Unmanaged memory load: [v298 @ X8_v30+48]
							Vector3 vector2 = quaternion * (Vector3)0;
							bool flag7 = _0024iNGopb == null;
							obj19 = 0;
							euler = (Vector3)0;
							num = (float)quaternion;
							obj11 = 0;
							acoustics = null;
							if (flag7)
							{
								break;
							}
							bool flag8 = (nint)obj13 < array.Length;
							object obj20 = !flag8;
							obj19 = 0;
							euler = (Vector3)0;
							num = (float)quaternion;
							obj11 = 0;
							acoustics = null;
							if (obj20 == null)
							{
								obj13++;
								object obj21 = (object)_0024iNGopb + (object)obj8;
								obj8 = (UnityEngine.Object)(obj8 + 12);
								bool flag9 = (nint)obj13 != 8;
								euler = (Vector3)0;
								if (flag9)
								{
									continue;
								}
								goto IL_0284;
							}
							goto IL_0a9b;
						}
					}
				}
			}
		}
		goto IL_0a8d;
		IL_0aa9:
		// not recovered: Method not found @186C100
		object obj22 = default;
		object obj23;
		OutOfMemoryException ex;
		if ((nint)acoustics == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj22 = 1;
			obj23 = obj19;
		}
		else
		{
			bool flag10 = (nint)acoustics != 1;
			OutOfMemoryException ex2 = default;
			ex = ex2;
			if (flag10)
			{
				goto IL_0ce5;
			}
			// not recovered: Method not found @3AE3D70
			object obj24 = default;
			obj23 = obj24;
			// not recovered: Method not found @3AE3D80
			obj19 = obj24;
		}
		// not recovered: Method not found @277284C
		bool flag11 = obj23 == null;
		object obj25 = !flag11;
		object obj26;
		IndexOutOfRangeException ex3;
		if (obj25 == null)
		{
			acoustics = null;
			ex3 = (IndexOutOfRangeException)euler;
			obj26 = 0;
			goto IL_0d08;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		acoustics = null;
		ex = ex4;
		goto IL_0ce5;
		IL_0a9b:
		ex3 = new IndexOutOfRangeException();
		goto IL_0aa9;
		IL_0ce5:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0d08:
		bool flag12 = obj22 == null;
		object obj27 = !flag12;
		if (obj27 == null)
		{
			if ((nint)obj26 != 7)
			{
				bool flag13 = obj26 == null;
				object obj28 = !flag13;
				if (obj28 != null)
				{
					return;
				}
			}
			object obj29 = obj;
			// not recovered: Unmanaged memory load: [v612 @ X8_v11+98]
			object obj30 = 0;
			// not recovered: Unmanaged memory load: [v613 @ X8_v12+C0]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v613 @ X8_v12+C0]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v304 @ X8_v13+1C]
				object obj32 = (nint)0 + (nint)1;
				_ = 0;
				// not recovered: Unmanaged memory load: [v304 @ X8_v13+18]
				if ((nint)0 >= (nint)1)
				{
					// not recovered: Unmanaged memory load: [v304 @ X8_v13+10]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v304 @ X8_v13+18]
					Array.Clear((Array)num2, 0, 0);
				}
				object obj33 = default;
				_0024SECsbI((_0024prsIKP)(&obj33));
				return;
			}
			goto IL_0a8d;
		}
		goto IL_0aa9;
		IL_0284:
		Vector3[] array2 = _0024iNGopb;
		bool flag14 = _0024iNGopb == null;
		obj19 = 0;
		euler = (Vector3)0;
		num = (float)quaternion;
		obj11 = 0;
		acoustics = null;
		if (!flag14)
		{
			bool flag15 = array2.Length < 8;
			object obj34 = !flag15;
			object obj35 = array2.Length - 8;
			bool flag16 = obj35 == null;
			object obj36 = ~obj34;
			object obj37 = obj36 | flag16;
			obj19 = 0;
			euler = (Vector3)0;
			num = (float)quaternion;
			obj11 = 0;
			acoustics = null;
			if (obj37 != null)
			{
				goto IL_0a9b;
			}
			object obj38 = obj12;
			// not recovered: Unmanaged memory load: [v646 @ X9_v11+98]
			object obj39 = 0;
			// not recovered: Unmanaged memory load: [v242 @ X9_v12+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [v242 @ X9_v12+20]
			_ = 0;
			UnityEngine.Object obj8 = (UnityEngine.Object)(object)_0024iNGopb;
			Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
			object obj40 = obj12;
			// not recovered: Unmanaged memory load: [v649 @ X8_v34+98]
			object obj41 = 0;
			// not recovered: Unmanaged memory load: [v300 @ X8_v35+48]
			Vector3 vector = (Vector3)0;
			// not recovered: Unmanaged memory load: [v300 @ X8_v35+4C]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v300 @ X8_v35+50]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [v242 @ X9_v12+18]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v300 @ X8_v35+48]
			Vector3 vector3 = (Quaternion)num3 * (Vector3)0;
			bool flag17 = _0024iNGopb == null;
			obj19 = 0;
			// not recovered: Unmanaged memory load: [A1CE08]
			euler = (Vector3)0;
			// not recovered: Unmanaged memory load: [v242 @ X9_v12+18]
			num = 0f;
			obj11 = 0;
			acoustics = null;
			if (!flag17)
			{
				// not recovered: Unmanaged memory load: [v271 @ X21_v1 (UnityEngine.Object)+18]
				bool flag18 = (nint)0 < (nint)9;
				object obj42 = !flag18;
				// not recovered: Unmanaged memory load: [v271 @ X21_v1 (UnityEngine.Object)+18]
				object obj43 = -9;
				bool flag19 = obj43 == null;
				object obj44 = ~obj42;
				object obj45 = obj44 | flag19;
				obj19 = 0;
				// not recovered: Unmanaged memory load: [A1CE08]
				euler = (Vector3)0;
				// not recovered: Unmanaged memory load: [v242 @ X9_v12+18]
				num = 0f;
				obj11 = 0;
				acoustics = null;
				if (obj45 != null)
				{
					goto IL_0a9b;
				}
				// not recovered: Unmanaged memory load: [v242 @ X9_v12+18]
				_ = 0;
				// not recovered: Unmanaged memory load: [v242 @ X9_v12+20]
				_ = 0;
				// not recovered: Unmanaged memory load: [A1CE08]
				_ = 0;
				obj8 = (UnityEngine.Object)(object)_0024iNGopb;
				Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
				object obj46 = obj12;
				// not recovered: Unmanaged memory load: [v656 @ X8_v38+98]
				object obj47 = 0;
				// not recovered: Unmanaged memory load: [v301 @ X8_v39+48]
				vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [v301 @ X8_v39+4C]
				obj17 = 0;
				// not recovered: Unmanaged memory load: [v301 @ X8_v39+50]
				obj18 = 0;
				// not recovered: Unmanaged memory load: [A1C940]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v301 @ X8_v39+48]
				Vector3 vector4 = (Quaternion)num4 * (Vector3)0;
				bool flag20 = _0024iNGopb == null;
				obj19 = 0;
				// not recovered: Unmanaged memory load: [A1C940]
				euler = (Vector3)0;
				// not recovered: Unmanaged memory load: [A1C940]
				num = 0f;
				obj11 = 0;
				acoustics = null;
				if (!flag20)
				{
					// not recovered: Unmanaged memory load: [v271 @ X21_v1 (UnityEngine.Object)+18]
					bool flag21 = (nint)0 < (nint)10;
					object obj48 = !flag21;
					// not recovered: Unmanaged memory load: [v271 @ X21_v1 (UnityEngine.Object)+18]
					object obj49 = -10;
					bool flag22 = obj49 == null;
					object obj50 = ~obj48;
					object obj51 = obj50 | flag22;
					obj19 = 0;
					// not recovered: Unmanaged memory load: [A1C940]
					euler = (Vector3)0;
					// not recovered: Unmanaged memory load: [A1C940]
					num = 0f;
					obj11 = 0;
					acoustics = null;
					if (obj51 != null)
					{
						goto IL_0a9b;
					}
					// not recovered: Unmanaged memory load: [A1C940]
					_ = 0;
					// not recovered: Unmanaged memory load: [v242 @ X9_v12+20]
					_ = 0;
					// not recovered: Unmanaged memory load: [A1CE08]
					_ = 0;
					obj8 = (UnityEngine.Object)(object)_0024iNGopb;
					Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in euler);
					object obj52 = obj12;
					// not recovered: Unmanaged memory load: [v663 @ X8_v42+98]
					object obj53 = 0;
					// not recovered: Unmanaged memory load: [v302 @ X8_v43+48]
					vector = (Vector3)0;
					// not recovered: Unmanaged memory load: [v302 @ X8_v43+4C]
					obj17 = 0;
					// not recovered: Unmanaged memory load: [v302 @ X8_v43+50]
					obj18 = 0;
					// not recovered: Unmanaged memory load: [A1C8B8]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v302 @ X8_v43+48]
					Vector3 vector5 = (Quaternion)num5 * (Vector3)0;
					bool flag23 = _0024iNGopb == null;
					obj19 = 0;
					// not recovered: Unmanaged memory load: [A1C8B8]
					euler = (Vector3)0;
					// not recovered: Unmanaged memory load: [A1C8B8]
					num = 0f;
					obj11 = 0;
					acoustics = null;
					if (!flag23)
					{
						// not recovered: Unmanaged memory load: [v271 @ X21_v1 (UnityEngine.Object)+18]
						bool flag24 = (nint)0 < (nint)11;
						object obj54 = !flag24;
						// not recovered: Unmanaged memory load: [v271 @ X21_v1 (UnityEngine.Object)+18]
						object obj55 = -11;
						bool flag25 = obj55 == null;
						object obj56 = ~obj54;
						object obj57 = obj56 | flag25;
						obj19 = 0;
						// not recovered: Unmanaged memory load: [A1C8B8]
						euler = (Vector3)0;
						// not recovered: Unmanaged memory load: [A1C8B8]
						num = 0f;
						obj11 = 0;
						acoustics = null;
						if (obj57 != null)
						{
							goto IL_0a9b;
						}
						// not recovered: Unmanaged memory load: [A1C8B8]
						_ = 0;
						// not recovered: Unmanaged memory load: [v242 @ X9_v12+20]
						_ = 0;
						// not recovered: Unmanaged memory load: [A1CE08]
						_ = 0;
						object obj58 = obj;
						// not recovered: Unmanaged memory load: [v667 @ X8_v45+98]
						object obj59 = 0;
						// not recovered: Unmanaged memory load: [v303 @ X8_v46+C0]
						bool flag26 = (nint)0 == 0;
						obj19 = 0;
						// not recovered: Unmanaged memory load: [A1C8B8]
						euler = (Vector3)0;
						// not recovered: Unmanaged memory load: [A1C8B8]
						num = 0f;
						obj11 = 0;
						acoustics = null;
						if (!flag26)
						{
							// not recovered: Unmanaged memory load: [v303 @ X8_v46+C0]
							List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
							List<System.__Canon>.Enumerator enumerator2 = default;
							while (enumerator2.MoveNext())
							{
								_0024FyGboV(null);
							}
							// not recovered: Method not found @277284C
							obj22 = 0;
							obj19 = 0;
							euler = (Vector3)(&enumerator2);
							// not recovered: Unmanaged memory load: [A1C8B8]
							num = 0f;
							obj11 = 0;
							acoustics = null;
							ex3 = (IndexOutOfRangeException)(&enumerator2);
							obj26 = 7;
							goto IL_0d08;
						}
					}
				}
			}
		}
		goto IL_0a8d;
		IL_0a8d:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0a9b;
	}

	[Token(Token = "0x6000A52")]
	[Address(RVA = "0x194BC94", Offset = "0x1947C94", Length = "0x348")]
	private unsafe void _0024FyGboV(AudioSource _1)
	{
		if (!_1)
		{
			return;
		}
		bool flag = _0024JwFlQA == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		UnityEngine.Object obj3 = null;
		List<System.__Canon> list = (List<System.__Canon>)66646016;
		object obj4;
		object obj5 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024JwFlQA).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator3 = default;
			while (true)
			{
				if (enumerator.MoveNext())
				{
					if (obj2 != null)
					{
						// not recovered: Unmanaged memory load: [v123 @ stack_-58+10]
						if (!(UnityEngine.Object)0)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v123 @ stack_-58+10]
						bool flag2 = (nint)0 == 0;
						obj3 = null;
						if (!flag2)
						{
							// not recovered: Unmanaged memory load: [v123 @ stack_-58+10]
							GameObject gameObject = ((Component)0).gameObject;
							bool flag3 = (object)_1 == null;
							obj3 = null;
							if (flag3)
							{
								goto IL_0546;
							}
							GameObject gameObject2 = _1.gameObject;
							bool flag4 = gameObject == gameObject2;
							bool flag5 = !flag4;
							nint num = unchecked((nint)null);
							if (flag5)
							{
								continue;
							}
							num = unchecked((nint)null);
							obj4 = 5;
							goto IL_06d8;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
						obj3 = null;
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_0546;
				}
				obj4 = 6;
				goto IL_06d8;
				IL_0546:
				NullReferenceException ex3 = new NullReferenceException();
				obj = 0;
				enumerator = enumerator3;
				obj5 = 0;
				List<System.__Canon>.Enumerator enumerator4 = enumerator3;
				ex4 = (NullReferenceException)(&enumerator);
				list = (List<System.__Canon>)66646016;
				break;
				IL_06d8:
				// not recovered: Method not found @277284C
				obj = 0;
				enumerator = enumerator3;
				obj5 = 0;
				enumerator4 = enumerator3;
				ex4 = (NullReferenceException)(&enumerator);
				obj3 = null;
				ex5 = (NullReferenceException)(&enumerator);
				list = (List<System.__Canon>)66646016;
				goto IL_0199;
			}
		}
		goto IL_0589;
		IL_0199:
		bool flag6 = obj == null;
		object obj6 = !flag6;
		if (obj6 == null)
		{
			if ((nint)obj4 != 6)
			{
				bool flag7 = obj4 == null;
				object obj7 = !flag7;
				if (obj7 != null)
				{
					return;
				}
			}
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD51E8]
				object obj8 = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj9 = default;
				bool flag8 = obj9;
				bool flag9 = !flag8;
				object obj10 = !flag9;
				obj3 = null;
				UnityEngine.Object obj11 = obj9;
				if (obj10 == null)
				{
					GameObject gameObject3 = _1.gameObject;
					bool flag10 = (object)gameObject3 == null;
					obj3 = null;
					if (flag10)
					{
						goto IL_0589;
					}
					// not recovered: Unmanaged memory load: [3CD5200]
					object obj12 = 0;
					obj3 = (UnityEngine.Object)obj12;
					// not recovered: Method not found @1E8AC94
					UnityEngine.Object obj13 = default;
					obj11 = obj13;
				}
				if ((object)obj11 != null)
				{
					UnityEngine.Object obj14 = obj11;
					// not recovered: Unmanaged memory load: [A1D96C]
					((AudioLowPassFilter)obj14).cutoffFrequency = 0f;
					((AudioLowPassFilter)obj11).lowpassResonanceQ = 1f;
					// not recovered: Unmanaged memory load: [3CD5288]
					object obj15 = 0;
					object obj16 = default;
					list = (List<System.__Canon>)(object)((Acoustics)obj16)._0024JwFlQA;
					obj16 = new object();
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					_ = 1.0;
					object obj17 = obj16 + 16;
					obj17 = _1;
					// not recovered: Method not found @1833880
					object obj18 = obj16 + 24;
					obj18 = obj11;
					// not recovered: Method not found @1833880
					bool flag11 = ((Acoustics)obj16)._0024JwFlQA == null;
					List<System.__Canon>.Enumerator enumerator4 = (List<System.__Canon>.Enumerator)1.0;
					obj3 = obj11;
					if (!flag11)
					{
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						bool flag12 = list._items == null;
						enumerator4 = (List<System.__Canon>.Enumerator)1.0;
						obj3 = obj11;
						if (!flag12)
						{
							version = list._size;
							bool flag13 = list._size < items.Length;
							object obj19 = !flag13;
							if (obj19 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag14 = list._size < items.Length;
								object obj20 = !flag14;
								enumerator4 = (List<System.__Canon>.Enumerator)1.0;
								obj3 = obj11;
								if (obj20 == null)
								{
									object obj21 = list._items + list._size;
									object obj22 = obj21 + 32;
									obj22 = obj16;
									// not recovered: Method not found @1833880
									return;
								}
								goto IL_05a6;
							}
							((List<System.__Canon>)(object)((Acoustics)obj16)._0024JwFlQA).AddWithResize((System.__Canon)obj16);
							return;
						}
					}
				}
			}
			goto IL_0589;
		}
		goto IL_0597;
		IL_0746:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_05a6:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		IndexOutOfRangeException ex7;
		if ((nint)obj3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj5;
		}
		else
		{
			bool flag15 = (nint)obj3 != 1;
			ex7 = ex6;
			if (flag15)
			{
				goto IL_0746;
			}
			// not recovered: Method not found @3AE3D70
			object obj23 = default;
			obj4 = obj23;
			// not recovered: Method not found @3AE3D80
			obj5 = obj23;
		}
		// not recovered: Method not found @277284C
		bool flag16 = obj4 == null;
		obj3 = null;
		ex5 = ex4;
		if (flag16)
		{
			goto IL_0199;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		obj3 = null;
		ex7 = (IndexOutOfRangeException)(object)ex8;
		goto IL_0746;
		IL_0589:
		ex5 = new NullReferenceException();
		goto IL_0597;
		IL_0597:
		// not recovered: Method not found @186C100
		goto IL_05a6;
	}

	[Token(Token = "0x6000A53")]
	[Address(RVA = "0x194C56C", Offset = "0x194856C", Length = "0x484")]
	private unsafe void Update()
	{
		// not recovered: Unmanaged memory load: [3F8F30F]
		int num = 0;
		bool flag = (object)this == null;
		object obj2 = default;
		object obj = obj2;
		IntPtr intPtr = default;
		_0024prsIKP obj3 = (_0024prsIKP)(nint)intPtr;
		Acoustics acoustics = this;
		object obj12;
		object obj16;
		if (!flag)
		{
			Transform transform = base.transform;
			bool flag2 = (object)transform == null;
			obj = obj2;
			obj3 = (_0024prsIKP)0;
			acoustics = this;
			if (!flag2)
			{
				NullReferenceException ex = default;
				object obj4 = (object)(&ex);
				Vector3 position = transform.position;
				float time = Time.time;
				float num2 = _0024JagUXk;
				bool flag3 = time < _0024JagUXk;
				object obj5 = !flag3;
				float num3 = time - _0024JagUXk;
				bool flag4 = num3 < 0f;
				bool flag5 = num3 == 0f;
				int num4 = time ^ _0024JagUXk;
				int num5 = time ^ num3;
				int num6 = num4 & num5;
				bool flag6 = num6 < 0;
				Vector3 _ = default;
				float num8 = default;
				if (!(time < _0024JagUXk))
				{
					float time2 = Time.time;
					float num7 = time2 + probeInterval;
					_0024JagUXk = num7;
					_0024GsQJAD(_);
					num2 = num8;
				}
				float deltaTime = Time.deltaTime;
				float num9 = blendSpeed * deltaTime;
				object obj6 = 0f - num9;
				// not recovered: Method not found @3AE3DA0
				float _2 = 1f - (float)obj6;
				_0024prsIKP obj8 = default;
				_0024prsIKP obj9 = default;
				_0024prsIKP obj7 = _0024prsIKP._0024NCNYIT((_0024prsIKP)(&obj8), (_0024prsIKP)(&obj9), _2);
				_0024pRHyLd = (_0024prsIKP)obj4;
				// not recovered: Unmanaged memory load: [v247 @ X23_v6+10]
				int num39 = 0;
				_0024prsIKP obj10 = default;
				_0024SECsbI((_0024prsIKP)(&obj10));
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024JwFlQA;
				bool flag7 = _0024JwFlQA == null;
				obj10 = (_0024prsIKP)obj4;
				// not recovered: Unmanaged memory load: [this @ X0 (Acoustics)+78]
				Vector3 vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [this @ X0 (Acoustics)+9C]
				obj = 0;
				object obj11 = (object)(&ex);
				obj3 = (_0024prsIKP)(&obj10);
				int num10 = default;
				num = num10;
				acoustics = this;
				if (!flag7)
				{
					num = checksPerFrame;
					// not recovered: Unmanaged memory load: [3CD47C0]
					obj12 = 0;
					object obj13 = checksPerFrame - list._size;
					bool flag8 = (nint)obj13 < 0;
					int num11 = checksPerFrame ^ list._size;
					int num12 = checksPerFrame ^ obj13;
					int num13 = num11 & num12;
					bool flag9 = num13 < 0;
					bool flag10 = flag8 == flag9;
					object obj14 = !flag10;
					object obj15 = ~obj14;
					int num14 = ((obj15 != null) ? list._size : checksPerFrame);
					bool flag11 = num14 < 1;
					obj5 = !flag11;
					num3 = (float)num14 - 1f;
					flag4 = num3 < 0f;
					flag5 = num3 == 0f;
					num4 = num14 ^ 1;
					num5 = num14 ^ num3;
					num6 = num4 & num5;
					flag6 = num6 < 0;
					bool flag12 = num14 < 1;
					obj10 = (_0024prsIKP)obj4;
					// not recovered: Unmanaged memory load: [this @ X0 (Acoustics)+78]
					vector = (Vector3)0;
					// not recovered: Unmanaged memory load: [this @ X0 (Acoustics)+9C]
					obj = 0;
					obj11 = (object)(&ex);
					obj3 = (_0024prsIKP)(&obj10);
					acoustics = this;
					if (flag12)
					{
						obj16 = 0;
						goto IL_13c3;
					}
					object obj18 = default;
					object obj17 = obj18;
					float num16 = default;
					float num15 = num16;
					float num18 = default;
					float num17 = num18;
					UnityEngine.Object obj20 = default;
					UnityEngine.Object obj19 = obj20;
					object obj21 = 0;
					obj16 = 0;
					// not recovered: Unmanaged memory load: [this @ X0 (Acoustics)+78]
					Vector3 vector2 = (Vector3)0;
					// not recovered: Unmanaged memory load: [this @ X0 (Acoustics)+9C]
					object obj22 = 0;
					bool flag13 = flag12;
					bool flag14 = flag6;
					int num19 = num6;
					int num20 = num5;
					int num21 = num4;
					bool flag15 = flag5;
					bool flag16 = flag4;
					float num22 = num3;
					object obj23 = obj5;
					// not recovered: Unmanaged memory load: [v247 @ X23_v6+10]
					float num23 = 0f;
					float num24 = (float)obj4;
					object obj31;
					do
					{
						num = _0024iJIUzs + 1;
						int num25 = num / list._size;
						object obj24 = num25 * list._size;
						int num26 = (_0024iJIUzs = num - obj24);
						System.__Canon _Canon = list[num26];
						bool flag17 = _Canon == null;
						object obj25 = 0;
						obj18 = obj17;
						num16 = num15;
						num18 = num17;
						obj20 = obj19;
						object obj26 = obj21;
						vector = vector2;
						obj = obj22;
						flag12 = flag13;
						flag6 = flag14;
						num6 = num19;
						num5 = num20;
						num4 = num21;
						flag5 = flag15;
						flag4 = flag16;
						num3 = num22;
						obj5 = obj23;
						obj11 = (object)(&ex);
						obj3 = (_0024prsIKP)num26;
						acoustics = this;
						if (flag17)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v262 @ X0_v63 (System.__Canon)+10]
						obj20 = (UnityEngine.Object)0;
						bool flag18 = obj16 == null;
						object obj27 = !flag18;
						if (obj27 == null)
						{
							object obj28 = obj12;
							// not recovered: Unmanaged memory load: [v764 @ X0_v79+DC]
							num = 0;
							obj16 = 1;
						}
						bool flag19 = obj20;
						bool flag20 = !flag19;
						obj3 = (_0024prsIKP)0;
						object obj29;
						_0024prsIKP obj30;
						int num28;
						if (!flag20)
						{
							// not recovered: Unmanaged memory load: [v262 @ X0_v63 (System.__Canon)+18]
							bool flag21 = (UnityEngine.Object)0;
							bool flag22 = !flag21;
							obj3 = (_0024prsIKP)0;
							if (!flag22)
							{
								// not recovered: Unmanaged memory load: [v262 @ X0_v63 (System.__Canon)+10]
								bool flag23 = (nint)0 == 0;
								obj25 = 0;
								obj18 = obj17;
								num16 = num15;
								num18 = num17;
								obj26 = obj21;
								vector = vector2;
								obj = obj22;
								flag12 = flag13;
								flag6 = flag14;
								num6 = num19;
								num5 = num20;
								num4 = num21;
								flag5 = flag15;
								flag4 = flag16;
								num3 = num22;
								obj5 = obj23;
								obj11 = (object)(&ex);
								obj3 = (_0024prsIKP)0;
								acoustics = this;
								if (flag23)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v262 @ X0_v63 (System.__Canon)+10]
								Transform transform2 = ((Component)0).transform;
								bool flag24 = (object)transform2 == null;
								obj25 = 0;
								obj18 = obj17;
								num16 = num15;
								num18 = num17;
								obj26 = obj21;
								vector = vector2;
								obj = obj22;
								flag12 = flag13;
								flag6 = flag14;
								num6 = num19;
								num5 = num20;
								num4 = num21;
								flag5 = flag15;
								flag4 = flag16;
								num3 = num22;
								obj5 = obj23;
								obj11 = (object)(&ex);
								obj3 = (_0024prsIKP)0;
								acoustics = this;
								if (flag24)
								{
									break;
								}
								Vector3 position2 = transform2.position;
								// not recovered: Unmanaged memory load: [v262 @ X0_v63 (System.__Canon)+10]
								bool flag25 = (nint)0 == 0;
								obj25 = 0;
								obj18 = obj17;
								num16 = num15;
								num18 = num17;
								obj26 = obj21;
								vector = vector2;
								obj = obj22;
								flag12 = flag13;
								flag6 = flag14;
								num6 = num19;
								num5 = num20;
								num4 = num21;
								flag5 = flag15;
								flag4 = flag16;
								num3 = num22;
								obj5 = obj23;
								obj11 = (object)(&ex);
								obj3 = (_0024prsIKP)0;
								acoustics = this;
								if (flag25)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v262 @ X0_v63 (System.__Canon)+10]
								float maxDistance = ((AudioSource)0).maxDistance;
								float num27 = _0024UdZMbb(_, (Vector3)num24, maxDistance);
								obj26 = obj21 + 1;
								bool flag26 = (nint)obj26 < num14;
								obj5 = !flag26;
								num3 = (float)obj26 - (float)num14;
								flag4 = num3 < 0f;
								flag5 = num3 == 0f;
								num4 = obj26 ^ num14;
								num5 = obj26 ^ num3;
								num6 = num4 & num5;
								flag6 = num6 < 0;
								flag12 = (nint)obj26 >= num14;
								obj25 = 0;
								obj18 = obj22;
								num16 = num23;
								num18 = maxDistance;
								vector = (Vector3)num24;
								obj = obj2;
								obj11 = (object)(&ex);
								obj3 = (_0024prsIKP)0;
								acoustics = this;
								if (!flag12)
								{
									list = (List<System.__Canon>)(object)_0024JwFlQA;
									obj29 = 0;
									obj17 = obj22;
									num15 = num23;
									num17 = maxDistance;
									obj21 = obj26;
									vector2 = (Vector3)num24;
									obj22 = obj2;
									flag13 = flag12;
									flag14 = flag6;
									num19 = num6;
									num20 = num5;
									num21 = num4;
									flag15 = flag5;
									flag16 = flag4;
									num22 = num3;
									obj23 = obj5;
									num23 = num8;
									num24 = num27;
									obj30 = (_0024prsIKP)0;
									num28 = num;
									goto IL_0c64;
								}
								goto IL_13c3;
							}
						}
						bool flag27 = _0024JwFlQA == null;
						obj25 = 0;
						obj18 = obj17;
						num16 = num15;
						num18 = num17;
						obj26 = obj21;
						vector = vector2;
						obj = obj22;
						flag12 = flag13;
						flag6 = flag14;
						num6 = num19;
						num5 = num20;
						num4 = num21;
						flag5 = flag15;
						flag4 = flag16;
						num3 = num22;
						obj5 = obj23;
						obj11 = (object)(&ex);
						acoustics = this;
						if (flag27)
						{
							break;
						}
						((List<System.__Canon>)(object)_0024JwFlQA).RemoveAt(_0024iJIUzs);
						list = (List<System.__Canon>)(object)_0024JwFlQA;
						num = _0024iJIUzs - 1;
						_0024iJIUzs = num;
						bool flag28 = _0024JwFlQA == null;
						obj25 = 0;
						obj18 = obj17;
						num16 = num15;
						num18 = num17;
						obj26 = obj21;
						vector = vector2;
						obj = obj22;
						flag12 = flag13;
						flag6 = flag14;
						num6 = num19;
						num5 = num20;
						num4 = num21;
						flag5 = flag15;
						flag4 = flag16;
						num3 = num22;
						obj5 = obj23;
						obj11 = (object)(&ex);
						obj3 = (_0024prsIKP)_0024iJIUzs;
						acoustics = this;
						if (flag28)
						{
							break;
						}
						num = list._size;
						bool flag29 = list._size == 0;
						obj25 = 0;
						obj18 = obj17;
						num16 = num15;
						num18 = num17;
						obj26 = obj21;
						vector = vector2;
						obj = obj22;
						flag12 = flag13;
						flag6 = flag14;
						num6 = num19;
						num5 = num20;
						num4 = num21;
						flag5 = flag15;
						flag4 = flag16;
						num3 = num22;
						obj5 = obj23;
						obj11 = (object)(&ex);
						obj3 = (_0024prsIKP)_0024iJIUzs;
						acoustics = this;
						if (!flag29)
						{
							obj21++;
							bool flag30 = (nint)obj21 < num14;
							obj23 = !flag30;
							num22 = (float)obj21 - (float)num14;
							flag16 = num22 < 0f;
							flag15 = num22 == 0f;
							num21 = obj21 ^ num14;
							num20 = obj21 ^ num22;
							num19 = num21 & num20;
							flag14 = num19 < 0;
							flag13 = (nint)obj21 >= num14;
							obj29 = 0;
							obj30 = (_0024prsIKP)_0024iJIUzs;
							num28 = list._size;
							obj25 = 0;
							obj18 = obj17;
							num16 = num15;
							num18 = num17;
							obj26 = obj21;
							vector = vector2;
							obj = obj22;
							flag12 = flag13;
							flag6 = flag14;
							num6 = num19;
							num5 = num20;
							num4 = num21;
							flag5 = flag15;
							flag4 = flag16;
							num3 = num22;
							obj5 = obj23;
							obj11 = (object)(&ex);
							obj3 = (_0024prsIKP)_0024iJIUzs;
							acoustics = this;
							if (!flag13)
							{
								goto IL_0c64;
							}
						}
						goto IL_13c3;
						IL_0c64:
						bool flag31 = list == null;
						obj31 = !flag31;
						obj25 = obj29;
						obj18 = obj17;
						num16 = num15;
						num18 = num17;
						obj26 = obj21;
						vector = vector2;
						obj = obj22;
						flag12 = flag13;
						flag6 = flag14;
						num6 = num19;
						num5 = num20;
						num4 = num21;
						flag5 = flag15;
						flag4 = flag16;
						num3 = num22;
						obj5 = obj23;
						obj11 = (object)(&ex);
						obj3 = obj30;
						num = num28;
						acoustics = this;
						obj19 = obj20;
					}
					while (obj31 != null);
				}
			}
		}
		goto IL_0d31;
		IL_0d31:
		throw new NullReferenceException();
		IL_13c3:
		float deltaTime2 = Time.deltaTime;
		acoustics = (Acoustics)(object)acoustics._0024JwFlQA;
		if (acoustics._0024JwFlQA != null)
		{
			float num29 = deltaTime2 * -10f;
			// not recovered: Method not found @3AE3DA0
			double num30 = 1.0 - (double)num29;
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)acoustics._0024JwFlQA).GetEnumerator();
			double num31 = num30 - 1.0;
			bool flag32 = num31 < 0.0;
			bool flag33 = num31 == 0.0;
			object obj32 = num30 ^ 1.0;
			object obj33 = num30 ^ num31;
			object obj34 = obj32 & obj33;
			bool flag34 = (nint)obj34 < 0;
			bool flag35 = flag32 == flag34;
			object obj35 = !flag33;
			object obj36 = flag35 & obj35;
			object obj37 = ~obj36;
			double num32 = ((obj37 != null) ? num30 : 1.0);
			double num35;
			List<System.__Canon>.Enumerator enumerator2 = default;
			if (num30 < 0.0)
			{
				double num33 = 0.0;
				float num34 = (float)num32;
				num35 = 0.0;
				NullReferenceException ex2 = (NullReferenceException)(&enumerator2);
			}
			else
			{
				double num33 = 0.0;
				float num34 = (float)num32;
				num35 = num32;
				NullReferenceException ex2 = (NullReferenceException)(&enumerator2);
			}
			System.__Canon _Canon2 = default;
			OutOfMemoryException ex8 = default;
			object obj49 = default;
			while (true)
			{
				object obj41;
				if (enumerator2.MoveNext())
				{
					if (_Canon2 != null)
					{
						bool flag36 = obj16 == null;
						object obj38 = !flag36;
						if (obj38 == null)
						{
							object obj39 = obj12;
							// not recovered: Unmanaged memory load: [v614 @ X0_v44+DC]
							NullReferenceException ex2 = (NullReferenceException)0;
							obj16 = 1;
						}
						// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
						if (!(UnityEngine.Object)0)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+24]
						nint num36 = 0;
						// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+20]
						object obj40 = num36 - 0;
						double num33 = (double)obj40 * num35;
						// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+20]
						float num34 = 0f + (float)num33;
						// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
						bool flag37 = (nint)0 == 0;
						obj41 = 0;
						if (!flag37)
						{
							// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
							((AudioLowPassFilter)0).cutoffFrequency = num34;
							// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
							bool flag38 = (nint)0 == 0;
							obj41 = 0;
							if (flag38)
							{
								goto IL_114a;
							}
							// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
							bool flag39 = ((Behaviour)0).enabled;
							// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+20]
							nint num37 = 0;
							// not recovered: Unmanaged memory load: [A1D834]
							object obj42 = num37 - 0;
							bool flag40 = (nint)obj42 < 0;
							NullReferenceException ex2 = (NullReferenceException)(flag40 ^ flag39);
							object obj43 = ex2 & 1;
							if (obj43 == null)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
							bool flag41 = (nint)0 == 0;
							obj41 = 0;
							if (!flag41)
							{
								// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+20]
								nint num38 = 0;
								// not recovered: Unmanaged memory load: [A1D834]
								object obj44 = num38 - 0;
								bool flag42 = (nint)obj44 < 0;
								// not recovered: Unmanaged memory load: [v436 @ stack_-B8 (System.__Canon)+18]
								((Behaviour)0).enabled = flag42;
								object obj25 = 0;
								continue;
							}
							goto IL_1158;
						}
					}
					else
					{
						NullReferenceException ex3 = new NullReferenceException();
						obj41 = 0;
					}
					NullReferenceException ex4 = new NullReferenceException();
					goto IL_114a;
				}
				// not recovered: Method not found @277284C
				object obj45 = 0;
				object obj46 = 0;
				obj41 = 0;
				NullReferenceException ex5 = (NullReferenceException)(&enumerator2);
				goto IL_10fc;
				IL_114a:
				NullReferenceException ex6 = new NullReferenceException();
				goto IL_1158;
				IL_10fc:
				bool flag43 = obj46 == null;
				object obj47 = !flag43;
				if (obj47 == null)
				{
					return;
				}
				goto IL_1178;
				IL_1158:
				ex5 = new NullReferenceException();
				obj45 = 0;
				obj46 = 0;
				goto IL_1178;
				IL_1178:
				// not recovered: Method not found @186C100
				object obj48;
				if ((nint)obj41 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj46 = 1;
					obj48 = obj45;
				}
				else
				{
					bool flag44 = (nint)obj41 != 1;
					OutOfMemoryException ex7 = ex8;
					if (flag44)
					{
						break;
					}
					// not recovered: Method not found @3AE3D70
					obj48 = obj49;
					// not recovered: Method not found @3AE3D80
					obj45 = obj49;
				}
				// not recovered: Method not found @277284C
				bool flag45 = obj48 == null;
				obj41 = 0;
				ex5 = (NullReferenceException)(&enumerator2);
				if (!flag45)
				{
					OutOfMemoryException ex9 = new OutOfMemoryException();
					obj41 = 0;
					OutOfMemoryException ex7 = ex9;
					break;
				}
				goto IL_10fc;
			}
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		goto IL_0d31;
	}

	[Token(Token = "0x6000A54")]
	[Address(RVA = "0x194D174", Offset = "0x1949174", Length = "0x410")]
	private float _0024UdZMbb(Vector3 _1, Vector3 _2, float _3)
	{
		Vector3 vector = default;
		object obj = vector - _1;
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj2 = 0;
		object obj4 = default;
		object obj5 = default;
		object obj3 = obj4 - obj5;
		object obj7 = default;
		object obj8 = default;
		object obj6 = obj7 - obj8;
		object obj9 = obj6 * obj6;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num = _3 * 0.5f;
		float num2 = muffleDistance - num;
		bool flag = num2 < 0f;
		bool flag2 = num2 == 0f;
		object obj10 = muffleDistance ^ num;
		object obj11 = muffleDistance ^ num2;
		object obj12 = obj10 & obj11;
		bool flag3 = (nint)obj12 < 0;
		bool flag4 = flag == flag3;
		object obj13 = !flag2;
		object obj14 = flag4 & obj13;
		object obj15 = ~obj14;
		if (obj15 == null)
		{
			num = muffleDistance;
		}
		float num3 = (float)obj5 / num;
		bool flag5 = num3 < 0f;
		double num4 = 0.0;
		if (!flag5)
		{
			bool flag6 = !((double)num3 > 1.0);
			num4 = num3;
			if (!flag6)
			{
				num4 = 1.0;
			}
		}
		// not recovered: Method not found @3AE3E40
		bool flag7 = num4 < 0.0;
		double num5 = 0.0;
		if (!flag7)
		{
			bool flag8 = !(num4 > 1.0);
			num5 = num4;
			if (!flag8)
			{
				num5 = 1.0;
			}
		}
		float num6 = farCutoff;
		// not recovered: Unmanaged memory load: [A1DCE8]
		float num7 = num6 + 0f;
		double num8 = (double)num7 * num5;
		double num9 = num8;
		// not recovered: Unmanaged memory load: [A1D96C]
		double num10 = num9 + 0.0;
		// not recovered: Unmanaged memory load: [A1D90C]
		if ((nint)obj5 > 0)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [A1DF8C]
			object obj17;
			object obj20;
			object obj21;
			if ((nint)obj5 > 0)
			{
				obj17 = obj / obj5;
				object obj18 = obj16;
				// not recovered: Unmanaged memory load: [v367 @ X8_v31+98]
				object obj19 = 0;
				obj20 = obj3 / obj5;
				obj21 = obj6 / obj5;
			}
			else
			{
				object obj22 = obj16;
				// not recovered: Unmanaged memory load: [v371 @ X8_v29+98]
				object obj19 = 0;
				obj17 = obj19;
				// not recovered: Unmanaged memory load: [v379 @ X8_v14+4]
				obj20 = 0;
				// not recovered: Unmanaged memory load: [v379 @ X8_v14+8]
				obj21 = 0;
			}
			object obj23 = obj21;
			// not recovered: Unmanaged memory load: [v379 @ X8_v14+18]
			object obj24 = obj23 * 0;
			object obj25 = obj20;
			// not recovered: Unmanaged memory load: [v379 @ X8_v14+18]
			object obj26 = obj25 * 0;
			object obj27 = obj20;
			// not recovered: Unmanaged memory load: [v379 @ X8_v14+20]
			object obj28 = obj27 * 0;
			object obj29 = obj21;
			// not recovered: Unmanaged memory load: [v379 @ X8_v14+1C]
			object obj30 = obj29 * 0;
			object obj31 = obj17;
			// not recovered: Unmanaged memory load: [v379 @ X8_v14+20]
			object obj32 = obj31 * 0;
			object obj33 = obj17;
			// not recovered: Unmanaged memory load: [v379 @ X8_v14+1C]
			object obj34 = obj33 * 0;
			object obj35 = obj28 - obj30;
			object obj36 = obj24 - obj32;
			object obj37 = obj34 - obj26;
			object obj38 = obj35 * obj35;
			object obj39 = obj36 * obj36;
			object obj40 = obj38 + obj39;
			object obj41 = obj37 * obj37;
			object obj42 = obj41 + obj40;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			object obj44;
			if ((nint)obj42 > 0)
			{
				object obj43 = obj35 / obj42;
				obj44 = obj43;
			}
			else
			{
				object obj45 = obj16;
				// not recovered: Unmanaged memory load: [v422 @ X9_v6+98]
				object obj46 = 0;
				obj44 = obj46;
			}
			if (Physics.Linecast(_1, vector, (int)walls, QueryTriggerInteraction.Ignore))
			{
				object obj47 = obj44;
				// not recovered: Unmanaged memory load: [A1DC98]
				object obj48 = obj47 * 0;
				Vector3 start = _1 + obj48;
				Vector3 end = vector + obj48;
				bool flag9 = Physics.Linecast(start, end, (int)walls, QueryTriggerInteraction.Ignore);
				object obj49 = obj16;
				// not recovered: Unmanaged memory load: [v455 @ X8_v22+98]
				object obj50 = 0;
				object obj51 = _1 - obj48;
				object obj52 = vector - obj48;
				// not recovered: Unmanaged memory load: [v460 @ X8_v23+18]
				nint num11 = 0;
				// not recovered: Unmanaged memory load: [A1DE08]
				object obj53 = num11 * 0;
				Vector3 start2 = (Vector3)(obj51 + obj53);
				Vector3 end2 = (Vector3)(obj52 + obj53);
				bool flag10 = Physics.Linecast(start2, end2, (int)walls, QueryTriggerInteraction.Ignore);
				double num12 = (double)(flag9 ? 1 : 0) + (double)(flag10 ? 1 : 0);
				float num13 = occludedCutoff;
				// not recovered: Unmanaged memory load: [A1DAC8]
				float num14 = num13 * 0f;
				bool flag11 = num12 < 0.0;
				double num15 = 0.0;
				if (!flag11)
				{
					bool flag12 = !(num12 > 1.0);
					num15 = num12;
					if (!flag12)
					{
						num15 = 1.0;
					}
				}
				float num16 = occludedCutoff - num14;
				double num17 = (double)num16 * num15;
				double num18 = (double)num14 + num17;
				if (!(num10 < num18))
				{
					num10 = num18;
				}
			}
		}
		return (float)num10;
	}

	[Token(Token = "0x6000A55")]
	[Address(RVA = "0x194C9F0", Offset = "0x19489F0", Length = "0x6A0")]
	private unsafe void _0024GsQJAD(Vector3 _1)
	{
		Vector3[] array = _0024iNGopb;
		bool flag = _0024iNGopb == null;
		Vector3 vector = (Vector3)0;
		int num = 66646016;
		if (flag)
		{
			goto IL_0359;
		}
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		object obj3 = default;
		object obj2 = obj3;
		float num3 = default;
		float num2 = num3;
		object obj5 = default;
		object obj4 = obj5;
		float num5 = default;
		float num4 = num5;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		float num7 = default;
		float num6 = num7;
		float num9 = default;
		float num8 = num9;
		QueryTriggerInteraction queryTriggerInteraction2 = default;
		QueryTriggerInteraction queryTriggerInteraction = queryTriggerInteraction2;
		RaycastHit raycastHit = (RaycastHit)0;
		object obj7 = default;
		object obj6 = obj7;
		object obj9 = default;
		object obj8 = obj9;
		float num11 = default;
		float num10 = num11;
		Vector3 vector5 = default;
		Vector3 vector4 = vector5;
		float num13 = default;
		float num12 = num13;
		object obj10 = 0;
		object obj11 = 0;
		object obj12 = 0;
		object obj13 = 0;
		object obj14 = 0;
		int num14 = 66646016;
		object obj16 = default;
		object obj17 = default;
		Vector3 vector6 = default;
		while (true)
		{
			bool flag2 = (nint)obj13 < array.Length;
			object obj15 = !flag2;
			bool flag3 = (nint)obj13 >= array.Length;
			obj3 = obj2;
			num3 = num2;
			obj5 = obj4;
			num5 = num4;
			vector3 = vector2;
			queryTriggerInteraction2 = queryTriggerInteraction;
			vector = (Vector3)raycastHit;
			obj7 = obj6;
			obj9 = obj8;
			num11 = num10;
			vector5 = vector4;
			num13 = num12;
			obj16 = obj10;
			obj17 = obj12;
			object obj18 = obj13;
			object obj19 = obj14;
			num = num14;
			if (flag3)
			{
				break;
			}
			bool flag4 = (nint)obj13 < array.Length;
			obj15 = !flag4;
			if (obj15 == null)
			{
				object obj20 = (object)array + obj14;
				num13 = probeRange;
				num = (int)walls;
				// not recovered: Unmanaged memory load: [v373 @ X8_v70+20]
				vector5 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v373 @ X8_v70+24]
				num11 = 0f;
				// not recovered: Unmanaged memory load: [v373 @ X8_v70+28]
				obj9 = 0;
				bool flag5 = obj11 == null;
				object obj21 = !flag5;
				if (obj21 == null)
				{
					obj11 = 1;
				}
				bool flag6 = Physics.Raycast(_1, vector5, out var _, num13, num, QueryTriggerInteraction.Ignore);
				float[] array2 = _0024DaTuBy;
				if (flag6)
				{
					bool flag7 = _0024DaTuBy == null;
					obj3 = 0;
					num3 = num13;
					obj5 = obj9;
					num5 = num11;
					vector3 = vector5;
					queryTriggerInteraction2 = QueryTriggerInteraction.Ignore;
					vector = _1;
					obj7 = obj6;
					obj16 = obj10;
					obj17 = obj12;
					obj18 = obj13;
					obj19 = obj14;
					if (flag7)
					{
						goto IL_0359;
					}
					obj7 = array2.Length;
					bool flag8 = (nint)obj13 < array2.Length;
					obj15 = !flag8;
					if (obj15 != null)
					{
						goto IL_0db0;
					}
					object obj22 = (object)_0024DaTuBy + obj13;
					obj12++;
					obj10 += vector6;
					vector = vector6;
				}
				else
				{
					bool flag9 = _0024DaTuBy == null;
					obj3 = 0;
					num3 = num13;
					obj5 = obj9;
					num5 = num11;
					vector3 = vector5;
					queryTriggerInteraction2 = QueryTriggerInteraction.Ignore;
					vector = _1;
					obj7 = obj6;
					obj16 = obj10;
					obj17 = obj12;
					obj18 = obj13;
					obj19 = obj14;
					if (flag9)
					{
						goto IL_0359;
					}
					obj7 = array2.Length;
					bool flag10 = (nint)obj13 < array2.Length;
					obj15 = !flag10;
					if (obj15 != null)
					{
						goto IL_0db0;
					}
					object obj23 = (object)_0024DaTuBy + obj13;
					_ = 3212836864L;
					vector = _1;
				}
				array = _0024iNGopb;
				obj18 = obj13 + 1;
				obj19 = obj14 + 12;
				bool flag11 = _0024iNGopb == null;
				object obj24 = !flag11;
				obj3 = 0;
				num3 = num13;
				obj5 = obj9;
				num5 = num11;
				vector3 = vector5;
				queryTriggerInteraction2 = QueryTriggerInteraction.Ignore;
				obj16 = obj10;
				obj17 = obj12;
				obj2 = 0;
				num2 = num13;
				obj4 = obj9;
				num4 = num11;
				vector2 = vector5;
				num6 = num7;
				num8 = num9;
				queryTriggerInteraction = QueryTriggerInteraction.Ignore;
				raycastHit = (RaycastHit)vector;
				obj6 = obj7;
				obj8 = obj9;
				num10 = num11;
				vector4 = vector5;
				num12 = num13;
				obj13 = obj18;
				obj14 = obj19;
				num14 = num;
				if (obj24 != null)
				{
					continue;
				}
				goto IL_0359;
			}
			goto IL_0db0;
		}
		goto IL_0377;
		IL_0b4f:
		float num15 = VoiceReverbZone._0024bKbWqv(_1);
		_0024prsIKP obj28 = default;
		if (num15 > 0f)
		{
			object obj26 = default;
			object obj27 = default;
			_0024prsIKP obj25 = _0024prsIKP._0024NCNYIT((_0024prsIKP)(&obj26), (_0024prsIKP)(&obj27), num15);
			_0024prsIKP obj29 = default;
			obj28 = obj29;
		}
		_0024PDJidM = obj28;
		return;
		IL_0377:
		float[] array3 = _0024DaTuBy;
		bool flag12 = _0024DaTuBy == null;
		num7 = num6;
		num9 = num8;
		if (flag12)
		{
			goto IL_0359;
		}
		obj7 = array3.Length;
		bool flag13 = array3.Length < 8;
		object obj30 = !flag13;
		object obj31 = array3.Length - 8;
		bool flag14 = obj31 == null;
		object obj32 = ~obj30;
		object obj33 = obj32 | flag14;
		_0024prsIKP obj70;
		RaycastHit raycastHit2;
		object obj71;
		RaycastHit raycastHit3;
		object obj86;
		if (obj33 == null)
		{
			bool flag15 = (nint)obj17 < 0;
			object obj15 = !flag15;
			vector5 = (((nint)obj17 <= 0) ? ((Vector3)probeRange) : ((Vector3)(obj16 / obj17)));
			num11 = array3[8];
			// not recovered: Unknown call target operand: "SzArrayNew"
			float num16 = _0024gJjATG(0, 4);
			int num17 = default;
			bool flag16 = num17 == 0;
			num7 = num6;
			num9 = num8;
			queryTriggerInteraction2 = (QueryTriggerInteraction)4;
			vector = (Vector3)num16;
			if (flag16)
			{
				goto IL_0359;
			}
			float num18 = _0024gJjATG(2, 6);
			float num19 = _0024gJjATG(1, 5);
			// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
			bool flag17 = (nint)0 < (nint)2;
			object obj34 = !flag17;
			// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
			object obj35 = -2;
			bool flag18 = obj35 == null;
			object obj36 = ~obj34;
			object obj37 = obj36 | flag18;
			if (obj37 == null)
			{
				float num20 = _0024gJjATG(3, 7);
				// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
				bool flag19 = (nint)0 < (nint)3;
				object obj38 = !flag19;
				// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
				object obj39 = -3;
				bool flag20 = obj39 == null;
				object obj40 = ~obj38;
				object obj41 = obj40 | flag20;
				if (obj41 == null)
				{
					// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+20]
					num13 = 0f;
					// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
					bool flag21 = (nint)0 < (nint)2;
					obj15 = !flag21;
					// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
					if ((nint)0 >= (nint)2)
					{
						// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+18]
						object obj42 = 0 & 0xFFFFFFFFL;
						object obj43 = num17 + 36;
						object obj44 = obj42 - 1;
						// not recovered: Unmanaged memory load: [v682 @ X0_v6 (System.Int32)+20]
						float num21 = 0f;
						bool flag3;
						do
						{
							num20 = (float)obj43;
							obj7 = obj43 + 4;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj43) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num21))
							{
								num21 = (float)obj43;
							}
							obj44--;
							bool flag22 = (nint)obj44 < 1;
							obj15 = !flag22;
							flag3 = (nint)obj44 != 1;
							num13 = num21;
							obj43 = obj7;
						}
						while (flag3);
					}
					// not recovered: Unknown call target operand: "SzArrayNew"
					float num22 = _0024gJjATG(0, 4);
					int num23 = default;
					bool flag23 = num23 == 0;
					num7 = num6;
					num9 = num8;
					queryTriggerInteraction2 = (QueryTriggerInteraction)4;
					vector = (Vector3)num22;
					if (flag23)
					{
						goto IL_0359;
					}
					float num24 = _0024gJjATG(2, 6);
					float num25 = _0024gJjATG(1, 5);
					// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+18]
					bool flag24 = (nint)0 < (nint)2;
					object obj45 = !flag24;
					// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+18]
					object obj46 = -2;
					bool flag25 = obj46 == null;
					object obj47 = ~obj45;
					object obj48 = obj47 | flag25;
					if (obj48 == null)
					{
						float num26 = _0024gJjATG(3, 7);
						// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+18]
						bool flag26 = (nint)0 < (nint)3;
						object obj49 = !flag26;
						// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+18]
						object obj50 = -3;
						bool flag27 = obj50 == null;
						object obj51 = ~obj49;
						object obj52 = obj51 | flag27;
						if (obj52 == null)
						{
							num7 = (float)obj17 / (float)array.Length;
							// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+20]
							num9 = 0f;
							// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+18]
							if ((nint)0 >= (nint)2)
							{
								// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+18]
								object obj53 = 0 & 0xFFFFFFFFL;
								object obj54 = num23 + 36;
								object obj55 = obj53 - 1;
								// not recovered: Unmanaged memory load: [v736 @ X0_v12 (System.Int32)+20]
								float num27 = 0f;
								bool flag32;
								do
								{
									obj7 = obj54 + 4;
									float num28 = (float)obj54 - num27;
									bool flag28 = num28 < 0f;
									bool flag29 = num28 == 0f;
									object obj56 = obj54 ^ num27;
									object obj57 = obj54 ^ num28;
									object obj58 = obj56 & obj57;
									bool flag30 = (nint)obj58 < 0;
									bool flag31 = flag28 == flag30;
									object obj59 = !flag29;
									object obj60 = flag31 & obj59;
									if ((int)(~obj60) == 0)
									{
										num27 = (float)obj54;
									}
									obj55--;
									flag32 = (nint)obj55 != 1;
									num9 = num27;
									obj54 = obj7;
								}
								while (flag32);
							}
							if (!((double)num7 < 0.5) && num11 > 0f)
							{
								// not recovered: Unmanaged memory load: [A1DB18]
								vector = (Vector3)0;
								float num29 = num7;
								// not recovered: Unmanaged memory load: [A1DB18]
								bool flag33 = num29 < 0f;
								obj15 = !flag33;
								float num30 = num7;
								// not recovered: Unmanaged memory load: [A1DB18]
								if (num30 > 0f)
								{
									float[] array4 = _0024DaTuBy;
									bool flag34 = _0024DaTuBy == null;
									queryTriggerInteraction2 = (QueryTriggerInteraction)7;
									if (flag34)
									{
										goto IL_0359;
									}
									obj7 = array4.Length;
									bool flag35 = array4.Length < 8;
									object obj61 = !flag35;
									object obj62 = array4.Length - 8;
									bool flag36 = obj62 == null;
									object obj63 = ~obj61;
									object obj64 = obj63 | flag36;
									if (obj64 != null)
									{
										goto IL_0db0;
									}
									num7 = array4[8];
									if ((double)array4[8] < 4.5 && vector5 > (object)9.0)
									{
										// not recovered: Unmanaged memory load: [3CD52C8]
										object obj65 = 0;
										object obj66 = this + 64;
										obj66 = obj65;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CD5278]
										object obj67 = 0;
										object obj68 = obj67;
										// not recovered: Unmanaged memory load: [v997 @ X0_v60+98]
										object obj69 = 0;
										// not recovered: Unmanaged memory load: [v1192 @ X8_v58+98]
										obj70 = (_0024prsIKP)0;
										// not recovered: Unmanaged memory load: [v1192 @ X8_v58+A8]
										raycastHit2 = (RaycastHit)0;
										// not recovered: Unmanaged memory load: [v1192 @ X8_v58+B8]
										obj71 = 0;
										goto IL_13ab;
									}
								}
								float num31 = num13;
								// not recovered: Unmanaged memory load: [A1D920]
								if (!(num31 < 0f) || !((double)num9 > 9.0))
								{
									bool flag37 = vector5 < (object)5.0;
									obj15 = !flag37;
									bool flag3 = vector5 >= (object)5.0;
									double num32 = 5.0;
									if (!flag3)
									{
										float[] array5 = _0024DaTuBy;
										bool flag38 = _0024DaTuBy == null;
										queryTriggerInteraction2 = (QueryTriggerInteraction)7;
										vector = (Vector3)5.0;
										if (flag38)
										{
											goto IL_0359;
										}
										bool flag39 = array5.Length < 8;
										object obj72 = !flag39;
										object obj73 = array5.Length - 8;
										bool flag40 = obj73 == null;
										object obj74 = ~obj72;
										object obj75 = obj74 | flag40;
										if (obj75 != null)
										{
											goto IL_0db0;
										}
										num9 = array5[8];
										bool flag41 = !((double)array5[8] < 4.0);
										num32 = 4.0;
										if (!flag41)
										{
											// not recovered: Unmanaged memory load: [3CD52B8]
											object obj76 = 0;
											object obj77 = this + 64;
											obj77 = obj76;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CD5278]
											object obj78 = 0;
											object obj79 = obj78;
											// not recovered: Unmanaged memory load: [v998 @ X0_v46+98]
											object obj80 = 0;
											// not recovered: Unmanaged memory load: [v1199 @ X8_v47+2C]
											obj70 = (_0024prsIKP)0;
											// not recovered: Unmanaged memory load: [v1199 @ X8_v47+3C]
											raycastHit2 = (RaycastHit)0;
											// not recovered: Unmanaged memory load: [v1199 @ X8_v47+4C]
											obj71 = 0;
											goto IL_13ab;
										}
									}
									// not recovered: Unmanaged memory load: [3CD52C0]
									object obj81 = 0;
									object obj82 = this + 64;
									obj82 = obj81;
									// not recovered: Method not found @1833880
									double num33 = (double)vector5 + -4.0;
									double num34 = num33 / 12.0;
									bool flag42 = num34 < 0.0;
									float _2 = 0f;
									if (!flag42)
									{
										bool flag43 = !(num34 > 1.0);
										_2 = (float)num34;
										if (!flag43)
										{
											_2 = 1f;
										}
									}
									object obj84 = default;
									object obj85 = default;
									_0024prsIKP obj83 = _0024prsIKP._0024NCNYIT((_0024prsIKP)(&obj84), (_0024prsIKP)(&obj85), _2);
									raycastHit3 = (RaycastHit)0;
									obj86 = 0;
									goto IL_0b4f;
								}
								// not recovered: Unmanaged memory load: [3CD52A8]
								object obj87 = 0;
								object obj88 = this + 64;
								obj88 = obj87;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD5278]
								object obj89 = 0;
								object obj90 = obj89;
								// not recovered: Unmanaged memory load: [v996 @ X0_v53+98]
								object obj91 = 0;
								// not recovered: Unmanaged memory load: [v1116 @ X8_v52+74]
								obj70 = (_0024prsIKP)0;
								// not recovered: Unmanaged memory load: [v1116 @ X8_v52+84]
								raycastHit2 = (RaycastHit)0;
								// not recovered: Unmanaged memory load: [v1116 @ X8_v52+94]
								obj71 = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD52B0]
								object obj92 = 0;
								object obj93 = this + 64;
								obj93 = obj92;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD5278]
								object obj94 = 0;
								object obj95 = obj94;
								// not recovered: Unmanaged memory load: [v931 @ X0_v30+98]
								object obj96 = 0;
								// not recovered: Unmanaged memory load: [v933 @ X8_v31+8]
								obj70 = (_0024prsIKP)0;
								// not recovered: Unmanaged memory load: [v933 @ X8_v31+18]
								raycastHit2 = (RaycastHit)0;
								// not recovered: Unmanaged memory load: [v933 @ X8_v31+28]
								obj71 = 0;
							}
							goto IL_13ab;
						}
					}
				}
			}
		}
		goto IL_0db0;
		IL_13ab:
		raycastHit3 = raycastHit2;
		obj86 = obj71;
		obj28 = obj70;
		goto IL_0b4f;
		IL_0359:
		NullReferenceException ex = new NullReferenceException();
		num6 = num7;
		num8 = num9;
		goto IL_0377;
		IL_0db0:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A56")]
	[Address(RVA = "0x194D584", Offset = "0x1949584", Length = "0x5C")]
	private float _0024gJjATG(int _1, int _2)
	{
		float[] array = _0024DaTuBy;
		if (_0024DaTuBy != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _0024DaTuBy + _1;
				// not recovered: Unmanaged memory load: [v69 @ X10_v3+20]
				float num = 0f;
				// not recovered: Unmanaged memory load: [v69 @ X10_v3+20]
				if ((nint)0 < (nint)0)
				{
					num = probeRange;
				}
				bool flag3 = array.Length < _2;
				object obj6 = !flag3;
				object obj7 = array.Length - _2;
				bool flag4 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag4;
				if (obj9 == null)
				{
					object obj10 = _0024DaTuBy + _2;
					// not recovered: Unmanaged memory load: [v122 @ X8_v2+20]
					float num2 = 0f;
					// not recovered: Unmanaged memory load: [v122 @ X8_v2+20]
					if ((nint)0 < (nint)0)
					{
						num2 = probeRange;
					}
					return num + num2;
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A57")]
	[Address(RVA = "0x194C484", Offset = "0x1948484", Length = "0xD0")]
	private void _0024SECsbI(_0024prsIKP _1)
	{
		_0024KMLQpC.room = _1._0024tdGbxF;
		_0024KMLQpC.roomHF = _1._0024UWUIcN;
		_0024KMLQpC.decayTime = _1._0024LMmINR;
		_0024KMLQpC.decayHFRatio = _1._0024FvceXU;
		_0024KMLQpC.reflectionsLevel = _1._0024SeNvVP;
		_0024KMLQpC.reflectionsDelay = _1._0024JKlNCh;
		_0024KMLQpC.reverbLevel = _1._0024FlOPdp;
		_0024KMLQpC.reverbDelay = _1._0024TBLdot;
		_0024KMLQpC.density = _1._0024CZjpjO;
	}

	[Token(Token = "0x6000A58")]
	[Address(RVA = "0x194D5E0", Offset = "0x19495E0", Length = "0x1AC")]
	public Acoustics()
	{
		// not recovered: Unmanaged memory load: [3CD52B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD52D0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD5278]
		object obj5 = 0;
		LayerMask layerMask = 1;
		walls = layerMask;
		checksPerFrame = 6;
		// not recovered: Unmanaged memory load: [A1E760]
		probeInterval = 0f;
		// not recovered: Unmanaged memory load: [A1CC90]
		farCutoff = 0f;
		object obj6 = this + 64;
		obj6 = obj;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		list._002Ector();
		object obj7 = this + 72;
		obj7 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj8 = this + 80;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj10 = this + 88;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		object obj12 = obj5;
		// not recovered: Unmanaged memory load: [v112 @ X0_v23+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v114 @ X8_v5+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v114 @ X8_v5+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v114 @ X8_v5+8]
		_0024pRHyLd = (_0024prsIKP)0;
		// not recovered: Unmanaged memory load: [v112 @ X0_v23+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v125 @ X8_v6+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v125 @ X8_v6+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v125 @ X8_v6+8]
		_0024PDJidM = (_0024prsIKP)0;
		base._002Ector();
	}

	[Token(Token = "0x6000A59")]
	[Address(RVA = "0x194D78C", Offset = "0x194978C", Length = "0x140")]
	static Acoustics()
	{
		// not recovered: Unmanaged memory load: [3CD5278]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5040]
		object obj2 = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [A1E770]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F470]
		_ = 0;
		_ = 1109393408;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A1F000]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F5F0]
		_ = 0;
		_ = 1120403456;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [A21510]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1E0B0]
		_ = 0;
		_ = 1120403456;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [A1E540]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1E3D0]
		_ = 0;
		_ = 1120403456;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [A20DC0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20C30]
		_ = 0;
		_ = 1120403456;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X8_v5+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v5+98]
		object obj11 = (nint)0 + (nint)192;
		// not recovered: Method not found @1833880
	}
}
