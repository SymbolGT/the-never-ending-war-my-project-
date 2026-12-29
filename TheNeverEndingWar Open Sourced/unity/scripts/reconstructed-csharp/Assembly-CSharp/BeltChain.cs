using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200015E")]
public class BeltChain : MonoBehaviour
{
	[Token(Token = "0x4000D2E")]
	[FieldOffset(Offset = "0x20")]
	public Mesh link;

	[Token(Token = "0x4000D2F")]
	[FieldOffset(Offset = "0x28")]
	public Material material;

	[Token(Token = "0x4000D30")]
	[FieldOffset(Offset = "0x30")]
	public Vector3[] rest;

	[Token(Token = "0x4000D31")]
	[FieldOffset(Offset = "0x38")]
	public float spacing = 0.0126f;

	[Token(Token = "0x4000D32")]
	[FieldOffset(Offset = "0x3C")]
	public int spare;

	[Token(Token = "0x4000D33")]
	[FieldOffset(Offset = "0x40")]
	public float hang;

	[Token(Token = "0x4000D34")]
	[FieldOffset(Offset = "0x44")]
	public float side;

	[Token(Token = "0x4000D35")]
	[FieldOffset(Offset = "0x48")]
	public float sideTop;

	[Token(Token = "0x4000D36")]
	[FieldOffset(Offset = "0x4C")]
	public float boxSide;

	[Token(Token = "0x4000D37")]
	[FieldOffset(Offset = "0x50")]
	public float boxTop;

	[Token(Token = "0x4000D38")]
	[FieldOffset(Offset = "0x54")]
	public float weight;

	[Token(Token = "0x4000D39")]
	[FieldOffset(Offset = "0x58")]
	public float drag;

	[Token(Token = "0x4000D3A")]
	[FieldOffset(Offset = "0x60")]
	private Transform[] _0024vbTdpk;

	[Token(Token = "0x4000D3B")]
	[FieldOffset(Offset = "0x68")]
	private Vector3[] _0024BAYYrB;

	[Token(Token = "0x4000D3C")]
	[FieldOffset(Offset = "0x70")]
	private Vector3[] _0024VkKKCF;

	[Token(Token = "0x4000D3D")]
	[FieldOffset(Offset = "0x78")]
	private float _0024YZbwio;

	[Token(Token = "0x4000D3E")]
	[FieldOffset(Offset = "0x7C")]
	private float _0024cjKeuv;

	[Token(Token = "0x4000D3F")]
	[FieldOffset(Offset = "0x80")]
	private float _0024QbkQzW;

	[Token(Token = "0x4000D40")]
	[FieldOffset(Offset = "0x84")]
	private bool _0024vtSYgN;

	[CompilerGenerated]
	[Token(Token = "0x4000D41")]
	[FieldOffset(Offset = "0x85")]
	private bool _0024sMOOyS;

