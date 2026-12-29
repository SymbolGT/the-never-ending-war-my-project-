using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x2000287")]
public class RpcGuard : MonoBehaviour
{
	[Token(Token = "0x2000288")]
	private class Counter
	{
		[Token(Token = "0x4001900")]
		[FieldOffset(Offset = "0x10")]
		public float start;

		[Token(Token = "0x4001901")]
		[FieldOffset(Offset = "0x14")]
		public int count;

		[Token(Token = "0x60013B4")]
		[Address(RVA = "0x1A80A74", Offset = "0x1A7CA74", Length = "0x8")]
		public Counter()
		{
		}
	}

	[Token(Token = "0x40018FA")]
	[FieldOffset(Offset = "0x20")]
	public int maxEvents = 200;

	[Token(Token = "0x40018FB")]
	private static readonly Dictionary<string, Counter> counters;

	[Token(Token = "0x40018FC")]
	private static readonly Dictionary<string, Tally> tallies;

	[Token(Token = "0x40018FD")]
	private static readonly HashSet<string> hidden;

	[Token(Token = "0x40018FE")]
	private static readonly HashSet<string> allowed;

	[Token(Token = "0x40018FF")]
	private static bool strict;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x60013A5")]
	[Address(RVA = "0x1A8012C", Offset = "0x1A7C12C", Length = "0x80")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		Reset();
	}

