using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x20001E7")]
public class Minefield : MonoBehaviour
{
	[Token(Token = "0x4001436")]
	[FieldOffset(Offset = "0x20")]
	public int map;

	[Token(Token = "0x4001437")]
	[FieldOffset(Offset = "0x28")]
	public TextAsset layout;

	[Token(Token = "0x4001438")]
	[FieldOffset(Offset = "0x30")]
	public Mesh mine;

	[Token(Token = "0x4001439")]
	[FieldOffset(Offset = "0x38")]
	public Material look;

	[Token(Token = "0x400143A")]
	[FieldOffset(Offset = "0x40")]
	public float reach;

	[Token(Token = "0x400143B")]
	[FieldOffset(Offset = "0x44")]
	public float height;

	[Token(Token = "0x400143C")]
	[FieldOffset(Offset = "0x48")]
	public float clearRadius;

	[Token(Token = "0x400143D")]
	[FieldOffset(Offset = "0x4C")]
	public float rearm;

	[Token(Token = "0x400143E")]
	[FieldOffset(Offset = "0x50")]
	public float seeRange;

	[Token(Token = "0x400143F")]
	[FieldOffset(Offset = "0x54")]
	public float hitSize;

	[Token(Token = "0x4001440")]
	[FieldOffset(Offset = "0x58")]
	public float shotGap;

	[Token(Token = "0x4001441")]
	[FieldOffset(Offset = "0x5C")]
	public Vector2 edge;

	[Token(Token = "0x4001442")]
	private static Minefield _0024vdTxhp;

	[Token(Token = "0x4001443")]
	private const float _0024oIPnAh = 4f;

	[Token(Token = "0x4001444")]
	[FieldOffset(Offset = "0x68")]
	private readonly Dictionary<Vector2Int, List<int>> _0024wSDQhM;

