using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

[Token(Token = "0x20000D9")]
public class Saves : MonoBehaviour
{
	[Token(Token = "0x20000DA")]
	private class _0024FWqbhs
	{
		[Token(Token = "0x400077A")]
		[FieldOffset(Offset = "0x10")]
		public Func<string> _0024LEBsON;

		[Token(Token = "0x400077B")]
		[FieldOffset(Offset = "0x18")]
		public float _0024ZnVdVv;

		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x1ACA800", Offset = "0x1AC6800", Length = "0x8")]
		public _0024FWqbhs()
		{
		}
	}

	[Token(Token = "0x4000772")]
	private const float _0024bGXEza = 60f;

	[Token(Token = "0x4000773")]
	private const float _0024LQWMJv = 20f;

	[Token(Token = "0x4000774")]
	private static Saves _0024WTnbjs;

	[Token(Token = "0x4000775")]
	private static float _0024hLwFGG;

	[Token(Token = "0x4000776")]
	private static bool _0024CWYMbU;

	[Token(Token = "0x4000777")]
	private static string _0024cCIbAE;

	[Token(Token = "0x4000778")]
	private static readonly Dictionary<string, _0024FWqbhs> _0024yGgVRZ;

	[Token(Token = "0x4000779")]
	private static Task _0024WVTKIC;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	[Token(Token = "0x60005DC")]
	[Address(RVA = "0x1ACA488", Offset = "0x1AC6488", Length = "0x1C8")]
	private static void Begin()
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		_ = 3212836864L;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj4 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v85 @ X8_v8+98]
		object obj7 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v85 @ X8_v8+98]
		object obj8 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		string persistentDataPath = Application.persistentDataPath;
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v128 @ X8_v11+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v128 @ X8_v11+98]
		object obj11 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj12 = obj;
		// not recovered: Unmanaged memory load: [v134 @ X8_v13+98]
		object obj13 = 0;
		if (!(UnityEngine.Object)obj13)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj14 = 0;
			object obj15 = default;
			GameObject gameObject = new GameObject((string)obj15);
			// not recovered: Unmanaged memory load: [3CDA348]
			obj15 = 0;
			// not recovered: Unmanaged memory load: [3CDA340]
			object obj16 = 0;
			// not recovered: Method not found @1E8AC94
			object obj17 = obj;
			// not recovered: Unmanaged memory load: [v152 @ X8_v21+98]
			object obj18 = 0;
			object obj19 = default;
			obj18 = obj19;
			object obj20 = obj;
			// not recovered: Method not found @1833880
			object obj21 = obj;
			// not recovered: Unmanaged memory load: [v157 @ X8_v24+98]
			object obj22 = 0;
			GameObject target = ((Component)obj22).gameObject;
			UnityEngine.Object.DontDestroyOnLoad(target);
		}
	}

	[Token(Token = "0x60005DD")]
	[Address(RVA = "0x1AB9CF0", Offset = "0x1AB5CF0", Length = "0xDC")]
	public static void _0024BwxHZw()
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v61 @ X8_v6+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v62 @ X8_v7+C]
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [v62 @ X8_v7+8]
				if ((nint)0 < (nint)0)
				{
					float unscaledTime = Time.unscaledTime;
					object obj6 = obj;
					// not recovered: Unmanaged memory load: [v123 @ X8_v10+98]
					object obj7 = 0;
					float num = unscaledTime + 1.1146363E+09f;
				}
				return;
			}
		}
		PlayerPrefs.Save();
	}

	[Token(Token = "0x60005DE")]
	[Address(RVA = "0x1AC9AE8", Offset = "0x1AC5AE8", Length = "0x268")]
	public static string _0024DQyVbm(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDA2E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj2 = 0;
		object obj3 = new object();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v63 @ X0_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDA2F8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v4+10]
		string path = (string)0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v4+10]
		bool flag = (nint)0 == 0;
		object obj7 = !flag;
		if (obj7 == null)
		{
			string persistentDataPath = Application.persistentDataPath;
			path = persistentDataPath;
		}
		string path2 = _1 + (string)obj6;
		string path3 = Path.Combine(path, path2);
		string result;
		if (File.Exists(path3))
		{
			string text = File.ReadAllText(path3);
			result = text;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD99F0]
			object obj8 = 0;
			bool flag2 = PlayerPrefs.HasKey(_1);
			result = (string)obj8;
			if (flag2)
			{
				string text2 = PlayerPrefs.GetString(_1, (string)obj8);
				if (obj3 == null)
				{
					throw new NullReferenceException();
				}
				object obj9 = obj3 + 16;
				obj9 = text2;
				// not recovered: Method not found @1833880
				PlayerPrefs.DeleteKey(_1);
				// not recovered: Unmanaged memory load: [3CD7FB0]
				object obj10 = 0;
				object obj11 = default;
				Func<System.__Canon> _2 = new Func<System.__Canon>(obj3, (IntPtr)obj11);
				// not recovered: Unmanaged memory load: [3CDA2F0]
				obj11 = 0;
				_0024LdrHIc(_1, (Func<string>)(object)_2);
				result = (string)obj9;
			}
		}
		return result;
	}

	[Token(Token = "0x60005DF")]
	[Address(RVA = "0x1AC3990", Offset = "0x1ABF990", Length = "0x1A4")]
	public static void _0024LdrHIc(string _1, Func<string> _2)
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v4+C]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CDA110]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v4+18]
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
			// not recovered: Indirect call: _2.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			string _3 = default;
			_0024lcofDi(_1, _3);
			return;
		}
		// not recovered: Unmanaged memory load: [3CDA118]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v4+18]
		if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
		{
			object obj6 = value + 16;
			obj6 = _2;
			// not recovered: Method not found @1833880
			return;
		}
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v156 @ X8_v9+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CDA128]
		object obj9 = 0;
		object obj10 = new object();
		object obj11 = obj10 + 16;
		obj11 = _2;
		// not recovered: Method not found @1833880
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + 20f;
		// not recovered: Unmanaged memory load: [v101 @ X8_v10+18]
		((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1] = (System.__Canon)obj10;
	}

	[Token(Token = "0x60005E0")]
	[Address(RVA = "0x1ACA808", Offset = "0x1AC6808", Length = "0x368")]
	private unsafe void Update()
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		float unscaledTime = Time.unscaledTime;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v127 @ X0_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v134 @ X8_v41+8]
		double num = 0.0;
		// not recovered: Unmanaged memory load: [v134 @ X8_v41+8]
		double num2;
		double num3;
		NullReferenceException ex;
		double num4 = default;
		if ((nint)0 >= (nint)0)
		{
			// not recovered: Unmanaged memory load: [v134 @ X8_v41+8]
			bool flag = !(unscaledTime < 0f);
			// not recovered: Unmanaged memory load: [v134 @ X8_v41+8]
			num2 = 0.0;
			num3 = num4;
			if (flag)
			{
				goto IL_010e;
			}
			bool flag2 = TeleportFade._0024ZMneaX;
			obj2 = obj;
			if (flag2)
			{
				// not recovered: Unmanaged memory load: [v127 @ X0_v5+98]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v134 @ X8_v41+8]
				object obj4 = 0 + 3262119936L;
				num2 = (double)obj4 + 5.0;
				bool flag3 = !((double)unscaledTime > num2);
				num3 = 5.0;
				num = num2;
				num4 = 5.0;
				ex = (NullReferenceException)3262119936L;
				if (!flag3)
				{
					goto IL_010e;
				}
			}
		}
		goto IL_071b;
		IL_07dd:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_053f:
		NullReferenceException ex2 = new NullReferenceException();
		double num5 = 0.0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		object obj5 = 0;
		NullReferenceException ex3 = (NullReferenceException)(&enumerator);
		nint num6 = unchecked((nint)null);
		double num7 = default;
		num4 = num7;
		ex = (NullReferenceException)(&enumerator);
		goto IL_0584;
		IL_0584:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0592;
		IL_010e:
		_ = 3212836864L;
		PlayerPrefs.Save();
		obj2 = obj;
		num = num2;
		num4 = num3;
		ex = (NullReferenceException)3212836864L;
		goto IL_071b;
		IL_071b:
		// not recovered: Unmanaged memory load: [v127 @ X0_v5+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v137 @ X8_v6+18]
		bool flag4 = (nint)0 == 0;
		num5 = num7;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
		object obj11;
		Action action;
		if (!flag4)
		{
			// not recovered: Method not found @26BEC84
			object obj7 = default;
			if (obj7 == null)
			{
				return;
			}
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v275 @ X8_v18+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v204 @ X8_v20+20]
			bool flag5 = (nint)0 == 0;
			num6 = unchecked((nint)null);
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [v204 @ X8_v20+20]
				if (!((Task)0).IsCompleted)
				{
					return;
				}
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v480 @ X8_v38+98]
				obj9 = 0;
				num6 = unchecked((nint)null);
			}
			// not recovered: Unmanaged memory load: [v204 @ X8_v20+18]
			bool flag6 = (nint)0 == 0;
			num5 = num7;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [v204 @ X8_v20+18]
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = ((Dictionary<System.__Canon, System.__Canon>)0).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CDA360]
				action = (Action)0;
				enumerator3 = enumerator2;
				object obj12 = default;
				while (true)
				{
					bool flag7 = enumerator.MoveNext();
					bool flag8 = !flag7;
					ex = (NullReferenceException)(&enumerator);
					if (flag8)
					{
						break;
					}
					obj11 = new object();
					if (obj12 != null)
					{
						// not recovered: Unmanaged memory load: [v518 @ stack_-58+18]
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						// not recovered: Unmanaged memory load: [v518 @ stack_-58+18]
						if (unscaledTime < 0f)
						{
							continue;
						}
						goto IL_0296;
					}
					goto IL_053f;
				}
				goto IL_04cf;
			}
		}
		goto IL_0584;
		IL_05bd:
		NullReferenceException ex5 = new NullReferenceException();
		object obj13;
		NullReferenceException ex6;
		if (num6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num5 = 1.0;
			obj13 = obj5;
		}
		else
		{
			bool flag9 = num6 != 1;
			ex6 = ex5;
			if (flag9)
			{
				goto IL_07dd;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj5 = obj14;
		}
		// not recovered: Method not found @27AFA94
		bool flag10 = obj13 == null;
		num6 = unchecked((nint)null);
		ex4 = ex3;
		if (flag10)
		{
			goto IL_0515;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num6 = unchecked((nint)null);
		ex6 = (NullReferenceException)(object)ex7;
		goto IL_07dd;
		IL_0296:
		bool flag11 = obj11 == null;
		num5 = 0.0;
		enumerator = enumerator2;
		obj5 = 0;
		ex3 = (NullReferenceException)(&enumerator);
		num6 = unchecked((nint)null);
		num4 = num7;
		ex = (NullReferenceException)(&enumerator);
		if (flag11)
		{
			goto IL_05a1;
		}
		action = (Action)(obj11 + 16);
		action = (Action)num7;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v518 @ stack_-58+10]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v518 @ stack_-58+10]
		bool flag12 = (nint)0 == 0;
		num5 = 0.0;
		enumerator = enumerator2;
		obj5 = 0;
		ex3 = (NullReferenceException)(&enumerator);
		num6 = (nint)num7;
		num4 = num7;
		ex = (NullReferenceException)(&enumerator);
		if (flag12)
		{
			goto IL_05af;
		}
		// not recovered: Unmanaged memory load: [v450 @ X8_v24+18]
		ex = (NullReferenceException)0;
		// not recovered: Indirect call: [v450 @ X8_v24+18] (should have been resolved before IL gen)
		object obj16 = obj11 + 24;
		IntPtr intPtr = default;
		obj16 = (nint)intPtr;
		// not recovered: Method not found @1833880
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v596 @ X8_v25+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v477 @ X8_v26+18]
		bool flag13 = (nint)0 == 0;
		num5 = 0.0;
		enumerator = enumerator2;
		obj5 = 0;
		ex3 = (NullReferenceException)(&enumerator);
		num6 = intPtr;
		num4 = num7;
		if (!flag13)
		{
			// not recovered: Unmanaged memory load: [v477 @ X8_v26+18]
			bool flag14 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)action);
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj19 = 0;
			object obj20 = default;
			Action action2 = new Action(obj11, (IntPtr)obj20);
			// not recovered: Unmanaged memory load: [3CDA358]
			obj20 = 0;
			Task data = Task.Run(action2);
			object obj21 = obj;
			// not recovered: Unmanaged memory load: [v619 @ X8_v36+98]
			ex = (NullReferenceException)0;
			((Exception)ex)._data = (IDictionary)data;
			// not recovered: Unmanaged memory load: [v619 @ X8_v36+98]
			object obj22 = (nint)0 + (nint)32;
			// not recovered: Method not found @1833880
			goto IL_04cf;
		}
		goto IL_05bd;
		IL_05a1:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_05af;
		IL_05af:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_05bd;
		IL_0592:
		// not recovered: Method not found @186C100
		goto IL_05a1;
		IL_04cf:
		// not recovered: Method not found @27AFA94
		num5 = 0.0;
		enumerator = enumerator2;
		obj5 = 0;
		ex3 = (NullReferenceException)(&enumerator);
		num6 = unchecked((nint)null);
		num4 = num7;
		ex4 = (NullReferenceException)(&enumerator);
		goto IL_0515;
		IL_0515:
		bool flag15 = num5 == 0.0;
		object obj23 = !flag15;
		if (obj23 == null)
		{
			return;
		}
		goto IL_0592;
	}

	[Token(Token = "0x60005E1")]
	[Address(RVA = "0x1ACA658", Offset = "0x1AC6658", Length = "0x1A8")]
	private static void _0024lcofDi(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CDA2F8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA350]
		object obj5 = 0;
		string path = _1 + (string)obj3;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4+10]
		string text = Path.Combine((string)0, path);
		string path2 = text + (string)obj5;
		File.WriteAllText(path2, _2);
		string sourceFileName = text + (string)obj5;
		File.Copy(sourceFileName, text, overwrite: true);
	}

	[Token(Token = "0x60005E2")]
	[Address(RVA = "0x1ACAB78", Offset = "0x1AC6B78", Length = "0x204")]
	private unsafe void _0024jcuAMt()
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X0_v8+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+20]
		bool flag = (nint)0 == 0;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		string text;
		string text2 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+20]
			bool isCompleted = ((Task)0).IsCompleted;
			obj2 = obj;
			bool flag2 = !isCompleted;
			object obj4 = !flag2;
			num = 0;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v52 @ X0_v8+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v59 @ X8_v28+20]
				bool flag3 = (nint)0 == 0;
				text = text2;
				num = 0;
				if (flag3)
				{
					goto IL_02c4;
				}
				// not recovered: Unmanaged memory load: [v59 @ X8_v28+20]
				bool flag4 = ((Task)0).Wait(1000);
				obj2 = obj;
				num = 1000;
			}
		}
		// not recovered: Unmanaged memory load: [v52 @ X0_v8+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v61 @ X8_v13+18]
		bool flag5 = (nint)0 == 0;
		text = text2;
		if (flag5)
		{
			goto IL_02c4;
		}
		// not recovered: Unmanaged memory load: [v61 @ X8_v13+18]
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)0).GetEnumerator();
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		object obj7 = default;
		string _ = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
		object obj9 = default;
		NullReferenceException ex3 = default;
		string text3;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4;
		while (enumerator2.MoveNext())
		{
			if (obj7 != null)
			{
				// not recovered: Unmanaged memory load: [v216 @ stack_-38+10]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v216 @ stack_-38+10]
				if ((nint)0 != 0)
				{
					// not recovered: Indirect call: [v198 @ X8_v20+18] (should have been resolved before IL gen)
					_0024lcofDi(text2, _);
					continue;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			NullReferenceException ex2 = new NullReferenceException();
			text = null;
			enumerator2 = enumerator3;
			obj9 = 0;
			text3 = text2;
			enumerator4 = enumerator3;
			ex3 = (NullReferenceException)(&enumerator2);
			num = 0;
			goto IL_02c4;
		}
		// not recovered: Method not found @27AFA94
		text = null;
		enumerator2 = enumerator3;
		obj9 = 0;
		text3 = text2;
		enumerator4 = enumerator3;
		ex3 = (NullReferenceException)(&enumerator2);
		num = 0;
		NullReferenceException ex4 = (NullReferenceException)(&enumerator2);
		object obj10 = 5;
		goto IL_048e;
		IL_048e:
		bool flag6 = text == null;
		object obj11 = !flag6;
		if (obj11 == null)
		{
			if ((nint)obj10 != 5)
			{
				bool flag7 = obj10 == null;
				object obj12 = !flag7;
				if (obj12 != null)
				{
					return;
				}
			}
			object obj13 = obj;
			// not recovered: Unmanaged memory load: [v295 @ X8_v8+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v145 @ X8_v9+18]
			if ((nint)0 != 0)
			{
				// not recovered: Method not found @26BF84C
				object obj15 = obj;
				// not recovered: Unmanaged memory load: [v336 @ X8_v10+98]
				object obj16 = 0;
				long num2 = 3212836864L;
				PlayerPrefs.Save();
				return;
			}
			goto IL_02c4;
		}
		goto IL_02d2;
		IL_02c4:
		ex4 = new NullReferenceException();
		goto IL_02d2;
		IL_046b:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02d2:
		// not recovered: Method not found @186C100
		object obj17;
		OutOfMemoryException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text = (string)1;
			obj17 = obj9;
		}
		else
		{
			bool flag8 = num != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag8)
			{
				goto IL_046b;
			}
			// not recovered: Method not found @3AE3D70
			object obj18 = default;
			obj17 = obj18;
			// not recovered: Method not found @3AE3D80
			obj9 = obj18;
		}
		// not recovered: Method not found @27AFA94
		bool flag9 = obj17 == null;
		object obj19 = !flag9;
		if (obj19 == null)
		{
			num = 0;
			ex4 = ex3;
			obj10 = 0;
			goto IL_048e;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num = 0;
		ex5 = ex7;
		goto IL_046b;
	}

	[Token(Token = "0x60005E3")]
	[Address(RVA = "0x1ACAD7C", Offset = "0x1AC6D7C", Length = "0x7C")]
	private void OnApplicationPause(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		Saves saves = (Saves)obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3 (Saves)+98]
		object obj2 = 0;
		if (_1)
		{
			saves._0024jcuAMt();
		}
	}

	[Token(Token = "0x60005E4")]
	[Address(RVA = "0x1ACADF8", Offset = "0x1AC6DF8", Length = "0x5C")]
	private void OnApplicationQuit()
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		Saves saves = (Saves)obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3 (Saves)+98]
		object obj2 = 0;
		_ = 1;
		saves._0024jcuAMt();
	}

	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x1ACAE54", Offset = "0x1AC6E54", Length = "0x8")]
	public Saves()
	{
	}

	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x1ACAE5C", Offset = "0x1AC6E5C", Length = "0xA8")]
	static Saves()
	{
		// not recovered: Unmanaged memory load: [3CD5020]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA368]
		object obj2 = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj4 = 0;
		_ = 3212836864L;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj7 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
	}
}
