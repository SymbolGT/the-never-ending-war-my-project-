using System;
using System.Collections.Generic;
using UnityEngine;

[Token(Token = "0x20001B7")]
public static class _0024HyMXIl
{
	[Token(Token = "0x20001B8")]
	private class _0024BuewqY
	{
		[Token(Token = "0x40012CC")]
		[FieldOffset(Offset = "0x10")]
		public readonly Queue<float> _0024lwGYMW;

		[Token(Token = "0x40012CD")]
		[FieldOffset(Offset = "0x18")]
		public readonly Queue<float> _0024IECaKA;

		[Token(Token = "0x40012CE")]
		[FieldOffset(Offset = "0x20")]
		public float _0024gDQmLH;

		[Token(Token = "0x40012CF")]
		[FieldOffset(Offset = "0x24")]
		public int _0024cSXLNs;

		[Token(Token = "0x40012D0")]
		[FieldOffset(Offset = "0x28")]
		public int _0024diLujz;

		[Token(Token = "0x40012D1")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024tDaBNE;

		[Token(Token = "0x40012D2")]
		[FieldOffset(Offset = "0x30")]
		public float _0024lVKaWX;

		[Token(Token = "0x40012D3")]
		[FieldOffset(Offset = "0x34")]
		public float _0024CbLaza;

		[Token(Token = "0x6000EBC")]
		[Address(RVA = "0x19E54BC", Offset = "0x19E14BC", Length = "0xCC")]
		public _0024BuewqY()
		{
			// not recovered: Unmanaged memory load: [3CD6DD0]
			object obj = 0;
			Queue<float> queue = new Queue<float>();
			object obj2 = this + 16;
			obj2 = queue;
			// not recovered: Method not found @1833880
			Queue<float> queue2 = new Queue<float>();
			object obj3 = this + 24;
			obj3 = queue2;
			// not recovered: Method not found @1833880
			_0024gDQmLH = -1f;
			_0024tDaBNE = 12f;
			_0024CbLaza = -99f;
			_0024cSXLNs = -1;
			base._002Ector();
		}
	}

	[Token(Token = "0x40012C2")]
	private const float _0024dDZOsm = 60f;

	[Token(Token = "0x40012C3")]
	private const float _0024QgjvVd = 180f;

	[Token(Token = "0x40012C4")]
	private const float _0024akkJqp = 600f;

	[Token(Token = "0x40012C5")]
	private const int _0024Ozyhqy = 6;

	[Token(Token = "0x40012C6")]
	private const int _0024ZYdlvF = 8;

	[Token(Token = "0x40012C7")]
	private const int _0024CAjAhz = 14;

	[Token(Token = "0x40012C8")]
	private const float _0024CkBMnJ = 12f;

	[Token(Token = "0x40012C9")]
	private const float _0024zvDCyJ = 0.5f;

	[Token(Token = "0x40012CA")]
	private const float _0024VcbSNE = 4f;

	[Token(Token = "0x40012CB")]
	private static readonly Dictionary<string, _0024BuewqY> _0024fsuNLW;

	[Token(Token = "0x6000EB2")]
	[Address(RVA = "0x19E535C", Offset = "0x19E135C", Length = "0x64")]
	public static void _0024zBkPrj()
	{
		// not recovered: Unmanaged memory load: [3CD5470]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
	}