	[Token(Token = "0x4001445")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<int> _0024EMrdZP;

	[Token(Token = "0x4001446")]
	[FieldOffset(Offset = "0x78")]
	private readonly Vector3[] _0024IAhaZB;

	[Token(Token = "0x4001447")]
	[FieldOffset(Offset = "0x80")]
	private Vector3[] _0024WEUCnR;

	[Token(Token = "0x4001448")]
	[FieldOffset(Offset = "0x88")]
	private Quaternion[] _0024cLcZJz;

	[Token(Token = "0x4001449")]
	[FieldOffset(Offset = "0x90")]
	private float[] _0024RNbxMr;

	[Token(Token = "0x400144A")]
	[FieldOffset(Offset = "0x98")]
	private float _0024MSTufi;

	[Token(Token = "0x400144B")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024dCORgi;

	[Token(Token = "0x400144C")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024ffILEJ;

	[Token(Token = "0x400144D")]
	[FieldOffset(Offset = "0xA8")]
	private readonly Queue<int> _0024AJlmtL;

	[Token(Token = "0x17000224")]
	private bool _0024ZMneaX
	{
		[Token(Token = "0x6000FFE")]
		[Address(RVA = "0x1A01974", Offset = "0x19FD974", Length = "0xD0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			object obj5;
			if ((bool)(UnityEngine.Object)obj3)
			{
				if (obj3 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+110]
				if ((nint)0 == 1)
				{
					// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+114]
					if ((nint)0 == map)
					{
						bool flag = TrainingGrounds._0024TuhcKq;
						obj5 = (flag ? 1 : 0) ^ 1;
						goto IL_00da;
					}
				}
			}
			obj5 = 0;
			goto IL_00da;
			IL_00da:
			return (byte)(obj5 & 1) != 0;
		}
	}

	[Token(Token = "0x6000FF6")]
	[Address(RVA = "0x1A00B6C", Offset = "0x19FCB6C", Length = "0x4E4")]
	private unsafe void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj = 0;
		List<Vector3> list = new List<Vector3>();
		string text = layout.text;
		string[] array = text.Split('\n');
		object obj2 = array.Length;
		bool flag = array.Length < 1;
		object obj3 = 0;
		StringSplitOptions stringSplitOptions = StringSplitOptions.None;
		if (flag)
		{
			goto IL_03d0;
		}
		// not recovered: Unmanaged memory load: [3CD75F8]
		object obj4 = 0;
		float num2 = default;
		float num = num2;
		float num4 = default;
		float num3 = num4;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		object obj5 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
			object obj6 = !flag2;
			if (obj6 != null)
			{
				break;
			}
			object obj7 = (object)array + obj5;
			// not recovered: Unmanaged memory load: [v332 @ X8_v33+20]
			string text2 = ((string)0).Trim();
			string[] array2 = text2.Split(' ');
			bool flag3 = array2.Length < 4;
			stringSplitOptions = StringSplitOptions.None;
			if (!flag3)
			{
				bool flag4 = array2[0] != (string)obj4;
				bool flag5 = !flag4;
				object obj8 = !flag5;
				stringSplitOptions = StringSplitOptions.None;
				if (obj8 == null)
				{
					float num5 = _0024Wnazqt(array2[1]);
					bool flag6 = array2.Length < 2;
					object obj9 = !flag6;
					object obj10 = array2.Length - 2;
					bool flag7 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag7;
					if (obj12 != null)
					{
						break;
					}
					float num6 = _0024Wnazqt(array2[2]);
					float num7 = _0024Wnazqt(array2[3]);
					Transform transform = base.transform;
					Vector3 vector3 = transform.TransformPoint((Vector3)num5);
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
					object obj14 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num8 = 0;
					// not recovered: Unmanaged memory load: [v334 @ X8_v40+18]
					bool flag8 = num8 < 0;
					object obj15 = !flag8;
					if (obj15 == null)
					{
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj16 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num9 = 0;
						// not recovered: Unmanaged memory load: [v334 @ X8_v40+18]
						bool flag9 = num9 < 0;
						object obj17 = !flag9;
						if (obj17 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj18 = (nint)0 * (nint)12;
						object obj19 = obj13 + obj18;
						num = num7;
						num3 = num6;
						vector = (Vector3)num5;
						stringSplitOptions = StringSplitOptions.None;
					}
					else
					{
						list.AddWithResize((Vector3)num5);
						num = num7;
						num3 = num6;
						vector = (Vector3)num5;
						stringSplitOptions = StringSplitOptions.None;
					}
				}
			}
			obj2 = array.Length;
			obj5++;
			bool flag10 = (nint)obj5 < array.Length;
			num2 = num;
			obj3 = 0;
			if (flag10)
			{
				continue;
			}
			goto IL_03d0;
		}
		goto IL_0884;
		IL_0884:
		throw new IndexOutOfRangeException();
		IL_03d0:
		Vector3[] array3 = list.ToArray();
		object obj20 = this + 128;
		obj20 = array3;
		// not recovered: Method not found @1833880
		object obj21 = obj20;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj22 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj23 = this + 144;
		object obj24 = default;
		obj23 = obj24;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v350 @ X21_v9-10]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [3CD4D30]
		object obj26 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj27 = this + 136;
		int num10 = default;
		obj27 = num10;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v348 @ X21_v11-8]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [3CD75E8]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [3CD57B0]
		object obj30 = 0;
		object obj31 = 1135869952;
		object obj32 = 1117388800;
		object obj33 = 0;
		object obj34 = 0;
		int num11 = num10;
		int num12 = 0;
		Vector3 euler = default;
		List<int> list2 = default;
		while (true)
		{
			int num13 = num12;
			// not recovered: Unmanaged memory load: [v692 @ X8_v13+18]
			if ((nint)num13 >= (nint)0)
			{
				return;
			}
			object obj35 = obj27;
			object obj36 = num12 * obj32;
			// not recovered: Method not found @3AE3EA0
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj37 = obj36 * 0;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			int num14 = num12;
			// not recovered: Unmanaged memory load: [v171 @ X23_v7+18]
			bool flag11 = (nint)num14 < (nint)0;
			object obj38 = !flag11;
			if (obj38 != null)
			{
				break;
			}
			object obj39 = obj35 + obj33;
			object obj40 = obj20;
			int num15 = num12;
			// not recovered: Unmanaged memory load: [v340 @ X8_v17+18]
			bool flag12 = (nint)num15 < (nint)0;
			object obj41 = !flag12;
			if (obj41 != null)
			{
				break;
			}
			object obj42 = obj40 + obj34;
			// not recovered: Unmanaged memory load: [v706 @ X8_v18+28]
			num2 = 0f;
			// not recovered: Unmanaged memory load: [v706 @ X8_v18+20]
			Vector2Int vector2Int = _0024FUElYF((Vector3)0);
			obj3 = obj29;
			bool flag13 = ((Dictionary<Vector2Int, System.__Canon>)(object)_0024wSDQhM).TryGetValue(vector2Int, out System.__Canon value);
			bool flag14 = !flag13;
			object obj43 = !flag14;
			System.__Canon _Canon = (System.__Canon)(&value);
			Vector2Int vector2Int2 = vector2Int;
			if (obj43 == null)
			{
				// not recovered: Unmanaged memory load: [3CD5B00]
				object obj44 = 0;
				list2 = new List<int>();
				// not recovered: Unmanaged memory load: [3CD75F0]
				object obj45 = 0;
				obj3 = obj45;
				((Dictionary<Vector2Int, System.__Canon>)(object)_0024wSDQhM)[vector2Int] = (System.__Canon)(object)list2;
				value = (System.__Canon)(object)list2;
				obj31 = 1135869952;
				obj32 = 1117388800;
				_Canon = (System.__Canon)(object)list2;
				vector2Int2 = vector2Int;
			}
			// not recovered: Unmanaged memory load: [v309 @ X0_v35 (System.Collections.Generic.List`1<System.Int32>)+10]
			object obj46 = 0;
			object obj47 = obj30;
			// not recovered: Unmanaged memory load: [v309 @ X0_v35 (System.Collections.Generic.List`1<System.Int32>)+1C]
			object obj48 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v309 @ X0_v35 (System.Collections.Generic.List`1<System.Int32>)+18]
			nint num16 = 0;
			// not recovered: Unmanaged memory load: [v343 @ X8_v21+18]
			bool flag15 = num16 < 0;
			object obj49 = !flag15;
			if (obj49 == null)
			{
				// not recovered: Unmanaged memory load: [v309 @ X0_v35 (System.Collections.Generic.List`1<System.Int32>)+18]
				object obj50 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v309 @ X0_v35 (System.Collections.Generic.List`1<System.Int32>)+18]
				nint num17 = 0;
				// not recovered: Unmanaged memory load: [v343 @ X8_v21+18]
				bool flag16 = num17 < 0;
				object obj51 = !flag16;
				if (obj51 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v309 @ X0_v35 (System.Collections.Generic.List`1<System.Int32>)+18]
				object obj52 = obj46 + 0;
				stringSplitOptions = (StringSplitOptions)_Canon;
				num11 = (int)vector2Int2;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v121 @ X9_v12+38]
				object obj53 = 0;
				// not recovered: Unmanaged memory load: [v746 @ X8_v24+58]
				stringSplitOptions = StringSplitOptions.None;
				list2.AddWithResize(num12);
				num11 = num12;
			}
			obj28 = obj20;
			num12++;
			obj33 += 16;
			obj34 += 12;
			bool flag17 = obj20 == null;
			object obj54 = !flag17;
			euler = (Vector3)0;
			List<int> list3 = list2;
			if (obj54 == null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_0884;
	}

	[Token(Token = "0x6000FF7")]
	[Address(RVA = "0x1A01140", Offset = "0x19FD140", Length = "0x58")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD7608]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0x1A01198", Offset = "0x19FD198", Length = "0xB8")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD7608]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 == this)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v60 @ X8_v6+98]
			object obj5 = 0;
			obj5 = 0;
			object obj6 = obj;
			// not recovered: Method not found @1833880
		}
		_0024AJlmtL.Clear();
	}

	[Token(Token = "0x6000FF9")]
	[Address(RVA = "0x1A01050", Offset = "0x19FD050", Length = "0x40")]
	private static float _0024Wnazqt(string _1)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return float.Parse(_1, invariantCulture);
	}

	[Token(Token = "0x6000FFA")]
	[Address(RVA = "0x1A01090", Offset = "0x19FD090", Length = "0xB0")]
	private static Vector2Int _0024FUElYF(Vector3 _1)
	{
		object obj = default;
		double num = (double)obj * 0.25;
		double num2 = (double)_1 * 0.25;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		return (Vector2Int)(num2 | num);
	}

	[Token(Token = "0x6000FFB")]
	[Address(RVA = "0x1A01250", Offset = "0x19FD250", Length = "0x350")]
	private unsafe void _0024HSwDkG(Vector3 _1, float _2, List<int> _3)
	{
		bool flag = _3 == null;
		Vector2Int vector2Int = (Vector2Int)_3;
		Vector3 vector = _1;
		float num;
		object obj4;
		List<int>.Enumerator enumerator;
		System.__Canon value;
		int num3 = default;
		nint num4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+1C]
			object obj = (nint)0 + (nint)1;
			_ = 0;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			Vector2Int vector2Int2 = _0024FUElYF(_1);
			object obj2 = 0 - _1;
			if (_1 < obj2)
			{
				return;
			}
			num = _2 * _2;
			// not recovered: Unmanaged memory load: [3CD75E8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD57B0]
			obj4 = 0;
			enumerator = (List<int>.Enumerator)0;
			List<int> list = _3;
			object obj5 = obj2;
			vector = _1;
			while (true)
			{
				object obj6 = obj5 + vector2Int2;
				vector2Int = (Vector2Int)list;
				object obj7 = obj2;
				int num2;
				while (_0024wSDQhM != null)
				{
					object obj8 = vector2Int2 + obj7;
					object obj9 = obj8 & -4294967296L;
					vector2Int = (Vector2Int)(obj9 | obj6);
					bool flag2 = ((Dictionary<Vector2Int, System.__Canon>)(object)_0024wSDQhM).TryGetValue(vector2Int, out value);
					bool flag3 = !flag2;
					num2 = num3;
					list = (List<int>)vector2Int;
					num4 = (nint)(&value);
					if (!flag3)
					{
						goto IL_013f;
					}
					obj7++;
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref _1);
					num3 = num2;
					vector2Int = (Vector2Int)list;
					if (flag4)
					{
						continue;
					}
					goto IL_04d3;
				}
				break;
				IL_04d3:
				obj5++;
				bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref _1);
				num3 = num2;
				if (!flag5)
				{
					return;
				}
			}
		}
		goto IL_050d;
		IL_050d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_051b;
		IL_0487:
		NullReferenceException ex2 = new NullReferenceException();
		NullReferenceException ex3 = (NullReferenceException)(&enumerator);
		vector2Int = (Vector2Int)num3;
		OutOfMemoryException ex4 = (OutOfMemoryException)(object)ex2;
		goto IL_05b5;
		IL_051b:
		// not recovered: Method not found @186C100
		ex4 = new OutOfMemoryException();
		goto IL_05b5;
		IL_05b5:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_04ad:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		ex3 = (NullReferenceException)(&enumerator);
		vector2Int = (Vector2Int)num3;
		ex4 = (OutOfMemoryException)(object)ex5;
		goto IL_05b5;
		IL_043a:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		ex3 = (NullReferenceException)(&enumerator);
		vector2Int = (Vector2Int)num3;
		ex4 = (OutOfMemoryException)(object)ex6;
		goto IL_05b5;
		IL_0460:
		NullReferenceException ex7 = new NullReferenceException();
		ex3 = (NullReferenceException)(&enumerator);
		vector2Int = (Vector2Int)0;
		ex4 = (OutOfMemoryException)(object)ex7;
		goto IL_05b5;
		IL_013f:
		bool flag6 = value == null;
		num4 = (nint)(&value);
		if (flag6)
		{
			goto IL_050d;
		}
		List<int>.Enumerator enumerator2 = ((List<int>)(object)value).GetEnumerator();
		num4 = (nint)(&value);
		List<int>.Enumerator enumerator3 = default;
		vector = (Vector3)enumerator3;
		object obj15 = default;
		while (enumerator.MoveNext())
		{
			Vector3[] array = _0024WEUCnR;
			if (_0024WEUCnR == null)
			{
				goto IL_0460;
			}
			bool flag7 = num3 < array.Length;
			object obj10 = !flag7;
			if (obj10 != null)
			{
				goto IL_043a;
			}
			object obj11 = num3 * 12;
			object obj12 = (object)_0024WEUCnR + obj11;
			// not recovered: Unmanaged memory load: [v586 @ X8_v23+20]
			object obj13 = 0 - _1;
			// not recovered: Unmanaged memory load: [v586 @ X8_v23+28]
			object obj14 = 0 - obj15;
			object obj16 = obj13 * obj13;
			object obj17 = obj14 * obj14;
			vector = (Vector3)(obj16 + obj17);
			if (vector >= (object)num)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+10]
			object obj18 = 0;
			object obj19 = obj4;
			// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+1C]
			object obj20 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+10]
			if ((nint)0 == 0)
			{
				goto IL_0487;
			}
			// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+18]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v358 @ X8_v24+18]
			bool flag8 = num5 < 0;
			object obj21 = !flag8;
			if (obj21 == null)
			{
				// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+18]
				object obj22 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+18]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [v358 @ X8_v24+18]
				bool flag9 = num6 < 0;
				object obj23 = !flag9;
				if (obj23 == null)
				{
					// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+10]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [_3 @ X1 (System.Collections.Generic.List`1<System.Int32>)+18]
					object obj24 = num7 + 0;
					continue;
				}
				goto IL_04ad;
			}
			// not recovered: Unmanaged memory load: [v345 @ X9_v12+38]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v588 @ X8_v25+58]
			num4 = 0;
			_3.AddWithResize(num3);
		}
		// not recovered: Method not found @277284C
		ex3 = (NullReferenceException)(&enumerator);
		vector2Int = (Vector2Int)0;
		ex = (NullReferenceException)(&enumerator);
		goto IL_051b;
	}

	[Token(Token = "0x6000FFC")]
	[Address(RVA = "0x1A015A0", Offset = "0x19FD5A0", Length = "0x10")]
	private static float _0024qisBXB(Vector3 _1)
	{
		object obj = _1 * _1;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		return (float)obj + (float)obj2;
	}

	[Token(Token = "0x6000FFD")]
	[Address(RVA = "0x1A015B0", Offset = "0x19FD5B0", Length = "0x3C4")]
	private unsafe void Update()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
		object obj3 = 0;
		List<int>.Enumerator enumerator;
		object obj7 = default;
		object obj8 = default;
		NullReferenceException ex = default;
		object obj14;
		NullReferenceException ex4;
		List<int> list;
		if ((bool)(UnityEngine.Object)obj3 && _0024ZMneaX)
		{
			_0024tKdqxd();
			float time = Time.time;
			double num = _0024MSTufi;
			bool flag = time < _0024MSTufi;
			list = null;
			if (!flag)
			{
				float time2 = Time.time;
				Vector3 vector = (Vector3)((double)time2 + 0.25);
				_0024MSTufi = (float)vector;
				Camera main = Camera.main;
				bool flag2 = main;
				bool flag3 = !flag2;
				num = 0.25;
				time = (float)vector;
				list = null;
				if (!flag3)
				{
					bool flag4 = (object)main == null;
					enumerator = (List<int>.Enumerator)0;
					num = 0.25;
					time = (float)vector;
					list = null;
					if (flag4)
					{
						goto IL_05d1;
					}
					Transform _ = main.transform;
					Vector3 vector2 = Drones._0024ToTwhx(_);
					float num2 = seeRange;
					list = _0024EMrdZP;
					_0024HSwDkG(vector, seeRange, _0024EMrdZP);
					num = 0.25;
					time = (float)vector;
				}
			}
			bool flag5 = _0024EMrdZP == null;
			enumerator = (List<int>.Enumerator)0;
			if (!flag5)
			{
				List<int>.Enumerator enumerator2 = _0024EMrdZP.GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = 0;
				List<int>.Enumerator enumerator4 = default;
				List<int>.Enumerator enumerator3 = enumerator4;
				double num3 = default;
				Vector3 pos = default;
				Quaternion q = default;
				Vector3 s = default;
				List<int>.Enumerator enumerator5 = default;
				List<int>.Enumerator enumerator6 = default;
				while (enumerator.MoveNext())
				{
					time = Time.time;
					float[] array = _0024RNbxMr;
					if (_0024RNbxMr != null)
					{
						bool flag6 = num3 < (double)array.Length;
						object obj6 = !flag6;
						if (obj6 == null)
						{
							double num4 = (double)_0024RNbxMr + num3;
							// not recovered: Unmanaged memory load: [v726 @ X8_v25 (System.Double)+20]
							num = 0.0;
							float num5 = time;
							// not recovered: Unmanaged memory load: [v726 @ X8_v25 (System.Double)+20]
							bool flag7 = num5 < 0f;
							enumerator3 = (List<int>.Enumerator)time;
							if (flag7)
							{
								continue;
							}
							Vector3[] array2 = _0024WEUCnR;
							bool flag8 = _0024WEUCnR == null;
							obj7 = 0;
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator);
							enumerator = enumerator4;
							list = null;
							if (flag8)
							{
								goto IL_060a;
							}
							bool flag9 = num3 < (double)array2.Length;
							object obj9 = !flag9;
							obj7 = 0;
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator);
							enumerator = enumerator4;
							list = null;
							if (obj9 != null)
							{
								goto IL_05fc;
							}
							Quaternion[] array3 = _0024cLcZJz;
							bool flag10 = _0024cLcZJz == null;
							obj7 = 0;
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator);
							enumerator = enumerator4;
							list = null;
							if (flag10)
							{
								goto IL_05ee;
							}
							object obj10 = array3.Length;
							bool flag11 = num3 < (double)array3.Length;
							object obj11 = !flag11;
							obj7 = 0;
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator);
							enumerator = enumerator4;
							list = null;
							if (obj11 == null)
							{
								double num6 = (double)_0024cLcZJz + num3;
								object obj12 = obj4;
								double num7 = num3 * 12.0;
								double num8 = (double)_0024WEUCnR + num7;
								// not recovered: Unmanaged memory load: [v823 @ X10_v10+98]
								obj10 = 0;
								// not recovered: Unmanaged memory load: [v283 @ X10_v1+C]
								float num2 = 0f;
								Matrix4x4 matrix4x = Matrix4x4.Internal_TRS(in pos, in q, in s);
								bool flag12 = obj5 == null;
								object obj13 = !flag12;
								if (obj13 == null)
								{
									obj5 = 1;
								}
								Graphics.DrawMesh(mine, (Matrix4x4)(&enumerator5), look, 0);
								s = (Vector3)num2;
								// not recovered: Unmanaged memory load: [v825 @ X8_v27 (System.Double)+20]
								pos = (Vector3)0;
								// not recovered: Unmanaged memory load: [v703 @ X9_v16 (System.Double)+20]
								q = (Quaternion)0;
								num = num3;
								enumerator3 = enumerator6;
								continue;
							}
							goto IL_0618;
						}
						IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
					}
					NullReferenceException ex3 = new NullReferenceException();
					obj7 = 0;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					list = null;
					goto IL_05d1;
				}
				// not recovered: Method not found @277284C
				obj7 = 0;
				obj8 = 0;
				ex = (NullReferenceException)(&enumerator);
				enumerator = enumerator4;
				time = (float)enumerator3;
				list = null;
				ex4 = (NullReferenceException)(&enumerator);
				obj14 = 7;
				goto IL_07dd;
			}
		}
		else
		{
			bool flag13 = _0024AJlmtL == null;
			enumerator = (List<int>.Enumerator)0;
			list = null;
			if (!flag13)
			{
				_0024AJlmtL.Clear();
				return;
			}
		}
		goto IL_05d1;
		IL_05fc:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		goto IL_060a;
		IL_05d1:
		ex4 = new NullReferenceException();
		goto IL_05df;
		IL_07ba:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_060a:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0618;
		IL_05ee:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_05fc;
		IL_07dd:
		bool flag14 = obj7 == null;
		object obj15 = !flag14;
		if (obj15 == null)
		{
			if ((nint)obj14 != 7)
			{
				bool flag15 = obj14 == null;
				object obj16 = !flag15;
				if (obj16 != null)
				{
					return;
				}
			}
			_0024kCEXek((Player)obj3);
			return;
		}
		goto IL_05df;
		IL_0618:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		object obj17;
		IndexOutOfRangeException ex9;
		if ((nint)list == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
			obj17 = obj8;
		}
		else
		{
			bool flag16 = (nint)list != 1;
			ex9 = ex8;
			if (flag16)
			{
				goto IL_07ba;
			}
			// not recovered: Method not found @3AE3D70
			object obj18 = default;
			obj17 = obj18;
			// not recovered: Method not found @3AE3D80
			obj8 = obj18;
		}
		// not recovered: Method not found @277284C
		bool flag17 = obj17 == null;
		object obj19 = !flag17;
		if (obj19 == null)
		{
			list = null;
			ex4 = ex;
			obj14 = 0;
			goto IL_07dd;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		ex9 = (IndexOutOfRangeException)(object)ex10;
		list = null;
		goto IL_07ba;
		IL_05df:
		// not recovered: Method not found @186C100
		goto IL_05ee;
	}

	[Token(Token = "0x6000FFF")]
	[Address(RVA = "0x1A021E0", Offset = "0x19FE1E0", Length = "0x120")]
	public static void _0024FeUxZd(Vector3 _1, Vector3 _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD7608]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X8_v3+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
			object obj5 = 0;
			if (((Minefield)obj5)._0024ZMneaX)
			{
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v144 @ X8_v9+98]
				object obj7 = 0;
				float _4 = _3 + 0.25f;
				((Minefield)obj7)._0024xdazwC(_1, _2, _4);
			}
		}
	}

	[Token(Token = "0x6001000")]
	[Address(RVA = "0x1A02300", Offset = "0x19FE300", Length = "0x220")]
	private void _0024xdazwC(Vector3 _1, Vector3 _2, float _3)
	{
		Vector3[] array = _0024WEUCnR;
		bool flag = _0024WEUCnR == null;
		Vector3 vector = _2;
		float num2 = default;
		float num = num2;
		Vector3 vector2 = default;
		float num3 = (float)vector2;
		int num4 = 66646016;
		if (!flag)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj3 = default;
			object obj2 = obj3;
			object obj5 = default;
			object obj4 = obj5;
			float num6 = default;
			float num5 = num6;
			float num8 = default;
			float num7 = num8;
			Vector3 vector3 = _2;
			float num9 = num2;
			int num10 = 0;
			object obj6 = 0;
			object obj8 = default;
			object obj7 = obj8;
			Vector3 vector5 = default;
			Vector3 vector4 = vector5;
			Vector3 vector6 = vector2;
			Vector3[] array2 = _0024WEUCnR;
			int num11 = -1;
			float num12 = _3;
			object obj15 = default;
			object obj21 = default;
			object obj22 = default;
			while (true)
			{
				object obj9 = array2.Length;
				float num13 = (float)num10 - (float)array2.Length;
				bool flag2 = num13 < 0f;
				bool flag3 = num13 == 0f;
				int num14 = num10 ^ array2.Length;
				int num15 = num10 ^ num13;
				int num16 = num14 & num15;
				bool flag4 = num16 < 0;
				bool flag5 = num10 >= array2.Length;
				obj3 = obj2;
				obj5 = obj4;
				num6 = num5;
				num8 = num7;
				vector = vector3;
				num = num9;
				int num17 = num10;
				object obj10 = obj6;
				vector5 = vector4;
				num3 = (float)vector6;
				array = array2;
				num4 = num11;
				if (!flag5)
				{
					bool flag6 = num10 < array2.Length;
					object obj11 = !flag6;
					if (obj11 == null)
					{
						object obj12 = obj;
						object obj13 = (object)array2 + obj6;
						// not recovered: Unmanaged memory load: [v299 @ X9_v9+98]
						obj9 = 0;
						// not recovered: Unmanaged memory load: [v188 @ X9_v1+18]
						object obj14 = 0 * obj15;
						// not recovered: Unmanaged memory load: [v188 @ X9_v1+20]
						nint num18 = 0;
						// not recovered: Unmanaged memory load: [A1E014]
						object obj16 = num18 * 0;
						// not recovered: Unmanaged memory load: [v300 @ X8_v10+20]
						object obj17 = 0 + obj14;
						// not recovered: Unmanaged memory load: [v300 @ X8_v10+28]
						object obj18 = 0 + obj16;
						vector = obj17 - vector6;
						num8 = (float)obj18 - num2;
						object obj19 = _2 * vector;
						object obj20 = obj21 * obj22;
						num = (float)obj19 + (float)obj20;
						vector5 = (Vector3)(obj7 * num8);
						num6 = (float)vector5 + num;
						bool flag7 = num6 < 0f;
						num15 = num6 ^ num6;
						num16 = num6 & num15;
						object obj23 = !flag7;
						obj5 = ~obj23;
						if (obj5 == null)
						{
							num13 = num6 - num12;
							flag2 = num13 < 0f;
							flag3 = num13 == 0f;
							num14 = num6 ^ num12;
							num15 = num6 ^ num13;
							num16 = num14 & num15;
							flag4 = num16 < 0;
						}
						else
						{
							flag4 = false;
							num14 = (int)num6;
							flag3 = false;
							flag2 = false;
							num13 = num6;
						}
						bool flag8 = flag2 == flag4;
						obj3 = !flag3;
						flag5 = (byte)((flag8 & obj3) ? 1 : 0) != 0;
						vector3 = vector;
						num3 = (float)vector6;
						if (!flag5)
						{
							num3 = Time.time;
							array = (Vector3[])(object)_0024RNbxMr;
							bool flag9 = _0024RNbxMr == null;
							num17 = num10;
							obj10 = obj6;
							num4 = num11;
							if (flag9)
							{
								break;
							}
							obj9 = array.Length;
							bool flag10 = num10 < array.Length;
							object obj24 = !flag10;
							if (obj24 != null)
							{
								goto IL_05b3;
							}
							object obj25 = _0024RNbxMr + num10;
							float num19 = num3;
							// not recovered: Unmanaged memory load: [v453 @ X8_v14+20]
							num13 = num19 - 0f;
							float num20 = num3;
							// not recovered: Unmanaged memory load: [v453 @ X8_v14+20]
							flag2 = num20 < 0f;
							flag3 = num13 == 0f;
							float num21 = num3;
							// not recovered: Unmanaged memory load: [v453 @ X8_v14+20]
							num14 = num21 ^ 0;
							num15 = num3 ^ num13;
							num16 = num14 & num15;
							flag4 = num16 < 0;
							vector3 = vector;
							obj7 = obj8;
							vector5 = vector;
							num3 = (float)vector2;
							if (!flag2)
							{
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								float num22 = num8 * num8;
								float num23 = num + num22;
								float num24 = num6 * num6;
								num = hitSize;
								vector3 = (Vector3)(num23 - num24);
								vector5 = (Vector3)(hitSize * hitSize);
								num13 = (float)vector3 - (float)vector5;
								flag2 = num13 < 0f;
								flag3 = num13 == 0f;
								num14 = vector3 ^ vector5;
								num15 = vector3 ^ num13;
								num16 = num14 & num15;
								flag4 = num16 < 0;
								obj3 = !flag3;
								flag5 = vector3 > vector5;
								obj7 = obj8;
								num3 = (float)vector2;
								if (!flag5)
								{
									obj7 = obj8;
									num3 = (float)vector2;
									num11 = num10;
									num12 = num6;
								}
							}
						}
						array = _0024WEUCnR;
						num17 = num10 + 1;
						obj10 = obj6 + 12;
						bool flag11 = _0024WEUCnR == null;
						object obj26 = !flag11;
						vector = vector3;
						num4 = num11;
						obj2 = obj3;
						obj4 = obj5;
						num5 = num6;
						num7 = num8;
						num9 = num;
						num10 = num17;
						obj6 = obj10;
						vector4 = vector5;
						vector6 = (Vector3)num3;
						array2 = _0024WEUCnR;
						if (obj26 == null)
						{
							break;
						}
						continue;
					}
					goto IL_05b3;
				}
				int num25 = (int)(num4 & 0x80000000L);
				bool flag12 = num25 == 0;
				object obj27 = !flag12;
				if (obj27 != null)
				{
					return;
				}
				if (_0024AJlmtL == null)
				{
					break;
				}
				if (!_0024AJlmtL.Contains(num4))
				{
					if (_0024AJlmtL == null)
					{
						break;
					}
					_0024AJlmtL.Enqueue(num4);
				}
				return;
				IL_05b3:
				throw new IndexOutOfRangeException();
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001001")]
	[Address(RVA = "0x1A01A44", Offset = "0x19FDA44", Length = "0x22C")]
	private void _0024tKdqxd()
	{
		Queue<int> queue = _0024AJlmtL;
		if (_0024AJlmtL != null)
		{
			// not recovered: Unmanaged memory load: [v41 @ X8_v3 (System.Collections.Generic.Queue`1<System.Int32>)+20]
			if ((nint)0 == 0)
			{
				return;
			}
			float time = Time.time;
			if (time < _0024ffILEJ)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD5418]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v252 @ X9_v4+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3)
			{
				return;
			}
			if (_0024AJlmtL != null)
			{
				int num = _0024AJlmtL.Dequeue();
				float time2 = Time.time;
				float[] array = _0024RNbxMr;
				if (_0024RNbxMr != null)
				{
					bool flag = num < array.Length;
					object obj4 = !flag;
					if (obj4 != null)
					{
						goto IL_028d;
					}
					object obj5 = _0024RNbxMr + num;
					// not recovered: Unmanaged memory load: [v157 @ X8_v16+20]
					if (time2 < 0f)
					{
						return;
					}
					float time3 = Time.time;
					float num2 = (_0024ffILEJ = time3 + shotGap);
					// not recovered: Unmanaged memory load: [3CD7618]
					object _ = 0;
					WarNet._0024eQZcph((string)_);
					Vector3[] array2 = _0024WEUCnR;
					if (_0024WEUCnR != null)
					{
						bool flag2 = num < array2.Length;
						object obj6 = !flag2;
						if (obj6 != null)
						{
							goto IL_028d;
						}
						object obj7 = obj;
						// not recovered: Unmanaged memory load: [v287 @ X9_v8+98]
						object obj8 = 0;
						if (obj8 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj9 = 0;
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							object obj10 = obj9;
							object obj11 = num * 12;
							object obj12 = (object)_0024WEUCnR + obj11;
							// not recovered: Unmanaged memory load: [v294 @ X9_v12+98]
							object obj13 = 0;
							// not recovered: Unmanaged memory load: [v213 @ X9_v13+18]
							float num3 = 0f * num2;
							// not recovered: Unmanaged memory load: [v235 @ X8_v25+20]
							Vector3 _2 = (Vector3)(0 + num3);
							((Grenades)obj8)._0024mrOedJ(_2);
							WarNet._0024eQZcph(null);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_028d;
		IL_028d:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001002")]
	[Address(RVA = "0x1A01C70", Offset = "0x19FDC70", Length = "0x570")]
	private unsafe void _0024kCEXek(Player _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v82 @ X0_v6+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v108 @ X0_v10+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v110 @ X8_v11+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 != null || !(UnityEngine.Object)obj4)
		{
			return;
		}
		bool flag2 = obj4 == null;
		object obj10 = 0;
		float num = default;
		float num2 = default;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [v87 @ X21_v3 (UnityEngine.Object)+E0]
			bool flag3 = (nint)0 == 0;
			object obj11 = !flag3;
			if (obj11 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD5540]
			object obj12 = 0;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [v214 @ X0_v50+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v651 @ X8_v33+14]
			bool flag4 = (nint)0 == 0;
			object obj15 = !flag4;
			if (obj15 != null)
			{
				return;
			}
			bool flag5 = TeleportFade._0024ZMneaX;
			bool flag6 = !flag5;
			object obj16 = !flag6;
			if (obj16 != null)
			{
				return;
			}
			num = Time.time;
			num2 = _0024dCORgi;
			if (num < _0024dCORgi)
			{
				return;
			}
			bool flag7 = (object)_1 == null;
			obj10 = 0;
			if (!flag7)
			{
				bool flag8 = (object)_1.leftHandFollower == null;
				obj10 = 0;
				if (!flag8)
				{
					Vector3[] array = _0024IAhaZB;
					Vector3 position = _1.leftHandFollower.position;
					bool flag9 = _0024IAhaZB == null;
					obj10 = 0;
					if (!flag9)
					{
						bool flag10 = array.Length == 0;
						obj10 = 0;
						if (flag10)
						{
							goto IL_0c64;
						}
						_ = _0024dCORgi;
						bool flag11 = (object)_1.rightHandFollower == null;
						obj10 = 0;
						if (!flag11)
						{
							Vector3[] array2 = _0024IAhaZB;
							Vector3 position2 = _1.rightHandFollower.position;
							bool flag12 = _0024IAhaZB == null;
							obj10 = 0;
							if (!flag12)
							{
								object obj17 = array2.Length & 0xFFFFFFFEL;
								bool flag13 = obj17 == null;
								obj10 = 0;
								if (flag13)
								{
									goto IL_0c64;
								}
								_ = _0024dCORgi;
								bool flag14 = (object)_1.headCollider == null;
								obj10 = 0;
								if (!flag14)
								{
									Vector3[] array3 = _0024IAhaZB;
									Transform transform = _1.headCollider.transform;
									bool flag15 = (object)transform == null;
									obj10 = 0;
									if (!flag15)
									{
										Vector3 position3 = transform.position;
										bool flag16 = _0024IAhaZB == null;
										obj10 = 0;
										if (!flag16)
										{
											bool flag17 = array3.Length < 2;
											object obj18 = !flag17;
											object obj19 = array3.Length - 2;
											bool flag18 = obj19 == null;
											object obj20 = ~obj18;
											object obj21 = obj20 | flag18;
											obj10 = 0;
											if (obj21 != null)
											{
												goto IL_0c64;
											}
											// not recovered: Unmanaged memory load: [3CD4870]
											object obj22 = 0;
											// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
											object obj23 = obj22;
											// not recovered: Unmanaged memory load: [A1DC98]
											float num3 = 0f;
											// not recovered: Unmanaged memory load: [v891 @ X8_v38+98]
											object obj24 = 0;
											// not recovered: Unmanaged memory load: [v892 @ X8_v39+24]
											float num4 = 0f;
											// not recovered: Unmanaged memory load: [v892 @ X8_v39+2C]
											object obj25 = 0;
											// not recovered: Unmanaged memory load: [v892 @ X8_v39+24]
											float num6 = default;
											float num5 = 0f * num6;
											// not recovered: Unmanaged memory load: [v892 @ X8_v39+2C]
											float num7 = 0f;
											// not recovered: Unmanaged memory load: [A1DC98]
											num6 = num7 * 0f;
											num += num5;
											float num8 = default;
											num2 = num8 + num6;
											Vector3[] array4 = _0024IAhaZB;
											bool flag19 = _0024IAhaZB == null;
											obj10 = 0;
											if (!flag19)
											{
												bool flag20 = array4.Length < 2;
												object obj26 = !flag20;
												object obj27 = array4.Length - 2;
												bool flag21 = obj27 == null;
												object obj28 = ~obj26;
												object obj29 = obj28 | flag21;
												obj10 = 0;
												if (obj29 != null)
												{
													goto IL_0c64;
												}
												Transform transform2 = base.transform;
												bool flag22 = (object)transform2 == null;
												obj10 = 0;
												if (!flag22)
												{
													Vector3 position4 = transform2.position;
													// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
													Vector2 vector = edge;
													if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref edge))
													{
														// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
														// not recovered: Unmanaged memory load: [this @ X0 (Minefield)+60]
														vector = (Vector2)0;
														float num9 = num;
														// not recovered: Unmanaged memory load: [this @ X0 (Minefield)+60]
														if (!(num9 > 0f))
														{
															bool flag23 = _0024EMrdZP == null;
															// not recovered: Unmanaged memory load: [this @ X0 (Minefield)+60]
															num2 = 0f;
															obj10 = 0;
															if (!flag23)
															{
																List<int>.Enumerator enumerator = _0024EMrdZP.GetEnumerator();
																List<int>.Enumerator enumerator2 = default;
																Vector3 vector2 = (Vector3)enumerator2;
																List<int>.Enumerator enumerator3 = default;
																object obj30 = default;
																while (true)
																{
																	IL_0d75:
																	bool flag24 = enumerator3.MoveNext();
																	bool flag25 = !flag24;
																	enumerator2 = (List<int>.Enumerator)(&enumerator3);
																	obj10 = 0;
																	if (flag25)
																	{
																		break;
																	}
																	num = Time.time;
																	float[] array5 = _0024RNbxMr;
																	bool flag26 = _0024RNbxMr == null;
																	enumerator2 = (List<int>.Enumerator)(&enumerator3);
																	num2 = (float)vector;
																	obj10 = 0;
																	if (flag26)
																	{
																		goto IL_0c80;
																	}
																	bool flag27 = (nint)obj30 < array5.Length;
																	object obj31 = !flag27;
																	enumerator2 = (List<int>.Enumerator)(&enumerator3);
																	num2 = (float)vector;
																	obj10 = 0;
																	if (obj31 != null)
																	{
																		goto IL_0c72;
																	}
																	object obj32 = (object)_0024RNbxMr + obj30;
																	// not recovered: Unmanaged memory load: [v827 @ X8_v47+20]
																	vector = (Vector2)0;
																	float num10 = num;
																	// not recovered: Unmanaged memory load: [v827 @ X8_v47+20]
																	bool flag28 = num10 < 0f;
																	vector2 = (Vector3)num;
																	if (flag28)
																	{
																		continue;
																	}
																	Vector3[] array6 = _0024IAhaZB;
																	bool flag29 = _0024IAhaZB == null;
																	enumerator2 = (List<int>.Enumerator)(&enumerator3);
																	// not recovered: Unmanaged memory load: [v827 @ X8_v47+20]
																	num2 = 0f;
																	obj10 = 0;
																	if (!flag29)
																	{
																		bool flag30 = array6.Length < 1;
																		vector2 = (Vector3)num;
																		if (flag30)
																		{
																			continue;
																		}
																		object obj33 = ~array6.Length;
																		object obj34 = array6.Length & obj33;
																		object obj35 = array6.Length & 0xFFFFFFFFL;
																		object obj36 = _0024IAhaZB + 40;
																		while (true)
																		{
																			bool flag31 = obj35 == null;
																			enumerator2 = (List<int>.Enumerator)(&enumerator3);
																			num2 = (float)vector;
																			obj10 = 0;
																			if (flag31)
																			{
																				break;
																			}
																			Vector3[] array7 = _0024WEUCnR;
																			bool flag32 = _0024WEUCnR == null;
																			enumerator2 = (List<int>.Enumerator)(&enumerator3);
																			num2 = (float)vector;
																			obj10 = 0;
																			if (!flag32)
																			{
																				bool flag33 = (nint)obj30 < array7.Length;
																				object obj37 = !flag33;
																				enumerator2 = (List<int>.Enumerator)(&enumerator3);
																				num2 = (float)vector;
																				obj10 = 0;
																				if (obj37 == null)
																				{
																					object obj38 = obj30 * 12;
																					object obj39 = (object)_0024WEUCnR + obj38;
																					num8 = height;
																					// not recovered: Unmanaged memory load: [v976 @ X11_v13+24]
																					vector = (Vector2)0;
																					// not recovered: Unmanaged memory load: [v495 @ X10_v17-4]
																					nint num11 = 0;
																					// not recovered: Unmanaged memory load: [v976 @ X11_v13+24]
																					vector2 = (Vector3)(num11 - 0);
																					Vector3 vector3 = vector2;
																					// not recovered: Unmanaged memory load: [A1DA04]
																					object obj40 = vector3 - 0;
																					bool flag34 = (nint)obj40 < 0;
																					object obj41 = !flag34;
																					object obj42 = ~obj41;
																					bool flag35;
																					bool flag36;
																					bool flag37;
																					if (obj42 == null)
																					{
																						float num12 = (float)vector2 - height;
																						flag35 = num12 < 0f;
																						flag36 = num12 == 0f;
																						object obj43 = vector2 ^ height;
																						object obj44 = vector2 ^ num12;
																						object obj45 = obj43 & obj44;
																						flag37 = (nint)obj45 < 0;
																					}
																					else
																					{
																						flag37 = false;
																						flag36 = false;
																						flag35 = false;
																					}
																					bool flag38 = flag35 == flag37;
																					object obj46 = !flag36;
																					object obj47 = flag38 & obj46;
																					if (obj47 == null)
																					{
																						object obj48 = obj39 + 32;
																						// not recovered: Unmanaged memory load: [v856 @ X11_v15+8]
																						num8 = 0f;
																						vector2 = (Vector3)obj48;
																						num3 = reach;
																						float num13 = (float)obj36;
																						// not recovered: Unmanaged memory load: [v856 @ X11_v15+8]
																						float num14 = num13 - 0f;
																						// not recovered: Unmanaged memory load: [v495 @ X10_v17-8]
																						object obj49 = 0 - obj48;
																						object obj50 = obj49 * obj49;
																						float num15 = num14 * num14;
																						num6 = (float)obj50 + num15;
																						num4 = reach * reach;
																						if (!(num6 > num4))
																						{
																							goto IL_0b4e;
																						}
																					}
																					obj36 += 12;
																					obj35--;
																					bool flag39 = (nint)obj34 != 1;
																					num = (float)vector2;
																					if (!flag39)
																					{
																						goto IL_0d75;
																					}
																					continue;
																				}
																				goto IL_0c3a;
																			}
																			goto IL_0c48;
																		}
																		goto IL_0c56;
																	}
																	goto IL_0c8e;
																	IL_0b4e:
																	object obj51 = obj22;
																	// not recovered: Unmanaged memory load: [v1028 @ X8_v51+98]
																	object obj52 = 0;
																	// not recovered: Unmanaged memory load: [v881 @ X8_v52+20]
																	obj25 = 0;
																	// not recovered: Unmanaged memory load: [v881 @ X8_v52+18]
																	float num16 = 0f;
																	// not recovered: Unmanaged memory load: [A1DDC8]
																	num4 = num16 * 0f;
																	// not recovered: Unmanaged memory load: [v881 @ X8_v52+1C]
																	float num17 = 0f;
																	// not recovered: Unmanaged memory load: [A1DDC8]
																	num3 = num17 * 0f;
																	// not recovered: Unmanaged memory load: [v881 @ X8_v52+20]
																	float num18 = 0f;
																	// not recovered: Unmanaged memory load: [A1DDC8]
																	num6 = num18 * 0f;
																	vector2 += num4;
																	vector += num3;
																	num8 += num6;
																	_0024kMQJOx(vector2);
																	enumerator2 = (List<int>.Enumerator)(&enumerator3);
																	obj10 = 0;
																	break;
																}
																goto IL_0c1c;
															}
															goto IL_0c2c;
														}
													}
													Vector3[] array8 = _0024IAhaZB;
													bool flag40 = _0024IAhaZB == null;
													num2 = (float)vector;
													obj10 = 0;
													if (!flag40)
													{
														bool flag41 = array8.Length < 2;
														object obj53 = !flag41;
														object obj54 = array8.Length - 2;
														bool flag42 = obj54 == null;
														object obj55 = ~obj53;
														object obj56 = obj55 | flag42;
														num2 = (float)vector;
														obj10 = 0;
														if (obj56 == null)
														{
															object obj57 = obj22;
															// not recovered: Unmanaged memory load: [v918 @ X9_v17+98]
															object obj58 = 0;
															// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
															// not recovered: Unmanaged memory load: [v297 @ X9_v18+24]
															float num19 = 0f * num;
															// not recovered: Unmanaged memory load: [v347 @ X8_v41 (UnityEngine.Vector3[])+38]
															Vector3 _2 = (Vector3)(0 + num19);
															_0024kMQJOx(_2);
															return;
														}
														goto IL_0c64;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0c2c;
		IL_0c80:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0c8e;
		IL_0c56:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_0c64;
		IL_0c48:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0c56;
		IL_0c2c:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0c3a;
		IL_0c3a:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		goto IL_0c48;
		IL_0c1c:
		// not recovered: Method not found @15D4A5C
		return;
		IL_0c8e:
		NullReferenceException ex6 = new NullReferenceException();
		if ((nint)obj10 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			Vector2 vector = (Vector2)num2;
			Vector3 vector2 = (Vector3)num;
		}
		else
		{
			if ((nint)obj10 != 1)
			{
				// not recovered: Method not found @15D4A5C
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			Vector2 vector = (Vector2)num2;
			Vector3 vector2 = (Vector3)num;
		}
		goto IL_0c1c;
		IL_0c72:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		goto IL_0c80;
		IL_0c64:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_0c72;
	}

	[Token(Token = "0x6001003")]
	[Address(RVA = "0x1A02520", Offset = "0x19FE520", Length = "0x174")]
	private void _0024kMQJOx(Vector3 _1)
	{
		float time = Time.time;
		float num = time + 1f;
		_0024dCORgi = num;
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD7630]
			object _2 = 0;
			WarNet._0024eQZcph((string)_2);
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v145 @ X8_v12+98]
			object obj5 = 0;
			((Grenades)obj5)._0024mrOedJ(_1);
			WarNet._0024eQZcph(null);
		}
	}

	[Token(Token = "0x6001004")]
	[Address(RVA = "0x1A02694", Offset = "0x19FE694", Length = "0x190")]
	public static bool _0024vPtqoV(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD7608]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj3 = 0;
		bool result;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
			object obj5 = 0;
			if (((Minefield)obj5)._0024ZMneaX)
			{
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v275 @ X8_v10+98]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v180 @ X8_v12+80]
				object obj9 = 0;
				object obj11 = default;
				object obj10 = obj11;
				object obj12 = 0;
				object obj13 = 0;
				object obj34 = default;
				while (true)
				{
					object obj14 = obj12;
					// not recovered: Unmanaged memory load: [v288 @ X8_v14+18]
					object obj15 = obj14 - 0;
					bool flag = (nint)obj15 < 0;
					object obj16 = obj12;
					// not recovered: Unmanaged memory load: [v288 @ X8_v14+18]
					object obj17 = obj16 ^ 0;
					object obj18 = obj12 ^ obj15;
					object obj19 = obj17 & obj18;
					bool flag2 = (nint)obj19 < 0;
					bool flag3 = flag == flag2;
					bool flag4 = !flag3;
					object obj20 = obj12;
					// not recovered: Unmanaged memory load: [v288 @ X8_v14+18]
					bool flag5 = (nint)obj20 >= 0;
					result = flag4;
					if (flag5)
					{
						break;
					}
					float time = Time.time;
					object obj21 = obj;
					// not recovered: Unmanaged memory load: [v293 @ X8_v16+98]
					object obj22 = 0;
					object obj23 = obj22;
					// not recovered: Unmanaged memory load: [v182 @ X8_v18+90]
					object obj24 = 0;
					object obj25 = obj12;
					// not recovered: Unmanaged memory load: [v164 @ X9_v6+18]
					bool flag6 = (nint)obj25 < 0;
					object obj26 = !flag6;
					if (obj26 == null)
					{
						object obj27 = obj24 + obj12;
						// not recovered: Unmanaged memory load: [v304 @ X9_v8+20]
						if (!(time < 0f))
						{
							// not recovered: Unmanaged memory load: [v182 @ X8_v18+80]
							object obj28 = 0;
							object obj29 = obj12;
							// not recovered: Unmanaged memory load: [v165 @ X9_v10+18]
							bool flag7 = (nint)obj29 < 0;
							object obj30 = !flag7;
							if (obj30 != null)
							{
								goto IL_02f1;
							}
							object obj31 = obj28 + obj13;
							// not recovered: Unmanaged memory load: [v210 @ X9_v11+28]
							obj10 = 0 - obj11;
							// not recovered: Unmanaged memory load: [v210 @ X9_v11+20]
							object obj32 = 0 - _1;
							// not recovered: Unmanaged memory load: [v210 @ X9_v11+24]
							object obj33 = 0 - obj34;
							object obj35 = obj32 * obj32;
							object obj36 = obj33 * obj33;
							object obj37 = obj35 + obj36;
							object obj38 = obj10 * obj10;
							object obj39 = obj37 + obj38;
							bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj39) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.25);
							result = flag4;
							if (flag8)
							{
								break;
							}
						}
						// not recovered: Unmanaged memory load: [v182 @ X8_v18+80]
						obj9 = 0;
						obj12++;
						obj13 += 12;
						// not recovered: Unmanaged memory load: [v182 @ X8_v18+80]
						bool flag9 = (nint)0 == 0;
						object obj40 = !flag9;
						if (obj40 == null)
						{
							throw new NullReferenceException();
						}
						continue;
					}
					goto IL_02f1;
					IL_02f1:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
				}
				goto IL_031c;
			}
		}
		result = false;
		goto IL_031c;
		IL_031c:
		return result;
	}

	[Token(Token = "0x6001005")]
	[Address(RVA = "0x1A02824", Offset = "0x19FE824", Length = "0x370")]
	public unsafe static void _0024cxPApg(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD7608]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v3+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X8_v6+98]
		object obj5 = 0;
		object obj6 = obj5;
		bool flag = obj5 == null;
		float num = 0f;
		object obj7 = 0;
		object obj8;
		float num2 = default;
		object obj10;
		object obj11 = default;
		object obj12 = default;
		OutOfMemoryException ex2 = default;
		List<int>.Enumerator enumerator7 = default;
		object obj9 = default;
		object obj23 = default;
		List<int>.Enumerator enumerator6 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v80 @ X8_v8+68]
			bool flag2 = (nint)0 == 0;
			num = 0f;
			obj7 = 0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v80 @ X8_v8+68]
				Dictionary<Vector2Int, System.__Canon>.Enumerator enumerator = ((Dictionary<Vector2Int, System.__Canon>)0).GetEnumerator();
				obj8 = obj9;
				OutOfMemoryException ex = (OutOfMemoryException)(&num2);
				obj10 = obj11;
				Dictionary<Vector2Int, System.__Canon>.Enumerator enumerator3 = default;
				Dictionary<Vector2Int, System.__Canon>.Enumerator enumerator2 = enumerator3;
				Dictionary<Vector2Int, System.__Canon>.Enumerator enumerator4 = default;
				bool flag3 = enumerator4.MoveNext();
				bool flag4 = !flag3;
				obj11 = 0;
				obj12 = 0;
				num = (float)enumerator2;
				ex2 = (OutOfMemoryException)(&num2);
				if (flag4)
				{
					goto IL_06d8;
				}
				List<int> list = default;
				if (list != null)
				{
					List<int>.Enumerator enumerator5 = list.GetEnumerator();
					num = (float)enumerator6;
					object obj17 = default;
					while (enumerator7.MoveNext())
					{
						object obj13 = obj;
						// not recovered: Unmanaged memory load: [v628 @ X8_v27+98]
						object obj14 = 0;
						object obj15 = obj14;
						if (obj14 == null)
						{
							goto IL_0491;
						}
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+80]
						object obj16 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+80]
						if ((nint)0 == 0)
						{
							goto IL_04da;
						}
						// not recovered: Unmanaged memory load: [v406 @ X9_v13+18]
						bool flag5 = (nint)obj17 < 0;
						object obj18 = !flag5;
						if (obj18 != null)
						{
							goto IL_0440;
						}
						object obj19 = obj17 * 12;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+80]
						ex = (OutOfMemoryException)(0 + obj19);
						object obj20 = (object)((Exception)ex)._innerException - obj9;
						object obj21 = ((Exception)ex)._data - _1;
						// not recovered: Unmanaged memory load: [v407 @ X9_v12 (System.OutOfMemoryException)+24]
						object obj22 = 0 - obj23;
						object obj24 = obj21 * obj21;
						object obj25 = obj22 * obj22;
						object obj26 = obj24 + obj25;
						object obj27 = obj20 * obj20;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+48]
						obj8 = 0;
						num = (float)obj26 + (float)obj27;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+48]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+48]
						obj10 = num3 * 0;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+90]
						object obj28 = 0;
						num = Time.time;
						object obj29 = obj;
						// not recovered: Unmanaged memory load: [v646 @ X8_v30+98]
						object obj30 = 0;
						object obj31 = obj30;
						if (obj30 == null)
						{
							goto IL_0523;
						}
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+90]
						if ((nint)0 == 0)
						{
							goto IL_0574;
						}
						// not recovered: Unmanaged memory load: [v335 @ X24_v11+18]
						ex = (OutOfMemoryException)0;
						// not recovered: Unmanaged memory load: [v335 @ X24_v11+18]
						bool flag6 = (nint)obj17 < 0;
						object obj32 = !flag6;
						if (obj32 == null)
						{
							// not recovered: Unmanaged memory load: [v433 @ X8_v32+4C]
							obj10 = 0;
							// not recovered: Unmanaged memory load: [v432 @ X8_v29+90]
							object obj33 = 0 + obj17;
							float num4 = num;
							// not recovered: Unmanaged memory load: [v433 @ X8_v32+4C]
							num = num4 + 0f;
							continue;
						}
						goto IL_05c5;
					}
					// not recovered: Method not found @277284C
					enumerator6 = (List<int>.Enumerator)(&enumerator7);
					enumerator2 = (Dictionary<Vector2Int, System.__Canon>.Enumerator)num;
					obj7 = 0;
				}
				else
				{
					NullReferenceException ex3 = new NullReferenceException();
					obj7 = 0;
					// not recovered: Method not found @186C100
				}
				OutOfMemoryException ex4 = new OutOfMemoryException();
				obj9 = obj8;
				obj11 = 0;
				obj12 = 0;
				obj23 = obj10;
				num = (float)enumerator2;
				ex2 = (OutOfMemoryException)(&num2);
			}
		}
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0697;
		IL_0574:
		ex5 = new NullReferenceException();
		// not recovered: Unmanaged memory load: [v432 @ X8_v29+48]
		obj9 = 0;
		enumerator6 = (List<int>.Enumerator)(&enumerator7);
		obj11 = 0;
		obj12 = 0;
		obj23 = obj10;
		ex2 = (OutOfMemoryException)(&num2);
		obj7 = 0;
		goto IL_0697;
		IL_0893:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_04da:
		ex5 = new NullReferenceException();
		obj9 = obj8;
		enumerator6 = (List<int>.Enumerator)(&enumerator7);
		obj11 = 0;
		obj12 = 0;
		obj23 = obj10;
		ex2 = (OutOfMemoryException)(&num2);
		obj7 = 0;
		goto IL_0697;
		IL_0697:
		// not recovered: Method not found @15D4A5C
		if ((nint)obj7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = obj9;
			obj11 = 1;
			obj10 = obj23;
			goto IL_06d8;
		}
		bool flag7 = (nint)obj7 != 1;
		NullReferenceException ex6 = ex5;
		if (flag7)
		{
			goto IL_0893;
		}
		// not recovered: Method not found @3AE3D70
		object obj35 = default;
		object obj34 = obj35;
		// not recovered: Method not found @3AE3D80
		obj8 = obj9;
		obj10 = obj23;
		goto IL_08b6;
		IL_05c5:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		// not recovered: Unmanaged memory load: [v432 @ X8_v29+48]
		obj9 = 0;
		enumerator6 = (List<int>.Enumerator)(&enumerator7);
		obj11 = 0;
		obj12 = 0;
		obj23 = obj10;
		ex2 = (OutOfMemoryException)(&num2);
		obj7 = 0;
		ex5 = (NullReferenceException)(object)ex7;
		goto IL_0697;
		IL_06d8:
		obj34 = obj12;
		goto IL_08b6;
		IL_0523:
		ex5 = new NullReferenceException();
		// not recovered: Unmanaged memory load: [v432 @ X8_v29+48]
		obj9 = 0;
		enumerator6 = (List<int>.Enumerator)(&enumerator7);
		obj11 = 0;
		obj12 = 0;
		obj23 = obj10;
		ex2 = (OutOfMemoryException)(&num2);
		obj7 = 0;
		goto IL_0697;
		IL_08b6:
		// not recovered: Method not found @27AFA94
		bool flag8 = obj34 == null;
		object obj36 = !flag8;
		if (obj36 == null)
		{
			bool flag9 = obj11 == null;
			object obj37 = !flag9;
			OutOfMemoryException ex8 = ex2;
			if (obj37 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex8 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex9 = default;
		ex6 = ex9;
		obj9 = obj8;
		obj23 = obj10;
		obj7 = 0;
		goto IL_0893;
		IL_0440:
		IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
		obj9 = obj8;
		enumerator6 = (List<int>.Enumerator)(&enumerator7);
		obj11 = 0;
		obj12 = 0;
		obj23 = obj10;
		ex2 = (OutOfMemoryException)(&num2);
		obj7 = 0;
		ex5 = (NullReferenceException)(object)ex10;
		goto IL_0697;
		IL_0491:
		ex5 = new NullReferenceException();
		obj9 = obj8;
		enumerator6 = (List<int>.Enumerator)(&enumerator7);
		obj11 = 0;
		obj12 = 0;
		obj23 = obj10;
		ex2 = (OutOfMemoryException)(&num2);
		obj7 = 0;
		goto IL_0697;
	}

	[Token(Token = "0x6001006")]
	[Address(RVA = "0x1A02B94", Offset = "0x19FEB94", Length = "0x68")]
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = (Color)1.0;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		Vector3 size = edge + edge;
		Gizmos.DrawWireCube((Vector3)1.0, size);
	}

	[Token(Token = "0x6001007")]
	[Address(RVA = "0x1A02BFC", Offset = "0x19FEBFC", Length = "0x288")]
	public Minefield()
	{
		// not recovered: Unmanaged memory load: [3CD7638]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5B00]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7648]
		object obj4 = 0;
		map = 3;
		shotGap = 0.6f;
		// not recovered: Unmanaged memory load: [A211B0]
		reach = 0f;
		// not recovered: Unmanaged memory load: [A1C8E0]
		seeRange = 0f;
		// not recovered: Unmanaged memory load: [A1D260]
		edge = (Vector2)0;
		Dictionary<Vector2Int, System.__Canon> dictionary = new Dictionary<Vector2Int, System.__Canon>();
		object obj5 = this + 104;
		obj5 = dictionary;
		// not recovered: Method not found @1833880
		List<int> list = new List<int>();
		object obj6 = this + 112;
		obj6 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 120;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		Queue<int> queue = new Queue<int>();
		object obj9 = this + 168;
		obj9 = queue;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
