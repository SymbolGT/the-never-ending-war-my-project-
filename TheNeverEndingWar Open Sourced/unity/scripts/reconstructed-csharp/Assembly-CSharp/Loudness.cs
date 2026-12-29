using System;
using System.Collections.Generic;
using UnityEngine;

[Token(Token = "0x200001B")]
public static class Loudness
{
	[Token(Token = "0x4000187")]
	private const string _0024mgCcIH = "game_volume";

	[Token(Token = "0x4000188")]
	private static float _0024uCNmnq;

	[Token(Token = "0x4000189")]
	private static float _0024fUYgWA;

	[Token(Token = "0x400018A")]
	private static readonly List<AudioSource> _0024naeHCR;

	[Token(Token = "0x1700001A")]
	public static float _0024ZMneaX
	{
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x193E138", Offset = "0x193A138", Length = "0xC4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4980]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X0_v3+98]
			object obj3 = 0;
			float result = (float)obj3;
			if ((nint)obj3 < 0)
			{
				// not recovered: Unmanaged memory load: [3CD5018]
				object key = 0;
				float num = PlayerPrefs.GetFloat((string)key, 1f);
				bool flag = num < 0f;
				double num2 = 0.0;
				if (!flag)
				{
					bool flag2 = !((double)num > 1.0);
					num2 = num;
					if (!flag2)
					{
						num2 = 1.0;
					}
				}
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v121 @ X8_v8+98]
				object obj5 = 0;
				obj5 = num2;
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v123 @ X8_v10+98]
				object obj7 = 0;
				result = (float)obj7;
			}
			return result;
		}
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x193E1FC", Offset = "0x193A1FC", Length = "0xDC")]
		set
		{
			bool flag = value < 0f;
			// not recovered: Unmanaged memory load: [3CD4980]
			object obj = 0;
			double num = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)value > 1.0);
				num = value;
				if (!flag2)
				{
					num = 1.0;
				}
			}
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CD5018]
			object key = 0;
			// not recovered: Unmanaged memory load: [v94 @ X0_v3+98]
			object obj3 = 0;
			obj3 = num;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v98 @ X8_v5+98]
			object obj5 = 0;
			PlayerPrefs.SetFloat((string)key, (float)obj5);
			Saves._0024BwxHZw();
			_0024EtRqUo();
		}
	}

	[Token(Token = "0x1700001B")]
	public static float _0024TuhcKq
	{
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x193E508", Offset = "0x193A508", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4980]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+4]
			return 0f;
		}
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x193E560", Offset = "0x193A560", Length = "0x7C")]
		set
		{
			bool flag = value < 0f;
			// not recovered: Unmanaged memory load: [3CD4980]
			object obj = 0;
			double num = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)value > 1.0);
				num = value;
				if (!flag2)
				{
					num = 1.0;
				}
			}
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v80 @ X0_v3+98]
			object obj3 = 0;
			_0024EtRqUo();
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x193E5DC", Offset = "0x193A5DC", Length = "0xA4")]
	private static void Begin()
	{
		// not recovered: Unmanaged memory load: [3CD4980]
		object obj = 0;
		Array array = (Array)obj;
		// not recovered: Unmanaged memory load: [v71 @ X0_v5 (System.Array)+98]
		object obj2 = 0;
		obj2 = 3212836864L;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v5+98]
		object obj4 = 0;
		_ = 1065353216;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v7+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v8+8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v9+1C]
		object obj8 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v9+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v49 @ X8_v9+10]
			array = (Array)0;
			// not recovered: Unmanaged memory load: [v49 @ X8_v9+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v49 @ X8_v9+18]
			Array.Clear((Array)num, 0, 0);
		}
		_0024EtRqUo();
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x193B344", Offset = "0x1937344", Length = "0x100")]
	public static void _0024bXEbpR(AudioSource _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4980]
			object obj = 0;
			_1.ignoreListenerVolume = true;
			float volume = _0024ZMneaX;
			_1.volume = volume;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v149 @ X8_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v7+8]
			List<System.__Canon> list = (List<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v7+8]
			if ((nint)0 != 0)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag = list._size < items.Length;
					object obj4 = !flag;
					if (obj4 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag2 = list._size < items.Length;
						object obj5 = !flag2;
						if (obj5 == null)
						{
							object obj6 = list._items + list._size;
							object obj7 = obj6 + 32;
							obj7 = _1;
							// not recovered: Method not found @1833880
							return;
						}
						goto IL_01ba;
					}
					// not recovered: Unmanaged memory load: [v60 @ X8_v7+8]
					((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)_1);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01ba;
		IL_01ba:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x193E2D8", Offset = "0x193A2D8", Length = "0x230")]
	private unsafe static void _0024EtRqUo()
	{
		// not recovered: Unmanaged memory load: [3CD4980]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5038]
		object obj2 = 0;
		float num = _0024ZMneaX;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4+98]
		object obj4 = 0;
		float num2 = num;
		// not recovered: Unmanaged memory load: [v62 @ X8_v5+4]
		float volume = num2 * 0f;
		AudioListener.volume = volume;
		object obj5 = obj;
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v67 @ X8_v6+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v8+8]
		Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v8+8]
		bool flag = (nint)0 == 0;
		object obj9 = !flag;
		Predicate<System.__Canon> predicate3 = default;
		if (obj9 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5028]
			object obj10 = 0;
			object obj11 = default;
			Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj8, (IntPtr)obj11);
			// not recovered: Unmanaged memory load: [3CD5030]
			obj11 = 0;
			nint num3 = (nint)obj11;
			object obj12 = obj2;
			// not recovered: Unmanaged memory load: [v135 @ X8_v23+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v135 @ X8_v23+98]
			object obj14 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			predicate = predicate2;
			predicate3 = predicate2;
		}
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+8]
		object obj17 = default;
		object obj18 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v69 @ X8_v7+8]
			int num4 = ((List<System.__Canon>)0).RemoveAll(predicate);
			object obj15 = obj;
			// not recovered: Unmanaged memory load: [v137 @ X8_v17+98]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v131 @ X8_v18+8]
			bool flag2 = (nint)0 == 0;
			nint num3 = 0;
			predicate3 = predicate;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v131 @ X8_v18+8]
				List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
				List<System.__Canon>.Enumerator enumerator2 = default;
				if (!enumerator2.MoveNext())
				{
					// not recovered: Method not found @277284C
					obj17 = 0;
					obj18 = 0;
					ex = (NullReferenceException)(&enumerator2);
					num3 = 0;
					predicate3 = null;
					ex2 = (NullReferenceException)(&enumerator2);
					goto IL_0213;
				}
				volume = _0024ZMneaX;
				NullReferenceException ex3 = new NullReferenceException();
				obj17 = 0;
				obj18 = 0;
				ex = (NullReferenceException)(&enumerator2);
				num3 = 0;
				predicate3 = null;
			}
		}
		ex2 = new NullReferenceException();
		goto IL_0280;
		IL_0413:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0280:
		// not recovered: Method not found @186C100
		object obj19;
		OutOfMemoryException ex4;
		if ((nint)predicate3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj17 = 1;
			obj19 = obj18;
		}
		else
		{
			bool flag3 = (nint)predicate3 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag3)
			{
				goto IL_0413;
			}
			// not recovered: Method not found @3AE3D70
			object obj20 = default;
			obj19 = obj20;
			// not recovered: Method not found @3AE3D80
			obj18 = obj20;
		}
		// not recovered: Method not found @277284C
		bool flag4 = obj19 == null;
		predicate3 = null;
		ex2 = ex;
		if (flag4)
		{
			goto IL_0213;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		predicate3 = null;
		ex4 = ex6;
		goto IL_0413;
		IL_0213:
		bool flag5 = obj17 == null;
		object obj21 = !flag5;
		if (obj21 == null)
		{
			return;
		}
		goto IL_0280;
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x193E680", Offset = "0x193A680", Length = "0xB8")]
	static Loudness()
	{
		// not recovered: Unmanaged memory load: [3CD4980]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5040]
		object obj2 = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj4 = 0;
		obj4 = 3212836864L;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+98]
		object obj6 = 0;
		_ = 1065353216;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
