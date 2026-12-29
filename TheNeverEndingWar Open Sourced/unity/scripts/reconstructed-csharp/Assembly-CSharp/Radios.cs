using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(660)]
[Token(Token = "0x20000BA")]
public class Radios : MonoBehaviour
{
	[Token(Token = "0x20000BB")]
	private class _0024QMZTVt
	{
		[Token(Token = "0x4000698")]
		[FieldOffset(Offset = "0x10")]
		public string _0024cDWydN;

		[Token(Token = "0x4000699")]
		[FieldOffset(Offset = "0x18")]
		public bool _0024HzDnRC;

		[Token(Token = "0x400069A")]
		[FieldOffset(Offset = "0x19")]
		public bool _0024VwsiyH;

		[Token(Token = "0x400069B")]
		[FieldOffset(Offset = "0x1C")]
		public int _0024bcebMj;

		[Token(Token = "0x400069C")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024jyNVBw;

		[Token(Token = "0x400069D")]
		[FieldOffset(Offset = "0x28")]
		public GameObject _0024FOTYiy;

		[Token(Token = "0x400069E")]
		[FieldOffset(Offset = "0x30")]
		public Renderer _0024LWDqrP;

		[Token(Token = "0x600053C")]
		[Address(RVA = "0x1ABAB9C", Offset = "0x1AB6B9C", Length = "0x8")]
		public _0024QMZTVt()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000688")]
	private static Radios _0024PdZVjo;

	[Token(Token = "0x4000689")]
	public const byte _0024bUJFNP = 48;

	[Token(Token = "0x400068A")]
	[FieldOffset(Offset = "0x20")]
	public GameObject model;

	[Token(Token = "0x400068B")]
	[FieldOffset(Offset = "0x28")]
	public GunShape shape;

	[Token(Token = "0x400068C")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip beep;

	[Token(Token = "0x400068D")]
	[FieldOffset(Offset = "0x38")]
	public Vector3 chest;

	[Token(Token = "0x400068E")]
	[FieldOffset(Offset = "0x44")]
	public Vector3 chestTurn;

	[Token(Token = "0x400068F")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 holdTurn;

	[Token(Token = "0x4000690")]
	[FieldOffset(Offset = "0x5C")]
	public float chestReach;

	[Token(Token = "0x4000691")]
	[FieldOffset(Offset = "0x60")]
	private readonly Dictionary<string, _0024QMZTVt> _0024mcWLJG;

	[Token(Token = "0x4000692")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<string> _0024zaoiVK;

	[Token(Token = "0x4000693")]
	[FieldOffset(Offset = "0x70")]
	private readonly byte[] _0024vvJSJP;

	[Token(Token = "0x4000694")]
	[FieldOffset(Offset = "0x78")]
	private readonly _0024QMZTVt _0024OxuyRe;

	[Token(Token = "0x4000695")]
	[FieldOffset(Offset = "0x80")]
	private MaterialPropertyBlock _0024OYAovf;

	[Token(Token = "0x4000696")]
	[FieldOffset(Offset = "0x88")]
	private float _0024aXiult;

	[Token(Token = "0x4000697")]
	private static int _0024pvFPKE;

	[Token(Token = "0x170000B7")]
	public static Radios _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x1AB9568", Offset = "0x1AB5568", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Radios)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x1AB95C0", Offset = "0x1AB55C0", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000B8")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000527")]
		[Address(RVA = "0x1AB9628", Offset = "0x1AB5628", Length = "0x11C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3)
			{
				return false;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v131 @ X0_v14+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v134 @ X8_v13+78]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v134 @ X8_v13+78]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v155 @ X8_v15+20]
					bool flag = (nint)0 == 0;
					return !flag;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x170000B9")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x1AB9BA0", Offset = "0x1AB5BA0", Length = "0x9C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+8]
			object obj5 = 0 & 0x80000000L;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD9F88]
				object key = 0;
				int num = PlayerPrefs.GetInt((string)key, 1);
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v77 @ X8_v10+8]
				obj4 = 0;
			}
			object obj9 = obj4 - 1;
			return obj9 == null;
		}
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x1AB9C3C", Offset = "0x1AB5C3C", Length = "0xB4")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CD9F88]
			object key = 0;
			// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v5+8]
			PlayerPrefs.SetInt((string)key, 0);
			Saves._0024BwxHZw();
		}
	}

	[Token(Token = "0x170000BA")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x1AB9DCC", Offset = "0x1AB5DCC", Length = "0x11C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3)
			{
				return false;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v131 @ X0_v14+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v134 @ X8_v13+78]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v134 @ X8_v13+78]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v155 @ X8_v15+18]
					bool flag = (nint)0 == 0;
					return !flag;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x1AB9744", Offset = "0x1AB5744", Length = "0xD0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6550]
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
		object obj6 = this + 128;
		obj6 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000529")]
	[Address(RVA = "0x1AB9814", Offset = "0x1AB5814", Length = "0xEC")]
	private static bool _0024HszPnz(RemotePlayer _1)
	{
		if ((bool)_1)
		{
			bool flag = Traitors._0024RNniif;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				if ((object)_1 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				int num = (int)(_1._0024JArvWr & 0x80000000L);
				bool flag3 = num == 0;
				object obj2 = !flag3;
				if (obj2 == null)
				{
					// not recovered: Unmanaged memory load: [3CD48A0]
					object obj3 = 0;
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v141 @ X0_v16+98]
					object obj5 = 0;
					int num2 = _1._0024JArvWr;
					// not recovered: Unmanaged memory load: [v143 @ X8_v9+10]
					object obj6 = (nint)num2 - (nint)0;
					return obj6 == null;
				}
			}
		}
		return false;
	}

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x1AB9900", Offset = "0x1AB5900", Length = "0x16C")]
	public static bool _0024tGCUEs(RemotePlayer _1)
	{
		// not recovered: Unmanaged memory load: [3CD6550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && _0024HszPnz(_1))
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v189 @ X0_v17+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null && (object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [v192 @ X8_v14+60]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v192 @ X8_v14+60]
					if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1.Id, out var value))
					{
						goto IL_0141;
					}
					if (value != null)
					{
						// not recovered: Unmanaged memory load: [v91 @ stack_-28_v5 (System.__Canon)+18]
						bool flag = (nint)0 == 0;
						return !flag;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0141;
		IL_0141:
		return false;
	}

	[Token(Token = "0x600052B")]
	[Address(RVA = "0x1AB9A6C", Offset = "0x1AB5A6C", Length = "0x134")]
	public static bool _0024DFEktq(RemotePlayer _1)
	{
		// not recovered: Unmanaged memory load: [3CD6550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v86 @ X0_v14+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v127 @ X8_v13+78]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v127 @ X8_v13+78]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v129 @ X8_v15+18]
					if ((nint)0 != 0)
					{
						return _0024HszPnz(_1);
					}
					goto IL_00b5;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00b5;
		IL_00b5:
		return false;
	}

	[Token(Token = "0x600052F")]
	[Address(RVA = "0x1AB9EE8", Offset = "0x1AB5EE8", Length = "0xD0")]
	private Vector3 _0024MiTlRS(Transform _1, float _2)
	{
		Vector3 vector = GunHands._0024HBTQUV(_1);
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion quaternion = (Quaternion)(_2 * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		return quaternion * chest;
	}

	[Token(Token = "0x6000530")]
	[Address(RVA = "0x1AB9FB8", Offset = "0x1AB5FB8", Length = "0x20C")]
	public static bool _0024wgYzKh(Vector3 _1, out Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD6550]
		object obj = 0;
		_2.x = (float)_1;
		float y = default;
		_2.y = y;
		float z = default;
		_2.z = z;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v106 @ X0_v10+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		if (!(UnityEngine.Object)obj4 || !(UnityEngine.Object)obj7)
		{
			goto IL_025f;
		}
		if (obj4 != null)
		{
			// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+78]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+78]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v139 @ X8_v15+18]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v139 @ X8_v15+19]
					bool flag = (nint)0 == 0;
					object obj10 = !flag;
					if (obj10 == null)
					{
						bool flag2 = GunHands._0024IVYkWz;
						bool flag3 = !flag2;
						object obj11 = !flag3;
						if (obj11 == null)
						{
							Camera main = Camera.main;
							if ((bool)main)
							{
								Camera main2 = Camera.main;
								if ((object)main2 != null)
								{
									Transform _3 = main2.transform;
									if (obj7 != null)
									{
										// not recovered: Unmanaged memory load: [v111 @ X21_v5 (UnityEngine.Object)+1D8]
										Vector3 vector = ((Radios)obj4)._0024MiTlRS(_3, 0f);
										// not recovered: Unmanaged memory load: [v111 @ X21_v5 (UnityEngine.Object)+1D8]
										_2.x = 0f;
										_2.y = y;
										_2.z = z;
										// not recovered: Method not found @1963D4C
										// not recovered: Unmanaged memory load: [A1DC98]
										object obj12 = _1 - 0;
										return (nint)obj12 < 0;
									}
								}
								goto IL_026d;
							}
						}
					}
				}
				goto IL_025f;
			}
		}
		goto IL_026d;
		IL_026d:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_025f:
		return false;
	}

	[Token(Token = "0x6000531")]
	[Address(RVA = "0x1ABA1C4", Offset = "0x1AB61C4", Length = "0x228")]
	public static bool _0024lzFggp(GunHands._0024ZSYPRu _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD6550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Camera main = Camera.main;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_032c;
			}
			// not recovered: Unmanaged memory load: [v80 @ X20_v3 (UnityEngine.Object)+20]
			if ((bool)(UnityEngine.Object)0 && (bool)main)
			{
				// not recovered: Unmanaged memory load: [v80 @ X20_v3 (UnityEngine.Object)+78]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v80 @ X20_v3 (UnityEngine.Object)+78]
				if ((nint)0 == 0)
				{
					goto IL_032c;
				}
				// not recovered: Unmanaged memory load: [v170 @ X8_v12+18]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v170 @ X8_v12+19]
					bool flag = (nint)0 == 0;
					object obj6 = !flag;
					if (obj6 == null)
					{
						bool flag2 = GunHands._0024IVYkWz;
						bool flag3 = !flag2;
						object obj7 = !flag3;
						if (obj7 == null)
						{
							if (_1 != null && (object)main != null)
							{
								Transform _3 = main.transform;
								Vector3 vector = ((Radios)obj3)._0024MiTlRS(_3, _2);
								// not recovered: Method not found @1963D4C
								Vector3 vector2 = _1._0024qEJIHU;
								// not recovered: Unmanaged memory load: [v80 @ X20_v3 (UnityEngine.Object)+5C]
								if (vector2 > (object)0)
								{
									goto IL_026f;
								}
								// not recovered: Method not found @1963E98
								GunHands gunHands = default;
								if ((object)gunHands != null)
								{
									if (gunHands._0024cTRcXz(_1, (float)_1._0024qEJIHU))
									{
										goto IL_026f;
									}
									// not recovered: Unmanaged memory load: [v80 @ X20_v3 (UnityEngine.Object)+78]
									if ((nint)0 != 0)
									{
										_ = 1;
										// not recovered: Unmanaged memory load: [v80 @ X20_v3 (UnityEngine.Object)+78]
										if ((nint)0 != 0)
										{
											_ = _1._0024hlTGix;
											_1._0024FskLXs = true;
											int _4 = _1._0024hlTGix;
											// not recovered: Unmanaged memory load: [A1DC98]
											nint num = 0;
											// not recovered: Unmanaged memory load: [A1DBBC]
											GunHands._0024HuNPDX(_4, num, 0f);
											((Radios)obj3)._0024UwtgZd(true);
											return true;
										}
									}
								}
							}
							goto IL_032c;
						}
					}
				}
			}
		}
		goto IL_026f;
		IL_032c:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_026f:
		return false;
	}

	[Token(Token = "0x6000532")]
	[Address(RVA = "0x1ABA558", Offset = "0x1AB6558", Length = "0x100")]
	public static void _0024ECPdoz(GunHands._0024ZSYPRu _1)
	{
		// not recovered: Unmanaged memory load: [3CD6550]
		object obj = 0;
		_1._0024FskLXs = false;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v103 @ X0_v8+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v63 @ X19_v6 (UnityEngine.Object)+78]
			object obj5 = 0;
			_ = 0;
			// not recovered: Unmanaged memory load: [v63 @ X19_v6 (UnityEngine.Object)+78]
			object obj6 = 0;
			_ = 0;
			((Radios)obj3)._0024UwtgZd(true);
		}
	}

	[Token(Token = "0x6000533")]
	[Address(RVA = "0x1ABA658", Offset = "0x1AB6658", Length = "0x124")]
	private void _0024XssoEA(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		if (obj != null)
		{
			goto IL_012b;
		}
		_0024QMZTVt obj2 = _0024OxuyRe;
		if (_0024OxuyRe != null)
		{
			if (~(obj2._0024VwsiyH ? 1u : 0u) != 0)
			{
				goto IL_012b;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v104 @ X0_v12+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				_0024QMZTVt obj7 = _0024OxuyRe;
				if (_0024OxuyRe != null)
				{
					// not recovered: Unmanaged memory load: [v110 @ X8_v14+118]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v110 @ X8_v14+118]
					if ((nint)0 != 0)
					{
						int num = obj7._0024bcebMj;
						// not recovered: Unmanaged memory load: [v111 @ X8_v15+18]
						bool flag2 = (nint)num < (nint)0;
						object obj9 = !flag2;
						if (obj9 == null)
						{
							// not recovered: Unmanaged memory load: [v110 @ X8_v14+118]
							object obj10 = (nint)0 + (nint)obj7._0024bcebMj;
							// not recovered: Unmanaged memory load: [v85 @ X8_v16+20]
							_0024ECPdoz((GunHands._0024ZSYPRu)0);
							goto IL_012b;
						}
						goto IL_017b;
					}
				}
			}
		}
		goto IL_016d;
		IL_017b:
		throw new IndexOutOfRangeException();
		IL_012b:
		_0024QMZTVt obj11 = _0024OxuyRe;
		if (_0024OxuyRe != null)
		{
			obj11._0024HzDnRC = _1;
			_0024UwtgZd(_1: true);
			return;
		}
		goto IL_016d;
		IL_016d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_017b;
	}

	[Token(Token = "0x6000534")]
	[Address(RVA = "0x1ABA3EC", Offset = "0x1AB63EC", Length = "0x16C")]
	private void _0024UwtgZd(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		float num = time + 2.5f;
		_0024aXiult = num;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X0_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024vvJSJP != null)
		{
			byte[] array = default;
			array[0] = 48;
			_0024QMZTVt obj4 = _0024OxuyRe;
			if (_0024OxuyRe != null && _0024vvJSJP != null)
			{
				object obj5 = (obj4._0024VwsiyH ? 1u : 0u) << 1;
				int num2 = obj5 | obj4._0024bcebMj;
				int num3 = num2 | (obj4._0024HzDnRC ? 1 : 0);
				int num4 = num3 | (obj4._0024jyNVBw ? 1 : 0);
				byte[] array2 = default;
				array2[1] = (byte)num4;
				if (obj3 != null)
				{
					((PlayerNetwork)obj3)._0024JyIUcS(_0024vvJSJP, 2, _1);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x1ABA77C", Offset = "0x1AB677C", Length = "0x420")]
	public void _0024OthyNu(string _1, byte[] _2, int _3)
	{
		if (_3 < 2)
		{
			return;
		}
		object obj4 = default;
		if (_0024mcWLJG != null)
		{
			// not recovered: Unmanaged memory load: [3CD9F80]
			object obj = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024mcWLJG).TryGetValue((System.__Canon)(object)_1, out System.__Canon _);
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 != null)
			{
				goto IL_0109;
			}
			// not recovered: Unmanaged memory load: [3CD9F98]
			object obj3 = 0;
			obj4 = new object();
			if (obj4 != null)
			{
				object obj5 = obj4 + 16;
				obj5 = _1;
				// not recovered: Method not found @1833880
				if (_0024mcWLJG != null)
				{
					((Dictionary<System.__Canon, System.__Canon>)(object)_0024mcWLJG)[(System.__Canon)(object)_1] = (System.__Canon)obj4;
					goto IL_0109;
				}
			}
		}
		goto IL_0522;
		IL_0522:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_0598:
		AudioClip _4;
		Vector3 _5;
		float _6;
		float _7;
		float _8;
		float _9;
		GunFX._0024kVGREa(_4, _5, _6, _7, _8, _9);
		return;
		IL_0109:
		if (_2 != null && obj4 != null)
		{
			int num = _2[1] & 1;
			int num2 = _2[1] >> 1;
			int num3 = num2 & 1;
			int num4 = _2[1] >> 2;
			int num5 = num4 & 1;
			int num6 = _2[1] >> 3;
			int num7 = num6 & 1;
			int num8 = num7 ^ 1;
			// not recovered: Unmanaged memory load: [v190 @ X0_v77 (System.Object)+20]
			int num9 = (int)((nint)num8 | (nint)0);
			bool flag3 = num9 == 0;
			object obj6 = !flag3;
			if (obj6 != null || !beep)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v364 @ X0_v18+98]
			object obj9 = 0;
			bool flag4 = (UnityEngine.Object)obj9;
			bool flag5 = !flag4;
			UnityEngine.Object obj10 = null;
			if (!flag5)
			{
				object obj11 = obj7;
				// not recovered: Unmanaged memory load: [v398 @ X0_v61+98]
				object obj12 = 0;
				if (obj12 == null)
				{
					goto IL_0522;
				}
				RemotePlayer remotePlayer = ((PlayerNetwork)obj12)._0024AynqvE(_1);
				obj10 = remotePlayer;
			}
			if ((bool)obj10 && _0024DFEktq((RemotePlayer)obj10))
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					Camera main2 = Camera.main;
					if ((object)main2 != null)
					{
						Transform _10 = main2.transform;
						Camera main3 = Camera.main;
						if ((object)main3 != null)
						{
							Transform _11 = main3.transform;
							float num10 = GunHands._0024odnYlF(_11);
							Vector3 vector = _0024MiTlRS(_10, num10);
							// not recovered: Unmanaged memory load: [A1DC98]
							_6 = 0f;
							// not recovered: Unmanaged memory load: [A1D90C]
							_8 = 0f;
							_9 = 8f;
							_7 = 1f;
							_5 = (Vector3)num10;
							_4 = beep;
							goto IL_0598;
						}
					}
					goto IL_0522;
				}
			}
			if (obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v190 @ X0_v77 (System.Object)+28]
				if (!(UnityEngine.Object)0)
				{
					return;
				}
				if (obj4 != null)
				{
					// not recovered: Unmanaged memory load: [v190 @ X0_v77 (System.Object)+28]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v190 @ X0_v77 (System.Object)+28]
						Transform transform = ((GameObject)0).transform;
						if ((object)transform != null)
						{
							Vector3 position = transform.position;
							// not recovered: Unmanaged memory load: [A1DF3C]
							_6 = 0f;
							// not recovered: Unmanaged memory load: [A1D90C]
							_8 = 0f;
							_9 = 8f;
							_7 = 1f;
							Vector3 vector2 = default;
							_5 = vector2;
							_4 = beep;
							goto IL_0598;
						}
					}
				}
			}
		}
		goto IL_0522;
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x1ABABA4", Offset = "0x1AB6BA4", Length = "0x24C")]
	private GameObject _0024CLomAz(_0024QMZTVt _1, bool _2)
	{
		object obj;
		GameObject result;
		if (_2)
		{
			if (_1 != null)
			{
				obj = _1 + 40;
				bool flag = (UnityEngine.Object)obj;
				bool flag2 = !flag;
				object obj2 = !flag2;
				if (obj2 != null)
				{
					goto IL_016f;
				}
				GameObject gameObject = _0024PKGcWB();
				obj = gameObject;
				// not recovered: Method not found @1833880
				if (obj != null)
				{
					Transform transform = ((GameObject)obj).transform;
					if ((object)transform != null)
					{
						// not recovered: Unmanaged memory load: [3CD9FA0]
						object n = 0;
						Transform transform2 = transform.Find((string)n);
						bool flag3 = transform2;
						bool flag4 = !flag3;
						object obj3 = 0;
						if (!flag4)
						{
							if ((object)transform2 == null)
							{
								goto IL_03d0;
							}
							// not recovered: Unmanaged memory load: [3CD4968]
							object obj4 = 0;
							// not recovered: Method not found @1E45870
							object obj5 = default;
							obj3 = obj5;
						}
						object obj6 = _1 + 48;
						obj6 = obj3;
						// not recovered: Method not found @1833880
						goto IL_016f;
					}
				}
			}
		}
		else if (_1 != null)
		{
			bool flag5 = _1._0024FOTYiy;
			bool flag6 = !flag5;
			result = null;
			if (!flag6)
			{
				if ((object)_1._0024FOTYiy == null)
				{
					goto IL_03d0;
				}
				bool activeSelf = _1._0024FOTYiy.activeSelf;
				bool flag7 = !activeSelf;
				result = null;
				if (!flag7)
				{
					if ((object)_1._0024FOTYiy == null)
					{
						goto IL_03d0;
					}
					_1._0024FOTYiy.SetActive(value: false);
					result = null;
				}
			}
			goto IL_0455;
		}
		goto IL_03d0;
		IL_0455:
		return result;
		IL_016f:
		if (obj != null)
		{
			bool activeSelf2 = ((GameObject)obj).activeSelf;
			bool flag8 = !activeSelf2;
			object obj7 = !flag8;
			if (obj7 == null)
			{
				if (obj == null)
				{
					goto IL_03d0;
				}
				((GameObject)obj).SetActive(true);
			}
			if (!_1._0024LWDqrP)
			{
				goto IL_02d8;
			}
			if ((object)_1._0024LWDqrP != null)
			{
				_1._0024LWDqrP.GetPropertyBlock(_0024OYAovf);
				if (_0024OYAovf != null)
				{
					// not recovered: Unmanaged memory load: [3CD4C28]
					object obj8 = 0;
					Color value;
					if (!_1._0024jyNVBw)
					{
						// not recovered: Unmanaged memory load: [A1DDC8]
						value = (Color)0;
					}
					else
					{
						value = (Color)1.0;
					}
					_0024OYAovf.SetColor((string)obj8, value);
					if ((object)_1._0024LWDqrP != null)
					{
						_1._0024LWDqrP.SetPropertyBlock(_0024OYAovf);
						goto IL_02d8;
					}
				}
			}
		}
		goto IL_03d0;
		IL_03d0:
		return (GameObject)(object)new NullReferenceException();
		IL_02d8:
		result = (GameObject)obj;
		goto IL_0455;
	}

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1ABADF0", Offset = "0x1AB6DF0", Length = "0x128")]
	private GameObject _0024PKGcWB()
	{
		// not recovered: Unmanaged memory load: [3CD5098]
		object obj = 0;
		// not recovered: Method not found @1F3ACEC
		UnityEngine.Object obj2 = default;
		if ((object)obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD9FA8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD5068]
			object obj4 = 0;
			obj2.name = (string)obj3;
			// not recovered: Method not found @1E8B618
			object obj5 = default;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_017d;
				}
				object obj7 = obj5 + 32;
				object obj8 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag;
					if (obj9 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v70 @ X22_v5+v119 @ X21_v7*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v70 @ X22_v5+v119 @ X21_v7*8]
						GameObject gameObject = ((Component)0).gameObject;
						if ((object)gameObject != null)
						{
							gameObject.layer = 2;
							// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
							obj6 = 0;
							obj8++;
							object obj10 = obj8;
							// not recovered: Unmanaged memory load: [v106 @ X0_v11+18]
							if ((nint)obj10 < 0)
							{
								continue;
							}
							goto IL_017d;
						}
					}
					goto IL_0182;
				}
				goto IL_0190;
			}
		}
		goto IL_0182;
		IL_0182:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0190;
		IL_017d:
		return (GameObject)obj2;
		IL_0190:
		return (GameObject)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1ABAF18", Offset = "0x1AB6F18", Length = "0x674")]
	private void _0024KQrmvF(_0024QMZTVt _1, GorillaBodyRig _2, Transform _3, float _4, Transform _5, Transform _6, bool _7)
	{
		bool _8;
		object obj2;
		if (_7 && ~(_1._0024HzDnRC ? 1u : 0u) == 0)
		{
			if ((bool)_3)
			{
				_8 = _2;
				bool flag = (object)this == null;
				object obj = !flag;
				obj2 = 0;
				if (obj != null)
				{
					goto IL_00a7;
				}
			}
			else
			{
				bool flag2 = (object)this == null;
				object obj3 = !flag2;
				obj2 = 0;
				_8 = false;
				if (obj3 != null)
				{
					goto IL_00a7;
				}
			}
			throw new NullReferenceException();
		}
		obj2 = 1;
		_8 = false;
		goto IL_00a7;
		IL_00a7:
		GameObject gameObject = _0024CLomAz(_1, _8);
		if (obj2 != null)
		{
		}
		if (!gameObject)
		{
			return;
		}
		Vector3 euler = default;
		object obj5 = default;
		object obj7 = default;
		if (~(_1._0024VwsiyH ? 1u : 0u) != 0)
		{
			Transform transform = gameObject.transform;
			Vector3 vector = _0024MiTlRS(_3, _4);
			float num = _4;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num2 = num * 0f;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num3 = (float)chestTurn * num2;
			// not recovered: Unmanaged memory load: [this @ X0 (Radios)+4C]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj4 = num4 * 0;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
			float num5 = (float)obj5 * num3;
			float num6 = num2 * (float)obj5;
			object obj6 = obj7 * obj4;
			float num7 = num5 + num6;
			// not recovered: Unmanaged memory load: [this @ X0 (Radios)+4C]
			object obj9 = default;
			object obj8 = obj9 * 0;
			float num8 = (float)obj8 + num7;
			Quaternion rotation = (Quaternion)(num8 - obj6);
			transform.SetPositionAndRotation((Vector3)_4, rotation);
			return;
		}
		Transform transform2 = ((_1._0024bcebMj != 0) ? _6 : _5);
		if ((bool)transform2)
		{
			object obj10;
			object obj11;
			if (_1._0024bcebMj != 0)
			{
				obj10 = _2 + 276;
				obj11 = _2 + 284;
			}
			else
			{
				obj10 = _2 + 264;
				obj11 = _2 + 272;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj12 = 0;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [v639 @ X0_v26+98]
			object obj14 = 0;
			object obj17;
			object obj18;
			if ((bool)(UnityEngine.Object)obj14)
			{
				object obj15 = obj12;
				// not recovered: Unmanaged memory load: [v245 @ X0_v48+98]
				object obj16 = 0;
				obj17 = obj16 + 60;
				obj18 = obj16 + 68;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj19 = 0;
				object obj20 = obj19;
				// not recovered: Unmanaged memory load: [v651 @ X8_v25+98]
				obj17 = 0;
				// not recovered: Unmanaged memory load: [v651 @ X8_v25+98]
				obj18 = (nint)0 + (nint)8;
			}
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			Quaternion rotation2 = transform2.rotation;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj21 = obj11;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj22 = obj21 * 0;
			object obj23 = default;
			Vector3 vector2 = (Vector3)(obj10 * obj23);
			Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
			object obj24 = obj18;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj25 = obj24 * 0;
			Vector3 vector3 = (Vector3)(obj17 * obj23);
			Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
			Vector3 vector4 = holdTurn * obj23;
			Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in euler);
			Transform transform3 = gameObject.transform;
			bool _9 = _1._0024bcebMj == 0;
			Vector3 vector5 = _2._0024AursQd(_9);
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj27 = default;
			object obj26 = obj7 * obj27;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj29 = default;
			object obj28 = obj7 * obj29;
			object obj30 = obj28 + obj26;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj31 = obj22 * obj29;
			object obj32 = obj17 * obj22;
			object obj34 = default;
			object obj33 = obj17 * obj34;
			object obj36 = default;
			object obj37 = default;
			object obj35 = obj36 * obj37;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj38 = obj32 + obj30;
			object obj39 = obj7 * vector2;
			object obj40 = obj31 + obj35;
			object obj41 = obj36 * vector2;
			object obj42 = obj38 - obj39;
			object obj43 = obj40 + obj41;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj44 = obj43 - obj33;
			object obj45 = obj42 * vector3;
			object obj47 = default;
			object obj46 = obj39 * obj47;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj49 = default;
			object obj48 = vector3 * obj49;
			object obj50 = obj44 * obj5;
			object obj51 = vector3 * obj47;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj52 = obj7 * obj25;
			object obj53 = obj48 + obj46;
			object obj55 = default;
			object obj54 = vector3 * obj55;
			object obj56 = obj44 * vector2;
			object obj57 = obj50 + obj52;
			object obj58 = obj53 + obj51;
			object obj59 = obj45 + obj57;
			object obj60 = obj59 - obj56;
			object obj61 = obj58 - obj54;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj62 = obj61 * obj5;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj63 = obj45 * vector4;
			object obj64 = obj60 * obj7;
			// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
			object obj65 = obj62 + obj63;
			object obj66 = obj7 * obj5;
			object obj67 = obj64 + obj65;
			Quaternion rotation3 = (Quaternion)(obj67 - obj66);
			transform3.SetPositionAndRotation(vector4, rotation3);
			Transform _10 = gameObject.transform;
			bool _11 = _1._0024bcebMj == 0;
			_2._0024yAOwPW(_11, _10, shape, 1f, 1f);
		}
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1ABB58C", Offset = "0x1AB758C", Length = "0x9A0")]
	private unsafe void LateUpdate()
	{
		if (!model)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v362 @ X0_v11+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v364 @ X8_v9+DC]
		int num = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		object obj7 = obj3;
		// not recovered: Unmanaged memory load: [v393 @ X0_v15+98]
		object obj8 = 0;
		UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
		float num3;
		RemotePlayer remotePlayer;
		bool flag;
		if (Traitors._0024RNniif)
		{
			remotePlayer = (RemotePlayer)66646016;
			flag = false;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			remotePlayer = (RemotePlayer)0;
			nint num2 = (nint)remotePlayer;
			// not recovered: Unmanaged memory load: [v414 @ X0_v167 (Il2CppClass<RemotePlayer>)+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v822 @ X8_v82+10]
			object obj11 = ~(nint)0;
			flag = (byte)(obj11 >> 31) != 0;
			num3 = 66646016f;
		}
		_0024QMZTVt obj12 = _0024OxuyRe;
		bool flag2 = _0024OxuyRe == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		float num4 = 0f;
		if (!flag2)
		{
			if (obj12._0024HzDnRC != flag)
			{
				_0024XssoEA(flag);
				obj12 = _0024OxuyRe;
				bool flag3 = _0024OxuyRe == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num4 = 0f;
				if (flag3)
				{
					goto IL_17b6;
				}
			}
			if (~(obj12._0024VwsiyH ? 1u : 0u) != 0 || !GunHands._0024IVYkWz)
			{
				remotePlayer = (RemotePlayer)1;
				goto IL_19a2;
			}
			bool flag4 = (object)obj6 == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			num4 = 0f;
			if (!flag4)
			{
				_0024QMZTVt obj13 = _0024OxuyRe;
				bool flag5 = _0024OxuyRe == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num4 = 0f;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
					bool flag6 = (nint)0 == 0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num4 = 0f;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v714 @ X8_v75+18]
						num = 0;
						int num5 = obj13._0024bcebMj;
						// not recovered: Unmanaged memory load: [v714 @ X8_v75+18]
						bool flag7 = (nint)num5 < (nint)0;
						object obj15 = !flag7;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num4 = 0f;
						if (obj15 != null)
						{
							goto IL_17c4;
						}
						// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
						object obj16 = (nint)0 + (nint)obj13._0024bcebMj;
						// not recovered: Unmanaged memory load: [3CD6550]
						num = 0;
						// not recovered: Unmanaged memory load: [v896 @ X8_v76+20]
						_0024ECPdoz((GunHands._0024ZSYPRu)0);
						remotePlayer = null;
						goto IL_19a2;
					}
				}
			}
		}
		goto IL_17b6;
		IL_1c55:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_17b6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_17c4;
		IL_1790:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		float num7;
		float num6 = num7;
		object obj18;
		object obj17 = obj18;
		int num8;
		num = num8;
		goto IL_17b6;
		IL_1c78:
		float num9;
		bool flag8 = num9 == 0f;
		object obj19 = !flag8;
		num6 = num9;
		object obj20;
		object obj23 = default;
		IndexOutOfRangeException ex3 = default;
		IndexOutOfRangeException ex4;
		if (obj19 == null)
		{
			if ((nint)obj20 != 27)
			{
				bool flag9 = obj20 == null;
				object obj21 = !flag9;
				if (obj21 != null)
				{
					return;
				}
			}
			bool flag10 = _0024zaoiVK == null;
			num6 = num9;
			if (flag10)
			{
				goto IL_17b6;
			}
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024zaoiVK).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD9FB0]
			object obj22 = 0;
			List<System.__Canon>.Enumerator enumerator3 = default;
			while (enumerator3.MoveNext())
			{
				bool flag11 = _0024mcWLJG == null;
				num7 = 0f;
				obj23 = 0;
				ex3 = (IndexOutOfRangeException)(&enumerator3);
				flag = false;
				if (!flag11)
				{
					int num10 = (int)obj22;
					bool flag12 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024mcWLJG).Remove((System.__Canon)null);
					continue;
				}
				goto IL_1764;
			}
			// not recovered: Method not found @277284C
			num6 = 0f;
			obj23 = 0;
			ex3 = (IndexOutOfRangeException)(&enumerator3);
			flag = false;
			ex4 = (IndexOutOfRangeException)(&enumerator3);
		}
		goto IL_17d2;
		IL_0e94:
		List<string> list = _0024zaoiVK;
		bool flag13 = _0024zaoiVK == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		obj17 = obj18;
		num = num8;
		GorillaBodyRig gorillaBodyRig;
		remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
		if (!flag13)
		{
			int num10 = list._size;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
				Transform transform = null;
				flag = false;
			}
			bool flag14 = _0024mcWLJG == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj17 = obj18;
			num = num8;
			remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
			if (!flag14)
			{
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024mcWLJG).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj25 = 0;
				object obj26 = 0;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = default;
				num4 = (float)enumerator5;
				remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
				System.__Canon[] array2 = default;
				System.__Canon[] array = array2;
				float num11 = default;
				UnityEngine.Object obj28 = default;
				float num12;
				while (enumerator.MoveNext())
				{
					if ((bool)(UnityEngine.Object)obj8)
					{
						bool flag15 = obj8 == null;
						num7 = 0f;
						obj23 = 0;
						enumerator = enumerator5;
						ex3 = (IndexOutOfRangeException)(&num11);
						num12 = num6;
						flag = false;
						if (flag15)
						{
							goto IL_1782;
						}
						RemotePlayer remotePlayer2 = ((PlayerNetwork)obj8)._0024AynqvE((string)num6);
						num10 = 0;
						remotePlayer = remotePlayer2;
					}
					else
					{
						remotePlayer = null;
					}
					bool flag16 = remotePlayer;
					bool flag17 = !flag16;
					object obj27 = !flag17;
					if (obj27 == null)
					{
						bool flag18 = (object)obj28 == null;
						flag = false;
						if (!flag18)
						{
							// not recovered: Unmanaged memory load: [v1395 @ stack_-98 (UnityEngine.Object)+28]
							bool flag19 = (UnityEngine.Object)0;
							bool flag20 = !flag19;
							flag = false;
							if (!flag20)
							{
								// not recovered: Unmanaged memory load: [v1395 @ stack_-98 (UnityEngine.Object)+28]
								UnityEngine.Object.Destroy((UnityEngine.Object)0);
								flag = false;
							}
							List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024zaoiVK;
							if (_0024zaoiVK != null)
							{
								array = list2._items;
								object obj29 = obj25;
								num8 = ++list2._version;
								if (list2._items != null)
								{
									num8 = list2._size;
									obj18 = array.Length;
									bool flag21 = list2._size < array.Length;
									object obj30 = !flag21;
									if (obj30 == null)
									{
										int size = list2._size + 1;
										list2._size = size;
										bool flag22 = list2._size < array.Length;
										object obj31 = !flag22;
										num7 = 0f;
										obj23 = 0;
										enumerator = enumerator5;
										ex3 = (IndexOutOfRangeException)(&num11);
										num12 = num6;
										if (obj31 == null)
										{
											object obj32 = array + list2._size;
											object obj33 = obj32 + 32;
											obj33 = num6;
											// not recovered: Method not found @1833880
											continue;
										}
										goto IL_1790;
									}
									// not recovered: Unmanaged memory load: [v1351 @ X9_v27+38]
									array = (System.__Canon[])0;
									num10 = (int)array[7];
									((List<System.__Canon>)(object)_0024zaoiVK).AddWithResize((System.__Canon)num6);
									continue;
								}
							}
							NullReferenceException ex5 = new NullReferenceException();
						}
						NullReferenceException ex6 = new NullReferenceException();
						num7 = 0f;
						obj23 = 0;
						ex3 = (IndexOutOfRangeException)(&num11);
						num12 = num6;
						obj17 = obj18;
						num = num8;
						goto IL_1764;
					}
					bool flag23 = (object)remotePlayer == null;
					num9 = 0f;
					obj23 = 0;
					enumerator = enumerator5;
					ex3 = (IndexOutOfRangeException)(&num11);
					num12 = num6;
					obj17 = obj18;
					num = num8;
					flag = false;
					if (flag23)
					{
						goto IL_17e9;
					}
					object obj37;
					GorillaBodyRig rig;
					Transform head;
					Camera id;
					if ((bool)remotePlayer.rig)
					{
						bool flag24 = (object)remotePlayer.rig == null;
						num9 = 0f;
						obj23 = 0;
						enumerator = enumerator5;
						ex3 = (IndexOutOfRangeException)(&num11);
						num12 = num6;
						obj17 = obj18;
						num = num8;
						flag = false;
						if (flag24)
						{
							goto IL_1805;
						}
						GameObject gameObject = remotePlayer.rig.gameObject;
						bool flag25 = (object)gameObject == null;
						num9 = 0f;
						obj23 = 0;
						enumerator = enumerator5;
						ex3 = (IndexOutOfRangeException)(&num11);
						num12 = num6;
						obj17 = obj18;
						num = num8;
						flag = false;
						if (flag25)
						{
							goto IL_17f7;
						}
						if (gameObject.activeSelf)
						{
							bool flag26 = obj26 == null;
							object obj34 = !flag26;
							if (obj34 == null)
							{
								object obj35 = obj24;
								// not recovered: Unmanaged memory load: [v1591 @ X0_v107+DC]
								array = (System.__Canon[])0;
								obj26 = 1;
							}
							bool flag27 = WarNet._0024GBSkKC(remotePlayer.Id);
							bool flag28 = !flag27;
							object obj36 = !flag28;
							if (obj36 != null || Traitors._0024RNniif)
							{
								obj37 = 0;
							}
							else
							{
								bool flag29 = MapVote._0024TuhcKq;
								obj37 = (flag29 ? 1 : 0) ^ 1;
							}
							rig = remotePlayer.rig;
							head = remotePlayer.head;
							id = (Camera)(object)remotePlayer.Id;
							goto IL_1bb5;
						}
					}
					rig = remotePlayer.rig;
					head = remotePlayer.head;
					id = (Camera)(object)remotePlayer.Id;
					if (obj26 != null)
					{
						obj37 = 0;
					}
					else
					{
						object obj38 = obj24;
						// not recovered: Unmanaged memory load: [v1561 @ X0_v92+DC]
						array = (System.__Canon[])0;
						obj37 = 0;
						obj26 = 1;
					}
					goto IL_1bb5;
					IL_1bb5:
					num4 = WarNet._0024CfxVuj((string)(object)id);
					Transform leftController = remotePlayer.leftController;
					Transform rightController = remotePlayer.rightController;
					bool _ = (byte)(obj37 & 1) != 0;
					_0024KQrmvF((_0024QMZTVt)(object)obj28, rig, head, num4, remotePlayer.leftController, remotePlayer.rightController, _);
					Transform transform = head;
					num10 = (int)rig;
				}
				// not recovered: Method not found @27AFA94
				num9 = 0f;
				obj23 = 0;
				ex3 = (IndexOutOfRangeException)(&num11);
				num12 = num6;
				obj17 = obj18;
				num = num8;
				flag = false;
				ex4 = (IndexOutOfRangeException)(&num11);
				obj20 = 27;
				goto IL_1c78;
			}
		}
		goto IL_17b6;
		IL_0601:
		num4 = 0f;
		num3 = 0f;
		goto IL_19df;
		IL_17c4:
		ex4 = new IndexOutOfRangeException();
		goto IL_17d2;
		IL_19df:
		_0024QMZTVt obj39;
		if ((float)(obj39._0024jyNVBw ? 1 : 0) == num3)
		{
			goto IL_093a;
		}
		obj39._0024jyNVBw = (byte)(int)num3 != 0;
		_0024QMZTVt obj40 = _0024OxuyRe;
		bool flag30 = _0024OxuyRe == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		obj17 = obj18;
		num = num8;
		bool flag31;
		flag = flag31;
		if (!flag30)
		{
			bool flag32 = num3 == 0f;
			// not recovered: Unmanaged memory load: [A1DAC0]
			num4 = 0f;
			object obj41 = !flag32;
			object obj42 = ~obj41;
			if (obj42 == null)
			{
				// not recovered: Unmanaged memory load: [A1DE08]
				num4 = 0f;
			}
			// not recovered: Unmanaged memory load: [A1DE44]
			float num12 = 0f;
			int _2 = obj40._0024bcebMj;
			float _3 = num4;
			// not recovered: Unmanaged memory load: [A1DE44]
			GunHands._0024HuNPDX(_2, _3, 0f);
			if (num3 == 0f)
			{
				_0024UwtgZd(_1: true);
				if ((object)remotePlayer != null)
				{
				}
				bool flag33 = _0024RNniif;
				bool flag34 = !flag33;
				num8 = 10604544;
				flag31 = true;
				if (!flag34)
				{
					_0024RNniif = false;
					num8 = 10604544;
					flag31 = true;
				}
				goto IL_093a;
			}
			_0024QMZTVt obj43 = _0024OxuyRe;
			bool flag35 = _0024OxuyRe == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj17 = obj18;
			num = 10604544;
			flag = false;
			if (!flag35)
			{
				if (!obj43._0024FOTYiy)
				{
					goto IL_088f;
				}
				_0024QMZTVt obj44 = _0024OxuyRe;
				bool flag36 = _0024OxuyRe == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj17 = obj18;
				num = 10604544;
				flag = false;
				if (!flag36)
				{
					bool flag37 = (object)obj44._0024FOTYiy == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					obj17 = obj18;
					num = 10604544;
					flag = false;
					if (!flag37)
					{
						Transform transform2 = obj44._0024FOTYiy.transform;
						bool flag38 = (object)transform2 == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						obj17 = obj18;
						num = 10604544;
						remotePlayer = (RemotePlayer)(object)beep;
						flag = false;
						if (!flag38)
						{
							Vector3 position = transform2.position;
							AudioClip _4 = beep;
							float num13 = num4;
							// not recovered: Unmanaged memory load: [A1D90C]
							GunFX._0024kVGREa(_4, (Vector3)num13, 0.5f, 1f, 0f, 8f);
							remotePlayer = (RemotePlayer)(object)beep;
							goto IL_088f;
						}
					}
				}
			}
		}
		goto IL_17b6;
		IL_088f:
		_0024UwtgZd(_1: true);
		num8 = 10604544;
		flag31 = true;
		goto IL_093a;
		IL_093a:
		_0024QMZTVt obj45 = _0024OxuyRe;
		bool flag39 = _0024OxuyRe == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		obj17 = obj18;
		num = num8;
		flag = flag31;
		if (!flag39)
		{
			if (~(obj45._0024HzDnRC ? 1u : 0u) == 0)
			{
				num4 = Time.time;
				float num12 = _0024aXiult;
				if (!(num4 < _0024aXiult))
				{
					_0024UwtgZd(_1: false);
				}
			}
			bool flag40 = (UnityEngine.Object)obj8;
			bool flag41 = !flag40;
			gorillaBodyRig = null;
			if (!flag41)
			{
				bool flag42 = obj8 == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj17 = obj18;
				num = num8;
				remotePlayer = null;
				flag = false;
				if (flag42)
				{
					goto IL_17b6;
				}
				// not recovered: Unmanaged memory load: [v397 @ X20_v9 (UnityEngine.Object)+28]
				gorillaBodyRig = (GorillaBodyRig)0;
			}
			Camera main = Camera.main;
			bool flag43 = obj6;
			bool flag44 = !flag43;
			Camera id = main;
			flag = false;
			if (flag44)
			{
				goto IL_0e94;
			}
			bool flag45 = (object)obj6 == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			id = main;
			obj17 = obj18;
			num = num8;
			remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
			flag = false;
			if (!flag45)
			{
				// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
				object obj46 = 0;
				// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
				bool flag46 = (nint)0 == 0;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				id = main;
				obj17 = obj18;
				num = num8;
				remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
				flag = false;
				if (!flag46)
				{
					// not recovered: Unmanaged memory load: [v723 @ X8_v54+18]
					bool flag47 = (nint)0 == 0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					id = main;
					obj17 = obj18;
					num = num8;
					remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
					flag = false;
					if (flag47)
					{
						goto IL_17c4;
					}
					// not recovered: Unmanaged memory load: [v723 @ X8_v54+20]
					bool flag48 = (nint)0 == 0;
					id = main;
					flag = false;
					if (flag48)
					{
						goto IL_0e94;
					}
					bool flag49 = main;
					bool flag50 = !flag49;
					Transform head = null;
					flag = false;
					if (!flag50)
					{
						bool flag51 = (object)main == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						head = null;
						id = main;
						obj17 = obj18;
						num = num8;
						remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
						flag = false;
						if (flag51)
						{
							goto IL_17b6;
						}
						Transform transform3 = main.transform;
						head = transform3;
						flag = false;
					}
					// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
					object obj47 = 0;
					// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
					bool flag52 = (nint)0 == 0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					id = main;
					obj17 = obj18;
					num = num8;
					remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
					if (!flag52)
					{
						// not recovered: Unmanaged memory load: [v725 @ X8_v56+18]
						num = 0;
						// not recovered: Unmanaged memory load: [v725 @ X8_v56+18]
						bool flag53 = (nint)0 == 0;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						id = main;
						obj17 = obj18;
						remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
						if (flag53)
						{
							goto IL_17c4;
						}
						// not recovered: Unmanaged memory load: [v725 @ X8_v56+20]
						object obj48 = 0;
						// not recovered: Unmanaged memory load: [v725 @ X8_v56+20]
						bool flag54 = (nint)0 == 0;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						id = main;
						obj17 = obj18;
						remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
						if (!flag54)
						{
							// not recovered: Unmanaged memory load: [v725 @ X8_v56+18]
							bool flag55 = (nint)0 == 1;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							id = main;
							obj17 = obj18;
							remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
							if (flag55)
							{
								goto IL_17c4;
							}
							// not recovered: Unmanaged memory load: [v725 @ X8_v56+28]
							object obj49 = 0;
							// not recovered: Unmanaged memory load: [v725 @ X8_v56+28]
							bool flag56 = (nint)0 == 0;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							id = main;
							obj17 = obj18;
							remotePlayer = (RemotePlayer)(object)gorillaBodyRig;
							if (!flag56)
							{
								// not recovered: Unmanaged memory load: [v634 @ X9_v31+20]
								obj6 = (UnityEngine.Object)0;
								// not recovered: Unmanaged memory load: [v726 @ X8_v57+20]
								id = (Camera)0;
								bool flag57 = GunHands._0024IVYkWz;
								object obj50 = !flag57;
								bool _ = (byte)(1 & obj50) != 0;
								_0024QMZTVt _5 = _0024OxuyRe;
								GorillaBodyRig _6 = gorillaBodyRig;
								Transform _7 = head;
								// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+1D8]
								nint num14 = 0;
								// not recovered: Unmanaged memory load: [v634 @ X9_v31+20]
								nint num15 = 0;
								// not recovered: Unmanaged memory load: [v726 @ X8_v57+20]
								_0024KQrmvF(_5, _6, _7, num14, (Transform)num15, (Transform)0, _);
								// not recovered: Unmanaged memory load: [v726 @ X8_v57+20]
								Transform rightController = (Transform)0;
								// not recovered: Unmanaged memory load: [v634 @ X9_v31+20]
								Transform leftController = (Transform)0;
								Transform transform = head;
								int num10 = (int)gorillaBodyRig;
								// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+1D8]
								num4 = 0f;
								// not recovered: Unmanaged memory load: [v725 @ X8_v56+18]
								num8 = 0;
								flag = (byte)(int)_0024OxuyRe != 0;
								goto IL_0e94;
							}
						}
					}
				}
			}
		}
		goto IL_17b6;
		IL_17d2:
		// not recovered: Method not found @186C100
		num9 = num6;
		goto IL_17e9;
		IL_1782:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_1790;
		IL_17e9:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_17f7;
		IL_1764:
		NullReferenceException ex9 = new NullReferenceException();
		obj18 = obj17;
		num8 = num;
		goto IL_1782;
		IL_19a2:
		obj39 = _0024OxuyRe;
		bool flag58 = _0024OxuyRe == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		num4 = 0f;
		if (!flag58)
		{
			bool flag59 = (byte)(~(obj39._0024VwsiyH ? 1u : 0u)) != 0;
			obj18 = obj17;
			num8 = num;
			flag31 = flag;
			if (flag59)
			{
				goto IL_0601;
			}
			if ((bool)obj6)
			{
				bool flag60 = (object)obj6 == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num4 = 0f;
				flag = false;
				if (!flag60)
				{
					obj39 = _0024OxuyRe;
					bool flag61 = _0024OxuyRe == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num4 = 0f;
					flag = false;
					if (!flag61)
					{
						// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
						object obj51 = 0;
						// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
						bool flag62 = (nint)0 == 0;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num4 = 0f;
						flag = false;
						if (!flag62)
						{
							num = obj39._0024bcebMj;
							// not recovered: Unmanaged memory load: [v629 @ X9_v34+18]
							obj17 = 0;
							int num16 = obj39._0024bcebMj;
							// not recovered: Unmanaged memory load: [v629 @ X9_v34+18]
							bool flag63 = (nint)num16 < (nint)0;
							object obj52 = !flag63;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							num4 = 0f;
							flag = false;
							if (obj52 != null)
							{
								goto IL_17c4;
							}
							// not recovered: Unmanaged memory load: [v731 @ X21_v14 (UnityEngine.Object)+118]
							object obj53 = (nint)0 + (nint)obj39._0024bcebMj;
							// not recovered: Unmanaged memory load: [v1215 @ X9_v35+20]
							object obj54 = 0;
							// not recovered: Unmanaged memory load: [v1215 @ X9_v35+20]
							bool flag64 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [v629 @ X9_v34+18]
							obj18 = 0;
							num8 = obj39._0024bcebMj;
							flag31 = false;
							if (flag64)
							{
								goto IL_0601;
							}
							// not recovered: Unmanaged memory load: [v1050 @ X9_v36+30]
							float num12 = 0f;
							// not recovered: Unmanaged memory load: [v1050 @ X9_v36+30]
							float num17 = 0f - 0.5f;
							bool flag65 = num17 < 0f;
							bool flag66 = num17 == 0f;
							// not recovered: Unmanaged memory load: [v1050 @ X9_v36+30]
							object obj55 = 0 ^ 0.5;
							// not recovered: Unmanaged memory load: [v1050 @ X9_v36+30]
							object obj56 = 0 ^ num17;
							object obj57 = obj55 & obj56;
							bool flag67 = (nint)obj57 < 0;
							bool flag68 = flag65 == flag67;
							object obj58 = !flag66;
							float num18 = (float)(flag68 & obj58);
							num4 = 0.5f;
							// not recovered: Unmanaged memory load: [v629 @ X9_v34+18]
							obj18 = 0;
							num8 = obj39._0024bcebMj;
							num3 = num18;
							flag31 = false;
							goto IL_19df;
						}
					}
				}
			}
			else
			{
				obj39 = _0024OxuyRe;
				bool flag69 = _0024OxuyRe == null;
				obj18 = obj17;
				num8 = num;
				flag31 = false;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num4 = 0f;
				flag = false;
				if (!flag69)
				{
					goto IL_0601;
				}
			}
		}
		goto IL_17b6;
		IL_17f7:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_1805;
		IL_1805:
		NullReferenceException ex11 = new NullReferenceException();
		object obj59;
		NullReferenceException ex12;
		if ((flag ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num9 = 1f;
			obj59 = obj23;
		}
		else
		{
			bool flag70 = !flag;
			ex12 = ex11;
			if (flag70)
			{
				goto IL_1c55;
			}
			// not recovered: Method not found @3AE3D70
			object obj60 = default;
			obj59 = obj60;
			// not recovered: Method not found @3AE3D80
			obj23 = obj60;
		}
		// not recovered: Method not found @27AFA94
		bool flag71 = obj59 == null;
		object obj61 = !flag71;
		if (obj61 == null)
		{
			flag = false;
			ex4 = ex3;
			obj20 = 0;
			goto IL_1c78;
		}
		OutOfMemoryException ex13 = new OutOfMemoryException();
		flag = false;
		ex12 = (NullReferenceException)(object)ex13;
		goto IL_1c55;
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1ABBF2C", Offset = "0x1AB7F2C", Length = "0x19C")]
	public Radios()
	{
		// not recovered: Unmanaged memory load: [3CD9FB8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD9F98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [A216B0]
		chest = (Vector3)0;
		// not recovered: Unmanaged memory load: [A211E0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1CF98]
		_ = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj5 = this + 96;
		obj5 = dictionary;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = this + 104;
		obj6 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 112;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		object obj9 = new object();
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj10 = 0;
		object obj11 = obj9 + 16;
		obj11 = obj10;
		// not recovered: Method not found @1833880
		object obj12 = this + 120;
		obj12 = obj9;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x1ABC0C8", Offset = "0x1AB80C8", Length = "0x4C")]
	static Radios()
	{
		// not recovered: Unmanaged memory load: [3CD6550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		_ = 4294967295L;
	}
}