	[Token(Token = "0x1700015A")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0x19526B8", Offset = "0x194E6B8", Length = "0x8")]
		get
		{
			return _0024sMOOyS;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0x19526C0", Offset = "0x194E6C0", Length = "0x8")]
		private set
		{
			_0024sMOOyS = value;
		}
	}

	[Token(Token = "0x1700015B")]
	private int _0024TuhcKq
	{
		[Token(Token = "0x6000A8F")]
		[Address(RVA = "0x19526C8", Offset = "0x194E6C8", Length = "0x20")]
		get
		{
			Vector3[] array = rest;
			if (rest != null)
			{
				return spare + array.Length;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[Token(Token = "0x6000A90")]
	[Address(RVA = "0x19526E8", Offset = "0x194E6E8", Length = "0x2B8")]
	private void _0024XsRLtQ()
	{
		Vector3[] array = rest;
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj = 0;
		object obj2 = spare + array.Length;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = this + 96;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v183 @ X20_v6-30]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj6 = 0;
		int num = spare;
		// not recovered: Unmanaged memory load: [v178 @ X8_v7+18]
		object obj7 = (nint)num + (nint)0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj8 = this + 104;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v129 @ X21_v5-38]
		object obj10 = 0;
		int num2 = spare;
		// not recovered: Unmanaged memory load: [v179 @ X8_v9+18]
		object obj11 = (nint)num2 + (nint)0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj12 = this + 112;
		object obj13 = default;
		obj12 = obj13;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v130 @ X21_v7-10]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CD5498]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [3CD4948]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD4950]
		object obj18 = 0;
		object obj19 = 32;
		object obj20 = 0;
		MeshFilter meshFilter = default;
		Renderer renderer = default;
		IndexOutOfRangeException ex = default;
		while (true)
		{
			object obj21 = obj20;
			// not recovered: Unmanaged memory load: [v311 @ X8_v12+18]
			if ((nint)obj21 >= 0)
			{
				return;
			}
			GameObject gameObject = new GameObject((string)obj16);
			GameObject gameObject2 = base.gameObject;
			int layer = gameObject2.layer;
			gameObject.layer = layer;
			Transform transform = gameObject.transform;
			Transform parent = base.transform;
			transform.SetParent(parent, worldPositionStays: false);
			// not recovered: Method not found @1E8AC94
			meshFilter.sharedMesh = link;
			// not recovered: Method not found @1E8AC94
			renderer.sharedMaterial = material;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			Transform[] array2 = _0024vbTdpk;
			Transform transform2 = gameObject.transform;
			bool flag = (object)transform2 == null;
			object obj22 = 0;
			object obj23;
			if (!flag)
			{
				nint num3 = (nint)array2;
				// not recovered: Unmanaged memory load: [v334 @ X8_v19 (Il2CppClass<UnityEngine.Transform[]>)+40]
				obj22 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v334 @ X8_v19 (Il2CppClass<UnityEngine.Transform[]>)+40]
				obj23 = 0;
				if (flag2)
				{
					break;
				}
			}
			bool flag3 = (nint)obj20 < array2.Length;
			object obj24 = !flag3;
			if (obj24 == null)
			{
				object obj25 = (object)array2 + obj20;
				object obj26 = (object)array2 + obj19;
				// not recovered: Method not found @1833880
				gameObject.SetActive(value: false);
				obj14 = obj3;
				obj20++;
				obj19 += 8;
				bool flag4 = obj3 == null;
				object obj27 = !flag4;
				if (obj27 == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			ex = new IndexOutOfRangeException();
			obj23 = obj22;
			break;
		}
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000A91")]
	[Address(RVA = "0x19529A0", Offset = "0x194E9A0", Length = "0xD4")]
	private Vector3 _0024drLKsr(float _1)
	{
		Vector3[] array = rest;
		if (rest != null)
		{
			object obj = array.Length - 1;
			float num = (float)obj - _1;
			bool flag = num < 0f;
			object obj2 = !flag;
			bool flag2 = num == 0f;
			object obj3 = ~obj2;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				float num2 = (float)array.Length - 2f;
				float num3 = num - num2;
				bool flag3 = num3 < 0f;
				object obj5 = num ^ num2;
				object obj6 = num ^ num3;
				object obj7 = obj5 & obj6;
				bool flag4 = (nint)obj7 < 0;
				bool flag5 = flag3 == flag4;
				object obj8 = !flag5;
				object obj9 = ~obj8;
				float num4 = ((obj9 != null) ? num2 : num);
				bool flag6 = num4 < (float)array.Length;
				object obj10 = !flag6;
				if (obj10 == null)
				{
					float num5 = num4 + 1f;
					bool flag7 = num5 < (float)array.Length;
					object obj11 = !flag7;
					if (obj11 == null)
					{
						goto IL_020b;
					}
				}
			}
			else if (array.Length != 1 && array.Length != 0)
			{
				goto IL_020b;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (Vector3)ex2;
		IL_020b:
		return (Vector3)this;
	}

	[Token(Token = "0x6000A92")]
	[Address(RVA = "0x1952A74", Offset = "0x194EA74", Length = "0xC")]
	public void _0024zBUgCG()
	{
		_0024QbkQzW = 1f;
	}

	[Token(Token = "0x6000A93")]
	[Address(RVA = "0x1952A80", Offset = "0x194EA80", Length = "0xA0")]
	public void _0024jlNafZ()
	{
		Transform[] array = _0024vbTdpk;
		_0024vtSYgN = false;
		_0024cjKeuv = 0f;
		if (_0024vbTdpk == null)
		{
			return;
		}
		object obj = array.Length;
		if (array.Length < 1)
		{
			return;
		}
		object obj2 = _0024vbTdpk + 32;
		object obj3 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v36 @ X22_v3+v88 @ X21_v4*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v36 @ X22_v3+v88 @ X21_v4*8]
				GameObject gameObject = ((Component)0).gameObject;
				if ((object)gameObject != null)
				{
					if (gameObject.activeSelf)
					{
						// not recovered: Unmanaged memory load: [v36 @ X22_v3+v88 @ X21_v4*8]
						GameObject gameObject2 = ((Component)0).gameObject;
						if ((object)gameObject2 == null)
						{
							goto IL_0184;
						}
						gameObject2.SetActive(value: false);
					}
					obj = array.Length;
					obj3++;
					if ((nint)obj3 >= array.Length)
					{
						return;
					}
					continue;
				}
			}
			goto IL_0184;
			IL_0184:
			NullReferenceException ex = new NullReferenceException();
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A94")]
	[Address(RVA = "0x1952B20", Offset = "0x194EB20", Length = "0x3EC")]
	public unsafe void _0024Lfpris(float _1, bool _2, bool _3, Vector3 _4, int _5)
	{
		bool flag = _0024vbTdpk == null;
		object obj = !flag;
		if (obj == null)
		{
			_0024XsRLtQ();
		}
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		float num = 0f - _0024QbkQzW;
		float num2 = _1 * 15f;
		float num3 = _1 * 15f;
		float num4 = 0f - num3;
		bool flag2 = num < 0f;
		object obj2 = num ^ num;
		object obj3 = num & obj2;
		bool flag3 = (nint)obj3 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag4 = flag2 == flag3;
		object obj4 = !flag4;
		object obj5 = ~obj4;
		if (obj5 != null)
		{
			num4 = num2;
		}
		bool flag5 = num < num2;
		object obj6 = !flag5;
		float num5 = num - num2;
		bool flag6 = num5 == 0f;
		float num6 = _0024QbkQzW + num4;
		object obj7 = !flag6;
		object obj8 = obj6 & obj7;
		object obj9 = ~obj8;
		float num7 = (_0024QbkQzW = ((obj9 != null) ? 0f : num6));
		if (_2)
		{
			bool flag7 = (byte)(~(_0024vtSYgN ? 1u : 0u)) != 0;
			object obj10 = !flag7;
			if (obj10 == null)
			{
				bool flag8 = num7 < 0f;
				object obj11 = !flag8;
				bool flag9 = num7 == 0f;
				object obj12 = !flag9;
				object obj13 = obj11 & obj12;
				if (obj13 == null)
				{
					if (~(_0024sMOOyS ? 1u : 0u) == 0)
					{
						_0024jlNafZ();
					}
					return;
				}
			}
			Vector3[] array = rest;
			_0024sMOOyS = true;
			float num8 = (float)array.Length - 2f;
			if (~(_0024vtSYgN ? 1u : 0u) == 0)
			{
				float num9 = _1;
				// not recovered: Unmanaged memory load: [A1DD3C]
				float num10 = num9 / 0f;
				float num11 = num8 - _0024YZbwio;
				float num12 = _1 * 1.1190927E+09f;
				float num13 = _1 * 1.1190927E+09f;
				float num14 = 0f - num13;
				bool flag10 = num11 < 0f;
				object obj14 = num11 ^ num11;
				object obj15 = num11 & obj14;
				bool flag11 = (nint)obj15 < 0;
				bool flag12 = flag10 == flag11;
				object obj16 = !flag12;
				object obj17 = ~obj16;
				float num15 = ((obj17 != null) ? num12 : num14);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num16 = _0024YZbwio + num15;
				bool flag13 = num14 < num12;
				object obj18 = !flag13;
				float num17 = num14 - num12;
				bool flag14 = num17 == 0f;
				float num18 = num10 + _0024cjKeuv;
				object obj19 = !flag14;
				object obj20 = obj18 & obj19;
				object obj21 = ~obj20;
				if (obj21 != null)
				{
					num16 = num8;
				}
				_0024YZbwio = num16;
				_0024cjKeuv = num18;
				if ((double)num18 < 1.0)
				{
					goto IL_05bb;
				}
				_0024vtSYgN = false;
			}
			_0024YZbwio = num8;
		}
		else
		{
			_0024sMOOyS = true;
			if (~(_0024vtSYgN ? 1u : 0u) != 0)
			{
				bool flag15 = !_3;
				Vector3[] array2 = _0024BAYYrB;
				_0024vtSYgN = true;
				object obj22 = !flag15;
				object obj23 = ~obj22;
				Vector3 vector = ((obj23 != null) ? ((Vector3)3.0) : ((Vector3)4.0));
				_0024YZbwio = (float)vector;
				object obj24 = 0;
				int num19 = 0;
				while (num19 < array2.Length)
				{
					Vector3[] array3 = _0024VkKKCF;
					Transform transform = base.transform;
					Vector3 vector2 = _0024DMBbwc(num19);
					Vector3 vector3 = transform.TransformPoint(vector);
					bool flag16 = num19 < array3.Length;
					object obj25 = !flag16;
					if (obj25 == null)
					{
						object obj26 = (object)array3 + obj24;
						_ = 4.0;
						_ = _0024QbkQzW;
						bool flag17 = num19 < array2.Length;
						object obj27 = !flag17;
						if (obj27 == null)
						{
							object obj28 = (object)array2 + obj24;
							obj24 += 12;
							num19++;
							_ = 4.0;
							_ = _0024QbkQzW;
							array2 = _0024BAYYrB;
							bool flag18 = _0024BAYYrB == null;
							object obj29 = !flag18;
							if (obj29 == null)
							{
								throw new NullReferenceException();
							}
							continue;
						}
					}
					throw new IndexOutOfRangeException();
				}
			}
			_0024cjKeuv = 0f;
			float num22;
			if (_3)
			{
				Transform transform2 = base.transform;
				Vector3[] array4 = rest;
				Vector3 vector4 = transform2.TransformPoint((Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array4[1]));
				// not recovered: Unmanaged memory load: [v240 @ X8_v26 (UnityEngine.Vector3[])+2C]
				object obj30 = _4 - 0;
				// not recovered: Unmanaged memory load: [v240 @ X8_v26 (UnityEngine.Vector3[])+30]
				object obj32 = default;
				object obj31 = obj32 - 0;
				// not recovered: Unmanaged memory load: [v240 @ X8_v26 (UnityEngine.Vector3[])+34]
				object obj34 = default;
				object obj33 = obj34 - 0;
				object obj35 = obj30 * obj30;
				object obj36 = obj31 * obj31;
				object obj37 = obj33 * obj33;
				object obj38 = obj35 + obj36;
				object obj39 = obj37 + obj38;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DBC8]
				object obj40 = obj39 * 0;
				float num20 = (float)obj40 / spacing;
				double num21 = (double)num20 + 1.5;
				num22 = (float)num21;
			}
			else
			{
				num22 = hang;
			}
			Vector3[] array5 = rest;
			object obj41 = _5 - 3;
			bool flag19 = (nint)obj41 < 0;
			bool flag20 = obj41 == null;
			int num23 = _5 ^ 3;
			int num24 = _5 ^ obj41;
			int num25 = num23 & num24;
			bool flag21 = num25 < 0;
			object obj42 = array5.Length + spare;
			bool flag22 = flag19 == flag21;
			object obj43 = !flag20;
			object obj44 = flag22 & obj43;
			object obj45 = ~obj44;
			int num26 = ((obj45 != null) ? 3 : _5);
			int num27 = obj42 - 2;
			object obj46 = num27 - num26;
			bool flag23 = (nint)obj46 < 0;
			int num28 = num27 ^ num26;
			int num29 = num27 ^ obj46;
			int num30 = num28 & num29;
			bool flag24 = num30 < 0;
			bool flag25 = flag23 == flag24;
			object obj47 = !flag25;
			object obj48 = ~obj47;
			if (obj48 != null)
			{
				num27 = num26;
			}
			bool flag26 = (double)num22 < 3.0;
			double num31 = 3.0;
			if (!flag26)
			{
				bool flag27 = !(num22 > (float)num27);
				num31 = num22;
				if (!flag27)
				{
					num31 = num27;
				}
			}
			bool flag28 = !_3;
			object obj49 = !flag28;
			object obj50 = ~obj49;
			double num32 = ((obj50 != null) ? 26.0 : 1119092736.0);
			double num33 = num31 - (double)_0024YZbwio;
			float num34 = _1 * (float)num32;
			float num35 = _1 * (float)num32;
			float num36 = 0f - num35;
			bool flag29 = num33 < 0.0;
			object obj51 = num33 ^ num33;
			object obj52 = num33 & obj51;
			bool flag30 = (nint)obj52 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag31 = flag29 == flag30;
			object obj53 = !flag31;
			object obj54 = ~obj53;
			if (obj54 != null)
			{
				num36 = num34;
			}
			bool flag32 = num33 < (double)num34;
			object obj55 = !flag32;
			double num37 = num33 - (double)num34;
			bool flag33 = num37 == 0.0;
			float num38 = _0024YZbwio + num36;
			object obj56 = !flag33;
			object obj57 = obj55 & obj56;
			object obj58 = ~obj57;
			double num39 = ((obj58 != null) ? num31 : ((double)num38));
			_0024YZbwio = (float)num39;
			_0024ZglABk(_1, _3, _4);
		}
		goto IL_05bb;
		IL_05bb:
		_0024fqWWzO(_2, _5);
	}