	[Token(Token = "0x60013A6")]
	[Address(RVA = "0x1A709F8", Offset = "0x1A6C9F8", Length = "0x8C")]
	internal static void Reset()
	{
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @29106C8
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @29106C8
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X8_v8+98]
		object obj7 = 0;
		_ = 0;
	}

	[Token(Token = "0x60013A7")]
	[Address(RVA = "0x1A70884", Offset = "0x1A6C884", Length = "0x60")]
	internal static void Expect()
	{
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj = 0;
		Reset();
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v41 @ X8_v4+98]
		object obj3 = 0;
		_ = 1;
	}

	[Token(Token = "0x60013A8")]
	[Address(RVA = "0x1A720AC", Offset = "0x1A6E0AC", Length = "0xB0")]
	internal static void Allow(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+10]
		bool flag = ((HashSet<System.__Canon>)0).Remove((System.__Canon)(object)_1);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X8_v8+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X8_v9+18]
		bool flag2 = ((HashSet<System.__Canon>)0).Add((System.__Canon)(object)_1);
	}

	[Token(Token = "0x60013A9")]
	[Address(RVA = "0x1A72B60", Offset = "0x1A6EB60", Length = "0x108")]
	internal static void Sort(string[] _1, string[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @29106C8
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @29106C8
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v102 @ X8_v8+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v9+10]
		((HashSet<System.__Canon>)0).UnionWith((IEnumerable<System.__Canon>)(object)_2);
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v104 @ X8_v10+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X8_v11+18]
		((HashSet<System.__Canon>)0).UnionWith((IEnumerable<System.__Canon>)(object)_1);
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v105 @ X8_v12+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X8_v13+18]
		((HashSet<System.__Canon>)0).ExceptWith((IEnumerable<System.__Canon>)(object)_2);
	}

	[Token(Token = "0x60013AA")]
	[Address(RVA = "0x1A71F3C", Offset = "0x1A6DF3C", Length = "0x80")]
	internal static bool IsAllowed(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v48 @ X8_v4+18]
			return ((HashSet<System.__Canon>)0).Contains((System.__Canon)(object)_1);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60013AB")]
	[Address(RVA = "0x1A801AC", Offset = "0x1A7C1AC", Length = "0x94")]
	internal static bool IsHidden(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD88F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v49 @ X0_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v51 @ X8_v4+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v51 @ X8_v4+10]
				return ((HashSet<System.__Canon>)0).Contains((System.__Canon)(object)_1);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x60013AC")]
	[Address(RVA = "0x1A80240", Offset = "0x1A7C240", Length = "0x154")]
	public static bool Trusted(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD88F8]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v73 @ X0_v8+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X8_v6+10]
			if ((nint)0 == 0)
			{
				goto IL_0127;
			}
			// not recovered: Unmanaged memory load: [v69 @ X8_v6+10]
			if (!((HashSet<System.__Canon>)0).Contains((System.__Canon)(object)_1))
			{
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v137 @ X8_v8+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v138 @ X8_v9+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD88F0]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Unmanaged memory load: [v166 @ X0_v19+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v149 @ X8_v16+8]
					if (!(_1 == (string)0))
					{
						object obj10 = obj2;
						// not recovered: Unmanaged memory load: [v170 @ X8_v17+98]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v114 @ X8_v18+18]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v114 @ X8_v18+18]
							return ((HashSet<System.__Canon>)0).Contains((System.__Canon)(object)_1);
						}
						goto IL_0127;
					}
				}
				return true;
			}
		}
		return false;
		IL_0127:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60013AD")]
	[Address(RVA = "0x1A80394", Offset = "0x1A7C394", Length = "0x1D8")]
	public static bool Near(string _1, Vector3 _2, float _3)
	{
		if (Trusted(_1))
		{
			Transform transform = MotionGuard.Find(_1);
			if (transform == null)
			{
				// not recovered: Unmanaged memory load: [3CD8FC0]
				object message = 0;
				Debug.LogWarning(message);
			}
			else
			{
				if ((object)transform == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				Vector3 position = transform.position;
				object obj = _2 - _2;
				object obj3 = default;
				object obj2 = obj3 - obj3;
				object obj5 = default;
				object obj4 = obj5 - obj5;
				object obj6 = obj * obj;
				object obj7 = obj2 * obj2;
				object obj8 = obj6 + obj7;
				object obj9 = obj4 * obj4;
				object obj10 = obj9 + obj8;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_3);
				object obj11 = !flag;
				float num = (float)obj10 - _3;
				bool flag2 = num == 0f;
				object obj12 = ~obj11;
				object obj13 = obj12 | flag2;
				if (obj13 != null)
				{
					return true;
				}
				bool flag3 = Deny(_1);
			}
		}
		return false;
	}

	[Token(Token = "0x60013AE")]
	[Address(RVA = "0x1A805E0", Offset = "0x1A7C5E0", Length = "0x94")]
	public static bool Rate(string _1, string _2, int _3)
	{
		if (Trusted(_1))
		{
			if (Count(_1, _2, _3))
			{
				return true;
			}
			bool flag = Deny(_1);
		}
		return false;
	}

	[Token(Token = "0x60013AF")]
	[Address(RVA = "0x1A8056C", Offset = "0x1A7C56C", Length = "0x74")]
	public static bool Deny(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8FC8]
		object _2 = 0;
		Blame(_1, (string)_2);
		return false;
	}

	[Token(Token = "0x60013B0")]
	[Address(RVA = "0x1A80674", Offset = "0x1A7C674", Length = "0x194")]
	private static bool Count(string _1, string _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD8B18]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj2 = 0;
		string key = _1 + (string)obj + _2;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v69 @ X8_v4+98]
		object obj4 = 0;
		if (obj4 != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj4).TryGetValue((System.__Canon)(object)key, out System.__Canon _);
			bool flag2 = !flag;
			object obj5 = !flag2;
			object obj9 = default;
			if (obj5 == null)
			{
				object obj6 = obj2;
				// not recovered: Unmanaged memory load: [v155 @ X8_v14+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3CD8FD0]
				object obj8 = 0;
				obj9 = new object();
				if (obj7 == null)
				{
					goto IL_0199;
				}
				((Dictionary<System.__Canon, System.__Canon>)obj7)[(System.__Canon)(object)key] = (System.__Canon)obj9;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (obj9 != null)
			{
				float num = realtimeSinceStartup;
				// not recovered: Unmanaged memory load: [v130 @ X0_v15 (System.Object)+10]
				float num2 = num - 0f;
				object obj10;
				if ((double)num2 < 1.0)
				{
					// not recovered: Unmanaged memory load: [v130 @ X0_v15 (System.Object)+14]
					obj10 = (nint)0 + (nint)1;
					System.__Canon _Canon = (System.__Canon)obj9;
				}
				else
				{
					float realtimeSinceStartup2 = Time.realtimeSinceStartup;
					if (obj9 == null)
					{
						goto IL_0199;
					}
					_ = 0;
					System.__Canon _Canon = (System.__Canon)obj9;
					obj10 = 1;
				}
				object obj11 = obj10 - _3;
				bool flag3 = (nint)obj11 < 0;
				bool flag4 = obj11 == null;
				int num3 = obj10 ^ _3;
				object obj12 = obj10 ^ obj11;
				int num4 = num3 & obj12;
				bool flag5 = num4 < 0;
				bool flag6 = flag3 == flag5;
				object obj13 = !flag6;
				return (byte)((obj13 | flag4) ? 1 : 0) != 0;
			}
		}
		goto IL_0199;
		IL_0199:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60013B1")]
	[Address(RVA = "0x1A80808", Offset = "0x1A7C808", Length = "0x26C")]
	private static void Blame(string _1, string _2)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v234 @ X0_v9+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v157 @ X8_v8+8]
		bool flag3 = _1 == (string)0;
		bool flag4 = !flag3;
		object obj5 = !flag4;
		if (obj5 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8E98]
		object value = 0;
		bool flag5 = _1.StartsWith((string)value);
		bool flag6 = !flag5;
		object obj6 = !flag6;
		if (obj6 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8B18]
		object obj7 = 0;
		string key = _1 + (string)obj7 + _2;
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v277 @ X8_v15+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v262 @ X8_v16+8]
		bool flag7 = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)key, out var _);
		bool flag8 = !flag7;
		object obj11 = !flag8;
		if (obj11 == null)
		{
			object obj12 = obj8;
			// not recovered: Unmanaged memory load: [v287 @ X8_v25+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [3CD8EC8]
			object obj14 = 0;
			object value3 = new object();
			_ = 4286578687L;
			// not recovered: Unmanaged memory load: [v289 @ X8_v26+8]
			((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)key] = (System.__Canon)value3;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup;
		// not recovered: Unmanaged memory load: [v257 @ X0_v25 (System.Object)+14]
		float num2 = num - 0f;
		if ((double)num2 < 1.0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v257 @ X0_v25 (System.Object)+18]
		if ((nint)0 != 0)
		{
			float num3 = realtimeSinceStartup;
			// not recovered: Unmanaged memory load: [v257 @ X0_v25 (System.Object)+10]
			float num4 = num3 - 0f;
			if (!(num4 > 1.1146363E+09f))
			{
				// not recovered: Unmanaged memory load: [v257 @ X0_v25 (System.Object)+18]
				object obj15 = (nint)0 + (nint)1;
				object obj16 = obj15 - 4;
				bool flag9 = (nint)obj16 < 0;
				bool flag10 = obj16 == null;
				object obj17 = obj15 ^ 4;
				object obj18 = obj15 ^ obj16;
				object obj19 = obj17 & obj18;
				bool flag11 = (nint)obj19 < 0;
				bool flag12 = flag9 == flag11;
				object obj20 = !flag10;
				object obj21 = flag12 & obj20;
				object obj22 = ~obj21;
				if (obj22 == null)
				{
					object obj23 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v257 @ X0_v25 (System.Object)+18]
					object obj23 = (nint)0 + (nint)1;
				}
				if ((nint)obj15 >= 5)
				{
					Guard.Report(_1, _2);
				}
				return;
			}
		}
		_ = 1;
	}

	[Token(Token = "0x60013B2")]
	[Address(RVA = "0x1A80A7C", Offset = "0x1A7CA7C", Length = "0x10")]
	public RpcGuard()
	{
	}

	[Token(Token = "0x60013B3")]
	[Address(RVA = "0x1A80A8C", Offset = "0x1A7CA8C", Length = "0x188")]
	static RpcGuard()
	{
		// not recovered: Unmanaged memory load: [3CD8FF8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD88F8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9008]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj4 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v70 @ X8_v3+98]
		object obj6 = 0;
		obj6 = dictionary;
		object obj7 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj10 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v101 @ X8_v8+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v8+98]
		object obj13 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet2 = new HashSet<System.__Canon>();
		object obj14 = obj2;
		// not recovered: Unmanaged memory load: [v111 @ X8_v10+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v111 @ X8_v10+98]
		object obj16 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
	}
}
