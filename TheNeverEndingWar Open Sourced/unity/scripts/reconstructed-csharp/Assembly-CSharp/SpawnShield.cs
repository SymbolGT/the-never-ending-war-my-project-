using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001FC")]
public class SpawnShield : MonoBehaviour
{
	[Token(Token = "0x20001FD")]
	private class _0024jZSwxc
	{
		[Token(Token = "0x4001537")]
		[FieldOffset(Offset = "0x10")]
		public GorillaBodyRig _0024VOyqTm;

		[Token(Token = "0x4001538")]
		[FieldOffset(Offset = "0x18")]
		public float _0024cSggRm;

		[Token(Token = "0x4001539")]
		[FieldOffset(Offset = "0x20")]
		public readonly List<Renderer> _0024AUAMLr;

		[Token(Token = "0x60010A6")]
		[Address(RVA = "0x1A11878", Offset = "0x1A0D878", Length = "0x88")]
		public _0024jZSwxc()
		{
			// not recovered: Unmanaged memory load: [3CD7188]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 32;
			obj2 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400152B")]
	private static SpawnShield _0024NyvLPI;

	[Token(Token = "0x400152C")]
	public const byte _0024fjbGjK = 34;

	[Token(Token = "0x400152D")]
	[FieldOffset(Offset = "0x20")]
	public float time;

	[Token(Token = "0x400152E")]
	[FieldOffset(Offset = "0x28")]
	public Material glow;

	[Token(Token = "0x400152F")]
	[FieldOffset(Offset = "0x30")]
	public SpawnGate[] gates;

	[Token(Token = "0x4001530")]
	[FieldOffset(Offset = "0x38")]
	public float strobe;

	[Token(Token = "0x4001531")]
	[FieldOffset(Offset = "0x40")]
	private readonly Dictionary<string, _0024jZSwxc> _0024XEofjc;

	[Token(Token = "0x4001532")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<string> _0024ABJTYx;

	[Token(Token = "0x4001533")]
	[FieldOffset(Offset = "0x50")]
	private readonly byte[] _0024TIkpwc;

	[Token(Token = "0x4001534")]
	private static readonly int _0024OgPkmM;

	[Token(Token = "0x4001535")]
	[FieldOffset(Offset = "0x58")]
	private MaterialPropertyBlock _0024gUiQkQ;

	[Token(Token = "0x4001536")]
	[FieldOffset(Offset = "0x60")]
	private _0024jZSwxc _0024uhWcSJ;

	[Token(Token = "0x17000234")]
	public static SpawnShield _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001092")]
		[Address(RVA = "0x1A10880", Offset = "0x1A0C880", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (SpawnShield)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001093")]
		[Address(RVA = "0x1A108D8", Offset = "0x1A0C8D8", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000235")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6001094")]
		[Address(RVA = "0x1A10940", Offset = "0x1A0C940", Length = "0x114")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v131 @ X0_v14+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v134 @ X8_v13+60]
					bool flag = (nint)0 == 0;
					return !flag;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x17000236")]
	public static float _0024RNniif
	{
		[Token(Token = "0x6001095")]
		[Address(RVA = "0x1A10A54", Offset = "0x1A0CA54", Length = "0xC8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5560]
			object obj = 0;
			bool flag = _0024TuhcKq;
			bool flag2 = !flag;
			float num = 0f;
			if (!flag2)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v128 @ X0_v8+98]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v131 @ X8_v9+60]
				object obj5 = 0;
				float num2 = Time.time;
				// not recovered: Unmanaged memory load: [v90 @ X8_v11+18]
				num = 0f - num2;
				if (num < 0f)
				{
					num = 0f;
				}
			}
			return num;
		}
	}

	[Token(Token = "0x6001096")]
	[Address(RVA = "0x1A10B1C", Offset = "0x1A0CB1C", Length = "0x170")]
	public static bool _0024ldFdUo(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD5560]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = _1 == null;
		bool result = false;
		if (!flag2)
		{
			bool flag3 = !flag;
			result = false;
			if (!flag3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v183 @ X0_v14+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v186 @ X8_v14+40]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v186 @ X8_v14+40]
						if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
						{
							float num = Time.time;
							if (value == null)
							{
								goto IL_0140;
							}
							float num2 = num;
							// not recovered: Unmanaged memory load: [v120 @ stack_-28_v4 (System.__Canon)+18]
							float num3 = num2 - 0f;
							bool flag4 = num3 < 0f;
							result = flag4;
						}
						else
						{
							result = false;
						}
						goto IL_0160;
					}
				}
				goto IL_0140;
			}
		}
		goto IL_0160;
		IL_0160:
		return result;
		IL_0140:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6001097")]
	[Address(RVA = "0x1A10C8C", Offset = "0x1A0CC8C", Length = "0xD0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5560]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj6 = this + 88;
		obj6 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001098")]
	[Address(RVA = "0x1A10D5C", Offset = "0x1A0CD5C", Length = "0x2F4")]
	public unsafe static void _0024EiptgU(GorillaBodyRig _1)
	{
		// not recovered: Unmanaged memory load: [3CD5560]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v6+98]
		NullReferenceException ex = (NullReferenceException)0;
		if (!(UnityEngine.Object)(object)ex)
		{
			return;
		}
		SpawnShield spawnShield = (SpawnShield)obj;
		// not recovered: Unmanaged memory load: [v239 @ X0_v14 (SpawnShield)+DC]
		_0024jZSwxc obj4;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v239 @ X0_v14 (SpawnShield)+98]
			object obj3 = 0;
			obj4 = (_0024jZSwxc)obj3;
		}
		else
		{
			spawnShield = (SpawnShield)obj;
			// not recovered: Unmanaged memory load: [3F8F6F4]
			ex = (NullReferenceException)0;
			// not recovered: Unmanaged memory load: [v239 @ X0_v14 (SpawnShield)+98]
			object obj5 = 0;
			obj4 = (_0024jZSwxc)obj5;
		}
		// not recovered: Unmanaged memory load: [v239 @ X0_v14 (SpawnShield)+98]
		object obj6 = 0;
		object obj7 = obj6;
		bool flag = obj6 == null;
		_0024jZSwxc obj9 = default;
		_0024jZSwxc obj8 = obj9;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		_0024jZSwxc obj10 = null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
		object obj16 = default;
		NullReferenceException ex2 = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
		NullReferenceException ex3;
		if (!flag)
		{
			bool flag2 = obj4 == null;
			obj8 = obj9;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			obj10 = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v242 @ X8_v15+60]
				obj10 = (_0024jZSwxc)0;
				SpawnShield spawnShield2 = spawnShield;
				// not recovered: Unmanaged memory load: [v242 @ X8_v15+60]
				spawnShield2._0024EIHROF((_0024jZSwxc)0, _1);
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v272 @ X0_v38+98]
				object obj12 = 0;
				object obj13 = obj12;
				bool flag3 = obj12 == null;
				obj8 = obj9;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				GorillaBodyRig gorillaBodyRig = _1;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v282 @ X8_v27+40]
					bool flag4 = (nint)0 == 0;
					obj8 = obj9;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
					gorillaBodyRig = _1;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CD7838]
						object obj14 = 0;
						obj10 = (_0024jZSwxc)obj14;
						// not recovered: Unmanaged memory load: [v282 @ X8_v27+40]
						Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)0).Values;
						bool flag5 = values == null;
						obj8 = obj9;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
						gorillaBodyRig = _1;
						if (!flag5)
						{
							Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = values.GetEnumerator();
							gorillaBodyRig = _1;
							while (enumerator.MoveNext())
							{
								SpawnShield spawnShield3 = (SpawnShield)obj;
								// not recovered: Unmanaged memory load: [v395 @ X0_v48 (SpawnShield)+98]
								object obj15 = 0;
								if (obj15 != null)
								{
									spawnShield3._0024EIHROF(obj9, _1);
									gorillaBodyRig = _1;
									continue;
								}
								goto IL_0251;
							}
							// not recovered: Method not found @27B0764
							obj8 = null;
							enumerator = enumerator3;
							obj16 = 0;
							enumerator4 = enumerator3;
							ex2 = (NullReferenceException)(&enumerator);
							ex = (NullReferenceException)(&enumerator);
							obj10 = null;
							ex3 = (NullReferenceException)(&enumerator);
							goto IL_0228;
						}
					}
				}
			}
		}
		goto IL_0293;
		IL_0228:
		bool flag6 = obj8 == null;
		object obj17 = !flag6;
		if (obj17 == null)
		{
			return;
		}
		goto IL_02a1;
		IL_0293:
		ex3 = new NullReferenceException();
		goto IL_02a1;
		IL_0251:
		NullReferenceException ex4 = new NullReferenceException();
		obj8 = null;
		enumerator = enumerator3;
		obj16 = 0;
		enumerator4 = enumerator3;
		ex2 = (NullReferenceException)(&enumerator);
		ex = (NullReferenceException)(&enumerator);
		obj10 = null;
		goto IL_0293;
		IL_042d:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02a1:
		// not recovered: Method not found @186C100
		object obj18;
		OutOfMemoryException ex5;
		if ((nint)obj10 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = (_0024jZSwxc)1;
			obj18 = obj16;
		}
		else
		{
			bool flag7 = (nint)obj10 != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag7)
			{
				goto IL_042d;
			}
			// not recovered: Method not found @3AE3D70
			object obj19 = default;
			obj18 = obj19;
			// not recovered: Method not found @3AE3D80
			obj16 = obj19;
		}
		// not recovered: Method not found @27B0764
		bool flag8 = obj18 == null;
		obj10 = null;
		ex3 = ex2;
		if (flag8)
		{
			goto IL_0228;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		obj10 = null;
		ex5 = ex7;
		goto IL_042d;
	}

	[Token(Token = "0x6001099")]
	[Address(RVA = "0x1A11050", Offset = "0x1A0D050", Length = "0xC4")]
	private void _0024EIHROF(_0024jZSwxc _1, GorillaBodyRig _2)
	{
		if (_1 != null)
		{
			object obj = _1 + 16;
			if (!((UnityEngine.Object)obj != _2))
			{
				_0024qqedtD(_1);
				_1._0024VOyqTm = null;
				// not recovered: Method not found @1833880
			}
		}
	}

	[Token(Token = "0x600109A")]
	[Address(RVA = "0x1A112D8", Offset = "0x1A0D2D8", Length = "0x1B4")]
	private static bool _0024zKOvar()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v7+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v7+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		object obj17;
		if ((bool)(UnityEngine.Object)obj4)
		{
			if (obj4 == null)
			{
				goto IL_01ff;
			}
			// not recovered: Unmanaged memory load: [v57 @ X20_v2 (UnityEngine.Object)+110]
			if ((nint)0 == 1)
			{
				bool flag = Traitors._0024RNniif;
				bool flag2 = !flag;
				object obj9 = !flag2;
				if (obj9 == null)
				{
					bool flag3 = TrainingGrounds._0024TuhcKq;
					bool flag4 = !flag3;
					object obj10 = !flag4;
					if (obj10 == null)
					{
						// not recovered: Method not found @19A2EBC
						object obj12 = default;
						object obj11 = obj12 & 1;
						bool flag5 = obj11 == null;
						object obj13 = !flag5;
						if (obj13 == null)
						{
							// not recovered: Method not found @19B713C
							object obj15 = default;
							object obj14 = obj15 & 0x80000000L;
							bool flag6 = obj14 == null;
							object obj16 = !flag6;
							if (obj16 == null && (bool)(UnityEngine.Object)obj7)
							{
								if (obj7 == null)
								{
									goto IL_01ff;
								}
								// not recovered: Unmanaged memory load: [v89 @ X19_v4 (UnityEngine.Object)+E0]
								if ((nint)0 == 0)
								{
									bool flag7 = TeleportFade._0024ZMneaX;
									obj17 = (flag7 ? 1 : 0) ^ 1;
									goto IL_022f;
								}
							}
						}
					}
				}
			}
		}
		obj17 = 0;
		goto IL_022f;
		IL_01ff:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_022f:
		return (byte)(obj17 & 1) != 0;
	}

	[Token(Token = "0x600109B")]
	[Address(RVA = "0x1A1148C", Offset = "0x1A0D48C", Length = "0x278")]
	private void Update()
	{
		bool flag = _0024zKOvar();
		object obj = 66646016;
		// not recovered: Unmanaged memory load: [3F8F28E]
		if ((nint)0 != 0)
		{
			if (flag)
			{
				goto IL_005a;
			}
		}
		else
		{
			int num3 = 1;
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 != null)
			{
				goto IL_005a;
			}
		}
		if (_0024uhWcSJ == null)
		{
			return;
		}
		goto IL_0336;
		IL_0336:
		_0024Oxxxfn();
		return;
		IL_005a:
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v89 @ X8_v13+98]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		if ((bool)(UnityEngine.Object)obj5)
		{
			// not recovered: Unmanaged memory load: [v93 @ X20_v7 (UnityEngine.Object)+20]
			Transform transform = ((Component)0).transform;
			Vector3 position = transform.position;
			SpawnGate[] array = gates;
			if (array.Length >= 1)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj7 = 0;
				object obj8 = array.Length & 0xFFFFFFFFL;
				object obj9 = array + 32;
				object obj10 = 0;
				object obj11 = 0;
				Vector3 _ = default;
				do
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
					object obj12 = !flag3;
					if (obj12 == null)
					{
						// not recovered: Unmanaged memory load: [v315 @ X25_v7+v360 @ X23_v8*8]
						UnityEngine.Object obj13 = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v315 @ X25_v7+v360 @ X23_v8*8]
						if ((bool)(UnityEngine.Object)0)
						{
							bool flag4 = obj11 == null;
							object obj14 = !flag4;
							if (obj14 == null)
							{
								obj11 = 1;
							}
							object obj15 = obj7;
							// not recovered: Unmanaged memory load: [v430 @ X0_v32+98]
							object obj16 = 0;
							// not recovered: Unmanaged memory load: [v350 @ X21_v11 (UnityEngine.Object)+20]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v461 @ X8_v27+10]
							if (num == 0)
							{
								// not recovered: Unmanaged memory load: [v315 @ X25_v7+v360 @ X23_v8*8]
								if (((Behaviour)0).isActiveAndEnabled)
								{
									// not recovered: Unmanaged memory load: [v315 @ X25_v7+v360 @ X23_v8*8]
									if (((SpawnGate)0)._0024jhbZwt(_))
									{
										_0024vmyhHc();
									}
								}
							}
						}
						obj8 = array.Length;
						obj10++;
						continue;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				while ((nint)obj10 < array.Length);
			}
		}
		object obj17 = this + 96;
		if (obj17 != null)
		{
			float num2 = Time.time;
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v170 @ X8_v18+18]
			if (num2 < 0f)
			{
				return;
			}
			goto IL_0336;
		}
	}

	[Token(Token = "0x600109C")]
	[Address(RVA = "0x1A11704", Offset = "0x1A0D704", Length = "0xFC")]
	private void _0024vmyhHc()
	{
		object obj = this + 96;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD7840]
			object obj2 = 0;
			_0024jZSwxc obj3 = new _0024jZSwxc();
			float num = Time.time;
			float num2 = num + time;
			obj3._0024cSggRm = num2;
			_0024uhWcSJ = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [A1DDC8]
			GunHands._0024HuNPDX(0, 0.5f, 0f);
			// not recovered: Unmanaged memory load: [A1DDC8]
			GunHands._0024HuNPDX(1, 0.5f, 0f);
			_0024YMbsPP(1);
		}
	}

	[Token(Token = "0x600109D")]
	[Address(RVA = "0x1A11800", Offset = "0x1A0D800", Length = "0x78")]
	private void _0024Oxxxfn()
	{
		object _ = this + 96;
		_0024qqedtD((_0024jZSwxc)_);
		_0024uhWcSJ = null;
		// not recovered: Method not found @1833880
		_0024YMbsPP(0);
	}

	[Token(Token = "0x600109E")]
	[Address(RVA = "0x1A11900", Offset = "0x1A0D900", Length = "0x130")]
	private void _0024YMbsPP(byte _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024TIkpwc != null)
		{
			byte[] array = default;
			array[0] = 34;
			if (_0024TIkpwc != null)
			{
				byte[] array2 = default;
				array2[1] = _1;
				if (obj3 != null)
				{
					((PlayerNetwork)obj3)._0024JyIUcS(_0024TIkpwc, 2, true);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600109F")]
	[Address(RVA = "0x1A11A30", Offset = "0x1A0DA30", Length = "0x140")]
	public void _0024senZHS(string _1, byte[] _2, int _3)
	{
		if (_3 < 2)
		{
			return;
		}
		float num2;
		float num;
		if (_0024XEofjc != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XEofjc).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
			if (_2 != null)
			{
				if (_2[1] == 0)
				{
					bool flag2 = value == null;
					object obj = !flag2;
					num = 0f;
					if (obj != null)
					{
					}
					return;
				}
				if (value != null)
				{
					num2 = Time.time;
					goto IL_015e;
				}
				// not recovered: Unmanaged memory load: [3CD7840]
				object obj2 = 0;
				_0024jZSwxc obj3 = new _0024jZSwxc();
				if (_0024XEofjc != null)
				{
					((Dictionary<System.__Canon, System.__Canon>)(object)_0024XEofjc)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj3;
					num2 = Time.time;
					if (obj3 != null)
					{
						goto IL_015e;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_015e:
		float num3 = num2 + time;
		float num4 = num3;
		// not recovered: Unmanaged memory load: [A1DB10]
		num = num4 + 0f;
	}

	[Token(Token = "0x60010A0")]
	[Address(RVA = "0x1A11B70", Offset = "0x1A0DB70", Length = "0x618")]
	private unsafe void LateUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		float num = Time.time;
		float num2 = num * strobe;
		float num3 = num2;
		// not recovered: Unmanaged memory load: [A1DE50]
		float num4 = num3 * 0f;
		float num5 = num4 + num4;
		// not recovered: Method not found @3AE3DE0
		float num6 = num5 * 0.5f;
		float num7 = num6 + 0.5f;
		float num8 = num7 * num7;
		float num9 = num8 - 1f;
		bool flag = num9 < 0f;
		bool flag2 = num9 == 0f;
		object obj2 = (double)num8 ^ 1.0;
		object obj3 = num8 ^ num9;
		object obj4 = obj2 & obj3;
		bool flag3 = (nint)obj4 < 0;
		bool flag4 = flag == flag3;
		object obj5 = !flag2;
		object obj6 = flag4 & obj5;
		object obj7 = ~obj6;
		if (obj7 == null)
		{
			num8 = 1f;
		}
		float num10 = num8;
		// not recovered: Unmanaged memory load: [A1D7C4]
		float num11 = num10 * 0f;
		// not recovered: Unmanaged memory load: [A1D9F8]
		float num12 = 0f;
		float num13 = num11;
		// not recovered: Unmanaged memory load: [A1D9F8]
		float num14 = num13 + 0f;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator;
		object obj14;
		nint num18 = default;
		if (_0024uhWcSJ != null)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			_0024jZSwxc obj8 = (_0024jZSwxc)0;
			nint num15 = (nint)obj8;
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v301 @ X0_v94 (Il2CppClass<SpawnShield+$jZSwxc>)+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v303 @ X8_v42+DC]
			int num16 = 0;
			bool flag5 = (UnityEngine.Object)obj10;
			bool flag6 = !flag5;
			GorillaBodyRig gorillaBodyRig = null;
			RemotePlayer remotePlayer;
			if (!flag6)
			{
				nint num17 = (nint)obj8;
				// not recovered: Unmanaged memory load: [v280 @ X0_v110 (Il2CppClass<SpawnShield+$jZSwxc>)+98]
				object obj11 = 0;
				object obj12 = obj11;
				bool flag7 = obj11 == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num18 = unchecked((nint)null);
				remotePlayer = (RemotePlayer)66646016;
				if (flag7)
				{
					goto IL_0733;
				}
				// not recovered: Unmanaged memory load: [v291 @ X8_v53+40]
				gorillaBodyRig = (GorillaBodyRig)0;
			}
			nint num19 = (nint)obj8;
			// not recovered: Unmanaged memory load: [v651 @ X0_v101 (Il2CppClass<SpawnShield+$jZSwxc>)+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v153 @ X8_v47+10]
			int num20 = 0;
			_0024jZSwxc _ = _0024uhWcSJ;
			GorillaBodyRig _2 = gorillaBodyRig;
			// not recovered: Unmanaged memory load: [v153 @ X8_v47+10]
			_0024DTOHAR(_, _2, 0, num14);
			GorillaBodyRig gorillaBodyRig2 = gorillaBodyRig;
			obj14 = 1;
			num18 = (nint)_0024uhWcSJ;
			remotePlayer = (RemotePlayer)66646016;
			num11 = num14;
		}
		else
		{
			obj14 = 0;
		}
		bool flag8 = _0024XEofjc == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		string text = default;
		string text2;
		object obj23 = default;
		NullReferenceException ex = default;
		string text3;
		object obj31;
		NullReferenceException ex4;
		if (!flag8)
		{
			// not recovered: Method not found @26BEC84
			object obj15 = default;
			if (obj15 == null)
			{
				return;
			}
			List<string> list = _0024ABJTYx;
			bool flag9 = _0024ABJTYx == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			num18 = unchecked((nint)null);
			if (!flag9)
			{
				int num21 = list._size;
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj16 = 0;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag10 = list._size < 1;
				num18 = unchecked((nint)null);
				if (!flag10)
				{
					Array.Clear(list._items, 0, list._size);
					int num20 = 0;
					num18 = unchecked((nint)null);
				}
				object obj17 = obj16;
				bool flag11 = _0024XEofjc == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				GorillaBodyRig gorillaBodyRig2 = (GorillaBodyRig)num21;
				if (!flag11)
				{
					// not recovered: Unmanaged memory load: [v281 @ X0_v21+98]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj19 = 0;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XEofjc).GetEnumerator();
					object obj20 = 0;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = enumerator4;
					num12 = (float)text;
					System.__Canon[] array2 = default;
					System.__Canon[] array = array2;
					_0024jZSwxc obj24 = default;
					while (enumerator.MoveNext())
					{
						bool flag12 = obj14 == null;
						object obj21 = !flag12;
						if (obj21 == null)
						{
							object obj22 = obj;
							// not recovered: Unmanaged memory load: [v791 @ X0_v51+DC]
							array = (System.__Canon[])0;
							obj14 = 1;
						}
						RemotePlayer remotePlayer;
						if ((bool)(UnityEngine.Object)obj18)
						{
							bool flag13 = obj18 == null;
							enumerator = enumerator4;
							text2 = null;
							obj23 = 0;
							ex = (NullReferenceException)(&enumerator);
							gorillaBodyRig2 = (GorillaBodyRig)num21;
							num18 = unchecked((nint)null);
							num11 = (float)enumerator3;
							if (flag13)
							{
								goto IL_071d;
							}
							RemotePlayer remotePlayer2 = ((PlayerNetwork)obj18)._0024AynqvE(text);
							gorillaBodyRig2 = null;
							remotePlayer = remotePlayer2;
						}
						else
						{
							gorillaBodyRig2 = (GorillaBodyRig)num21;
							remotePlayer = null;
						}
						bool flag14 = remotePlayer;
						bool flag15 = !flag14;
						num11 = (float)enumerator3;
						if (flag15)
						{
							goto IL_037d;
						}
						num11 = Time.time;
						if (obj24 != null)
						{
							num12 = obj24._0024cSggRm;
							if (!(num11 < obj24._0024cSggRm))
							{
								goto IL_037d;
							}
							if ((object)remotePlayer != null)
							{
								int num20 = remotePlayer._0024JArvWr;
								_0024DTOHAR(obj24, remotePlayer.rig, remotePlayer._0024JArvWr, num14);
								num21 = (int)remotePlayer.rig;
								enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num14;
								continue;
							}
						}
						else
						{
							NullReferenceException ex2 = new NullReferenceException();
						}
						NullReferenceException ex3 = new NullReferenceException();
						enumerator = enumerator4;
						text2 = null;
						obj23 = 0;
						ex = (NullReferenceException)(&enumerator);
						num18 = unchecked((nint)null);
						goto IL_070f;
						IL_037d:
						bool flag16 = obj20 == null;
						object obj25 = !flag16;
						if (obj25 == null)
						{
							obj20 = 1;
						}
						_0024qqedtD(obj24);
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024ABJTYx;
						bool flag17 = _0024ABJTYx == null;
						enumerator = enumerator4;
						text3 = null;
						obj23 = 0;
						ex = (NullReferenceException)(&enumerator);
						num18 = unchecked((nint)null);
						if (!flag17)
						{
							array = list2._items;
							object obj26 = obj19;
							int num16 = list2._version + 1;
							list2._version = num16;
							bool flag18 = list2._items == null;
							enumerator = enumerator4;
							text3 = null;
							obj23 = 0;
							ex = (NullReferenceException)(&enumerator);
							num18 = unchecked((nint)null);
							if (!flag18)
							{
								num16 = list2._size;
								bool flag19 = list2._size < array.Length;
								object obj27 = !flag19;
								if (obj27 == null)
								{
									int size = list2._size + 1;
									list2._size = size;
									bool flag20 = list2._size < array.Length;
									object obj28 = !flag20;
									enumerator = enumerator4;
									text3 = null;
									obj23 = 0;
									ex = (NullReferenceException)(&enumerator);
									num18 = unchecked((nint)null);
									if (obj28 == null)
									{
										object obj29 = array + list2._size;
										object obj30 = obj29 + 32;
										obj30 = text;
										// not recovered: Method not found @1833880
										num21 = (int)gorillaBodyRig2;
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
										continue;
									}
									goto IL_0766;
								}
								// not recovered: Unmanaged memory load: [v335 @ X9_v9+38]
								array = (System.__Canon[])0;
								num21 = (int)array[7];
								((List<System.__Canon>)(object)_0024ABJTYx).AddWithResize((System.__Canon)(object)text);
								enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
								continue;
							}
						}
						goto IL_0749;
					}
					// not recovered: Method not found @27AFA94
					enumerator = enumerator4;
					text3 = null;
					obj23 = 0;
					ex = (NullReferenceException)(&enumerator);
					gorillaBodyRig2 = (GorillaBodyRig)num21;
					num18 = unchecked((nint)null);
					num11 = (float)enumerator3;
					ex4 = (NullReferenceException)(&enumerator);
					obj31 = 12;
					goto IL_0c0b;
				}
			}
		}
		goto IL_0733;
		IL_0766:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		object obj32;
		IndexOutOfRangeException ex6;
		if (num18 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text3 = (string)1;
			obj32 = obj23;
		}
		else
		{
			bool flag21 = num18 != 1;
			ex6 = ex5;
			if (flag21)
			{
				goto IL_0be8;
			}
			// not recovered: Method not found @3AE3D70
			object obj33 = default;
			obj32 = obj33;
			// not recovered: Method not found @3AE3D80
			obj23 = obj33;
		}
		// not recovered: Method not found @27AFA94
		bool flag22 = obj32 == null;
		object obj34 = !flag22;
		if (obj34 == null)
		{
			num18 = unchecked((nint)null);
			ex4 = ex;
			obj31 = 0;
			goto IL_0c0b;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num18 = unchecked((nint)null);
		ex6 = (IndexOutOfRangeException)(object)ex7;
		goto IL_0be8;
		IL_0757:
		// not recovered: Method not found @186C100
		goto IL_0766;
		IL_0733:
		NullReferenceException ex8 = new NullReferenceException();
		text3 = text;
		goto IL_0749;
		IL_071d:
		NullReferenceException ex9 = new NullReferenceException();
		text = text2;
		goto IL_0733;
		IL_0749:
		ex4 = new NullReferenceException();
		goto IL_0757;
		IL_0c0b:
		bool flag23 = text3 == null;
		object obj35 = !flag23;
		if (obj35 == null)
		{
			if ((nint)obj31 != 12)
			{
				bool flag24 = obj31 == null;
				object obj36 = !flag24;
				if (obj36 != null)
				{
					return;
				}
			}
			bool flag25 = _0024ABJTYx == null;
			text = text3;
			if (flag25)
			{
				goto IL_0733;
			}
			List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)(object)_0024ABJTYx).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD7850]
			object obj37 = 0;
			List<System.__Canon>.Enumerator enumerator6 = default;
			while (enumerator6.MoveNext())
			{
				bool flag26 = _0024XEofjc == null;
				text2 = null;
				obj23 = 0;
				ex = (NullReferenceException)(&enumerator6);
				num18 = unchecked((nint)null);
				if (!flag26)
				{
					GorillaBodyRig gorillaBodyRig2 = (GorillaBodyRig)obj37;
					bool flag27 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XEofjc).Remove((System.__Canon)null);
					continue;
				}
				goto IL_070f;
			}
			// not recovered: Method not found @277284C
			text3 = null;
			obj23 = 0;
			ex = (NullReferenceException)(&enumerator6);
			num18 = unchecked((nint)null);
			ex4 = (NullReferenceException)(&enumerator6);
		}
		goto IL_0757;
		IL_070f:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_071d;
		IL_0be8:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60010A1")]
	[Address(RVA = "0x1A12188", Offset = "0x1A0E188", Length = "0x2D4")]
	private unsafe void _0024DTOHAR(_0024jZSwxc _1, GorillaBodyRig _2, int _3, float _4)
	{
		bool flag = _1 == null;
		_0024jZSwxc obj = _1;
		GorillaBodyRig gorillaBodyRig2 = default;
		GorillaBodyRig gorillaBodyRig = gorillaBodyRig2;
		object obj2 = 66646016;
		float num = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj5 = default;
		object obj7 = default;
		_0024jZSwxc obj9 = default;
		object obj10 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			obj2 = _1 + 16;
			// not recovered: Unmanaged memory load: [3CD5560]
			object obj3 = 0;
			if ((UnityEngine.Object)obj2 != gorillaBodyRig2)
			{
				_0024qqedtD(_1);
				_1._0024VOyqTm = gorillaBodyRig2;
				// not recovered: Method not found @1833880
				if ((bool)gorillaBodyRig2)
				{
					_0024SgHBmj(_1);
				}
				gorillaBodyRig = (GorillaBodyRig)1;
			}
			else
			{
				gorillaBodyRig = null;
			}
			Color color = Teams._0024puazkm(_3);
			bool flag2 = _1._0024AUAMLr == null;
			gorillaBodyRig2 = null;
			obj = null;
			if (!flag2)
			{
				List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_1._0024AUAMLr).GetEnumerator();
				List<System.__Canon>.Enumerator enumerator2 = default;
				num = (float)enumerator2;
				gorillaBodyRig2 = null;
				int num2 = _3;
				_0024jZSwxc obj4 = default;
				object obj6 = default;
				object obj8 = default;
				float num4 = default;
				while (enumerator3.MoveNext())
				{
					if (!(UnityEngine.Object)(object)obj4)
					{
						continue;
					}
					bool flag3 = obj4 == null;
					obj5 = obj6;
					obj7 = obj8;
					obj9 = null;
					enumerator3 = enumerator2;
					obj10 = 0;
					ex = (NullReferenceException)(&enumerator3);
					obj = null;
					if (flag3)
					{
						goto IL_0318;
					}
					((Renderer)(object)obj4).GetPropertyBlock(_0024gUiQkQ);
					num2 = (int)_0024gUiQkQ;
					bool flag4 = (object)gorillaBodyRig == null;
					object obj11 = !flag4;
					if (obj11 == null)
					{
						gorillaBodyRig = (GorillaBodyRig)1;
					}
					bool flag5 = num2 == 0;
					obj5 = obj6;
					obj7 = obj8;
					obj9 = null;
					enumerator3 = enumerator2;
					obj10 = 0;
					ex = (NullReferenceException)(&enumerator3);
					gorillaBodyRig2 = null;
					obj = (_0024jZSwxc)(object)_0024gUiQkQ;
					if (!flag5)
					{
						object obj12 = obj3;
						// not recovered: Unmanaged memory load: [v486 @ X8_v21+98]
						object obj13 = 0;
						int num3 = num2;
						// not recovered: Unmanaged memory load: [v407 @ X8_v22+8]
						((MaterialPropertyBlock)num3).SetColor(0, (Color)num4);
						((Renderer)(object)obj4).SetPropertyBlock(_0024gUiQkQ);
						num = num4;
						gorillaBodyRig2 = null;
						continue;
					}
					goto IL_0326;
				}
				// not recovered: Method not found @277284C
				obj5 = obj6;
				obj7 = obj8;
				obj9 = null;
				enumerator3 = enumerator2;
				obj10 = 0;
				ex = (NullReferenceException)(&enumerator3);
				obj = null;
				ex2 = (NullReferenceException)(&enumerator3);
				goto IL_02a8;
			}
		}
		ex2 = new NullReferenceException();
		enumerator3 = (List<System.__Canon>.Enumerator)0;
		goto IL_02e9;
		IL_0326:
		NullReferenceException ex3 = new NullReferenceException();
		object obj14;
		NullReferenceException ex4;
		if ((nint)obj == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = (_0024jZSwxc)1;
			obj14 = obj10;
		}
		else
		{
			bool flag6 = (nint)obj != 1;
			ex4 = ex3;
			if (flag6)
			{
				goto IL_04e9;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj10 = obj15;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj14 == null;
		obj = null;
		ex2 = ex;
		if (flag7)
		{
			goto IL_02a8;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj = null;
		ex4 = (NullReferenceException)(object)ex5;
		goto IL_04e9;
		IL_02e9:
		// not recovered: Method not found @186C100
		obj5 = obj5;
		obj7 = obj7;
		obj9 = obj9;
		num = num;
		goto IL_0318;
		IL_0318:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0326;
		IL_04e9:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02a8:
		bool flag8 = obj9 == null;
		object obj16 = !flag8;
		if (obj16 == null)
		{
			return;
		}
		goto IL_02e9;
	}

	[Token(Token = "0x60010A2")]
	[Address(RVA = "0x1A1245C", Offset = "0x1A0E45C", Length = "0x40C")]
	private unsafe void _0024SgHBmj(_0024jZSwxc _1)
	{
		bool flag = _1 == null;
		_0024jZSwxc obj = _1;
		NullReferenceException ex = default;
		if (!flag)
		{
			bool flag2 = (object)_1._0024VOyqTm == null;
			obj = _1;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD7858]
				object obj2 = 0;
				obj = (_0024jZSwxc)obj2;
				// not recovered: Method not found @1E46204
				object obj3 = default;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v195 @ X0_v8+18]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v195 @ X0_v8+18]
					if ((nint)0 < (nint)1)
					{
						return;
					}
					object obj5 = 0;
					object obj6 = 0;
					object obj11 = default;
					Mesh mesh = default;
					object obj14 = default;
					object obj16 = default;
					Material[] array = default;
					while (true)
					{
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
						object obj7 = !flag3;
						nint num;
						object obj15;
						object obj13;
						if (obj7 == null)
						{
							object obj8 = obj3 + obj5;
							// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
							bool flag4 = ((Renderer)0).enabled;
							bool flag5 = !flag4;
							obj = null;
							if (!flag5)
							{
								// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
								Mesh sharedMesh = ((SkinnedMeshRenderer)0).sharedMesh;
								bool flag6 = obj6 == null;
								object obj9 = !flag6;
								if (obj9 == null)
								{
									obj6 = 1;
								}
								bool flag7 = sharedMesh;
								bool flag8 = !flag7;
								obj = null;
								if (!flag8)
								{
									// not recovered: Unmanaged memory load: [3CD4940]
									object obj10 = 0;
									GameObject gameObject = new GameObject((string)obj11);
									// not recovered: Unmanaged memory load: [3CD76C8]
									obj11 = 0;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									GameObject gameObject2 = ((Component)0).gameObject;
									bool flag9 = (object)gameObject2 == null;
									num = unchecked((nint)null);
									obj = null;
									if (flag9)
									{
										break;
									}
									int layer = gameObject2.layer;
									bool flag10 = (object)gameObject == null;
									num = unchecked((nint)null);
									obj = null;
									if (flag10)
									{
										break;
									}
									gameObject.layer = layer;
									Transform transform = gameObject.transform;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									Transform parent = ((Component)0).transform;
									bool flag11 = (object)transform == null;
									num = unchecked((nint)null);
									obj = null;
									if (flag11)
									{
										break;
									}
									transform.SetParent(parent, worldPositionStays: false);
									// not recovered: Unmanaged memory load: [3CD5820]
									object obj12 = 0;
									// not recovered: Method not found @1E8AC94
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									Mesh sharedMesh2 = ((SkinnedMeshRenderer)0).sharedMesh;
									bool flag12 = (object)mesh == null;
									obj13 = 0;
									num = unchecked((nint)null);
									obj = null;
									if (flag12)
									{
										break;
									}
									((SkinnedMeshRenderer)(object)mesh).sharedMesh = sharedMesh2;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									Transform[] bones = ((SkinnedMeshRenderer)0).bones;
									((SkinnedMeshRenderer)(object)mesh).bones = bones;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									Transform rootBone = ((SkinnedMeshRenderer)0).rootBone;
									((SkinnedMeshRenderer)(object)mesh).rootBone = rootBone;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									Bounds localBounds = ((Renderer)0).localBounds;
									((Renderer)(object)mesh).localBounds = (Bounds)(&obj14);
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									bool updateWhenOffscreen = ((SkinnedMeshRenderer)0).updateWhenOffscreen;
									((SkinnedMeshRenderer)(object)mesh).updateWhenOffscreen = updateWhenOffscreen;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									SkinQuality quality = ((SkinnedMeshRenderer)0).quality;
									((SkinnedMeshRenderer)(object)mesh).quality = quality;
									// not recovered: Unmanaged memory load: [v219 @ X8_v11+20]
									Mesh sharedMesh3 = ((SkinnedMeshRenderer)0).sharedMesh;
									bool flag13 = (object)sharedMesh3 == null;
									obj15 = obj16;
									obj13 = 0;
									num = unchecked((nint)null);
									obj = null;
									if (flag13)
									{
										break;
									}
									int subMeshCount = sharedMesh3.subMeshCount;
									// not recovered: Unmanaged memory load: [3CD68A8]
									object obj17 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									bool flag14 = array == null;
									obj15 = obj16;
									obj13 = 0;
									num = unchecked((nint)null);
									obj = (_0024jZSwxc)subMeshCount;
									if (flag14)
									{
										break;
									}
									if (array.Length < 1)
									{
										goto IL_0588;
									}
									Transform transform2 = (Transform)(array + 32);
									object obj18 = array.Length & 0xFFFFFFFFL;
									object obj19 = 0;
									obj = (_0024jZSwxc)subMeshCount;
									while (true)
									{
										if ((object)glow != null)
										{
											nint num2 = (nint)array;
											// not recovered: Unmanaged memory load: [v279 @ X8_v34 (Il2CppClass<UnityEngine.Material[]>)+40]
											obj = (_0024jZSwxc)0;
											// not recovered: Method not found @1833984
											bool flag15 = ex == null;
											obj15 = obj16;
											obj13 = 0;
											num = unchecked((nint)null);
											if (flag15)
											{
												break;
											}
											obj18 = array.Length;
										}
										bool flag16 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
										object obj20 = !flag16;
										obj15 = obj16;
										obj13 = 0;
										num = unchecked((nint)null);
										if (obj20 == null)
										{
											transform2 = (Transform)(object)glow;
											// not recovered: Method not found @1833880
											obj18 = array.Length;
											object obj21 = obj19 + 1;
											bool flag17 = (nint)obj21 < array.Length;
											obj19 = obj21;
											obj = (_0024jZSwxc)(object)glow;
											if (flag17)
											{
												continue;
											}
											goto IL_0588;
										}
										goto IL_0820;
									}
									goto IL_083c;
								}
							}
							goto IL_07dd;
						}
						goto IL_0820;
						IL_0820:
						IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
						break;
						IL_07dd:
						// not recovered: Unmanaged memory load: [v195 @ X0_v8+18]
						obj4 = 0;
						obj5++;
						object obj22 = obj5;
						// not recovered: Unmanaged memory load: [v195 @ X0_v8+18]
						if ((nint)obj22 >= 0)
						{
							return;
						}
						continue;
						IL_0588:
						((Renderer)(object)mesh).sharedMaterials = array;
						((Renderer)(object)mesh).shadowCastingMode = ShadowCastingMode.Off;
						((Renderer)(object)mesh).receiveShadows = false;
						List<System.__Canon> list = (List<System.__Canon>)(object)_1._0024AUAMLr;
						bool flag18 = _1._0024AUAMLr == null;
						obj15 = obj16;
						obj13 = 0;
						num = unchecked((nint)null);
						obj = null;
						if (flag18)
						{
							break;
						}
						System.__Canon[] items = list._items;
						// not recovered: Unmanaged memory load: [3CD7180]
						object obj23 = 0;
						int version = list._version + 1;
						object obj24 = obj23;
						list._version = version;
						bool flag19 = list._items == null;
						obj15 = obj16;
						obj13 = 0;
						num = unchecked((nint)null);
						obj = null;
						if (flag19)
						{
							break;
						}
						bool flag20 = list._size < items.Length;
						object obj25 = !flag20;
						if (obj25 == null)
						{
							int size = list._size + 1;
							list._size = size;
							obj24 = items.Length;
							bool flag21 = list._size < items.Length;
							object obj26 = !flag21;
							obj15 = obj16;
							obj13 = 0;
							num = unchecked((nint)null);
							obj = null;
							if (obj26 != null)
							{
								goto IL_0820;
							}
							object obj27 = list._items + list._size;
							object obj28 = obj27 + 32;
							obj28 = mesh;
							// not recovered: Method not found @1833880
							obj14 = obj16;
							obj15 = obj16;
							obj13 = 0;
							num = unchecked((nint)null);
							obj = (_0024jZSwxc)(object)mesh;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v314 @ X9_v6+38]
							object obj29 = 0;
							// not recovered: Unmanaged memory load: [v485 @ X8_v29+58]
							num = 0;
							((List<System.__Canon>)(object)_1._0024AUAMLr).AddWithResize((System.__Canon)(object)mesh);
							obj14 = obj16;
							obj15 = obj16;
							obj13 = 0;
							obj = (_0024jZSwxc)(object)mesh;
						}
						goto IL_07dd;
					}
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_083c;
		IL_083c:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60010A3")]
	[Address(RVA = "0x1A11114", Offset = "0x1A0D114", Length = "0x1C4")]
	private unsafe static void _0024qqedtD(_0024jZSwxc _1)
	{
		bool flag = _1 == null;
		UnityEngine.Object obj2 = default;
		UnityEngine.Object obj = obj2;
		List<System.__Canon>.Enumerator enumerator2 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj6 = default;
		NullReferenceException ex = default;
		nint num = default;
		NullReferenceException ex2;
		List<System.__Canon>.Enumerator enumerator4;
		if (!flag)
		{
			bool flag2 = _1._0024AUAMLr == null;
			obj = obj2;
			if (!flag2)
			{
				List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_1._0024AUAMLr).GetEnumerator();
				object obj3 = 0;
				while (enumerator2.MoveNext())
				{
					bool flag3 = obj3 == null;
					object obj4 = !flag3;
					if (obj4 == null)
					{
						obj3 = 1;
					}
					if (!obj2)
					{
						continue;
					}
					if ((object)obj2 != null)
					{
						GameObject obj5 = ((Component)obj2).gameObject;
						UnityEngine.Object.Destroy(obj5);
						continue;
					}
					goto IL_01f7;
				}
				// not recovered: Method not found @277284C
				obj = null;
				enumerator2 = enumerator3;
				obj6 = 0;
				enumerator4 = enumerator3;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(&enumerator2);
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_010d;
			}
		}
		goto IL_0231;
		IL_03bc:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_023f:
		// not recovered: Method not found @186C100
		object obj7;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = (UnityEngine.Object)1;
			obj7 = obj6;
		}
		else
		{
			bool flag4 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag4)
			{
				goto IL_03bc;
			}
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @3AE3D80
			obj6 = obj8;
		}
		// not recovered: Method not found @277284C
		bool flag5 = obj7 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag5)
		{
			goto IL_010d;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_03bc;
		IL_0231:
		ex2 = new NullReferenceException();
		goto IL_023f;
		IL_01f7:
		NullReferenceException ex6 = new NullReferenceException();
		obj = null;
		enumerator2 = enumerator3;
		obj6 = 0;
		enumerator4 = enumerator3;
		num = unchecked((nint)null);
		ex = (NullReferenceException)(&enumerator2);
		goto IL_0231;
		IL_010d:
		bool flag6 = (object)obj == null;
		object obj9 = !flag6;
		if (obj9 == null)
		{
			List<Renderer> list = _1._0024AUAMLr;
			if (_1._0024AUAMLr != null)
			{
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				if (list._size >= 1)
				{
					Array.Clear(list._items, 0, list._size);
				}
				object obj10 = _1 + 16;
				obj10 = 0;
				// not recovered: Method not found @1833880
				return;
			}
			goto IL_0231;
		}
		goto IL_023f;
	}

	[Token(Token = "0x60010A4")]
	[Address(RVA = "0x1A12868", Offset = "0x1A0E868", Length = "0x11C")]
	public SpawnShield()
	{
		// not recovered: Unmanaged memory load: [3CD7860]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj3 = 0;
		time = 3f;
		strobe = 2.5f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj4 = this + 64;
		obj4 = dictionary;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj5 = this + 72;
		obj5 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj6 = this + 80;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x60010A5")]
	[Address(RVA = "0x1A12984", Offset = "0x1A0E984", Length = "0x68")]
	static SpawnShield()
	{
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5560]
		object obj2 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
	}
}