	[Token(Token = "0x6000A95")]
	[Address(RVA = "0x1952F0C", Offset = "0x194EF0C", Length = "0x6C")]
	private Vector3 _0024DMBbwc(int _1)
	{
		Vector3[] array = rest;
		if (rest != null)
		{
			object obj = array.Length & 0xFFFFFFFEL;
			if (obj != null)
			{
				float num = (float)_1 - _0024YZbwio;
				if (num < 0f)
				{
				}
				return (Vector3)this;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Vector3)ex2;
	}

	[Token(Token = "0x6000A96")]
	[Address(RVA = "0x1952F78", Offset = "0x194EF78", Length = "0x540")]
	private void _0024ZglABk(float _1, bool _2, Vector3 _3)
	{
		float num = _1 / 3f;
		float num2 = drag * num;
		object obj = 0f - num2;
		// not recovered: Method not found @3AE3DA0
		// not recovered: Unmanaged memory load: [A1DE08]
		Vector3 vector = (Vector3)0;
		bool flag = !_2;
		object obj2 = !flag;
		bool flag2 = (byte)(int)(~obj2) != 0;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [A1DBBC]
			vector = (Vector3)0;
		}
		object obj3 = (_2 ? 1 : 0) * 12;
		Vector3[] array = _0024BAYYrB;
		Vector3 vector2 = (Vector3)(obj3 + 40);
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj4 = 0;
		object obj5 = 0;
		bool flag3 = _2;
		Vector3 vector4 = default;
		Vector3 vector3 = vector4;
		object obj7 = default;
		object obj6 = obj7;
		object obj8 = 10604544;
		object obj9 = 10604544;
		// not recovered: Unmanaged memory load: [A1DE5C]
		Vector3 vector5 = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		Vector3 vector6 = (Vector3)0;
		Vector3[] array4 = default;
		float num4 = default;
		object obj13 = default;
		Vector3 vector9 = default;
		Vector3 vector11 = default;
		Vector3 vector13 = default;
		Vector3 vector16 = default;
		object obj38 = default;
		object obj40 = default;
		Vector3 vector19 = default;
		nint num15 = default;
		bool flag17 = default;
		bool flag19 = default;
		object obj53 = default;
		while (true)
		{
			Transform transform2;
			if (array != null)
			{
				object obj10 = array + 24;
				object obj11 = obj10 & 0xFFFFFFFFL;
				if ((nint)obj10 >= 1)
				{
					Vector3[] array2 = array;
					bool flag4 = flag3;
					Vector3[] array3 = array4;
					Vector3 vector7 = vector3;
					float num3 = num4;
					object obj12 = obj13;
					object obj14 = obj6;
					Vector3 vector8 = vector9;
					Vector3 vector10 = vector11;
					Vector3 vector12 = vector13;
					object obj15 = 40;
					Vector3 vector14 = (Vector3)0;
					object obj16 = obj8;
					object obj17 = obj9;
					Vector3 vector15 = vector16;
					while (true)
					{
						float num5 = _0024YZbwio;
						bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_0024YZbwio) < System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector14);
						object obj18 = !flag5;
						float num6 = _0024YZbwio - (float)vector14;
						bool flag6 = num6 == 0f;
						object obj19 = ~obj18;
						object obj20 = obj19 | flag6;
						if (obj20 == null)
						{
							bool flag7 = vector14 < obj11;
							object obj21 = !flag7;
							if (obj21 != null)
							{
								break;
							}
							Vector3[] array5 = _0024VkKKCF;
							if (_0024VkKKCF != null)
							{
								bool flag8 = vector14 < (object)array5.Length;
								object obj22 = !flag8;
								if (obj22 != null)
								{
									break;
								}
								object obj23 = (object)array2 + obj15;
								object obj24 = (object)_0024VkKKCF + obj15;
								// not recovered: Unmanaged memory load: [v810 @ X8_v41-8]
								vector8 = (Vector3)0;
								// not recovered: Unmanaged memory load: [v458 @ X9_v16-8]
								nint num7 = 0;
								// not recovered: Unmanaged memory load: [v810 @ X8_v41-8]
								obj12 = num7 - 0;
								vector12 = (Vector3)(obj23 - obj24);
								object obj25 = obj12 * obj12;
								object obj26 = vector12 * vector12;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								vector10 = (Vector3)(obj26 + obj25);
								Vector3 vector17 = vector10;
								// not recovered: Unmanaged memory load: [A1D878]
								if (vector17 > (object)0)
								{
									// not recovered: Unmanaged memory load: [3CD47E8]
									object obj27 = 0;
									vector15 = (Vector3)obj27;
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									object obj28 = obj12 / obj26;
									object obj29 = vector12 / obj25;
									obj12 = obj28 * vector;
									// not recovered: Unmanaged memory load: [A1DBBC]
									vector12 = (Vector3)(obj29 * 0);
								}
								Vector3[] array6 = _0024BAYYrB;
								if (_0024BAYYrB != null)
								{
									bool flag9 = vector14 < (object)array6.Length;
									object obj30 = !flag9;
									if (obj30 != null)
									{
										break;
									}
									Vector3[] array7 = _0024VkKKCF;
									if (_0024VkKKCF != null)
									{
										obj16 = array7.Length;
										bool flag10 = vector14 < (object)array7.Length;
										object obj31 = !flag10;
										if (obj31 != null)
										{
											break;
										}
										object obj32 = (object)_0024BAYYrB + obj15;
										object obj33 = (object)_0024VkKKCF + obj15;
										// not recovered: Unmanaged memory load: [v981 @ X8_v45-8]
										_ = 0;
										obj33 = obj32;
										Vector3[] array8 = _0024BAYYrB;
										if (_0024BAYYrB != null)
										{
											bool flag11 = vector14 < (object)array8.Length;
											object obj34 = !flag11;
											if (obj34 != null)
											{
												break;
											}
											object obj35 = obj4;
											object obj36 = (object)_0024BAYYrB + obj15;
											float num8 = num * weight;
											// not recovered: Unmanaged memory load: [v988 @ X9_v21+98]
											obj17 = 0;
											object obj37 = obj12 * obj38;
											num3 = (float)obj * (float)vector12;
											float num9 = num * num8;
											// not recovered: Unmanaged memory load: [v465 @ X9_v14+24]
											object obj39 = 0 * obj40;
											// not recovered: Unmanaged memory load: [v465 @ X9_v14+2C]
											float num10 = 0f * num9;
											// not recovered: Unmanaged memory load: [v977 @ X8_v47-8]
											obj14 = 0;
											object obj41 = obj37 + obj39;
											float num11 = num3 + num10;
											vector7 = (Vector3)obj36;
											// not recovered: Unmanaged memory load: [v977 @ X8_v47-8]
											num5 = 0f + (float)obj41;
											vector5 = (Vector3)(obj36 + num11);
											obj36 = vector5;
											flag3 = flag4;
											array4 = array3;
											vector16 = vector15;
											goto IL_1169;
										}
									}
								}
							}
						}
						else
						{
							array4 = _0024VkKKCF;
							Transform transform = base.transform;
							Vector3 vector18 = _0024DMBbwc((int)vector14);
							if ((object)transform != null)
							{
								vector16 = transform.TransformPoint(vector14);
								if (_0024VkKKCF != null)
								{
									bool flag12 = vector14 < (object)array4.Length;
									object obj42 = !flag12;
									if (obj42 != null)
									{
										break;
									}
									object obj43 = (object)_0024VkKKCF + obj15;
									_ = _0024YZbwio;
									obj43 = obj14;
									bool flag13 = vector14 < obj10;
									object obj44 = !flag13;
									if (obj44 != null)
									{
										break;
									}
									object obj45 = (object)array2 + obj15;
									_ = _0024YZbwio;
									obj45 = obj14;
									transform2 = transform;
									flag3 = false;
									vector5 = vector14;
									goto IL_1169;
								}
							}
						}
						goto IL_103a;
						IL_1169:
						array = _0024BAYYrB;
						if (_0024BAYYrB != null)
						{
							vector19 = vector14 + 1;
							object obj46 = obj15 + 12;
							obj10 = _0024BAYYrB + 24;
							obj11 = obj10;
							bool flag14 = vector19 < obj10;
							vector3 = vector7;
							num4 = num3;
							obj13 = obj12;
							obj6 = obj14;
							vector9 = vector8;
							vector11 = vector10;
							vector13 = vector12;
							obj8 = obj16;
							obj9 = obj17;
							vector6 = (Vector3)num5;
							array2 = _0024BAYYrB;
							flag4 = flag3;
							array3 = array4;
							obj15 = obj46;
							vector14 = vector19;
							vector15 = vector16;
							if (flag14)
							{
								continue;
							}
							goto IL_067b;
						}
						goto IL_103a;
					}
					break;
				}
				goto IL_067b;
			}
			goto IL_103a;
			IL_067b:
			if (_2)
			{
				array = _0024BAYYrB;
				vector5 = vector4;
				vector6 = _3;
			}
			object obj47 = 0;
			int num12 = (int)vector19;
			BeltChain beltChain = (BeltChain)vector16;
			float num13 = (float)vector5;
			while (array != null)
			{
				object obj48 = array.Length - 1;
				bool flag15 = (nint)obj48 < 1;
				int num14 = (int)num15;
				if (!flag15)
				{
					bool flag16 = flag17;
					int num16 = (int)num15;
					bool flag18 = flag19;
					Vector3[] array9 = array;
					int num17 = 0;
					int num18 = num12;
					BeltChain beltChain2 = beltChain;
					bool flag21;
					do
					{
						vector6 = (Vector3)_0024YZbwio;
						bool flag20 = !(_0024YZbwio > (float)num17);
						flag17 = flag16;
						num14 = num16;
						flag19 = flag18;
						array = array9;
						flag3 = (byte)num17 != 0;
						num12 = num18;
						beltChain = beltChain2;
						num13 = num17;
						if (flag20)
						{
							break;
						}
						num13 = spacing;
						num12 = num17 + 1;
						_0024RlqScA(num17, num12, spacing, _4: true, _2);
						array = _0024BAYYrB;
						if (_0024BAYYrB == null)
						{
							goto end_IL_12fa;
						}
						object obj49 = array.Length - 1;
						flag21 = num12 < (nint)obj49;
						flag17 = true;
						num14 = num12;
						flag19 = _2;
						flag3 = (byte)num12 != 0;
						beltChain = this;
						flag16 = true;
						num16 = num12;
						flag18 = _2;
						array9 = _0024BAYYrB;
						num17 = num12;
						num18 = num12;
						beltChain2 = this;
					}
					while (flag21);
				}
				object obj50 = array.Length - 2;
				bool flag22 = (nint)obj50 < 1;
				num15 = num14;
				if (!flag22)
				{
					bool flag23 = flag17;
					nint num19 = num14;
					bool flag24 = flag19;
					Vector3[] array10 = array;
					int num20 = 0;
					int num21 = num12;
					BeltChain beltChain3 = beltChain;
					bool flag26;
					do
					{
						vector6 = (Vector3)_0024YZbwio;
						bool flag25 = !(_0024YZbwio > (float)num20);
						flag17 = flag23;
						num15 = num19;
						flag19 = flag24;
						array = array10;
						flag3 = (byte)num20 != 0;
						num12 = num21;
						beltChain = beltChain3;
						num13 = num20;
						if (flag25)
						{
							break;
						}
						num12 = num20 + 2;
						num13 = spacing * 1.75f;
						_0024RlqScA(num20, num12, num13, _4: false, _2);
						array = _0024BAYYrB;
						if (_0024BAYYrB == null)
						{
							goto end_IL_12fa;
						}
						flag3 = (byte)(num12 - 1) != 0;
						object obj51 = array.Length - 2;
						flag26 = (flag3 ? 1 : 0) < (nint)obj51;
						flag17 = false;
						num15 = num12;
						flag19 = _2;
						beltChain = this;
						flag23 = false;
						num19 = num12;
						flag24 = _2;
						array10 = _0024BAYYrB;
						num20 = (flag3 ? 1 : 0);
						num21 = num12;
						beltChain3 = this;
					}
					while (flag26);
				}
				obj47++;
				if ((nint)obj47 != 14)
				{
					continue;
				}
				goto IL_09ba;
				continue;
				end_IL_12fa:
				break;
			}
			goto IL_103a;
			IL_09ba:
			bool flag27 = array.Length <= (_2 ? 1 : 0);
			Vector3 vector20 = (Vector3)_2;
			float num22 = (float)vector3;
			Vector3 vector21 = vector2;
			object obj52 = obj53;
			Vector3[] array11 = array;
			transform2 = (Transform)_2;
			bool flag28 = flag3;
			Vector3[] array12 = array4;
			float num23 = num4;
			object obj54 = obj13;
			object obj55 = obj6;
			Vector3 vector22 = vector9;
			Vector3 vector23 = vector13;
			vector19 = vector2;
			bool flag29 = flag2;
			object obj56 = obj9;
			vector16 = (Vector3)beltChain;
			vector5 = (Vector3)num13;
			Vector3 vector24 = vector6;
			if (!flag27)
			{
				while (true)
				{
					vector5 = (Vector3)_0024YZbwio;
					bool flag30 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_0024YZbwio) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector20);
					obj52 = obj53;
					array11 = array;
					transform2 = (Transform)vector20;
					flag28 = flag3;
					array12 = array4;
					vector3 = (Vector3)num22;
					num23 = num4;
					obj54 = obj13;
					obj55 = obj6;
					vector22 = vector9;
					vector11 = vector20;
					vector23 = vector13;
					vector19 = vector21;
					flag29 = flag2;
					obj56 = obj9;
					vector16 = (Vector3)beltChain;
					vector24 = vector6;
					if (flag30)
					{
						break;
					}
					Transform transform3 = base.transform;
					Vector3[] array13 = _0024BAYYrB;
					object obj58;
					if (_0024BAYYrB != null)
					{
						bool flag31 = vector20 < (object)array13.Length;
						object obj57 = !flag31;
						if (obj57 != null)
						{
							goto end_IL_138c;
						}
						if ((object)transform3 != null)
						{
							obj58 = _0024BAYYrB + vector21;
							// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
							Vector3 vector25 = transform3.InverseTransformPoint((Vector3)0);
							Vector3[] array14 = rest;
							if (rest != null)
							{
								obj9 = array14.Length;
								float num24 = _0024YZbwio;
								// not recovered: Unmanaged memory load: [A1DE5C]
								float num25 = num24 + 0f;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num25) > System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector20))
								{
									// not recovered: Unmanaged memory load: [v986 @ X8_v22-4]
									if (0f < boxTop)
									{
										// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
										if (0f > boxSide)
										{
											// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
											num22 = 0f - boxSide;
											float num26 = boxTop;
											// not recovered: Unmanaged memory load: [v986 @ X8_v22-4]
											num4 = num26 - 0f;
											float num27;
											if (num22 < num4)
											{
												// not recovered: Unmanaged memory load: [v986 @ X8_v22-4]
												num27 = 0f;
											}
											else
											{
												num27 = boxTop;
											}
											flag2 = !(num22 < num4);
											if (!flag2)
											{
												vector11 = (Vector3)boxSide;
											}
											else
											{
												// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
												vector11 = (Vector3)0;
											}
											obj52 = obj53;
											vector13 = (Vector3)num27;
											goto IL_134b;
										}
									}
								}
								// not recovered: Unmanaged memory load: [v986 @ X8_v22-4]
								if (0f < sideTop)
								{
									vector11 = (Vector3)side;
									// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
									object obj59 = 0 - side;
									bool flag32 = obj59 == null;
									obj53 = !flag32;
									// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
									bool flag33 = 0f > side;
									obj52 = obj53;
									// not recovered: Unmanaged memory load: [v986 @ X8_v22-4]
									vector13 = (Vector3)0;
									if (flag33)
									{
										goto IL_134b;
									}
								}
								obj52 = obj53;
								// not recovered: Unmanaged memory load: [v986 @ X8_v22-8]
								vector11 = (Vector3)0;
								// not recovered: Unmanaged memory load: [v986 @ X8_v22-4]
								vector13 = (Vector3)0;
								goto IL_134b;
							}
						}
					}
					goto IL_103a;
					IL_134b:
					// not recovered: Unmanaged memory load: [v474 @ X8_v23 (UnityEngine.Vector3[])+34]
					vector9 = (Vector3)0;
					array12 = _0024BAYYrB;
					Transform transform4 = base.transform;
					if ((object)transform4 != null)
					{
						// not recovered: Unmanaged memory load: [v474 @ X8_v23 (UnityEngine.Vector3[])+34]
						object obj60 = 0 - obj58;
						object obj61 = vector * obj60;
						obj6 = obj58 + obj61;
						vector16 = transform4.TransformPoint(vector11);
						if (_0024BAYYrB != null)
						{
							bool flag34 = vector20 < (object)array12.Length;
							object obj62 = !flag34;
							if (obj62 != null)
							{
								goto end_IL_138c;
							}
							object obj63 = _0024BAYYrB + vector21;
							obj63 = obj6;
							array = _0024BAYYrB;
							if (_0024BAYYrB != null)
							{
								transform2 = (Transform)(vector20 + 1);
								vector21 += 12;
								bool flag35 = (nint)transform2 < array.Length;
								obj53 = obj52;
								vector20 = (Vector3)transform2;
								flag3 = false;
								array4 = _0024BAYYrB;
								obj13 = obj58;
								beltChain = (BeltChain)vector16;
								vector6 = vector13;
								array11 = _0024BAYYrB;
								flag28 = false;
								vector3 = (Vector3)num22;
								num23 = num4;
								obj54 = obj58;
								obj55 = obj6;
								// not recovered: Unmanaged memory load: [v474 @ X8_v23 (UnityEngine.Vector3[])+34]
								vector22 = (Vector3)0;
								vector23 = vector13;
								vector19 = vector21;
								flag29 = flag2;
								obj56 = obj9;
								vector5 = vector11;
								vector24 = vector13;
								if (!flag35)
								{
									break;
								}
								continue;
							}
						}
					}
					goto IL_103a;
				}
			}
			obj5++;
			bool flag36 = (nint)obj5 != 3;
			obj53 = obj52;
			array = array11;
			flag3 = flag28;
			array4 = array12;
			num4 = num23;
			obj13 = obj54;
			obj6 = obj55;
			vector9 = vector22;
			vector13 = vector23;
			flag2 = flag29;
			obj9 = obj56;
			vector6 = vector24;
			if (!flag36)
			{
				return;
			}
			continue;
			IL_103a:
			NullReferenceException ex = new NullReferenceException();
			break;
			continue;
			end_IL_138c:
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A97")]
	[Address(RVA = "0x1953850", Offset = "0x194F850", Length = "0x1DC")]
	private void _0024RlqScA(int _1, int _2, float _3, bool _4, bool _5)
	{
		Vector3[] array = _0024BAYYrB;
		bool flag = array.Length < _2;
		object obj = !flag;
		object obj2 = array.Length - _2;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null)
		{
			bool flag3 = array.Length < _1;
			object obj5 = !flag3;
			object obj6 = array.Length - _1;
			bool flag4 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag4;
			if (obj8 == null)
			{
				object obj9 = array + 32;
				object obj10 = _2 * 12;
				object obj11 = obj9 + obj10;
				object obj12 = _1 * 12;
				object obj13 = obj9 + obj12;
				object obj14 = obj11 - obj13;
				// not recovered: Unmanaged memory load: [v109 @ X10_v3+8]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v219 @ X8_v5+8]
				object obj15 = num - 0;
				object obj16 = obj15 * obj15;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num2 = (float)obj16 - _3;
				bool flag5 = num2 < 0f;
				object obj17 = obj16 ^ _3;
				object obj18 = obj16 ^ num2;
				object obj19 = obj17 & obj18;
				bool flag6 = (nint)obj19 < 0;
				bool flag7 = flag5 == flag6;
				object obj20 = !flag7;
				// not recovered: Unmanaged memory load: [A1DF8C]
				if ((nint)obj16 < 0)
				{
					return;
				}
				object obj21 = obj20 | _4;
				object obj22 = obj21 & 1;
				if (obj22 == null)
				{
					return;
				}
				bool flag8 = _1 == 0;
				object obj23 = flag8 & _5;
				bool flag9 = obj23 == null;
				object obj24 = !flag9;
				object obj25 = ~obj24;
				double num3 = ((obj25 != null) ? 1.0 : 0.0);
				bool flag10 = _0024YZbwio < (float)_2;
				object obj26 = !flag10;
				float num4 = _0024YZbwio - (float)_2;
				bool flag11 = num4 == 0f;
				object obj27 = !flag11;
				object obj28 = obj26 & obj27;
				object obj29 = ~obj28;
				double num5 = ((obj29 != null) ? 0.0 : 1.0);
				double num6 = num3 + num5;
				bool flag12 = num6 < 0.0;
				object obj30 = !flag12;
				bool flag13 = num6 == 0.0;
				object obj31 = ~obj30;
				object obj32 = obj31 | flag13;
				if (obj32 != null)
				{
					return;
				}
				Vector3[] array2 = _0024BAYYrB;
				bool flag14 = array2.Length < _1;
				object obj33 = !flag14;
				object obj34 = array2.Length - _1;
				bool flag15 = obj34 == null;
				object obj35 = ~obj33;
				object obj36 = obj35 | flag15;
				if (obj36 == null)
				{
					float num7 = (float)obj16 - _3;
					object obj37 = _1 * 12;
					object obj38 = (object)array2 + obj37;
					float num8 = num7 / (float)obj16;
					float num9 = num8 / (float)num6;
					object obj40 = default;
					object obj39 = obj14 * obj40;
					float num10 = (float)obj15 * num9;
					object obj42 = default;
					object obj41 = obj39 * obj42;
					double num11 = num3 * (double)num10;
					// not recovered: Unmanaged memory load: [v382 @ X8_v16+20]
					object obj43 = obj41 + 0;
					double num12 = num11;
					// not recovered: Unmanaged memory load: [v382 @ X8_v16+28]
					double num13 = num12 + 0.0;
					Vector3[] array3 = _0024BAYYrB;
					bool flag16 = array3.Length < _2;
					object obj44 = !flag16;
					object obj45 = array3.Length - _2;
					bool flag17 = obj45 == null;
					object obj46 = ~obj44;
					object obj47 = obj46 | flag17;
					if (obj47 == null)
					{
						object obj49 = default;
						object obj48 = obj39 * obj49;
						double num14 = num5 * (double)num10;
						object obj50 = _2 * 12;
						object obj51 = (object)array3 + obj50;
						// not recovered: Unmanaged memory load: [v342 @ X8_v18+20]
						object obj52 = 0 - obj48;
						// not recovered: Unmanaged memory load: [v342 @ X8_v18+28]
						double num15 = 0.0 - num14;
						return;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A98")]
	[Address(RVA = "0x19534B8", Offset = "0x194F4B8", Length = "0x398")]
	private void _0024fqWWzO(bool _1, int _2)
	{
		double num7 = default;
		double num8 = default;
		double num9 = default;
		double num10;
		if (_1)
		{
			if (~(_0024vtSYgN ? 1u : 0u) == 0)
			{
				bool flag = _0024cjKeuv < 0f;
				double num = 0.0;
				if (!flag)
				{
					bool flag2 = !((double)_0024cjKeuv > 1.0);
					num = _0024cjKeuv;
					if (!flag2)
					{
						num = 1.0;
					}
				}
				double num2 = num + num;
				double num3 = num * 3.0;
				double num4 = num * num2;
				double num5 = num * num4;
				double num6 = num * num3;
				num7 = num6 - num5;
				num8 = 1.0 - num7;
				num9 = num8 * 0.0;
				num10 = num7 + num9;
			}
			else
			{
				num10 = 1.0;
			}
		}
		else
		{
			bool flag3 = (object)this == null;
			object obj = !flag3;
			num10 = 0.0;
			if (obj == null)
			{
				goto IL_05a5;
			}
		}
		Transform transform = base.transform;
		Vector3 forward = transform.forward;
		Transform[] array = _0024vbTdpk;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj2 = 0;
		int num11 = 0;
		double num12 = num7;
		Vector3 forward2 = default;
		Vector3 upwards = default;
		while (true)
		{
			if (num11 >= array.Length)
			{
				return;
			}
			bool flag5;
			if (num11 < _2)
			{
				float num13 = (float)num11 - _0024YZbwio;
				float num14 = num13;
				// not recovered: Unmanaged memory load: [A1DE3C]
				float num15 = num14 - 0f;
				bool flag4 = num15 < 0f;
				flag5 = flag4;
				// not recovered: Unmanaged memory load: [A1DE3C]
				num12 = 0.0;
			}
			else
			{
				flag5 = false;
			}
			bool flag6 = num11 < array.Length;
			object obj3 = !flag6;
			if (obj3 == null)
			{
				object obj4 = array + num11;
				// not recovered: Unmanaged memory load: [v367 @ X8_v5+20]
				GameObject gameObject = ((Component)0).gameObject;
				bool activeSelf = gameObject.activeSelf;
				if (flag5 != activeSelf)
				{
					Transform[] array2 = _0024vbTdpk;
					bool flag7 = num11 < array2.Length;
					object obj5 = !flag7;
					if (obj5 != null)
					{
						goto IL_05b1;
					}
					object obj6 = array2 + num11;
					// not recovered: Unmanaged memory load: [v369 @ X8_v15+20]
					GameObject gameObject2 = ((Component)0).gameObject;
					gameObject2.SetActive(flag5);
				}
				if (flag5)
				{
					Vector3 vector = _0024TQoILc(num11, (float)num10);
					int _3 = num11 - 1;
					Vector3 vector2 = _0024TQoILc(_3, (float)num10);
					int num16 = num11 + 1;
					Vector3 vector3 = _0024TQoILc(num16, (float)num10);
					float num17 = (float)num10 - (float)num10;
					double num18 = num12 - num12;
					double num19 = num8 - num8;
					float num20 = num17 * num17;
					double num21 = num18 * num18;
					float num22 = num20 + (float)num21;
					double num23 = num19 * num19;
					float num24 = (float)num23 + num22;
					float num25 = num24;
					// not recovered: Unmanaged memory load: [A1DE14]
					if (num25 < 0f)
					{
						Transform transform2 = base.transform;
						Vector3 up = transform2.up;
						// not recovered: Unmanaged memory load: [A1DE14]
						float num26 = 0f;
						// not recovered: Unmanaged memory load: [A1DE14]
						float num27 = num26 * 0f;
						double num28 = num23 * num23;
						float num29 = num27 + (float)num28;
						double num30 = num8 * num8;
						num24 = (float)num30 + num29;
						// not recovered: Unmanaged memory load: [A1DE14]
						num17 = 0f;
						num19 = num8;
						num18 = num23;
					}
					object obj7 = obj2;
					// not recovered: Unmanaged memory load: [v673 @ X8_v10+98]
					object obj8 = 0;
					bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num24) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
					float num31 = (float)num7;
					float num32 = (float)num9;
					float num33 = (float)num8;
					if (!flag8)
					{
						double num34 = num8 * num19;
						float num35 = (float)num9 * num17;
						double num36 = num7 * num18;
						float num37 = num35 + (float)num36;
						float num38 = (float)num34 + num37;
						float num39 = num38 / num24;
						float num40 = num17 * num39;
						float num41 = (float)num18 * num39;
						float num42 = (float)num19 * num39;
						num32 = (float)num9 - num40;
						num31 = (float)num7 - num41;
						num33 = (float)num8 - num42;
					}
					float num43 = num32 * num32;
					float num44 = num31 * num31;
					float num45 = num43 + num44;
					float num46 = num33 * num33;
					float num47 = num45 + num46;
					// not recovered: Unmanaged memory load: [A1DF14]
					if (num47 < 0f)
					{
						Transform transform3 = base.transform;
						Vector3 right = transform3.right;
					}
					Transform[] array3 = _0024vbTdpk;
					bool flag9 = num11 < array3.Length;
					object obj9 = !flag9;
					if (obj9 != null)
					{
						goto IL_05b1;
					}
					object obj10 = array3 + num11;
					Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
					// not recovered: Unmanaged memory load: [v373 @ X8_v13+20]
					((Transform)0).SetPositionAndRotation((Vector3)num10, (Quaternion)num32);
					upwards = (Vector3)num17;
					forward2 = (Vector3)num32;
					num11 = num16;
				}
				else
				{
					num11++;
				}
				array = _0024vbTdpk;
				bool flag10 = _0024vbTdpk == null;
				object obj11 = !flag10;
				if (obj11 == null)
				{
					break;
				}
				continue;
			}
			goto IL_05b1;
			IL_05b1:
			throw new IndexOutOfRangeException();
		}
		goto IL_05a5;
		IL_05a5:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A99")]
	[Address(RVA = "0x1953A2C", Offset = "0x194FA2C", Length = "0x11C")]
	private Vector3 _0024TQoILc(int _1, float _2)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			float num = _0024QbkQzW + (float)_1;
			Vector3 vector = _0024drLKsr(num);
			if ((object)transform != null)
			{
				Vector3 result = transform.TransformPoint((Vector3)num);
				if ((double)_2 < 1.0)
				{
					Vector3[] array = _0024BAYYrB;
					int num2 = (int)(_1 & 0x80000000L);
					bool flag = num2 == 0;
					object obj = !flag;
					if (obj == null)
					{
						if (_0024BAYYrB == null)
						{
							goto IL_021d;
						}
						int num3 = array.Length - 1;
						object obj2 = _1 - num3;
						bool flag2 = (nint)obj2 < 0;
						int num4 = _1 ^ num3;
						int num5 = _1 ^ obj2;
						int num6 = num4 & num5;
						bool flag3 = num6 < 0;
						bool flag4 = flag2 == flag3;
						object obj3 = !flag4;
						object obj4 = ~obj3;
						if (obj4 == null)
						{
							num3 = _1;
						}
						bool flag5 = num3 < array.Length;
						object obj5 = !flag5;
						if (obj5 != null)
						{
							goto IL_022b;
						}
					}
					else
					{
						if (_0024BAYYrB == null)
						{
							goto IL_021d;
						}
						if (array.Length == 1 || array.Length == 0)
						{
							goto IL_022b;
						}
					}
					if (!(_2 < 0f) && (double)_2 > 1.0)
					{
						goto IL_021d;
					}
				}
				return result;
			}
		}
		goto IL_021d;
		IL_021d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_022b;
		IL_022b:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Vector3)ex2;
	}

	[Token(Token = "0x6000A9A")]
	[Address(RVA = "0x1953B48", Offset = "0x194FB48", Length = "0x3C")]
	public BeltChain()
	{
		// not recovered: Unmanaged memory load: [A20FE0]
		hang = 0f;
		// not recovered: Unmanaged memory load: [A1D1C0]
		boxTop = 0f;
		drag = 1.6f;
		base._002Ector();
	}
}