	[Token(Token = "0x6000EB3")]
	[Address(RVA = "0x19E53C0", Offset = "0x19E13C0", Length = "0xFC")]
	private static _0024BuewqY _0024SFKEtI(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD5470]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj3).TryGetValue((System.__Canon)(object)_1, out System.__Canon _);
			bool flag2 = !flag;
			object obj4 = !flag2;
			_0024BuewqY obj8 = default;
			if (obj4 == null)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v87 @ X8_v9+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CD6DC8]
				object obj7 = 0;
				obj8 = new _0024BuewqY();
				if (obj6 == null)
				{
					goto IL_00c3;
				}
				((Dictionary<System.__Canon, System.__Canon>)obj6)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj8;
			}
			return obj8;
		}
		goto IL_00c3;
		IL_00c3:
		return (_0024BuewqY)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000EB4")]
	[Address(RVA = "0x19E5588", Offset = "0x19E1588", Length = "0xB8")]
	public static bool _0024SRKSon(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5470]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				if (!((Dictionary<System.__Canon, System.__Canon>)obj3).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
				{
					goto IL_00af;
				}
				float time = Time.time;
				if (value != null)
				{
					float num = time;
					// not recovered: Unmanaged memory load: [v50 @ stack_-18_v5 (System.__Canon)+20]
					float num2 = num - 0f;
					return num2 < 0f;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00af;
		IL_00af:
		return false;
	}

	[Token(Token = "0x6000EB5")]
	[Address(RVA = "0x19E5640", Offset = "0x19E1640", Length = "0x98")]
	public static void _0024xbHAUU(string _1)
	{
		_0024BuewqY obj = _0024SFKEtI(_1);
		_0024eOObgb(obj._0024lwGYMW, 60f);
		Queue<float> queue = obj._0024lwGYMW;
		// not recovered: Unmanaged memory load: [v56 @ X8_v6 (System.Collections.Generic.Queue`1<System.Single>)+20]
		if ((nint)0 >= (nint)6)
		{
			_0024jHyLGs(obj);
		}
	}

	[Token(Token = "0x6000EB6")]
	[Address(RVA = "0x19E56D8", Offset = "0x19E16D8", Length = "0xD0")]
	private static void _0024eOObgb(Queue<float> _1, float _2)
	{
		float time = Time.time;
		_1.Enqueue(time);
		// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.Queue`1<System.Single>)+20]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		do
		{
			float num = _1.Peek();
			float num2 = time - num;
			if (num2 > _2)
			{
				float num3 = _1.Dequeue();
				// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.Queue`1<System.Single>)+20]
				continue;
			}
			break;
		}
		while ((nint)0 >= (nint)1);
	}

	[Token(Token = "0x6000EB7")]
	[Address(RVA = "0x19E57A8", Offset = "0x19E17A8", Length = "0x4C")]
	private static void _0024jHyLGs(_0024BuewqY _1)
	{
		float time = Time.time;
		float num = time + 1.1422925E+09f;
		_1._0024gDQmLH = num;
		_1._0024lwGYMW.Clear();
		_1._0024IECaKA.Clear();
	}

	[Token(Token = "0x6000EB8")]
	[Address(RVA = "0x19E57F4", Offset = "0x19E17F4", Length = "0x23C")]
	public unsafe static void _0024MOHsEP(string _1, int _2, int _3)
	{
		_0024BuewqY obj = _0024SFKEtI(_1);
		int num2;
		object obj7 = default;
		object obj8 = default;
		Queue<float>.Enumerator enumerator3 = default;
		int num = default;
		NullReferenceException ex;
		if (num == 1)
		{
			bool flag = obj == null;
			num2 = num;
			if (!flag)
			{
				int num3 = (int)(obj._0024cSXLNs & 0x80000000L);
				bool flag2 = num3 == 0;
				object obj2 = !flag2;
				if (obj2 != null)
				{
					obj._0024cSXLNs = 1;
					goto IL_0492;
				}
				if (obj._0024cSXLNs == 1)
				{
					obj._0024cSXLNs = 1;
					obj._0024diLujz = _3;
					if (obj._0024diLujz == _3)
					{
						return;
					}
				}
				else
				{
					obj._0024cSXLNs = 1;
					obj._0024diLujz = _3;
				}
				_0024eOObgb(obj._0024IECaKA, 180f);
				bool flag3 = obj._0024IECaKA == null;
				float num4 = 1.1274813E+09f;
				num2 = num;
				if (!flag3)
				{
					Queue<float>.Enumerator enumerator = obj._0024IECaKA.GetEnumerator();
					num4 = 1.1274813E+09f;
					num2 = 0;
					Queue<float>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						float current = enumerator2.Current;
						float time = Time.time;
						num4 = time - current;
						bool flag4 = num4 < 1.1146363E+09f;
						object obj3 = !flag4;
						float num5 = num4 - 1.1146363E+09f;
						bool flag5 = num5 == 0f;
						object obj4 = !flag5;
						object obj5 = obj3 & obj4;
						object obj6 = 1114636288;
						if (obj5 == null)
						{
							num2++;
							obj6 = 1114636288;
						}
					}
					enumerator2.Dispose();
					obj7 = 0;
					obj8 = 0;
					enumerator3 = (Queue<float>.Enumerator)(&enumerator2);
					num = 0;
					ex = (NullReferenceException)(&enumerator2);
					goto IL_0282;
				}
			}
		}
		else
		{
			bool flag6 = obj == null;
			num2 = num;
			if (!flag6)
			{
				obj._0024cSXLNs = num;
				goto IL_0492;
			}
		}
		goto IL_032d;
		IL_033b:
		// not recovered: Method not found @186C100
		object obj9;
		OutOfMemoryException ex2;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
			obj9 = obj8;
		}
		else
		{
			bool flag7 = num != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag7)
			{
				goto IL_04ce;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj8 = obj10;
		}
		((Queue<float>.Enumerator*)enumerator3)->Dispose();
		bool flag8 = obj9 == null;
		num = 0;
		ex = (NullReferenceException)enumerator3;
		if (flag8)
		{
			goto IL_0282;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		num = 0;
		ex2 = ex4;
		goto IL_04ce;
		IL_032d:
		ex = new NullReferenceException();
		goto IL_033b;
		IL_0492:
		obj._0024diLujz = _3;
		return;
		IL_04ce:
		// not recovered: Method not found @15D4F1C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0282:
		bool flag9 = obj7 == null;
		object obj11 = !flag9;
		if (obj11 == null)
		{
			if (num2 <= 8)
			{
				Queue<float> queue = obj._0024IECaKA;
				if (obj._0024IECaKA == null)
				{
					goto IL_032d;
				}
				// not recovered: Unmanaged memory load: [v142 @ X8_v14 (System.Collections.Generic.Queue`1<System.Single>)+20]
				if ((nint)0 < (nint)15)
				{
					return;
				}
			}
			_0024jHyLGs(obj);
			return;
		}
		goto IL_033b;
	}

	[Token(Token = "0x6000EB9")]
	[Address(RVA = "0x19E5A30", Offset = "0x19E1A30", Length = "0xB4")]
	public static bool _0024Laneqt(string _1)
	{
		_0024BuewqY obj = _0024SFKEtI(_1);
		float time = Time.time;
		if (obj != null)
		{
			float num = time - obj._0024lVKaWX;
			float num2 = num * 0.5f;
			float num3 = obj._0024tDaBNE + num2;
			float num4 = num3 - 12f;
			bool flag = num4 < 0f;
			bool flag2 = num4 == 0f;
			object obj2 = (double)num3 ^ 12.0;
			object obj3 = num3 ^ num4;
			object obj4 = obj2 & obj3;
			bool flag3 = (nint)obj4 < 0;
			bool flag4 = flag == flag3;
			object obj5 = !flag2;
			object obj6 = flag4 & obj5;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				num3 = 12f;
			}
			bool flag5 = (double)num3 < 1.0;
			obj._0024tDaBNE = num3;
			obj._0024lVKaWX = time;
			if (!flag5)
			{
				float num5 = num3 + -1f;
				obj._0024tDaBNE = num5;
			}
			float num6 = num3 - 1f;
			bool flag6 = num6 < 0f;
			return !flag6;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EBA")]
	[Address(RVA = "0x19E5AE4", Offset = "0x19E1AE4", Length = "0x9C")]
	public static bool _0024TksbRL(string _1)
	{
		_0024BuewqY obj = _0024SFKEtI(_1);
		float time = Time.time;
		if (obj != null)
		{
			float num = time - obj._0024CbLaza;
			if (!((double)num < 4.0))
			{
				float time2 = Time.time;
				obj._0024CbLaza = time2;
			}
			float num2 = num - 4f;
			bool flag = num2 < 0f;
			return !flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EBB")]
	[Address(RVA = "0x19E5B80", Offset = "0x19E1B80", Length = "0x98")]
	static _0024HyMXIl()
	{
		// not recovered: Unmanaged memory load: [3CD6E08]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5470]
		object obj2 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		obj4 = dictionary;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
