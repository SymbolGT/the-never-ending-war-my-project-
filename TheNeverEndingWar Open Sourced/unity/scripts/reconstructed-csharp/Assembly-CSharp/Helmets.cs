using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001B3")]
public class Helmets : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001B4")]
	public class Variant
	{
		[Token(Token = "0x40012AB")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x40012AC")]
		[FieldOffset(Offset = "0x18")]
		public Material material;

		[Token(Token = "0x6000EAB")]
		[Address(RVA = "0x19E3FCC", Offset = "0x19DFFCC", Length = "0x8")]
		public Variant()
		{
		}
	}

	[Token(Token = "0x20001B5")]
	private class _0024IODVCH
	{
		[Token(Token = "0x40012AD")]
		[FieldOffset(Offset = "0x10")]
		public VestPickup _0024WkMttg;

		[Token(Token = "0x40012AE")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024lGrbQr;

		[Token(Token = "0x40012AF")]
		[FieldOffset(Offset = "0x20")]
		public float _0024ITGsZS;

		[Token(Token = "0x6000EAC")]
		[Address(RVA = "0x19E23B0", Offset = "0x19DE3B0", Length = "0x8")]
		public _0024IODVCH()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400129B")]
	private static Helmets _0024zfhqWf;

	[Token(Token = "0x400129C")]
	[FieldOffset(Offset = "0x20")]
	public Mesh mesh;

	[Token(Token = "0x400129D")]
	[FieldOffset(Offset = "0x28")]
	public Variant[] variants;

	[Token(Token = "0x400129E")]
	[FieldOffset(Offset = "0x30")]
	public Transform anchor;

	[Token(Token = "0x400129F")]
	[FieldOffset(Offset = "0x38")]
	public Transform[] slots;

	[Token(Token = "0x40012A0")]
	[FieldOffset(Offset = "0x40")]
	public float returnDelay;

	[Token(Token = "0x40012A1")]
	[FieldOffset(Offset = "0x44")]
	public float refillDelay;

	[Token(Token = "0x40012A2")]
	[FieldOffset(Offset = "0x48")]
	public float equipDistance;

	[Token(Token = "0x40012A3")]
	[FieldOffset(Offset = "0x4C")]
	public float spareTime;

	[Token(Token = "0x40012A4")]
	[FieldOffset(Offset = "0x50")]
	public float knockTime;

	[Token(Token = "0x40012A5")]
	[FieldOffset(Offset = "0x54")]
	public float strapLength;

	[Token(Token = "0x40012A6")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<_0024IODVCH> _0024VLIPvU;

	[Token(Token = "0x40012A7")]
	[FieldOffset(Offset = "0x60")]
	private readonly List<VestPickup> _0024sHNNHQ;

	[Token(Token = "0x40012A8")]
	[FieldOffset(Offset = "0x68")]
	private float _0024NCIZpM;

	[Token(Token = "0x40012A9")]
	[FieldOffset(Offset = "0x6C")]
	private bool _0024qGNnyx;

	[CompilerGenerated]
	[Token(Token = "0x40012AA")]
	[FieldOffset(Offset = "0x70")]
	private int _0024DmAAUQ;

	[Token(Token = "0x170001ED")]
	public static Helmets _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E93")]
		[Address(RVA = "0x19E20D4", Offset = "0x19DE0D4", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C18]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Helmets)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0x19E211C", Offset = "0x19DE11C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4C18]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001EE")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E95")]
		[Address(RVA = "0x19E2174", Offset = "0x19DE174", Length = "0x8")]
		get
		{
			return _0024DmAAUQ;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E96")]
		[Address(RVA = "0x19E217C", Offset = "0x19DE17C", Length = "0x8")]
		private set
		{
			_0024DmAAUQ = value;
		}
	}

	[Token(Token = "0x6000E97")]
	[Address(RVA = "0x19E2184", Offset = "0x19DE184", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E98")]
	[Address(RVA = "0x19E21DC", Offset = "0x19DE1DC", Length = "0x1D4")]
	private void Start()
	{
		if (!mesh)
		{
			return;
		}
		Variant[] array = variants;
		if (variants == null || array.Length == 0)
		{
			return;
		}
		Transform[] array2 = slots;
		if (slots == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6D28]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6D20]
		object obj2 = 0;
		object obj3 = 4;
		while (true)
		{
			object obj4 = obj3 - 4;
			if ((nint)obj4 < array2.Length)
			{
				bool flag = (nint)obj4 < array2.Length;
				object obj5 = !flag;
				if (obj5 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v230 @ X8_v8 (UnityEngine.Transform[])+v176 @ X23_v4*8]
				if ((bool)(UnityEngine.Object)0)
				{
					object obj6 = new object();
					Transform[] array3 = slots;
					bool flag2 = (nint)obj4 < array3.Length;
					object obj7 = !flag2;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = obj6 + 24;
					// not recovered: Unmanaged memory load: [v276 @ X8_v14 (UnityEngine.Transform[])+v176 @ X23_v4*8]
					obj8 = 0;
					// not recovered: Method not found @1833880
					_0024JGEADs((_0024IODVCH)obj6);
					List<System.__Canon> list = (List<System.__Canon>)(object)_0024VLIPvU;
					System.__Canon[] items = list._items;
					object obj9 = obj2;
					int version = list._version + 1;
					list._version = version;
					bool flag3 = list._size < items.Length;
					object obj10 = !flag3;
					if (obj10 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag4 = list._size < items.Length;
						object obj11 = !flag4;
						if (obj11 != null)
						{
							break;
						}
						object obj12 = items + list._size;
						object obj13 = obj12 + 32;
						obj13 = obj6;
						// not recovered: Method not found @1833880
					}
					else
					{
						// not recovered: Unmanaged memory load: [v283 @ X9_v8+38]
						object obj14 = 0;
						list.AddWithResize((System.__Canon)obj6);
						bool flag5 = (byte)(int)list != 0;
					}
				}
				array2 = slots;
				obj3++;
				bool flag6 = slots == null;
				object obj15 = !flag6;
				if (obj15 == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			bool _ = Loadout._0024WGppCI;
			_0024ZRYxtq(anchor, -1, _);
			return;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E99")]
	[Address(RVA = "0x19E23B8", Offset = "0x19DE3B8", Length = "0xE4")]
	private void _0024JGEADs(_0024IODVCH _1)
	{
		Vector3 position = _1._0024lGrbQr.position;
		Quaternion rotation = _1._0024lGrbQr.rotation;
		Vector3 vector = default;
		VestPickup vestPickup = _0024slUokr(mesh, 0, vector, (Quaternion)vector, 1f);
		object obj = _1 + 16;
		obj = vestPickup;
		// not recovered: Method not found @1833880
		object obj2 = obj;
		_ = 1;
		((VestPickup)obj)._0024VNvpob();
		float time = Time.time;
		_1._0024ITGsZS = time;
	}

	[Token(Token = "0x6000E9A")]
	[Address(RVA = "0x19E24D4", Offset = "0x19DE4D4", Length = "0x2DC")]
	private VestPickup _0024slUokr(Mesh _1, int _2, Vector3 _3, Quaternion _4, float _5)
	{
		Variant[] array = variants;
		if (variants != null)
		{
			bool flag = array.Length < _2;
			object obj = !flag;
			object obj2 = array.Length - _2;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_0557;
			}
			object obj5 = variants + _2;
			// not recovered: Unmanaged memory load: [v215 @ X8_v8+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v215 @ X8_v8+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CD4C10]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v263 @ X9_v6+98]
				object obj9 = 0;
				if (obj9 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v265 @ X9_v8+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v186 @ X9_v9+10]
					float num = 0f;
					// not recovered: Unmanaged memory load: [v186 @ X9_v9+14]
					double num2 = 0.0;
					// not recovered: Unmanaged memory load: [v186 @ X9_v9+C]
					Vector3 vector = (Vector3)0;
					// not recovered: Unmanaged memory load: [v207 @ X8_v9+10]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v186 @ X9_v9+C]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v207 @ X8_v9+18]
					VestPickup vestPickup = ((VestArmor)obj9)._0024zvDCyJ((string)num3, _1, (Vector3)num4, (Material)0, _3, _4);
					if ((object)vestPickup != null)
					{
						vestPickup.helmet = true;
						bool flag3 = _1 != mesh;
						bool flag4 = !flag3;
						float num6 = default;
						float num5 = num6;
						float num8 = default;
						float num7 = num8;
						Vector3 vector2 = _3;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [3CD64C0]
							object obj13 = 0;
							// not recovered: Method not found @1E45870
							BoxCollider boxCollider = default;
							if ((object)boxCollider == null)
							{
								goto IL_0549;
							}
							Vector3 center = boxCollider.center;
							object obj14 = obj10;
							// not recovered: Unmanaged memory load: [v374 @ X8_v20+98]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v379 @ X8_v21+18]
							object obj17 = default;
							object obj16 = 0 * obj17;
							// not recovered: Unmanaged memory load: [v379 @ X8_v21+20]
							float num9 = 0f * strapLength;
							object obj18 = obj16 * 63;
							double num10 = (double)num9 * 0.5;
							// not recovered: Unmanaged memory load: [v186 @ X9_v9+C]
							Vector3 vector3 = (Vector3)(0 + obj18);
							// not recovered: Unmanaged memory load: [v186 @ X9_v9+14]
							double num11 = 0.0 + num10;
							boxCollider.center = vector3;
							Vector3 size = boxCollider.size;
							object obj19 = obj10;
							// not recovered: Unmanaged memory load: [v408 @ X8_v22+98]
							object obj20 = 0;
							// not recovered: Unmanaged memory load: [v359 @ X8_v23+18]
							num7 = 0f * strapLength;
							// not recovered: Unmanaged memory load: [v359 @ X8_v23+1C]
							num5 = 0f * strapLength;
							// not recovered: Unmanaged memory load: [v359 @ X8_v23+20]
							vector2 = (Vector3)(0 * strapLength);
							vector = vector3 - num7;
							object obj21 = default;
							num = (float)obj21 - num5;
							num2 = num11 - (double)vector2;
							boxCollider.size = vector;
						}
						vestPickup.variant = _2;
						vestPickup.armor = _5;
						List<System.__Canon> list = (List<System.__Canon>)(object)_0024sHNNHQ;
						if (_0024sHNNHQ != null)
						{
							System.__Canon[] items = list._items;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag5 = list._size < items.Length;
								object obj22 = !flag5;
								if (obj22 == null)
								{
									int size2 = list._size + 1;
									list._size = size2;
									bool flag6 = list._size < items.Length;
									object obj23 = !flag6;
									if (obj23 != null)
									{
										goto IL_0557;
									}
									object obj24 = list._items + list._size;
									object obj25 = obj24 + 32;
									obj25 = vestPickup;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)_0024sHNNHQ).AddWithResize((System.__Canon)(object)vestPickup);
								}
								if (~(_0024qGNnyx ? 1u : 0u) == 0)
								{
									GameObject gameObject = vestPickup.gameObject;
									if ((object)gameObject == null)
									{
										goto IL_0549;
									}
									gameObject.SetActive(value: false);
								}
								return vestPickup;
							}
						}
					}
				}
			}
		}
		goto IL_0549;
		IL_0549:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0557;
		IL_0557:
		return (VestPickup)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E9B")]
	[Address(RVA = "0x19DF058", Offset = "0x19DB058", Length = "0x2C8")]
	public static VestPickup _0024CUzvlJ(Vector3 _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X8_v5+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj4 = null;
		Vector3 vector = default;
		if (!flag2)
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v113 @ X8_v42+98]
			object obj6 = 0;
			if (obj6 == null)
			{
				goto IL_034a;
			}
			VestPickup vestPickup = ((VestArmor)obj6)._0024fsuNLW(vector, _2);
			obj4 = vestPickup;
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v124 @ X8_v10+98]
		object obj9 = 0;
		bool flag3 = (UnityEngine.Object)obj9;
		bool flag4 = !flag3;
		VestPickup result = (VestPickup)obj4;
		if (flag4)
		{
			goto IL_0345;
		}
		object obj10 = obj7;
		// not recovered: Unmanaged memory load: [v320 @ X8_v15+98]
		object obj11 = 0;
		object obj12 = obj11;
		if (obj11 != null)
		{
			// not recovered: Unmanaged memory load: [v207 @ X8_v17+6C]
			bool flag5 = (nint)0 == 0;
			object obj13 = !flag5;
			result = (VestPickup)obj4;
			if (obj13 != null)
			{
				goto IL_0345;
			}
			bool flag6 = obj4;
			bool flag7 = !flag6;
			float num = (float)vector;
			float num2 = _2;
			if (!flag7)
			{
				num = VestArmor._0024VcbSNE((VestPickup)obj4, vector);
				num2 = num;
			}
			object obj14 = obj7;
			// not recovered: Unmanaged memory load: [v344 @ X8_v21+98]
			object obj15 = 0;
			object obj16 = obj15;
			if (obj15 != null)
			{
				// not recovered: Unmanaged memory load: [v203 @ X8_v23+60]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v203 @ X8_v23+60]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v204 @ X8_v24+18]
					int num3 = 0;
					// not recovered: Unmanaged memory load: [v204 @ X8_v24+18]
					bool flag8 = (nint)0 < (nint)1;
					result = (VestPickup)obj4;
					if (flag8)
					{
						goto IL_0345;
					}
					while (true)
					{
						object obj18 = obj7;
						// not recovered: Unmanaged memory load: [v355 @ X8_v27+98]
						object obj19 = 0;
						object obj20 = obj19;
						if (obj19 == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v205 @ X8_v29+60]
						if ((nint)0 == 0)
						{
							break;
						}
						num3--;
						// not recovered: Unmanaged memory load: [v205 @ X8_v29+60]
						System.__Canon _Canon = ((List<System.__Canon>)0)[num3];
						if ((bool)(UnityEngine.Object)(object)_Canon)
						{
							if (_Canon == null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v358 @ X0_v21 (System.__Canon)+34]
							bool flag9 = (nint)0 == 0;
							object obj21 = !flag9;
							if (obj21 == null)
							{
								// not recovered: Unmanaged memory load: [v358 @ X0_v21 (System.__Canon)+24]
								num = 0f;
								// not recovered: Unmanaged memory load: [v358 @ X0_v21 (System.__Canon)+24]
								bool flag10 = (nint)0 < (nint)0;
								object obj22 = !flag10;
								// not recovered: Unmanaged memory load: [v358 @ X0_v21 (System.__Canon)+24]
								bool flag11 = (nint)0 == 0;
								object obj23 = ~obj22;
								object obj24 = obj23 | flag11;
								if (obj24 == null)
								{
									num = VestArmor._0024VcbSNE((VestPickup)(object)_Canon, vector);
									if (num < num2)
									{
										obj4 = (UnityEngine.Object)(object)_Canon;
										num2 = num;
									}
								}
							}
						}
						else
						{
							object obj25 = obj7;
							// not recovered: Unmanaged memory load: [v369 @ X8_v32+98]
							object obj26 = 0;
							object obj27 = obj26;
							if (obj26 == null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v206 @ X8_v34+60]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v206 @ X8_v34+60]
							((List<System.__Canon>)0).RemoveAt(num3);
						}
						bool flag12 = num3 > 0;
						result = (VestPickup)obj4;
						if (!flag12)
						{
							goto IL_0345;
						}
					}
				}
			}
		}
		goto IL_034a;
		IL_034a:
		return (VestPickup)(object)new NullReferenceException();
		IL_0345:
		return result;
	}

	[Token(Token = "0x6000E9C")]
	[Address(RVA = "0x19E27B0", Offset = "0x19DE7B0", Length = "0x268")]
	public bool _0024AaKlrz(VestPickup _1)
	{
		Camera main = Camera.main;
		bool flag = Loadout._0024WGppCI;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && (bool)_1 && (bool)main)
		{
			if ((object)_1 == null)
			{
				goto IL_0323;
			}
			bool flag3 = _1.armor < 0f;
			object obj2 = !flag3;
			bool flag4 = _1.armor == 0f;
			object obj3 = ~obj2;
			object obj4 = obj3 | flag4;
			if (obj4 == null)
			{
				bool flag5 = (byte)(~(_0024qGNnyx ? 1u : 0u)) != 0;
				object obj5 = !flag5;
				if (obj5 == null)
				{
					Transform transform = _1.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						if ((object)main != null)
						{
							Transform transform2 = main.transform;
							if ((object)transform2 != null)
							{
								Vector3 position2 = transform2.position;
								// not recovered: Method not found @1963D4C
								if (_1.armor > equipDistance)
								{
									goto IL_01b8;
								}
								int num = (int)(_0024DmAAUQ & 0x80000000L);
								bool flag6 = num == 0;
								object obj6 = !flag6;
								if (obj6 == null)
								{
									_0024HaNRLd();
								}
								_0024DmAAUQ = _1.variant;
								if (_0024sHNNHQ != null)
								{
									bool flag7 = ((List<System.__Canon>)(object)_0024sHNNHQ).Remove((System.__Canon)(object)_1);
									GameObject obj7 = _1.gameObject;
									UnityEngine.Object.Destroy(obj7);
									bool _2 = Loadout._0024WGppCI;
									_0024ZRYxtq(anchor, _0024DmAAUQ, _2);
									_0024TxPTxp();
									// not recovered: Unmanaged memory load: [3CD4C10]
									object obj8 = 0;
									object obj9 = obj8;
									// not recovered: Unmanaged memory load: [v308 @ X8_v18+98]
									object obj10 = 0;
									if (obj10 != null)
									{
										// not recovered: Unmanaged memory load: [3CD63F8]
										object _3 = 0;
										// not recovered: Unmanaged memory load: [A1D960]
										((VestArmor)obj10)._0024zyxqko((string)_3, 0f);
										// not recovered: Unmanaged memory load: [A1DF3C]
										nint num2 = 0;
										// not recovered: Unmanaged memory load: [A1DCDC]
										GunHands._0024HuNPDX(0, num2, 0f);
										// not recovered: Unmanaged memory load: [A1DF3C]
										nint num3 = 0;
										// not recovered: Unmanaged memory load: [A1DCDC]
										GunHands._0024HuNPDX(1, num3, 0f);
										return true;
									}
								}
							}
						}
					}
					goto IL_0323;
				}
			}
		}
		goto IL_01b8;
		IL_0323:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01b8:
		return false;
	}

	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0x19E2FF8", Offset = "0x19DEFF8", Length = "0x64")]
	public void _0024ZPtZjJ(int _1)
	{
		if (~(_0024qGNnyx ? 1u : 0u) != 0)
		{
			Variant[] array = variants;
			if (variants != null && array.Length > _1)
			{
				_0024DmAAUQ = _1;
				bool _2 = Loadout._0024WGppCI;
				_0024ZRYxtq(anchor, _1, _2);
			}
		}
	}

	[Token(Token = "0x6000E9E")]
	[Address(RVA = "0x19E2E1C", Offset = "0x19DEE1C", Length = "0x1DC")]
	public void _0024TxPTxp()
	{
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		int num = (int)(_0024DmAAUQ & 0x80000000L);
		bool flag = num == 0;
		object obj5 = !flag;
		if (obj5 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v69 @ X8_v14+98]
		object obj8 = 0;
		UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
		int _;
		bool _2;
		Transform _3;
		if ((bool)(UnityEngine.Object)obj8)
		{
			// not recovered: Unmanaged memory load: [v73 @ X21_v4 (UnityEngine.Object)+30]
			if ((nint)0 == 1)
			{
				int num2 = (_0024DmAAUQ = ((GearLocker)obj8)._0024nHOhZE());
				bool flag2 = Loadout._0024WGppCI;
				_ = num2;
				_2 = flag2;
				_3 = anchor;
				goto IL_0306;
			}
		}
		int num3 = (int)(_0024DmAAUQ & 0x80000000L);
		bool flag3 = num3 == 0;
		object obj10 = !flag3;
		if (obj10 != null || !(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v52 @ X20_v3 (UnityEngine.Object)+94]
		object obj11 = 0 & 0x80000000L;
		bool flag4 = obj11 == null;
		object obj12 = !flag4;
		if (obj12 != null)
		{
			return;
		}
		Variant[] array = variants;
		int num4 = 0;
		while (true)
		{
			bool flag5 = num4 < array.Length;
			object obj13 = !flag5;
			if (num4 >= array.Length)
			{
				break;
			}
			if (obj13 == null)
			{
				object obj14 = array + num4;
				// not recovered: Unmanaged memory load: [v305 @ X8_v25+20]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v52 @ X20_v3 (UnityEngine.Object)+50]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v52 @ X20_v3 (UnityEngine.Object)+94]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v253 @ X9_v11+18]
				bool flag6 = num5 < 0;
				object obj17 = !flag6;
				if (obj17 == null)
				{
					// not recovered: Unmanaged memory load: [v52 @ X20_v3 (UnityEngine.Object)+94]
					object obj18 = obj16 + 0;
					// not recovered: Unmanaged memory load: [v307 @ X9_v12+20]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [v265 @ X8_v26+18]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v251 @ X9_v13+20]
					if ((UnityEngine.Object)num6 == (UnityEngine.Object)0)
					{
						_0024DmAAUQ = num4;
					}
					array = variants;
					num4++;
					bool flag7 = variants == null;
					object obj20 = !flag7;
					if (obj20 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
			}
			throw new IndexOutOfRangeException();
		}
		bool flag8 = Loadout._0024WGppCI;
		_ = _0024DmAAUQ;
		_2 = flag8;
		_3 = anchor;
		goto IL_0306;
		IL_0306:
		_0024ZRYxtq(_3, _, _2);
	}

	[Token(Token = "0x6000E9F")]
	[Address(RVA = "0x19E305C", Offset = "0x19DF05C", Length = "0xCC")]
	public void _0024qaekZp()
	{
		int num = (int)(_0024DmAAUQ & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			_0024HaNRLd();
			_0024DmAAUQ = -1;
			bool _ = Loadout._0024WGppCI;
			_0024ZRYxtq(anchor, -1, _);
			// not recovered: Unmanaged memory load: [3CD4C10]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v85 @ X8_v9+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD63F8]
			object _2 = 0;
			// not recovered: Unmanaged memory load: [A1DF48]
			((VestArmor)obj4)._0024zyxqko((string)_2, 0f);
		}
	}

	[Token(Token = "0x6000EA0")]
	[Address(RVA = "0x19E3128", Offset = "0x19DF128", Length = "0x3C")]
	public void _0024mmkovw()
	{
		_0024DmAAUQ = -1;
		bool _ = Loadout._0024WGppCI;
		_0024ZRYxtq(anchor, -1, _);
	}

	[Token(Token = "0x6000EA1")]
	[Address(RVA = "0x19E2B38", Offset = "0x19DEB38", Length = "0x2E4")]
	private void _0024HaNRLd()
	{
		Camera main = Camera.main;
		Component component;
		if ((bool)main)
		{
			Camera main2 = Camera.main;
			bool flag = (object)main2 == null;
			object obj = !flag;
			component = main2;
			if (obj == null)
			{
				throw new NullReferenceException();
			}
		}
		else
		{
			component = this;
		}
		Transform transform = component.transform;
		Vector3 forward = transform.forward;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v244 @ X8_v5+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v6+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v6+18]
		object obj6 = num * 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v6+1C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v6+1C]
		object obj7 = num2 * 0;
		object obj8 = obj5;
		// not recovered: Unmanaged memory load: [v252 @ X9_v5+98]
		object obj9 = 0;
		object obj10 = obj6 + obj7;
		// not recovered: Unmanaged memory load: [v245 @ X8_v6+20]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v6+20]
		object obj11 = num3 * 0;
		object obj12 = obj11 + obj10;
		bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
		object obj14 = default;
		object obj13 = obj14;
		object obj16 = default;
		object obj15 = obj16;
		object obj18 = default;
		object obj17 = obj18;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+18]
			object obj19 = obj18 * 0;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+1C]
			object obj20 = obj16 * 0;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+20]
			object obj21 = obj14 * 0;
			object obj22 = obj19 + obj20;
			object obj23 = obj21 + obj22;
			object obj24 = obj23 / obj12;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+18]
			object obj25 = 0 * obj24;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+1C]
			object obj26 = 0 * obj24;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+20]
			object obj27 = 0 * obj24;
			obj17 = obj18 - obj25;
			obj15 = obj16 - obj26;
			obj13 = obj14 - obj27;
		}
		object obj28 = obj17 * obj17;
		object obj29 = obj15 * obj15;
		object obj30 = obj28 + obj29;
		object obj31 = obj13 * obj13;
		object obj32 = obj30 + obj31;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if ((nint)obj32 < 0)
		{
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+48]
			obj17 = 0;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+4C]
			obj15 = 0;
			// not recovered: Unmanaged memory load: [v245 @ X8_v6+50]
			obj13 = 0;
		}
		object obj33 = obj17 * obj17;
		object obj34 = obj15 * obj15;
		object obj35 = obj33 + obj34;
		object obj36 = obj13 * obj13;
		object obj37 = obj35 + obj36;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		bool flag3 = (nint)obj37 <= 0;
		object obj38 = 0;
		if (!flag3)
		{
			obj38 = obj17 / obj37;
		}
		Vector3 position = transform.position;
		object obj39 = obj2;
		object obj40 = obj38;
		// not recovered: Unmanaged memory load: [A1DC98]
		object obj41 = obj40 * 0;
		// not recovered: Unmanaged memory load: [v350 @ X8_v14+98]
		object obj42 = 0;
		Vector3 _ = (Vector3)(obj41 + obj37);
		Vector3 forward2 = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
		Mesh _2 = mesh;
		int _3 = _0024DmAAUQ;
		// not recovered: Unmanaged memory load: [v168 @ X8_v15+18]
		VestPickup vestPickup = _0024slUokr(_2, _3, _, (Quaternion)0, 1f);
		object obj43 = obj2;
		// not recovered: Unmanaged memory load: [v362 @ X8_v16+98]
		object obj44 = 0;
		object obj45 = obj38;
		// not recovered: Unmanaged memory load: [A1D994]
		object obj46 = obj45 * 0;
		// not recovered: Unmanaged memory load: [v232 @ X8_v17+18]
		double num4 = 0.0 * 0.5;
		Vector3 _4 = (Vector3)(obj46 + num4);
		vestPickup._0024tYomgm(_4);
	}

	[Token(Token = "0x6000EA2")]
	[Address(RVA = "0x19E3164", Offset = "0x19DF164", Length = "0xD0")]
	public bool _0024GJIVcr(Vector3 _1, out bool _2)
	{
		_2.m_value = false;
		float time = Time.time;
		if (time < _0024NCIZpM)
		{
			return true;
		}
		int num = (int)(_0024DmAAUQ & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			_2.m_value = true;
			float time2 = Time.time;
			_0024DmAAUQ = -1;
			float num2 = time2 + spareTime;
			_0024NCIZpM = num2;
			bool _3 = Loadout._0024WGppCI;
			_0024ZRYxtq(anchor, -1, _3);
			_0024TUgupD(anchor, _0024DmAAUQ, _1);
			return true;
		}
		return false;
	}

	[Token(Token = "0x6000EA3")]
	[Address(RVA = "0x19E3234", Offset = "0x19DF234", Length = "0x440")]
	public void _0024TUgupD(Transform _1, int _2, Vector3 _3)
	{
		bool flag = _1;
		bool flag2 = !flag;
		UnityEngine.Object obj = null;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD6D40]
			object n = 0;
			Transform transform = _1.Find((string)n);
			obj = transform;
		}
		bool flag3 = obj;
		int num = (int)(_2 & 0x80000000L);
		bool flag4 = num == 0;
		object obj2 = !flag4;
		if (obj2 != null || !flag3)
		{
			return;
		}
		Variant[] array = variants;
		if (array.Length <= _2)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v364 @ X8_v12+98]
		object obj5 = 0;
		if ((bool)(UnityEngine.Object)obj5)
		{
			// not recovered: Unmanaged memory load: [3CD5D98]
			object obj6 = 0;
			// not recovered: Method not found @1E45870
			MeshFilter meshFilter = default;
			Mesh sharedMesh = meshFilter.sharedMesh;
			Vector3 position = _1.position;
			Quaternion rotation = _1.rotation;
			VestPickup vestPickup = _0024slUokr(sharedMesh, _2, _3, (Quaternion)_3, 0f);
			object obj7 = _3 * _3;
			object obj9 = default;
			object obj8 = obj9 * obj9;
			object obj10 = obj7 + obj8;
			object obj12 = default;
			object obj11 = obj12 * obj12;
			object obj13 = obj10 + obj11;
			vestPickup.despawnAfter = knockTime;
			// not recovered: Unmanaged memory load: [A1DF14]
			float num2;
			object obj14;
			object obj15;
			if ((nint)obj13 > 0)
			{
				// not recovered: Method not found @198C704
				num2 = knockTime;
				obj14 = obj12;
				// not recovered: Unmanaged memory load: [A1DF14]
				obj15 = 0;
			}
			else
			{
				Vector3 forward = _1.forward;
				num2 = 0f - knockTime;
				// not recovered: Unmanaged memory load: [A1DF14]
				obj15 = -0;
				obj14 = 0 - obj12;
			}
			// not recovered: Unmanaged memory load: [A1D920]
			float num3 = UnityEngine.Random.Range(2f, 0f);
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj16 = 0;
			float num4 = num2 * num3;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v417 @ X8_v18+98]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [A1DAC8]
			float num5 = UnityEngine.Random.Range(0f, 3f);
			// not recovered: Unmanaged memory load: [v418 @ X8_v19+18]
			float num6 = 0f * num5;
			Vector3 _4 = (Vector3)(num4 + num6);
			vestPickup._0024tYomgm(_4);
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj19 = 0;
			// not recovered: Method not found @1E45870
			object obj20 = obj16;
			// not recovered: Unmanaged memory load: [v433 @ X8_v23+98]
			object obj21 = 0;
			float num7 = UnityEngine.Random.Range(9f, 15f);
			Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			object obj22 = obj14;
			// not recovered: Unmanaged memory load: [v212 @ X8_v24+1C]
			object obj23 = obj22 * 0;
			object obj24 = obj15;
			// not recovered: Unmanaged memory load: [v212 @ X8_v24+20]
			object obj25 = obj24 * 0;
			float num8 = num7 * 4f;
			object obj26 = obj23 - obj25;
			float num9 = num7 * (float)obj26;
			Rigidbody rigidbody = default;
			Vector3 _5 = (rigidbody.angularVelocity = (Vector3)(num9 + num8));
			// not recovered: Unmanaged memory load: [3CD66F8]
			object _6 = 0;
			AudioClip _7 = _0024JmxsHp._0024syCyPo((string)_6);
			Vector3 position2 = _1.position;
			// not recovered: Unmanaged memory load: [A1DB18]
			nint num10 = 0;
			// not recovered: Unmanaged memory load: [A1D974]
			float _8 = UnityEngine.Random.Range(num10, 0f);
			// not recovered: Unmanaged memory load: [A1D790]
			GunFX._0024kVGREa(_7, _5, 0f, _8, 1.5f, 45f);
		}
	}

	[Token(Token = "0x6000EA4")]
	[Address(RVA = "0x19E3674", Offset = "0x19DF674", Length = "0x138")]
	public void _0024rGsUdC(bool _1)
	{
		object obj = !_1;
		bool flag = (byte)(1 & obj) != 0;
		_0024qGNnyx = flag;
		bool flag2 = !_1;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			_0024DmAAUQ = -1;
			bool _2 = Loadout._0024WGppCI;
			_0024ZRYxtq(anchor, -1, _2);
		}
		List<VestPickup> list = _0024sHNNHQ;
		int num = list._size;
		if (list._size < 1)
		{
			return;
		}
		object obj3 = 0;
		do
		{
			num--;
			System.__Canon _Canon = ((List<System.__Canon>)(object)_0024sHNNHQ)[num];
			bool flag3 = obj3 == null;
			object obj4 = !flag3;
			if (obj4 == null)
			{
				obj3 = 1;
			}
			if ((bool)(UnityEngine.Object)(object)_Canon)
			{
				System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024sHNNHQ)[num];
				GameObject gameObject = ((Component)(object)_Canon2).gameObject;
				gameObject.SetActive(_1);
			}
			else
			{
				((List<System.__Canon>)(object)_0024sHNNHQ).RemoveAt(num);
			}
		}
		while (num > 0);
	}

	[Token(Token = "0x6000EA5")]
	[Address(RVA = "0x19E37AC", Offset = "0x19DF7AC", Length = "0xC0")]
	public void _0024irqLsO(GorillaBodyRig _1)
	{
		object obj = this + 48;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		if (!flag2)
		{
			_0024ZRYxtq(anchor, -1, _3: false);
			num = -1;
		}
		Transform transform = _0024gtIWNV(_1);
		anchor = transform;
		// not recovered: Method not found @1833880
		bool _2 = Loadout._0024WGppCI;
		_0024ZRYxtq(anchor, _0024DmAAUQ, _2);
	}

	[Token(Token = "0x6000EA6")]
	[Address(RVA = "0x19E249C", Offset = "0x19DE49C", Length = "0x38")]
	public void _0024DDINac(Transform _1, int _2)
	{
		bool _3 = Loadout._0024WGppCI;
		_0024ZRYxtq(_1, _2, _3);
	}

	[Token(Token = "0x6000EA7")]
	[Address(RVA = "0x19E386C", Offset = "0x19DF86C", Length = "0x238")]
	public void _0024ZRYxtq(Transform _1, int _2, bool _3)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD6D48]
				object n = 0;
				Transform transform = _1.Find((string)n);
				if (!transform)
				{
					goto IL_017a;
				}
				if ((object)transform != null)
				{
					GameObject gameObject = transform.gameObject;
					if ((object)gameObject != null)
					{
						bool activeSelf = gameObject.activeSelf;
						if (activeSelf != _3)
						{
							GameObject gameObject2 = transform.gameObject;
							if ((object)gameObject2 == null)
							{
								goto IL_0463;
							}
							gameObject2.SetActive(_3);
						}
						goto IL_017a;
					}
				}
			}
		}
		else
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				goto IL_017a;
			}
		}
		goto IL_0463;
		IL_0463:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0471;
		IL_017a:
		bool flag3 = _1;
		bool flag4 = !flag3;
		UnityEngine.Object obj2 = null;
		if (!flag4)
		{
			if ((object)_1 == null)
			{
				goto IL_0463;
			}
			// not recovered: Unmanaged memory load: [3CD6D40]
			object n2 = 0;
			Transform transform2 = _1.Find((string)n2);
			obj2 = transform2;
		}
		if (!obj2)
		{
			return;
		}
		bool flag8;
		if (!_3)
		{
			int num = (int)(_2 & 0x80000000L);
			bool flag5 = num == 0;
			object obj3 = !flag5;
			if (obj3 == null)
			{
				Variant[] array = variants;
				if (variants != null && array.Length > _2)
				{
					if ((object)obj2 != null)
					{
						// not recovered: Unmanaged memory load: [3CD4968]
						object obj4 = 0;
						// not recovered: Method not found @1E45870
						Variant[] array2 = variants;
						if (variants != null)
						{
							bool flag6 = array2.Length < _2;
							object obj5 = !flag6;
							object obj6 = array2.Length - _2;
							bool flag7 = obj6 == null;
							object obj7 = ~obj5;
							object obj8 = obj7 | flag7;
							if (obj8 != null)
							{
								goto IL_0471;
							}
							object obj9 = variants + _2;
							// not recovered: Unmanaged memory load: [v344 @ X8_v16+20]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v344 @ X8_v16+20]
							Renderer renderer = default;
							if ((nint)0 != 0 && (object)renderer != null)
							{
								// not recovered: Unmanaged memory load: [v206 @ X8_v17+18]
								renderer.sharedMaterial = (Material)0;
								flag8 = true;
								goto IL_04a7;
							}
						}
					}
					goto IL_0463;
				}
			}
		}
		if ((object)obj2 == null)
		{
			goto IL_0463;
		}
		flag8 = false;
		goto IL_04a7;
		IL_04a7:
		GameObject gameObject3 = ((Component)obj2).gameObject;
		if ((object)gameObject3 != null)
		{
			bool activeSelf2 = gameObject3.activeSelf;
			if (flag8 == activeSelf2)
			{
				return;
			}
			GameObject gameObject4 = ((Component)obj2).gameObject;
			if ((object)gameObject4 != null)
			{
				gameObject4.SetActive(flag8);
				return;
			}
		}
		goto IL_0463;
		IL_0471:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0x19E3AA4", Offset = "0x19DFAA4", Length = "0xAC")]
	public static Transform _0024gtIWNV(GorillaBodyRig _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				if (!_1.headBone)
				{
					goto IL_00c8;
				}
				if ((object)_1.headBone != null)
				{
					// not recovered: Unmanaged memory load: [3CD6D50]
					object n = 0;
					return _1.headBone.Find((string)n);
				}
			}
			return (Transform)(object)new NullReferenceException();
		}
		goto IL_00c8;
		IL_00c8:
		return null;
	}

	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0x19E3B50", Offset = "0x19DFB50", Length = "0x378")]
	private unsafe void Update()
	{
		float time = Time.time;
		bool flag = _0024VLIPvU == null;
		_0024IODVCH obj2 = default;
		_0024IODVCH obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		float num = time;
		object obj11 = default;
		NullReferenceException ex11 = default;
		nint num3 = default;
		NullReferenceException ex13;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024VLIPvU).GetEnumerator();
			object obj3 = 0;
			List<System.__Canon>.Enumerator enumerator4 = default;
			List<System.__Canon>.Enumerator enumerator3 = enumerator4;
			Quaternion quaternion2 = default;
			List<System.__Canon>.Enumerator enumerator6 = default;
			float num2 = default;
			while (enumerator.MoveNext())
			{
				List<System.__Canon>.Enumerator enumerator5;
				float num7;
				List<System.__Canon>.Enumerator enumerator7;
				Quaternion quaternion3;
				if (obj2 != null)
				{
					UnityEngine.Object obj4 = obj2._0024WkMttg;
					bool flag2 = obj3 == null;
					object obj5 = !flag2;
					if (obj5 == null)
					{
						obj3 = 1;
					}
					if (!obj4)
					{
						num2 = refillDelay;
						enumerator3 = (List<System.__Canon>.Enumerator)(time - obj2._0024ITGsZS);
						if (enumerator3 > (object)refillDelay)
						{
							_0024JGEADs(obj2);
						}
						continue;
					}
					bool flag3 = (object)obj2._0024WkMttg == null;
					num3 = unchecked((nint)null);
					if (flag3)
					{
						goto IL_0604;
					}
					Transform transform = obj2._0024WkMttg.transform;
					bool flag4 = (object)transform == null;
					num3 = unchecked((nint)null);
					if (flag4)
					{
						goto IL_0612;
					}
					Vector3 position = transform.position;
					bool flag5 = (object)obj2._0024lGrbQr == null;
					num3 = unchecked((nint)null);
					if (!flag5)
					{
						Vector3 position2 = obj2._0024lGrbQr.position;
						Component component = obj2._0024WkMttg;
						bool flag6 = (object)obj2._0024WkMttg == null;
						num3 = unchecked((nint)null);
						if (!flag6)
						{
							object obj6 = enumerator3 - enumerator3;
							float num4 = num2 - num2;
							enumerator5 = (List<System.__Canon>.Enumerator)(enumerator6 - enumerator6);
							object obj7 = obj6 * obj6;
							float num5 = num4 * num4;
							float num6 = (float)obj7 + num5;
							num7 = (float)enumerator5 * (float)enumerator5;
							enumerator7 = (List<System.__Canon>.Enumerator)(num7 + num6);
							List<System.__Canon>.Enumerator enumerator8 = enumerator7;
							// not recovered: Unmanaged memory load: [A1DEAC]
							bool flag7 = enumerator8 < (object)0;
							Quaternion quaternion = quaternion2;
							if (!flag7)
							{
								// not recovered: Unmanaged memory load: [v725 @ X0_v62 (UnityEngine.Component)+34]
								bool flag8 = (nint)0 == 0;
								object obj8 = !flag8;
								quaternion = quaternion2;
								if (obj8 == null)
								{
									num7 = returnDelay;
									enumerator7 = (List<System.__Canon>.Enumerator)(time - obj2._0024ITGsZS);
									bool flag9 = enumerator7 < (object)returnDelay;
									object obj9 = !flag9;
									float num8 = (float)enumerator7 - returnDelay;
									bool flag10 = num8 == 0f;
									object obj10 = !flag10;
									if ((obj9 & obj10) == 0)
									{
										Transform transform2 = obj2._0024WkMttg.transform;
										bool flag11 = (object)transform2 == null;
										quaternion3 = quaternion2;
										num3 = unchecked((nint)null);
										if (flag11)
										{
											goto IL_0686;
										}
										Vector3 position3 = transform2.position;
										bool flag12 = (double)returnDelay > -30.0;
										enumerator6 = enumerator5;
										num2 = returnDelay;
										enumerator3 = enumerator7;
										if (flag12)
										{
											continue;
										}
										component = obj2._0024WkMttg;
										bool flag13 = (object)obj2._0024WkMttg == null;
										quaternion3 = quaternion2;
										num = (float)enumerator7;
										num3 = unchecked((nint)null);
										if (flag13)
										{
											goto IL_069c;
										}
									}
									Transform transform3 = component.transform;
									bool flag14 = (object)obj2._0024lGrbQr == null;
									obj4 = transform3;
									num3 = unchecked((nint)null);
									if (flag14)
									{
										goto IL_0646;
									}
									Vector3 position4 = obj2._0024lGrbQr.position;
									bool flag15 = (object)obj2._0024lGrbQr == null;
									obj4 = transform3;
									num3 = unchecked((nint)null);
									if (flag15)
									{
										goto IL_0654;
									}
									Quaternion rotation = obj2._0024lGrbQr.rotation;
									bool flag16 = (object)transform3 == null;
									obj4 = transform3;
									num3 = unchecked((nint)null);
									if (flag16)
									{
										goto IL_0662;
									}
									transform3.SetPositionAndRotation((Vector3)enumerator7, (Quaternion)enumerator7);
									bool flag17 = (object)obj2._0024WkMttg == null;
									quaternion3 = (Quaternion)enumerator7;
									Quaternion quaternion4 = quaternion2;
									Quaternion quaternion5 = quaternion2;
									List<System.__Canon>.Enumerator enumerator9 = enumerator5;
									float num9 = num7;
									obj4 = transform3;
									num3 = unchecked((nint)null);
									if (flag17)
									{
										goto IL_0678;
									}
									obj2._0024WkMttg._0024VNvpob();
									quaternion = (Quaternion)enumerator7;
									quaternion4 = quaternion2;
									quaternion5 = quaternion2;
									enumerator9 = enumerator5;
									num9 = num7;
									obj4 = transform3;
								}
							}
							obj2._0024ITGsZS = time;
							quaternion2 = quaternion;
							enumerator6 = enumerator5;
							num2 = num7;
							enumerator3 = enumerator7;
							continue;
						}
						goto IL_0620;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					num3 = unchecked((nint)null);
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_0604;
				IL_0620:
				NullReferenceException ex3 = new NullReferenceException();
				enumerator5 = enumerator6;
				num7 = num2;
				enumerator7 = enumerator3;
				goto IL_0646;
				IL_0612:
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_0620;
				IL_0604:
				NullReferenceException ex5 = new NullReferenceException();
				goto IL_0612;
				IL_0646:
				NullReferenceException ex6 = new NullReferenceException();
				goto IL_0654;
				IL_0654:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_0662;
				IL_0678:
				NullReferenceException ex8 = new NullReferenceException();
				goto IL_0686;
				IL_0686:
				NullReferenceException ex9 = new NullReferenceException();
				num = (float)enumerator7;
				goto IL_069c;
				IL_069c:
				NullReferenceException ex10 = new NullReferenceException();
				quaternion2 = quaternion3;
				enumerator6 = enumerator5;
				num2 = num7;
				obj = null;
				enumerator = enumerator4;
				obj11 = 0;
				ex11 = (NullReferenceException)(&enumerator);
				goto IL_06e2;
				IL_0662:
				NullReferenceException ex12 = new NullReferenceException();
				quaternion3 = quaternion2;
				goto IL_0678;
			}
			// not recovered: Method not found @277284C
			obj = null;
			enumerator = enumerator4;
			obj11 = 0;
			num = (float)enumerator3;
			num3 = unchecked((nint)null);
			ex11 = (NullReferenceException)(&enumerator);
			ex13 = (NullReferenceException)(&enumerator);
			goto IL_05ba;
		}
		goto IL_06e2;
		IL_05ba:
		bool flag18 = obj == null;
		object obj12 = !flag18;
		if (obj12 == null)
		{
			return;
		}
		goto IL_06f0;
		IL_06f0:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex14;
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = (_0024IODVCH)1;
			obj13 = obj11;
		}
		else
		{
			bool flag19 = num3 != 1;
			OutOfMemoryException ex15 = default;
			ex14 = ex15;
			if (flag19)
			{
				goto IL_088b;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj11 = obj14;
		}
		// not recovered: Method not found @277284C
		bool flag20 = obj13 == null;
		num3 = unchecked((nint)null);
		ex13 = ex11;
		if (flag20)
		{
			goto IL_05ba;
		}
		OutOfMemoryException ex16 = new OutOfMemoryException();
		num3 = unchecked((nint)null);
		ex14 = ex16;
		goto IL_088b;
		IL_088b:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_06e2:
		ex13 = new NullReferenceException();
		goto IL_06f0;
	}

	[Token(Token = "0x6000EAA")]
	[Address(RVA = "0x19E3EC8", Offset = "0x19DFEC8", Length = "0x104")]
	public Helmets()
	{
		// not recovered: Unmanaged memory load: [3CD6D58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6D68]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [A20A90]
		returnDelay = 0f;
		// not recovered: Unmanaged memory load: [A1C648]
		knockTime = 0f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 88;
		obj3 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj4 = this + 96;
		obj4 = list2;
		// not recovered: Method not found @1833880
		_0024NCIZpM = -1f;
		_0024DmAAUQ = -1;
		base._002Ector();
	}
}
