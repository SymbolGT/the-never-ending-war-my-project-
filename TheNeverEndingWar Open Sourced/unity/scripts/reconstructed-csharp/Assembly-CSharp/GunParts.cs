using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001AF")]
public class GunParts : MonoBehaviour
{
	[Token(Token = "0x20001B0")]
	private class _0024KIfTNG
	{
		[Token(Token = "0x400128D")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024PyNaME;

		[Token(Token = "0x400128E")]
		[FieldOffset(Offset = "0x18")]
		public GunPart _0024fMRRYb;

		[Token(Token = "0x400128F")]
		[FieldOffset(Offset = "0x20")]
		public GameObject _0024ofUhRw;

		[Token(Token = "0x4001290")]
		[FieldOffset(Offset = "0x28")]
		public GameObject _0024EITAWi;

		[Token(Token = "0x4001291")]
		[FieldOffset(Offset = "0x30")]
		public Transform _0024JtdXCW;

		[Token(Token = "0x4001292")]
		[FieldOffset(Offset = "0x38")]
		public float _0024OHCQlu;

		[Token(Token = "0x170001EB")]
		public bool _0024ZMneaX
		{
			[Token(Token = "0x6000E88")]
			[Address(RVA = "0x19E1740", Offset = "0x19DD740", Length = "0x40")]
			get
			{
				if ((object)_0024ofUhRw != null)
				{
					if (!_0024ofUhRw.activeSelf)
					{
						return false;
					}
					if ((object)_0024EITAWi != null)
					{
						return _0024EITAWi.activeSelf;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}

		[Token(Token = "0x170001EC")]
		public Vector3 _0024TuhcKq
		{
			[Token(Token = "0x6000E89")]
			[Address(RVA = "0x19E1780", Offset = "0x19DD780", Length = "0x3C")]
			get
			{
				if ((object)_0024EITAWi != null)
				{
					Transform transform = _0024EITAWi.transform;
					GunPart gunPart = _0024fMRRYb;
					if ((object)_0024fMRRYb != null && (object)transform != null)
					{
						return transform.TransformPoint(gunPart.middle);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
		}

		[Token(Token = "0x6000E8A")]
		[Address(RVA = "0x19E0BD4", Offset = "0x19DCBD4", Length = "0x8")]
		public _0024KIfTNG()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4001282")]
	private static GunParts _0024zefFVP;

	[Token(Token = "0x4001283")]
	[FieldOffset(Offset = "0x20")]
	public GunPart can;

	[Token(Token = "0x4001284")]
	[FieldOffset(Offset = "0x28")]
	public GunPart sight;

	[Token(Token = "0x4001285")]
	[FieldOffset(Offset = "0x30")]
	public GameObject lamp;

	[Token(Token = "0x4001286")]
	[FieldOffset(Offset = "0x38")]
	public float walkUp;

	[Token(Token = "0x4001287")]
	[FieldOffset(Offset = "0x3C")]
	public float reach;

	[Token(Token = "0x4001288")]
	[FieldOffset(Offset = "0x40")]
	public float refill;

	[Token(Token = "0x4001289")]
	[FieldOffset(Offset = "0x44")]
	public float seen;

	[Token(Token = "0x400128A")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<_0024KIfTNG> _0024pTJGdU;

	[Token(Token = "0x400128B")]
	[FieldOffset(Offset = "0x50")]
	private bool _0024MSDdNr;

	[Token(Token = "0x400128C")]
	[FieldOffset(Offset = "0x54")]
	private float _0024UXXjkF;

	[Token(Token = "0x170001EA")]
	public static GunParts _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E7C")]
		[Address(RVA = "0x19E049C", Offset = "0x19DC49C", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6588]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (GunParts)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E7D")]
		[Address(RVA = "0x19E04E4", Offset = "0x19DC4E4", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6588]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000E7E")]
	[Address(RVA = "0x19E053C", Offset = "0x19DC53C", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6588]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E7F")]
	[Address(RVA = "0x19E0594", Offset = "0x19DC594", Length = "0x1C0")]
	private void _0024QHiyYb(Armory _1)
	{
		_0024MSDdNr = true;
		Transform[] slots = _1.slots;
		object obj = 4;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj - 4;
			if ((nint)obj3 >= slots.Length)
			{
				return;
			}
			int _2 = obj - 4;
			int num = _1._0024sbKbcR(_2);
			Transform[] slots2 = _1.slots;
			bool flag = (nint)obj3 < slots2.Length;
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			bool flag2 = obj2 == null;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v184 @ X8_v9 (UnityEngine.Transform[])+v156 @ X24_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				int num2 = (int)(num & 0x80000000L);
				bool flag3 = num2 == 0;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					Gun[] guns = _1.guns;
					bool flag4 = num < guns.Length;
					object obj7 = !flag4;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = guns + num;
					// not recovered: Unmanaged memory load: [v331 @ X8_v15+20]
					if ((bool)(UnityEngine.Object)0)
					{
						Gun[] guns2 = _1.guns;
						bool flag5 = num < guns2.Length;
						object obj9 = !flag5;
						if (obj9 != null)
						{
							break;
						}
						object obj10 = guns2 + num;
						GunPart gunPart = can;
						// not recovered: Unmanaged memory load: [v338 @ X8_v17+20]
						if (gunPart._0024YIxMYG((Gun)0))
						{
							Transform[] slots3 = _1.slots;
							bool flag6 = (nint)obj3 < slots3.Length;
							object obj11 = !flag6;
							if (obj11 != null)
							{
								break;
							}
							GunPart _3 = can;
							// not recovered: Unmanaged memory load: [v187 @ X8_v22 (UnityEngine.Transform[])+v156 @ X24_v5*8]
							_0024gSzYPl(_3, (Transform)0);
						}
						Gun[] guns3 = _1.guns;
						bool flag7 = num < guns3.Length;
						object obj12 = !flag7;
						if (obj12 != null)
						{
							break;
						}
						object obj13 = guns3 + num;
						GunPart gunPart2 = sight;
						// not recovered: Unmanaged memory load: [v332 @ X8_v20+20]
						if (gunPart2._0024YIxMYG((Gun)0))
						{
							Transform[] slots4 = _1.slots;
							bool flag8 = (nint)obj3 < slots4.Length;
							object obj14 = !flag8;
							if (obj14 != null)
							{
								break;
							}
							GunPart _4 = sight;
							// not recovered: Unmanaged memory load: [v189 @ X8_v21 (UnityEngine.Transform[])+v156 @ X24_v5*8]
							_0024gSzYPl(_4, (Transform)0);
						}
					}
				}
			}
			slots = _1.slots;
			obj++;
			bool flag9 = _1.slots == null;
			object obj15 = !flag9;
			if (obj15 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E80")]
	[Address(RVA = "0x19E0A5C", Offset = "0x19DCA5C", Length = "0x178")]
	public static void _0024amebAK(Transform _1, GunPart _2, Transform _3)
	{
		Vector3 right = _3.right;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v134 @ X8_v2+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v3+24]
		object obj5 = default;
		object obj4 = obj5 * 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v3+28]
		object obj7 = default;
		object obj6 = obj7 * 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v3+2C]
		object obj9 = default;
		object obj8 = obj9 * 0;
		object obj10 = obj4 + obj6;
		object obj11 = obj8 + obj10;
		object obj12 = (((nint)obj11 >= 0) ? obj11 : ((object)0));
		// not recovered: Unmanaged memory load: [v135 @ X8_v3+3C]
		object obj14 = default;
		object obj13 = 0 * obj14;
		Vector3 vector = _2.beside + obj13;
		Vector3 vector2 = _3.TransformPoint(vector);
		bool flag = (byte)(~(_2.sight ? 1u : 0u)) != 0;
		Vector3 rotation = vector;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [A1DF48]
			rotation = (Vector3)0;
			// not recovered: Unmanaged memory load: [A1DF48]
			if ((nint)obj12 > 0)
			{
				Vector3 forward = _3.forward;
				object obj15 = obj;
				// not recovered: Unmanaged memory load: [v268 @ X8_v8+98]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v265 @ X8_v9+18]
				rotation = (Vector3)0;
				Vector3 forward2 = default;
				Vector3 upwards = default;
				Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
				goto IL_0167;
			}
		}
		Quaternion rotation2 = _3.rotation;
		goto IL_0167;
		IL_0167:
		_1.SetPositionAndRotation(vector, (Quaternion)rotation);
	}

	[Token(Token = "0x6000E81")]
	[Address(RVA = "0x19E0754", Offset = "0x19DC754", Length = "0x308")]
	private void _0024gSzYPl(GunPart _1, Transform _2)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6CB8]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD6CC8]
					object obj3 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					_0024amebAK(transform, _1, _2);
					// not recovered: Method not found @1F3AE00
					Behaviour behaviour = default;
					if ((object)behaviour != null)
					{
						// not recovered: Unmanaged memory load: [3CD4880]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [3CD5EF8]
						object obj5 = 0;
						// not recovered: Method not found @1E45870
						UnityEngine.Object obj6 = default;
						UnityEngine.Object.Destroy(obj6);
						behaviour.enabled = false;
						// not recovered: Method not found @1F3AE00
						GameObject gameObject2 = default;
						if ((object)gameObject2 != null)
						{
							Transform transform2 = gameObject2.transform;
							if ((object)_1 != null && (object)transform2 != null)
							{
								transform2.localPosition = _1.lampAt;
								GameObject gameObject3 = transform.gameObject;
								if ((object)gameObject3 != null)
								{
									// not recovered: Unmanaged memory load: [3CD6CD0]
									object obj7 = 0;
									gameObject3.SetActive(value: false);
									List<System.__Canon> list = (List<System.__Canon>)(object)_0024pTJGdU;
									object obj8 = new object();
									if (obj8 != null)
									{
										object obj9 = obj8 + 16;
										obj9 = _2;
										// not recovered: Method not found @1833880
										object obj10 = obj8 + 24;
										obj10 = _1;
										// not recovered: Method not found @1833880
										GameObject gameObject4 = transform.gameObject;
										object obj11 = obj8 + 32;
										obj11 = gameObject4;
										// not recovered: Method not found @1833880
										GameObject gameObject5 = behaviour.gameObject;
										object obj12 = obj8 + 40;
										obj12 = gameObject5;
										// not recovered: Method not found @1833880
										Transform transform3 = gameObject2.transform;
										if ((object)transform3 != null)
										{
											Transform child = transform3.GetChild(0);
											object obj13 = obj8 + 48;
											obj13 = child;
											// not recovered: Method not found @1833880
											if (_0024pTJGdU != null)
											{
												System.__Canon[] items = list._items;
												int version = list._version + 1;
												list._version = version;
												if (list._items != null)
												{
													bool flag = list._size < items.Length;
													object obj14 = !flag;
													if (obj14 == null)
													{
														int size = list._size + 1;
														list._size = size;
														bool flag2 = list._size < items.Length;
														object obj15 = !flag2;
														if (obj15 == null)
														{
															object obj16 = list._items + list._size;
															object obj17 = obj16 + 32;
															obj17 = obj8;
															// not recovered: Method not found @1833880
															return;
														}
														goto IL_0472;
													}
													((List<System.__Canon>)(object)_0024pTJGdU).AddWithResize((System.__Canon)obj8);
													return;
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
		NullReferenceException ex = new NullReferenceException();
		goto IL_0472;
		IL_0472:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E82")]
	[Address(RVA = "0x19E0BDC", Offset = "0x19DCBDC", Length = "0x5F8")]
	private unsafe void Update()
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Camera main = Camera.main;
		if (!(UnityEngine.Object)obj3 || !main)
		{
			return;
		}
		List<System.__Canon>.Enumerator enumerator;
		GunParts gunParts;
		List<System.__Canon>.Enumerator enumerator3;
		List<System.__Canon>.Enumerator enumerator4 = default;
		object obj5 = default;
		object obj7;
		object obj8 = default;
		NullReferenceException ex = default;
		float num5 = default;
		float num13;
		object obj22;
		object obj23;
		bool flag2;
		float num7;
		double num6;
		double num;
		NullReferenceException ex2;
		float num3;
		if (~(_0024MSDdNr ? 1u : 0u) == 0)
		{
			float time = Time.time;
			bool flag = time < _0024UXXjkF;
			enumerator = (List<System.__Canon>.Enumerator)0;
			flag2 = false;
			gunParts = this;
			if (flag)
			{
				goto IL_0a36;
			}
			float time2 = Time.time;
			// not recovered: Unmanaged memory load: [A1DE08]
			num = 0.0;
			float num2 = time2;
			// not recovered: Unmanaged memory load: [A1DE08]
			num3 = num2 + 0f;
			_0024UXXjkF = num3;
			bool flag3 = _0024pTJGdU == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			flag2 = false;
			gunParts = this;
			if (!flag3)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024pTJGdU).GetEnumerator();
				enumerator3 = enumerator4;
				while (enumerator.MoveNext())
				{
					bool flag16;
					if (Traitors._0024RNniif)
					{
						bool flag4 = obj5 == null;
						object obj6 = !flag4;
						flag2 = false;
						if (obj6 == null)
						{
							goto IL_0195;
						}
					}
					else
					{
						bool flag5 = obj5 == null;
						obj7 = 0;
						enumerator = enumerator4;
						obj8 = 0;
						ex = (NullReferenceException)(&enumerator);
						flag2 = false;
						gunParts = this;
						if (flag5)
						{
							goto IL_0f1b;
						}
						// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+10]
						bool flag6 = (UnityEngine.Object)0;
						bool flag7 = !flag6;
						flag2 = false;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+10]
							bool flag8 = (nint)0 == 0;
							obj7 = 0;
							enumerator = enumerator4;
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator);
							flag2 = false;
							gunParts = this;
							if (flag8)
							{
								goto IL_0f53;
							}
							// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+10]
							GameObject gameObject = ((Component)0).gameObject;
							bool flag9 = (object)gameObject == null;
							obj7 = 0;
							enumerator = enumerator4;
							obj8 = 0;
							ex = (NullReferenceException)(&enumerator);
							flag2 = false;
							gunParts = this;
							if (flag9)
							{
								goto IL_0f45;
							}
							bool activeInHierarchy = gameObject.activeInHierarchy;
							bool flag10 = !activeInHierarchy;
							flag2 = false;
							if (!flag10)
							{
								// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
								bool flag11 = (nint)0 == 0;
								obj7 = 0;
								enumerator = enumerator4;
								obj8 = 0;
								ex = (NullReferenceException)(&enumerator);
								num3 = (float)enumerator3;
								flag2 = false;
								gunParts = this;
								if (flag11)
								{
									goto IL_0f93;
								}
								// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
								Transform transform = ((GameObject)0).transform;
								bool flag12 = (object)transform == null;
								obj7 = 0;
								enumerator = enumerator4;
								obj8 = 0;
								ex = (NullReferenceException)(&enumerator);
								num3 = (float)enumerator3;
								flag2 = false;
								gunParts = this;
								if (flag12)
								{
									goto IL_0f85;
								}
								Vector3 position = transform.position;
								bool flag13 = (object)main == null;
								obj7 = 0;
								enumerator = enumerator4;
								obj8 = 0;
								ex = (NullReferenceException)(&enumerator);
								flag2 = false;
								gunParts = this;
								if (flag13)
								{
									goto IL_0f61;
								}
								Transform transform2 = main.transform;
								bool flag14 = (object)transform2 == null;
								float num4 = num5;
								num6 = num;
								num7 = (float)enumerator3;
								obj7 = 0;
								enumerator = enumerator4;
								obj8 = 0;
								ex = (NullReferenceException)(&enumerator);
								flag2 = false;
								gunParts = this;
								if (flag14)
								{
									goto IL_0f6f;
								}
								Vector3 position2 = transform2.position;
								object obj9 = enumerator3 - enumerator3;
								double num8 = num - num;
								float num9 = num5 - num5;
								object obj10 = obj9 * obj9;
								double num10 = num8 * num8;
								double num11 = (double)obj10 + num10;
								float num12 = num9 * num9;
								num13 = seen;
								List<System.__Canon>.Enumerator enumerator5 = (List<System.__Canon>.Enumerator)((double)num12 + num11);
								double num14 = (double)seen * (double)seen;
								double num15 = (double)enumerator5 - num14;
								bool flag15 = num15 < 0.0;
								flag16 = flag15;
								num4 = num5;
								num6 = num;
								num7 = (float)enumerator3;
								num = num14;
								enumerator3 = enumerator5;
								flag2 = false;
								goto IL_1102;
							}
						}
					}
					flag16 = false;
					num13 = num5;
					goto IL_1102;
					IL_1102:
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
					bool flag17 = (nint)0 == 0;
					obj7 = 0;
					enumerator = enumerator4;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					gunParts = this;
					if (flag17)
					{
						goto IL_0eb1;
					}
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
					bool activeSelf = ((GameObject)0).activeSelf;
					object obj11 = flag16 ^ activeSelf;
					object obj12 = obj11 & 1;
					bool flag18 = obj12 == null;
					flag2 = false;
					if (!flag18)
					{
						// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
						bool flag19 = (nint)0 == 0;
						num5 = num13;
						obj7 = 0;
						enumerator = enumerator4;
						obj8 = 0;
						ex = (NullReferenceException)(&enumerator);
						flag2 = false;
						gunParts = this;
						if (flag19)
						{
							goto IL_0f29;
						}
						// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
						((GameObject)0).SetActive(flag16);
						object obj13 = 0;
						flag2 = flag16;
					}
					float time3 = Time.time;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+28]
					bool flag20 = (nint)0 == 0;
					num5 = num13;
					obj7 = 0;
					enumerator = enumerator4;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)time3;
					gunParts = this;
					if (flag20)
					{
						goto IL_0e9b;
					}
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+38]
					num6 = 0.0;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+28]
					bool activeSelf2 = ((GameObject)0).activeSelf;
					float num16 = time3;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+38]
					float num17 = num16 - 0f;
					bool flag21 = num17 < 0f;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+38]
					object obj14 = time3 ^ 0;
					object obj15 = time3 ^ num17;
					object obj16 = obj14 & obj15;
					bool flag22 = (nint)obj16 < 0;
					bool flag23 = flag21 == flag22;
					object obj17 = flag23 ^ activeSelf2;
					object obj18 = obj17 & 1;
					bool flag24 = obj18 == null;
					num5 = num13;
					num7 = time3;
					enumerator3 = (List<System.__Canon>.Enumerator)time3;
					if (flag24)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+28]
					bool flag25 = (nint)0 == 0;
					num5 = num13;
					num7 = time3;
					obj7 = 0;
					enumerator = enumerator4;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)time3;
					flag2 = false;
					gunParts = this;
					if (!flag25)
					{
						float num18 = time3;
						// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+38]
						float num19 = num18 - 0f;
						bool flag26 = num19 < 0f;
						// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+38]
						object obj19 = time3 ^ 0;
						object obj20 = time3 ^ num19;
						object obj21 = obj19 & obj20;
						bool flag27 = (nint)obj21 < 0;
						bool active = flag26 == flag27;
						// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+28]
						((GameObject)0).SetActive(active);
						object obj13 = 0;
						num5 = num13;
						num7 = time3;
						enumerator3 = (List<System.__Canon>.Enumerator)time3;
						continue;
					}
					goto IL_0f37;
				}
				// not recovered: Method not found @277284C
				obj22 = 0;
				enumerator = enumerator4;
				obj8 = 0;
				ex = (NullReferenceException)(&enumerator);
				num3 = (float)enumerator3;
				flag2 = false;
				ex2 = (NullReferenceException)(&enumerator);
				obj23 = 6;
				gunParts = this;
				goto IL_1206;
			}
		}
		else
		{
			bool flag28 = obj3 == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			flag2 = false;
			gunParts = this;
			if (!flag28)
			{
				// not recovered: Unmanaged memory load: [v68 @ X21_v2 (UnityEngine.Object)+98]
				if ((nint)0 != 0)
				{
					_0024QHiyYb((Armory)obj3);
				}
				return;
			}
		}
		goto IL_0fa9;
		IL_1206:
		bool flag29 = obj22 == null;
		object obj24 = !flag29;
		if (obj24 == null)
		{
			bool flag30 = (nint)obj23 == 6;
			obj5 = obj22;
			if (!flag30)
			{
				bool flag31 = obj23 == null;
				object obj25 = !flag31;
				obj5 = obj22;
				if (obj25 != null)
				{
					return;
				}
			}
			goto IL_0a36;
		}
		goto IL_0fbf;
		IL_0f53:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0f61;
		IL_0f61:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0f6f;
		IL_0195:
		obj7 = 0;
		enumerator = enumerator4;
		obj8 = 0;
		ex = (NullReferenceException)(&enumerator);
		flag2 = false;
		gunParts = this;
		goto IL_0f0d;
		IL_0f0d:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0f1b;
		IL_11f7:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0f1b:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0f29;
		IL_0f29:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0f37;
		IL_0f45:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0f53;
		IL_0f37:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0f45;
		IL_0ee3:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0ef1;
		IL_0e9b:
		NullReferenceException ex11 = new NullReferenceException();
		num13 = num5;
		goto IL_0eb1;
		IL_0ecd:
		NullReferenceException ex12 = new NullReferenceException();
		num5 = num13;
		goto IL_0ee3;
		IL_0ef1:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_0eff;
		IL_0ebf:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_0ecd;
		IL_0eff:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_0f0d;
		IL_0fbf:
		// not recovered: Method not found @186C100
		object obj26;
		OutOfMemoryException ex16;
		if ((flag2 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj26 = obj8;
			obj22 = 1;
		}
		else
		{
			bool flag32 = !flag2;
			OutOfMemoryException ex17 = default;
			ex16 = ex17;
			if (flag32)
			{
				goto IL_11f7;
			}
			// not recovered: Method not found @3AE3D70
			object obj27 = default;
			obj26 = obj27;
			// not recovered: Method not found @3AE3D80
			obj8 = obj27;
		}
		// not recovered: Method not found @277284C
		bool flag33 = obj26 == null;
		object obj28 = !flag33;
		if (obj28 == null)
		{
			flag2 = false;
			ex2 = ex;
			obj23 = 0;
			goto IL_1206;
		}
		OutOfMemoryException ex18 = new OutOfMemoryException();
		ex16 = ex18;
		flag2 = false;
		goto IL_11f7;
		IL_0fa9:
		ex2 = new NullReferenceException();
		obj22 = obj5;
		goto IL_0fbf;
		IL_0f93:
		NullReferenceException ex19 = new NullReferenceException();
		obj5 = obj7;
		goto IL_0fa9;
		IL_0a36:
		float time4 = Time.time;
		num3 = time4 * 3f;
		// not recovered: Method not found @3AE3DE0
		bool flag34 = gunParts._0024pTJGdU == null;
		num = 3.0;
		if (flag34)
		{
			goto IL_0fa9;
		}
		float num20 = num3;
		// not recovered: Unmanaged memory load: [A1DE4C]
		float num21 = num20 * 0f;
		// not recovered: Unmanaged memory load: [A1DCD8]
		num = 0.0;
		float num22 = num21;
		// not recovered: Unmanaged memory load: [A1DCD8]
		num7 = num22 + 0f;
		List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)(object)gunParts._0024pTJGdU).GetEnumerator();
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [A1DFE8]
		num6 = 0.0;
		List<System.__Canon>.Enumerator enumerator7 = default;
		Quaternion quaternion = (Quaternion)enumerator7;
		while (enumerator.MoveNext())
		{
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+20]
					if (!((GameObject)0).activeSelf)
					{
						continue;
					}
					bool flag35 = (object)main == null;
					num13 = num5;
					obj7 = 0;
					enumerator = enumerator7;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)quaternion;
					flag2 = false;
					if (flag35)
					{
						goto IL_0ebf;
					}
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+30]
					gunParts = (GunParts)0;
					Transform transform3 = main.transform;
					bool flag36 = (object)transform3 == null;
					obj7 = 0;
					enumerator = enumerator7;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)quaternion;
					flag2 = false;
					if (flag36)
					{
						goto IL_0ee3;
					}
					Quaternion rotation = transform3.rotation;
					bool flag37 = (object)gunParts == null;
					obj7 = 0;
					enumerator = enumerator7;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)quaternion;
					flag2 = false;
					if (flag37)
					{
						goto IL_0ef1;
					}
					((Transform)(object)gunParts).rotation = quaternion;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+28]
					bool flag38 = (nint)0 == 0;
					num13 = num5;
					obj7 = 0;
					enumerator = enumerator7;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)quaternion;
					flag2 = false;
					if (flag38)
					{
						goto IL_0ecd;
					}
					object obj30 = obj29;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+30]
					gunParts = (GunParts)0;
					// not recovered: Unmanaged memory load: [v1262 @ X8_v44+98]
					object obj31 = 0;
					// not recovered: Unmanaged memory load: [v593 @ X8_v45+C]
					float num4 = 0f;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+28]
					bool activeSelf3 = ((GameObject)0).activeSelf;
					// not recovered: Unmanaged memory load: [v333 @ stack_-78_v7+30]
					bool flag39 = (nint)0 == 0;
					obj7 = 0;
					enumerator = enumerator7;
					obj8 = 0;
					ex = (NullReferenceException)(&enumerator);
					enumerator3 = (List<System.__Canon>.Enumerator)quaternion;
					flag2 = false;
					if (!flag39)
					{
						bool flag40 = !activeSelf3;
						object obj32 = !flag40;
						object obj33 = ~obj32;
						float num23 = ((obj33 != null) ? ((float)num6) : num7);
						// not recovered: Unmanaged memory load: [v593 @ X8_v45+14]
						num5 = 0f * num23;
						// not recovered: Unmanaged memory load: [v593 @ X8_v45+10]
						num = 0.0 * (double)num23;
						Vector3 vector = (((Transform)(object)gunParts).localScale = (Vector3)(num4 * num23));
						quaternion = (Quaternion)vector;
						continue;
					}
					goto IL_0eff;
				}
			}
			else
			{
				NullReferenceException ex20 = new NullReferenceException();
			}
			NullReferenceException ex21 = new NullReferenceException();
			obj7 = 0;
			enumerator = enumerator7;
			obj8 = 0;
			ex = (NullReferenceException)(&enumerator);
			enumerator3 = (List<System.__Canon>.Enumerator)quaternion;
			flag2 = false;
			goto IL_0e9b;
		}
		// not recovered: Method not found @277284C
		obj22 = 0;
		enumerator = enumerator7;
		obj8 = 0;
		ex = (NullReferenceException)(&enumerator);
		num3 = (float)quaternion;
		flag2 = false;
		ex2 = (NullReferenceException)(&enumerator);
		goto IL_0fbf;
		IL_0f85:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_0f93;
		IL_0eb1:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_0ebf;
		IL_0f6f:
		NullReferenceException ex24 = new NullReferenceException();
		num3 = (float)enumerator3;
		goto IL_0f85;
	}

	[Token(Token = "0x6000E83")]
	[Address(RVA = "0x19E11D4", Offset = "0x19DD1D4", Length = "0xDC")]
	public GunPart _0024ByinmL(GunPart _1, Vector3 _2, Quaternion _3)
	{
		// not recovered: Unmanaged memory load: [3CD6CD8]
		object obj = 0;
		// not recovered: Method not found @1F3AF14
		GunPart gunPart = default;
		if ((object)gunPart != null)
		{
			gunPart._0024EXsvYd();
			return gunPart;
		}
		return (GunPart)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000E84")]
	[Address(RVA = "0x19E12B0", Offset = "0x19DD2B0", Length = "0x490")]
	public unsafe GunPart _0024lYQydt(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD6C88]
		UnityEngine.Object obj = (UnityEngine.Object)0;
		nint num = (nint)obj;
		// not recovered: Unmanaged memory load: [v80 @ X0_v3 (Il2CppClass<UnityEngine.Object>)+98]
		object obj2 = 0;
		bool flag = obj2 == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		float num3 = default;
		float num2 = num3;
		GunPart gunPart2 = default;
		GunPart gunPart = gunPart2;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		Vector3 vector3 = _1;
		GunParts gunParts = this;
		if (flag)
		{
			goto IL_068c;
		}
		List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)obj2).GetEnumerator();
		Vector3 vector4 = vector2;
		float num4 = num3;
		float num5 = reach;
		GunPart gunPart3 = null;
		List<System.__Canon>.Enumerator enumerator5 = default;
		List<System.__Canon>.Enumerator enumerator4 = enumerator5;
		_0024KIfTNG obj3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		nint num6 = default;
		while (true)
		{
			vector = vector4;
			num2 = num4;
			vector3 = (Vector3)enumerator4;
			while (enumerator2.MoveNext())
			{
				bool flag2 = (object)gunPart2 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				gunPart = null;
				obj3 = (_0024KIfTNG)1;
				obj4 = 0;
				num6 = unchecked((nint)null);
				ex = (NullReferenceException)(&enumerator2);
				if (!flag2)
				{
					Vector3 vector5 = gunPart2._0024ZMneaX;
					object obj5 = _1 - vector3;
					float num7 = num3 - num2;
					vector4 = vector2 - vector;
					object obj6 = obj5 * obj5;
					float num8 = num7 * num7;
					float num9 = (float)obj6 + num8;
					num2 = (float)vector4 * (float)vector4;
					enumerator4 = (List<System.__Canon>.Enumerator)(num2 + num9);
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					bool flag3 = vector >= (object)num5;
					vector = vector4;
					vector3 = (Vector3)enumerator4;
					if (!flag3)
					{
						goto IL_0154;
					}
					continue;
				}
				goto IL_0670;
			}
			break;
			IL_0154:
			num4 = num2;
			num5 = (float)vector4;
			gunPart3 = gunPart2;
		}
		// not recovered: Method not found @277284C
		enumerator = (List<System.__Canon>.Enumerator)0;
		gunPart = null;
		obj3 = (_0024KIfTNG)1;
		enumerator2 = enumerator5;
		obj4 = 0;
		num6 = unchecked((nint)null);
		ex = (NullReferenceException)(&enumerator2);
		NullReferenceException ex2 = (NullReferenceException)(&enumerator2);
		gunParts = this;
		obj = gunPart3;
		goto IL_069a;
		IL_069a:
		OutOfMemoryException ex4 = default;
		object obj8 = default;
		object obj10;
		GunPart result = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			object obj7;
			OutOfMemoryException ex3;
			if (num6 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				gunPart = (GunPart)1;
				obj7 = obj4;
			}
			else
			{
				bool flag4 = num6 != 1;
				ex3 = ex4;
				if (flag4)
				{
					goto IL_0879;
				}
				// not recovered: Method not found @3AE3D70
				obj7 = obj8;
				// not recovered: Method not found @3AE3D80
				obj4 = obj8;
			}
			// not recovered: Method not found @277284C
			bool flag5 = obj7 == null;
			object obj9 = !flag5;
			if (obj9 == null)
			{
				num6 = unchecked((nint)null);
				ex2 = ex;
				obj10 = 0;
				bool flag6 = (object)gunPart == null;
				object obj11 = !flag6;
				if (obj11 == null)
				{
					break;
				}
				continue;
			}
			OutOfMemoryException ex5 = new OutOfMemoryException();
			ex3 = ex5;
			num6 = unchecked((nint)null);
			goto IL_0879;
			IL_0879:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return result;
		}
		GunPart result2;
		if ((nint)obj10 != 7)
		{
			bool flag7 = obj10 == null;
			object obj12 = !flag7;
			result2 = (GunPart)obj;
			if (obj12 != null)
			{
				goto IL_0620;
			}
		}
		if (obj3 != null)
		{
			float time = Time.time;
			num2 = gunParts.refill;
			vector3 = (Vector3)(time + gunParts.refill);
			obj3._0024OHCQlu = (float)vector3;
			if ((object)obj3._0024EITAWi != null)
			{
				obj3._0024EITAWi.SetActive(value: false);
				bool flag8 = (object)obj3._0024EITAWi == null;
				object obj13 = 0;
				num6 = unchecked((nint)null);
				if (!flag8)
				{
					gunParts = (GunParts)(object)obj3._0024fMRRYb;
					Transform transform = obj3._0024EITAWi.transform;
					bool flag9 = (object)transform == null;
					obj13 = 0;
					num6 = unchecked((nint)null);
					if (!flag9)
					{
						Vector3 position = transform.position;
						bool flag10 = (object)obj3._0024EITAWi == null;
						obj13 = 0;
						num6 = unchecked((nint)null);
						if (!flag10)
						{
							Transform transform2 = obj3._0024EITAWi.transform;
							bool flag11 = (object)transform2 == null;
							obj13 = 0;
							num6 = unchecked((nint)null);
							if (!flag11)
							{
								Quaternion rotation = transform2.rotation;
								GunPart gunPart4 = ((GunParts)rotation)._0024ByinmL((GunPart)(object)gunParts, vector3, (Quaternion)vector3);
								result2 = gunPart4;
								goto IL_0620;
							}
						}
					}
				}
			}
			goto IL_068c;
		}
		bool flag12 = obj;
		bool flag13 = !flag12;
		result2 = (GunPart)obj;
		if (!flag13)
		{
			bool flag14 = (object)obj == null;
			num6 = unchecked((nint)null);
			if (flag14)
			{
				goto IL_068c;
			}
			((GunPart)obj)._0024EXsvYd();
			result2 = (GunPart)obj;
		}
		goto IL_0620;
		IL_0670:
		NullReferenceException ex6 = new NullReferenceException();
		gunParts = this;
		obj = gunPart3;
		goto IL_068c;
		IL_0620:
		return result2;
		IL_068c:
		ex2 = new NullReferenceException();
		goto IL_069a;
	}

	[Token(Token = "0x6000E85")]
	[Address(RVA = "0x19E17BC", Offset = "0x19DD7BC", Length = "0x128")]
	private static string _0024qWKVOj(GunPart _1, Gun _2)
	{
		if ((object)_1 != null)
		{
			object result;
			if ((bool)_1.on)
			{
				if (~(_1.wasTight ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [3CD6CE8]
					result = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD6C78]
					result = 0;
				}
			}
			else if (_1._0024YIxMYG(_2))
			{
				bool flag = _1._0024vuPtSO(_2);
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj != null || ~(_1.away ? 1u : 0u) != 0)
				{
					return null;
				}
				if (~(_1.sight ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [3CD6CF0]
					result = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD6CF8]
					result = 0;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD6CE0]
				result = 0;
			}
			return (string)result;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000E86")]
	[Address(RVA = "0x19DE458", Offset = "0x19DA458", Length = "0x720")]
	public unsafe bool _0024UzKyrY(GunHands _1, Vector3 _2, out string _3, out Vector3 _4)
	{
		ref string reference = ref *(string*)null;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X8_v5+98]
		object obj3 = 0;
		float num = (float)obj3;
		// not recovered: Unmanaged memory load: [v87 @ X8_v6+8]
		float num2 = 0f;
		_4.x = (float)obj3;
		// not recovered: Unmanaged memory load: [v87 @ X8_v6+8]
		_4.z = 0f;
		bool flag = (object)_1 == null;
		Gun gun = null;
		ref string reference2 = ref _3;
		ref string reference3 = default;
		UnityEngine.Object obj6 = default;
		float num4 = default;
		_0024KIfTNG obj12;
		_0024KIfTNG obj13 = default;
		List<System.__Canon>.Enumerator enumerator = default;
		object obj16 = default;
		GunHands._0024ZSYPRu[] hands;
		Vector3 vector;
		object obj15;
		float num5;
		object obj14;
		ref string reference5;
		float num3;
		if (!flag)
		{
			hands = _1.hands;
			bool flag2 = _1.hands == null;
			gun = null;
			reference3 = ref _3;
			reference2 = ref _3;
			if (!flag2)
			{
				object obj4 = hands.Length;
				bool flag3 = hands.Length < 1;
				gun = null;
				reference2 = ref _3;
				if (flag3)
				{
					goto IL_0418;
				}
				Gun gun2 = null;
				UnityEngine.Object obj5 = obj6;
				object obj8 = default;
				object obj7 = obj8;
				object obj9 = 0;
				object obj10 = 0;
				ref string reference4 = ref _3;
				while (true)
				{
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
					object obj11 = !flag4;
					reference5 = ref _3;
					num3 = num4;
					obj12 = obj13;
					enumerator = (List<System.__Canon>.Enumerator)0;
					gun = gun2;
					obj6 = obj5;
					obj8 = obj7;
					obj14 = obj9;
					reference3 = ref _3;
					reference2 = ref reference4;
					vector = _2;
					obj15 = obj16;
					num5 = num4;
					if (obj11 != null)
					{
						break;
					}
					object obj17 = (object)hands + obj9;
					// not recovered: Unmanaged memory load: [v201 @ X8_v61+20]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v201 @ X8_v61+20]
					bool flag5 = (nint)0 == 0;
					gun = gun2;
					obj6 = obj5;
					obj8 = obj7;
					obj14 = obj9;
					reference3 = ref _3;
					reference2 = ref reference4;
					if (!flag5)
					{
						GunHands._0024ZSYPRu[] hands2 = _1.hands;
						bool flag6 = _1.hands == null;
						gun = gun2;
						obj6 = obj5;
						obj8 = obj7;
						obj14 = obj9;
						reference3 = ref _3;
						reference2 = ref reference4;
						if (!flag6)
						{
							obj8 = hands2.Length;
							// not recovered: Unmanaged memory load: [v209 @ X19_v32+10]
							object obj19 = (nint)1 - (nint)0;
							bool flag7 = (nint)obj19 < hands2.Length;
							object obj20 = !flag7;
							reference5 = ref _3;
							num3 = num4;
							obj12 = obj13;
							enumerator = (List<System.__Canon>.Enumerator)0;
							gun = gun2;
							obj6 = obj5;
							obj14 = obj9;
							reference3 = ref _3;
							reference2 = ref reference4;
							vector = _2;
							obj15 = obj16;
							num5 = num4;
							if (obj20 != null)
							{
								break;
							}
							object obj21 = (object)_1.hands + obj19;
							// not recovered: Unmanaged memory load: [v764 @ X8_v63+20]
							object obj22 = 0;
							// not recovered: Unmanaged memory load: [v764 @ X8_v63+20]
							bool flag8 = (nint)0 == 0;
							gun = gun2;
							obj6 = obj5;
							obj14 = obj9;
							reference3 = ref _3;
							reference2 = ref reference4;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v203 @ X8_v64+38]
								reference2 = ref *(string*)null;
								// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
								obj6 = (UnityEngine.Object)0;
								bool flag9 = obj10 == null;
								object obj23 = !flag9;
								if (obj23 == null)
								{
									obj10 = 1;
								}
								bool flag10 = obj6;
								bool flag11 = !flag10;
								object obj24 = !flag11;
								if (obj24 == null)
								{
									bool flag12 = (UnityEngine.Object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
									bool flag13 = !flag12;
									gun = null;
									if (!flag13)
									{
										bool flag14 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) == null;
										gun = null;
										obj14 = obj9;
										reference3 = ref _3;
										if (flag14)
										{
											goto IL_1411;
										}
										// not recovered: Unmanaged memory load: [v1190 @ X23_v8 (System.String&)+221]
										bool flag15 = (nint)0 == 0;
										gun = null;
										if (!flag15)
										{
											bool flag16 = ((Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2))._0024rmOuMZ;
											bool flag17 = !flag16;
											gun = null;
											if (flag17)
											{
												goto IL_1300;
											}
										}
									}
									obj4 = hands.Length;
									obj14 = obj9 + 1;
									bool flag18 = (nint)obj14 < hands.Length;
									gun2 = gun;
									obj5 = obj6;
									obj7 = obj8;
									obj9 = obj14;
									reference4 = ref reference2;
									if (flag18)
									{
										continue;
									}
									goto IL_0418;
								}
								goto IL_1114;
							}
						}
					}
					goto IL_1411;
				}
				goto IL_144f;
			}
		}
		goto IL_1411;
		IL_145d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_146b;
		IL_146b:
		NullReferenceException ex2 = new NullReferenceException();
		_0024KIfTNG obj25 = (_0024KIfTNG)(object)obj6;
		goto IL_1481;
		IL_1481:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_148f;
		IL_14f1:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_14ff;
		IL_14e3:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_14f1;
		IL_151b:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		goto IL_1529;
		IL_150d:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		goto IL_151b;
		IL_14ff:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_150d;
		IL_14d5:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_14e3;
		IL_1538:
		NullReferenceException ex10 = new NullReferenceException();
		object obj26;
		object obj27 = default;
		ref string reference6;
		NullReferenceException ex11;
		if ((nint)gun == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj12 = (_0024KIfTNG)1;
			obj26 = obj27;
			reference6 = ref reference3;
		}
		else
		{
			bool flag19 = (nint)gun != 1;
			ex11 = ex10;
			if (flag19)
			{
				goto IL_189d;
			}
			// not recovered: Method not found @3AE3D70
			object obj28 = default;
			obj26 = obj28;
			// not recovered: Method not found @3AE3D80
			obj27 = obj28;
			reference6 = ref reference3;
		}
		// not recovered: Method not found @277284C
		bool flag20 = obj26 == null;
		object obj29 = !flag20;
		IndexOutOfRangeException ex12 = default;
		object obj30;
		if (obj29 == null)
		{
			gun = null;
			obj6 = (UnityEngine.Object)(object)obj25;
			ex6 = ex12;
			obj30 = 0;
			goto IL_18c0;
		}
		OutOfMemoryException ex13 = new OutOfMemoryException();
		gun = null;
		ex11 = (NullReferenceException)(object)ex13;
		goto IL_189d;
		IL_1529:
		// not recovered: Method not found @186C100
		goto IL_1538;
		IL_1114:
		// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
		string text = _0024qWKVOj((GunPart)0, (Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2));
		reference = ref *(string*)text;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
		bool flag21 = (nint)0 == 0;
		gun = (Gun)(object)text;
		reference3 = ref _3;
		if (!flag21)
		{
			// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
			if (((GunPart)0)._0024YIxMYG((Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)))
			{
				// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
				bool flag22 = (nint)0 == 0;
				gun = (Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
				reference3 = ref _3;
				if (!flag22)
				{
					// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
					Vector3 vector2 = ((GunPart)0)._0024bIXFxl((Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2));
					goto IL_1254;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
				bool flag23 = (nint)0 == 0;
				gun = (Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
				reference3 = ref _3;
				if (!flag23)
				{
					// not recovered: Unmanaged memory load: [v209 @ X19_v32+78]
					Vector3 vector3 = ((GunPart)0)._0024ZMneaX;
					goto IL_1254;
				}
			}
		}
		goto IL_1411;
		IL_1441:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_144f;
		IL_1831:
		_0024KIfTNG obj31;
		return (byte)(obj31 & 1) != 0;
		IL_14ab:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_14b9;
		IL_144f:
		IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
		goto IL_145d;
		IL_1844:
		string text2;
		bool flag24 = text2 == null;
		_0024KIfTNG obj32 = (_0024KIfTNG)(!flag24);
		obj31 = obj32;
		goto IL_1831;
		IL_1254:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj33 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj34 = obj33;
		// not recovered: Unmanaged memory load: [v1917 @ X8_v69+98]
		object obj35 = 0;
		// not recovered: Unmanaged memory load: [v1918 @ X8_v70+18]
		float num7 = default;
		float num6 = 0f * num7;
		// not recovered: Unmanaged memory load: [v1918 @ X8_v70+20]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [A1DFE0]
		object obj36 = num8 * 0;
		float x = num + num6;
		float z = num4 + (float)obj36;
		_4.x = x;
		_4.z = z;
		text2 = _3;
		goto IL_1844;
		IL_18c0:
		bool flag25 = obj12 == null;
		object obj37 = !flag25;
		obj25 = (_0024KIfTNG)(object)obj6;
		if (obj37 != null)
		{
			goto IL_1529;
		}
		if ((nint)obj30 != 10)
		{
			bool flag26 = obj30 == null;
			object obj38 = !flag26;
			obj31 = obj12;
			if (obj38 != null)
			{
				goto IL_1831;
			}
		}
		text2 = reference6;
		goto IL_1844;
		IL_148f:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_149d;
		IL_149d:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_14ab;
		IL_14c7:
		IndexOutOfRangeException ex19 = new IndexOutOfRangeException();
		goto IL_14d5;
		IL_1300:
		// not recovered: Unmanaged memory load: [3CD6C78]
		object obj39 = 0;
		gun = (Gun)obj39;
		reference = ref *(string*)obj39;
		// not recovered: Method not found @1833880
		bool flag27 = (object)can == null;
		reference3 = ref _3;
		if (flag27)
		{
			goto IL_1411;
		}
		Vector3 vector4 = can._0024bIXFxl((Gun)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2));
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj40 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj41 = obj40;
		// not recovered: Unmanaged memory load: [v1927 @ X8_v79+98]
		object obj42 = 0;
		// not recovered: Unmanaged memory load: [v1472 @ X8_v80+18]
		float num9 = 0f * num7;
		// not recovered: Unmanaged memory load: [v1472 @ X8_v80+20]
		nint num10 = 0;
		// not recovered: Unmanaged memory load: [A1DFE0]
		object obj43 = num10 * 0;
		float x2 = num + num9;
		float z2 = num4 + (float)obj43;
		_4.x = x2;
		_4.z = z2;
		obj31 = (_0024KIfTNG)1;
		goto IL_1831;
		IL_189d:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_14b9:
		NullReferenceException ex20 = new NullReferenceException();
		goto IL_14c7;
		IL_0418:
		bool flag28 = _0024pTJGdU == null;
		reference3 = ref _3;
		if (flag28)
		{
			goto IL_1411;
		}
		// not recovered: Unmanaged memory load: [3CD6C70]
		hands = (GunHands._0024ZSYPRu[])0;
		List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024pTJGdU).GetEnumerator();
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [3CD47E8]
		reference2 = ref *(string*)null;
		reference5 = ref _3;
		num3 = num4;
		double num11 = 2139095039.0;
		double num12 = 0.5;
		// not recovered: Unmanaged memory load: [A1DD50]
		num = 0f;
		vector = _2;
		obj15 = obj16;
		num5 = num4;
		List<System.__Canon>.Enumerator enumerator3 = default;
		while (enumerator.MoveNext())
		{
			bool flag29 = obj13 == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			gun = null;
			obj6 = (UnityEngine.Object)(object)obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag29)
			{
				goto IL_1441;
			}
			bool flag30 = obj13._0024ZMneaX;
			bool flag31 = !flag30;
			obj6 = (UnityEngine.Object)(object)obj13;
			if (flag31)
			{
				continue;
			}
			GunHands._0024ZSYPRu[] hands3 = _1.hands;
			bool flag32 = _1.hands == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			gun = null;
			obj6 = (UnityEngine.Object)(object)obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag32)
			{
				goto IL_146b;
			}
			bool flag33 = hands3.Length == 0;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			gun = null;
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag33)
			{
				goto IL_1481;
			}
			GunHands._0024ZSYPRu obj44 = hands3[0];
			bool flag34 = hands3[0] == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			gun = null;
			obj6 = (UnityEngine.Object)(object)obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag34)
			{
				goto IL_145d;
			}
			bool flag35 = (object)obj13._0024fMRRYb == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			gun = null;
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag35)
			{
				goto IL_148f;
			}
			gun = obj44._0024wSjgHQ;
			bool flag36 = obj13._0024fMRRYb._0024vuPtSO(obj44._0024wSjgHQ);
			bool flag37 = !flag36;
			object obj45 = !flag37;
			obj6 = (UnityEngine.Object)(object)obj13;
			if (obj45 != null)
			{
				continue;
			}
			GunHands._0024ZSYPRu[] hands4 = _1.hands;
			bool flag38 = _1.hands == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag38)
			{
				goto IL_14ab;
			}
			object obj46 = hands4.Length & 0xFFFFFFFEL;
			bool flag39 = obj46 == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag39)
			{
				goto IL_14c7;
			}
			GunHands._0024ZSYPRu obj47 = hands4[1];
			bool flag40 = hands4[1] == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag40)
			{
				goto IL_149d;
			}
			bool flag41 = (object)obj13._0024fMRRYb == null;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			if (flag41)
			{
				goto IL_14b9;
			}
			gun = obj47._0024wSjgHQ;
			bool flag42 = obj13._0024fMRRYb._0024vuPtSO(obj47._0024wSjgHQ);
			bool flag43 = !flag42;
			object obj48 = !flag43;
			obj6 = (UnityEngine.Object)(object)obj13;
			if (obj48 != null)
			{
				continue;
			}
			Vector3 vector5 = obj13._0024TuhcKq;
			float num13 = num2 - (float)obj15;
			float num14 = num - (float)vector;
			float num15 = num3 - num5;
			double num16 = (double)num13 * num12;
			float num17 = num14 * num14;
			double num18 = num16 * num16;
			double num19 = (double)num17 + num18;
			float num20 = num15 * num15;
			double num21 = (double)num20 + num19;
			num2 = walkUp * walkUp;
			bool flag44 = !(num21 < (double)num2);
			num3 = walkUp;
			obj6 = (UnityEngine.Object)(object)obj13;
			num = (float)num21;
			if (flag44)
			{
				continue;
			}
			GunHands._0024ZSYPRu[] hands5 = _1.hands;
			bool flag45 = _1.hands == null;
			num3 = walkUp;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num21;
			if (flag45)
			{
				goto IL_14ff;
			}
			bool flag46 = hands5.Length == 0;
			num3 = walkUp;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num21;
			if (flag46)
			{
				goto IL_150d;
			}
			GunHands._0024ZSYPRu obj49 = hands5[0];
			bool flag47 = hands5[0] == null;
			num3 = walkUp;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num21;
			if (flag47)
			{
				goto IL_14d5;
			}
			// not recovered: Unmanaged memory load: [v1342 @ X8_v48 (GunHands+$ZSYPRu)+108]
			num12 = 0.0;
			Vector3 vector6 = obj13._0024TuhcKq;
			GunHands._0024ZSYPRu[] hands6 = _1.hands;
			bool flag48 = _1.hands == null;
			double num22 = walkUp;
			num3 = walkUp;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num21;
			if (flag48)
			{
				goto IL_14f1;
			}
			object obj50 = hands6.Length & 0xFFFFFFFEL;
			bool flag49 = obj50 == null;
			num22 = walkUp;
			num3 = walkUp;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num21;
			if (flag49)
			{
				goto IL_151b;
			}
			GunHands._0024ZSYPRu obj51 = hands6[1];
			bool flag50 = hands6[1] == null;
			num22 = walkUp;
			num3 = walkUp;
			obj12 = null;
			enumerator = enumerator3;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num21;
			if (flag50)
			{
				goto IL_14e3;
			}
			Vector3 vector7 = obj13._0024TuhcKq;
			// not recovered: Unmanaged memory load: [v1342 @ X8_v48 (GunHands+$ZSYPRu)+108]
			double num23 = 0.0 - (double)num2;
			// not recovered: Unmanaged memory load: [v1342 @ X8_v48 (GunHands+$ZSYPRu)+10C]
			double num24 = 0.0 - (double)walkUp;
			double num25 = (double)obj49._0024qEJIHU - num21;
			// not recovered: Unmanaged memory load: [v1586 @ X8_v52 (GunHands+$ZSYPRu)+10C]
			num7 = 0f - walkUp;
			double num26 = num23 * num23;
			double num27 = num24 * num24;
			double num28 = num25 * num25;
			double num29 = num28 + num26;
			double num30 = num27 + num29;
			Vector3 vector8 = obj51._0024qEJIHU;
			// not recovered: Unmanaged memory load: [v1586 @ X8_v52 (GunHands+$ZSYPRu)+10C]
			object obj52 = vector8 - 0;
			// not recovered: Unmanaged memory load: [v1586 @ X8_v52 (GunHands+$ZSYPRu)+108]
			object obj53 = 0 - obj51._0024qEJIHU;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			object obj54 = obj52 * obj52;
			object obj55 = obj53 * obj53;
			object obj56 = obj54 + obj55;
			num3 = num7 * num7;
			num2 = num3 + (float)obj56;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			num22 = ((!(num30 < (double)num2)) ? ((double)num2) : num30);
			bool flag51 = !(num22 < num11);
			num12 = 0.5;
			obj6 = (UnityEngine.Object)(object)obj13;
			num = (float)num11;
			vector = _2;
			obj15 = obj16;
			num5 = num4;
			if (flag51)
			{
				continue;
			}
			GunPart gunPart = obj13._0024fMRRYb;
			bool flag52 = (object)obj13._0024fMRRYb == null;
			obj12 = null;
			enumerator = enumerator3;
			num12 = 0.5;
			obj27 = 0;
			ex12 = (IndexOutOfRangeException)(&enumerator);
			obj25 = obj13;
			obj14 = 66646016;
			reference3 = ref _3;
			num = (float)num11;
			vector = _2;
			obj15 = obj16;
			num5 = num4;
			if (!flag52)
			{
				string text3 = (string)(object)hands + gunPart.called;
				reference = ref *(string*)text3;
				// not recovered: Method not found @1833880
				Vector3 vector9 = obj13._0024TuhcKq;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj57 = 0;
				object obj58 = obj57;
				// not recovered: Unmanaged memory load: [v2010 @ X8_v58+98]
				object obj59 = 0;
				// not recovered: Unmanaged memory load: [v637 @ X8_v59+18]
				object obj60 = 0 * enumerator3;
				// not recovered: Unmanaged memory load: [v637 @ X8_v59+20]
				float num31 = 0f;
				// not recovered: Unmanaged memory load: [A1DD50]
				num7 = num31 * 0f;
				num = (float)num11 + (float)obj60;
				num2 = num3 + num7;
				_4.x = num;
				_4.z = num2;
				reference5 = ref *(string*)null;
				num11 = num22;
				num12 = 0.5;
				obj6 = (UnityEngine.Object)(object)obj13;
				vector = _2;
				obj15 = obj16;
				num5 = num4;
				continue;
			}
			goto IL_1538;
		}
		// not recovered: Method not found @277284C
		obj12 = null;
		enumerator = enumerator3;
		obj27 = 0;
		ex12 = (IndexOutOfRangeException)(&enumerator);
		gun = null;
		obj14 = 66646016;
		reference3 = ref _3;
		ex6 = (IndexOutOfRangeException)(&enumerator);
		obj30 = 10;
		reference6 = ref _3;
		goto IL_18c0;
		IL_1411:
		NullReferenceException ex21 = new NullReferenceException();
		reference5 = ref _3;
		num3 = num4;
		obj12 = obj13;
		enumerator = (List<System.__Canon>.Enumerator)0;
		goto IL_1441;
	}

	[Token(Token = "0x6000E87")]
	[Address(RVA = "0x19E18E4", Offset = "0x19DD8E4", Length = "0x94")]
	public GunParts()
	{
		// not recovered: Unmanaged memory load: [3CD6D00]
		object obj = 0;
		// not recovered: Unmanaged memory load: [A216A0]
		walkUp = 0f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 72;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
