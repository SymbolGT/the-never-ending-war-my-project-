using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000210")]
public class VestArmor : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000211")]
	public class Variant
	{
		[Token(Token = "0x400160B")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x400160C")]
		[FieldOffset(Offset = "0x18")]
		public int design;

		[Token(Token = "0x400160D")]
		[FieldOffset(Offset = "0x20")]
		public Material material;

		[Token(Token = "0x400160E")]
		[FieldOffset(Offset = "0x28")]
		public float armor = 100f;

		[Token(Token = "0x600118D")]
		[Address(RVA = "0x1A28F08", Offset = "0x1A24F08", Length = "0x10")]
		public Variant()
		{
		}
	}

	[Token(Token = "0x2000212")]
	private class _0024zTXbOH
	{
		[Token(Token = "0x400160F")]
		[FieldOffset(Offset = "0x10")]
		public VestPickup _0024nyFIBj;

		[Token(Token = "0x4001610")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024mfjBJl;

		[Token(Token = "0x4001611")]
		[FieldOffset(Offset = "0x20")]
		public int _0024iJJNLo;

		[Token(Token = "0x4001612")]
		[FieldOffset(Offset = "0x24")]
		public float _0024MUUzln;

		[Token(Token = "0x600118E")]
		[Address(RVA = "0x1A270C4", Offset = "0x1A230C4", Length = "0x8")]
		public _0024zTXbOH()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40015F5")]
	private static VestArmor _0024iXuRnY;

	[Token(Token = "0x40015F6")]
	[FieldOffset(Offset = "0x20")]
	public Mesh[] designs;

	[Token(Token = "0x40015F7")]
	[FieldOffset(Offset = "0x28")]
	public Mesh[] fullShapes;

	[Token(Token = "0x40015F8")]
	[FieldOffset(Offset = "0x30")]
	public Mesh[] farShapes;

	[Token(Token = "0x40015F9")]
	[FieldOffset(Offset = "0x38")]
	public float[] designOffsets;

	[Token(Token = "0x40015FA")]
	[FieldOffset(Offset = "0x40")]
	public Vector3 wornScale;

	[Token(Token = "0x40015FB")]
	[FieldOffset(Offset = "0x50")]
	public Variant[] variants;

	[Token(Token = "0x40015FC")]
	[FieldOffset(Offset = "0x58")]
	public Transform anchor;

	[Token(Token = "0x40015FD")]
	[FieldOffset(Offset = "0x60")]
	public Transform[] slots;

	[Range(0f, 1f)]
	[Token(Token = "0x40015FE")]
	[FieldOffset(Offset = "0x68")]
	public float absorb;

	[Token(Token = "0x40015FF")]
	[FieldOffset(Offset = "0x6C")]
	public float returnDelay;

	[Token(Token = "0x4001600")]
	[FieldOffset(Offset = "0x70")]
	public float equipDistance;

	[Token(Token = "0x4001601")]
	[FieldOffset(Offset = "0x74")]
	public int wallKinds;

	[Token(Token = "0x4001602")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024zTXbOH> _0024WmIjEt;

	[Token(Token = "0x4001603")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<VestPickup> _0024fLBRXz;

	[Token(Token = "0x4001604")]
	[FieldOffset(Offset = "0x88")]
	private AudioSource _0024meaJTn;

	[Token(Token = "0x4001605")]
	[FieldOffset(Offset = "0x90")]
	private float _0024PwkiKr;

	[CompilerGenerated]
	[Token(Token = "0x4001606")]
	[FieldOffset(Offset = "0x94")]
	private int _0024rUEHwm;

	[CompilerGenerated]
	[Token(Token = "0x4001607")]
	[FieldOffset(Offset = "0x98")]
	private float _0024jPZihm;

	[Token(Token = "0x4001608")]
	[FieldOffset(Offset = "0x9C")]
	private bool _0024RaQtIN;

	[Token(Token = "0x4001609")]
	[FieldOffset(Offset = "0xA0")]
	public int peopleLayer;

	[Token(Token = "0x400160A")]
	[FieldOffset(Offset = "0xA8")]
	private Collider[] _0024FeOkjZ;

	[Token(Token = "0x17000251")]
	public static VestArmor _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600116F")]
		[Address(RVA = "0x1A26810", Offset = "0x1A22810", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (VestArmor)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001170")]
		[Address(RVA = "0x1A26858", Offset = "0x1A22858", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4C10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000252")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6001171")]
		[Address(RVA = "0x1A268B0", Offset = "0x1A228B0", Length = "0x8")]
		get
		{
			return _0024rUEHwm;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001172")]
		[Address(RVA = "0x1A268B8", Offset = "0x1A228B8", Length = "0x8")]
		private set
		{
			_0024rUEHwm = value;
		}
	}

	[Token(Token = "0x17000253")]
	public float _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6001173")]
		[Address(RVA = "0x1A268C0", Offset = "0x1A228C0", Length = "0x8")]
		get
		{
			return _0024jPZihm;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001174")]
		[Address(RVA = "0x1A268C8", Offset = "0x1A228C8", Length = "0x8")]
		private set
		{
			_0024jPZihm = value;
		}
	}

	[Token(Token = "0x17000254")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x6001175")]
		[Address(RVA = "0x1A268D0", Offset = "0x1A228D0", Length = "0x40")]
		get
		{
			int num = (int)(_0024rUEHwm & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			float result = 0f;
			if (obj == null)
			{
				Variant[] array = variants;
				bool flag2 = _0024rUEHwm >= array.Length;
				result = 0f;
				if (!flag2)
				{
					object obj2 = array + _0024rUEHwm;
					// not recovered: Unmanaged memory load: [v93 @ X8_v4+20]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v45 @ X8_v5+28]
					result = 0f;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x17000255")]
	public float _0024RDPaOs
	{
		[Token(Token = "0x6001176")]
		[Address(RVA = "0x1A26910", Offset = "0x1A22910", Length = "0x8")]
		get
		{
			return _0024PwkiKr;
		}
	}

	[Token(Token = "0x17000256")]
	public Vector3 _0024yOjqiO
	{
		[Token(Token = "0x6001177")]
		[Address(RVA = "0x1A26918", Offset = "0x1A22918", Length = "0x84")]
		get
		{
			Transform transform;
			if ((bool)anchor)
			{
				transform = anchor;
				if ((object)anchor != null)
				{
					goto IL_005a;
				}
			}
			else
			{
				transform = base.transform;
				bool flag = (object)transform == null;
				object obj = !flag;
				if (obj != null)
				{
					goto IL_005a;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
			IL_005a:
			return transform.position;
		}
	}

	[Token(Token = "0x6001178")]
	[Address(RVA = "0x1A2524C", Offset = "0x1A2124C", Length = "0x138")]
	public void _0024ZYdlvF(bool _1)
	{
		object obj = !_1;
		bool flag = (byte)(1 & obj) != 0;
		_0024RaQtIN = flag;
		bool flag2 = !_1;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			_0024rUEHwm = -1;
			_0024CbLaza(anchor, -1);
			float time = Time.time;
			_0024PwkiKr = time;
		}
		List<VestPickup> list = _0024fLBRXz;
		int num = list._size;
		if (list._size < 1)
		{
			return;
		}
		object obj3 = 0;
		do
		{
			num--;
			System.__Canon _Canon = ((List<System.__Canon>)(object)_0024fLBRXz)[num];
			bool flag3 = obj3 == null;
			object obj4 = !flag3;
			if (obj4 == null)
			{
				obj3 = 1;
			}
			if ((bool)(UnityEngine.Object)(object)_Canon)
			{
				System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024fLBRXz)[num];
				GameObject gameObject = ((Component)(object)_Canon2).gameObject;
				gameObject.SetActive(_1);
			}
			else
			{
				((List<System.__Canon>)(object)_0024fLBRXz).RemoveAt(num);
			}
		}
		while (num > 0);
	}

	[Token(Token = "0x6001179")]
	[Address(RVA = "0x1A269CC", Offset = "0x1A229CC", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600117A")]
	[Address(RVA = "0x1A26A24", Offset = "0x1A22A24", Length = "0x3DC")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7B08]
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
					// not recovered: Unmanaged memory load: [3CD4888]
					List<System.__Canon> list = (List<System.__Canon>)0;
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					object obj3 = this + 136;
					object obj4 = default;
					obj3 = obj4;
					// not recovered: Method not found @1833880
					if (obj3 != null)
					{
						((AudioSource)obj3).spatialBlend = 0f;
						if (obj3 != null)
						{
							((AudioSource)obj3).playOnAwake = false;
							Loudness._0024bXEbpR((AudioSource)obj3);
							Transform[] array = slots;
							if (slots != null)
							{
								// not recovered: Unmanaged memory load: [3CD7B18]
								object obj5 = 0;
								// not recovered: Unmanaged memory load: [3CD7B10]
								object obj6 = 0;
								object obj7 = 4;
								object obj8 = 0;
								float num = 0f;
								object obj9 = 0;
								Quaternion quaternion = default;
								object obj33;
								do
								{
									object obj10 = obj7 - 4;
									if ((nint)obj10 < array.Length)
									{
										Variant[] array2 = variants;
										if (variants == null)
										{
											break;
										}
										if (array2.Length != 0)
										{
											bool flag = (nint)obj10 < array.Length;
											object obj11 = !flag;
											if (obj11 == null)
											{
												bool flag2 = obj8 == null;
												object obj12 = !flag2;
												if (obj12 == null)
												{
													obj8 = 1;
												}
												// not recovered: Unmanaged memory load: [v323 @ X8_v7 (UnityEngine.Transform[])+v249 @ X27_v5*8]
												bool flag3 = (UnityEngine.Object)0;
												bool flag4 = !flag3;
												quaternion = quaternion;
												if (flag4)
												{
													goto IL_07bd;
												}
												Variant[] array3 = variants;
												if (variants == null)
												{
													break;
												}
												Transform[] array4 = slots;
												object obj13 = wallKinds - array3.Length;
												bool flag5 = (nint)obj13 < 0;
												int num2 = wallKinds ^ array3.Length;
												int num3 = wallKinds ^ obj13;
												int num4 = num2 & num3;
												bool flag6 = num4 < 0;
												bool flag7 = flag5 == flag6;
												object obj14 = !flag7;
												object obj15 = ~obj14;
												int num5 = ((obj15 != null) ? array3.Length : wallKinds);
												if (slots == null)
												{
													break;
												}
												bool flag8 = (nint)obj10 < array4.Length;
												object obj16 = !flag8;
												if (obj16 == null)
												{
													// not recovered: Unmanaged memory load: [v325 @ X8_v13 (UnityEngine.Transform[])+v249 @ X27_v5*8]
													if ((nint)0 == 0)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [v325 @ X8_v13 (UnityEngine.Transform[])+v249 @ X27_v5*8]
													Vector3 position = ((Transform)0).position;
													Transform[] array5 = slots;
													if (slots == null)
													{
														break;
													}
													bool flag9 = (nint)obj10 < array5.Length;
													object obj17 = !flag9;
													if (obj17 == null)
													{
														// not recovered: Unmanaged memory load: [v326 @ X8_v14 (UnityEngine.Transform[])+v249 @ X27_v5*8]
														if ((nint)0 == 0)
														{
															break;
														}
														// not recovered: Unmanaged memory load: [v326 @ X8_v14 (UnityEngine.Transform[])+v249 @ X27_v5*8]
														Quaternion rotation = ((Transform)0).rotation;
														Variant[] array6 = variants;
														if (variants == null)
														{
															break;
														}
														object obj18 = obj7 - 4;
														int num6 = obj18 / num5;
														object obj19 = num6 * num5;
														int num7 = obj18 - obj19;
														bool flag10 = num7 < array6.Length;
														object obj20 = !flag10;
														if (obj20 == null)
														{
															object obj21 = variants + num7;
															// not recovered: Unmanaged memory load: [v588 @ X8_v16+20]
															object obj22 = 0;
															// not recovered: Unmanaged memory load: [v588 @ X8_v16+20]
															if ((nint)0 == 0)
															{
																break;
															}
															float num8 = num;
															float num9 = num;
															// not recovered: Unmanaged memory load: [v328 @ X8_v17+28]
															VestPickup vestPickup = _0024CkBMnJ(num7, (Vector3)num8, (Quaternion)num9, 0f);
															if ((object)vestPickup == null)
															{
																break;
															}
															vestPickup.onStand = true;
															vestPickup._0024VNvpob();
															list = (List<System.__Canon>)(object)_0024WmIjEt;
															object obj23 = new object();
															if (obj23 == null)
															{
																break;
															}
															object obj24 = obj23 + 16;
															obj24 = vestPickup;
															// not recovered: Method not found @1833880
															Transform[] array7 = slots;
															if (slots == null)
															{
																break;
															}
															bool flag11 = (nint)obj10 < array7.Length;
															object obj25 = !flag11;
															if (obj25 == null)
															{
																object obj26 = obj23 + 24;
																// not recovered: Unmanaged memory load: [v329 @ X8_v18 (UnityEngine.Transform[])+v249 @ X27_v5*8]
																obj26 = 0;
																// not recovered: Method not found @1833880
																float time = Time.time;
																if (_0024WmIjEt == null)
																{
																	break;
																}
																System.__Canon[] items = list._items;
																object obj27 = obj6;
																int version = list._version + 1;
																list._version = version;
																if (list._items == null)
																{
																	break;
																}
																bool flag12 = list._size < items.Length;
																object obj28 = !flag12;
																if (obj28 == null)
																{
																	int size = list._size + 1;
																	list._size = size;
																	bool flag13 = list._size < items.Length;
																	object obj29 = !flag13;
																	if (obj29 != null)
																	{
																		goto IL_0821;
																	}
																	object obj30 = list._items + list._size;
																	object obj31 = obj30 + 32;
																	obj31 = obj23;
																	// not recovered: Method not found @1833880
																	quaternion = (Quaternion)num;
																	Quaternion quaternion2 = (Quaternion)num;
																	num = time;
																}
																else
																{
																	// not recovered: Unmanaged memory load: [v155 @ X9_v13+38]
																	object obj32 = 0;
																	// not recovered: Unmanaged memory load: [v578 @ X8_v20+58]
																	obj9 = 0;
																	((List<System.__Canon>)(object)_0024WmIjEt).AddWithResize((System.__Canon)obj23);
																	quaternion = (Quaternion)num;
																	Quaternion quaternion2 = (Quaternion)num;
																	num = time;
																}
																goto IL_07bd;
															}
														}
													}
												}
											}
											goto IL_0821;
										}
									}
									_0024CbLaza(anchor, -1);
									return;
									IL_0821:
									throw new IndexOutOfRangeException();
									IL_07bd:
									array = slots;
									obj7++;
									bool flag14 = slots == null;
									obj33 = !flag14;
								}
								while (obj33 != null);
							}
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600117B")]
	[Address(RVA = "0x1A270CC", Offset = "0x1A230CC", Length = "0x2A4")]
	public void _0024CAjAhz(Collider _1)
	{
		object obj = this + 168;
		object obj2 = obj;
		object obj3;
		if (obj != null)
		{
			obj3 = 0;
			goto IL_0414;
		}
		// not recovered: Unmanaged memory load: [3CD5810]
		object obj4 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		// not recovered: Unmanaged memory load: [3CD7B28]
		object obj5 = 0;
		nint num = (nint)obj5;
		// not recovered: Method not found @1F3AB94
		// not recovered: Unmanaged memory load: [v295 @ X0_v26+18]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v295 @ X0_v26+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0297;
		}
		// not recovered: Unmanaged memory load: [3CD57F8]
		object obj7 = 0;
		object obj8 = 0;
		nint num2 = (nint)obj5;
		object obj11 = default;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj9 = !flag;
			if (obj9 != null)
			{
				break;
			}
			object obj10 = obj11 + obj8;
			// not recovered: Unmanaged memory load: [v398 @ X8_v28+20]
			GameObject gameObject = ((Component)0).gameObject;
			int layer = gameObject.layer;
			if (layer == peopleLayer)
			{
				System.__Canon[] items = list._items;
				object obj12 = obj7;
				int version = list._version + 1;
				list._version = version;
				bool flag2 = list._size < items.Length;
				object obj13 = !flag2;
				if (obj13 == null)
				{
					int size = list._size + 1;
					list._size = size;
					obj12 = items.Length;
					bool flag3 = list._size < items.Length;
					object obj14 = !flag3;
					if (obj14 != null)
					{
						break;
					}
					object obj15 = items + list._size;
					object obj16 = obj15 + 32;
					// not recovered: Unmanaged memory load: [v398 @ X8_v28+20]
					obj16 = 0;
					// not recovered: Method not found @1833880
				}
				else
				{
					// not recovered: Unmanaged memory load: [v419 @ X9_v6+38]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [v495 @ X8_v33+58]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v398 @ X8_v28+20]
					list.AddWithResize((System.__Canon)0);
				}
			}
			// not recovered: Unmanaged memory load: [v295 @ X0_v26+18]
			obj6 = 0;
			obj8++;
			object obj18 = obj8;
			// not recovered: Unmanaged memory load: [v295 @ X0_v26+18]
			bool flag4 = (nint)obj18 < 0;
			num = num2;
			if (flag4)
			{
				continue;
			}
			goto IL_0297;
		}
		goto IL_03cf;
		IL_0297:
		System.__Canon[] array = list.ToArray();
		obj = array;
		// not recovered: Method not found @1833880
		obj2 = obj;
		obj3 = 1;
		goto IL_0414;
		IL_03cf:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0414:
		// not recovered: Unmanaged memory load: [v115 @ X22_v2+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v115 @ X22_v2+18]
		object obj19 = 0 & 0xFFFFFFFFL;
		object obj20 = obj2 + 32;
		object obj21 = 0;
		object obj22 = 0;
		while (true)
		{
			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19);
			object obj23 = !flag5;
			if (obj23 != null)
			{
				break;
			}
			bool flag6 = obj3 == null;
			object obj24 = !flag6;
			if (obj24 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v149 @ X26_v4+v218 @ X23_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				bool flag7 = obj21 == null;
				object obj25 = !flag7;
				if (obj25 == null)
				{
					obj21 = 1;
				}
				// not recovered: Unmanaged memory load: [v149 @ X26_v4+v218 @ X23_v5*8]
				Physics.IgnoreCollision(_1, (Collider)0, ignore: true);
				object obj26 = 0;
				num = 1;
			}
			// not recovered: Unmanaged memory load: [v115 @ X22_v2+18]
			obj19 = 0;
			obj22++;
			object obj27 = obj22;
			// not recovered: Unmanaged memory load: [v115 @ X22_v2+18]
			if ((nint)obj27 >= 0)
			{
				return;
			}
		}
		goto IL_03cf;
	}

	[Token(Token = "0x600117C")]
	[Address(RVA = "0x1A26E00", Offset = "0x1A22E00", Length = "0x1A0")]
	public VestPickup _0024CkBMnJ(int _1, Vector3 _2, Quaternion _3, float _4)
	{
		Variant[] array = variants;
		if (variants != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_033a;
			}
			object obj5 = variants + _1;
			// not recovered: Unmanaged memory load: [v174 @ X8_v6+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v174 @ X8_v6+20]
			if ((nint)0 != 0)
			{
				Mesh[] array2 = designs;
				if (designs != null)
				{
					// not recovered: Unmanaged memory load: [v168 @ X8_v7+18]
					bool flag3 = (nint)0 < (nint)array2.Length;
					object obj7 = !flag3;
					if (obj7 != null)
					{
						goto IL_033a;
					}
					Mesh[] array3 = designs;
					// not recovered: Unmanaged memory load: [v168 @ X8_v7+18]
					object obj8 = array3 + 0;
					// not recovered: Unmanaged memory load: [v168 @ X8_v7+10]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v152 @ X9_v5+20]
					nint num2 = 0;
					Vector3 _5 = wornScale;
					// not recovered: Unmanaged memory load: [v168 @ X8_v7+20]
					VestPickup vestPickup = _0024zvDCyJ((string)num, (Mesh)num2, _5, (Material)0, _2, _3);
					if ((object)vestPickup != null)
					{
						vestPickup.variant = _1;
						vestPickup.armor = _4;
						List<System.__Canon> list = (List<System.__Canon>)(object)_0024fLBRXz;
						if (_0024fLBRXz != null)
						{
							System.__Canon[] items = list._items;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag4 = list._size < items.Length;
								object obj9 = !flag4;
								if (obj9 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag5 = list._size < items.Length;
									object obj10 = !flag5;
									if (obj10 != null)
									{
										goto IL_033a;
									}
									object obj11 = list._items + list._size;
									object obj12 = obj11 + 32;
									obj12 = vestPickup;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)_0024fLBRXz).AddWithResize((System.__Canon)(object)vestPickup);
								}
								if (~(_0024RaQtIN ? 1u : 0u) == 0)
								{
									GameObject gameObject = vestPickup.gameObject;
									if ((object)gameObject == null)
									{
										goto IL_032c;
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
		goto IL_032c;
		IL_033a:
		return (VestPickup)(object)new IndexOutOfRangeException();
		IL_032c:
		NullReferenceException ex = new NullReferenceException();
		goto IL_033a;
	}

	[Token(Token = "0x600117D")]
	[Address(RVA = "0x1A27370", Offset = "0x1A23370", Length = "0x3F4")]
	public VestPickup _0024zvDCyJ(string _1, Mesh _2, Vector3 _3, Material _4, Vector3 _5, Quaternion _6)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		if ((object)gameObject != null)
		{
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD6A10]
				object obj2 = 0;
				transform.SetPositionAndRotation(_5, _6);
				GameObject gameObject2 = new GameObject((string)obj2);
				if ((object)gameObject2 != null)
				{
					gameObject2.layer = 2;
					Transform transform2 = gameObject2.transform;
					Transform parent = gameObject.transform;
					if ((object)transform2 != null)
					{
						transform2.SetParent(parent, worldPositionStays: false);
						Transform transform3 = gameObject2.transform;
						if ((object)transform3 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4948]
							object obj3 = 0;
							transform3.localScale = _3;
							// not recovered: Method not found @1E8AC94
							MeshFilter meshFilter = default;
							if ((object)meshFilter != null)
							{
								// not recovered: Unmanaged memory load: [3CD4950]
								object obj4 = 0;
								meshFilter.sharedMesh = _2;
								// not recovered: Method not found @1E8AC94
								Renderer renderer = default;
								if ((object)renderer != null)
								{
									renderer.sharedMaterial = _4;
									renderer.shadowCastingMode = ShadowCastingMode.Off;
									if (fullShapes != null && farShapes != null)
									{
										// not recovered: Unmanaged memory load: [3CD7B30]
										object obj5 = 0;
										int num = Array.IndexOf((System.__Canon[])(object)fullShapes, (System.__Canon)(object)_2);
										int num2 = (int)(num & 0x80000000L);
										bool flag = num2 == 0;
										object obj6 = !flag;
										if (obj6 == null)
										{
											Mesh[] array = farShapes;
											if (farShapes != null)
											{
												if (num >= array.Length)
												{
													goto IL_0558;
												}
												// not recovered: Unmanaged memory load: [3CD7B38]
												object obj7 = 0;
												// not recovered: Method not found @1E8AC94
												// not recovered: Unmanaged memory load: [3CD6840]
												object obj8 = 0;
												// not recovered: Method not found @1E8AD04
												object obj9 = default;
												if (obj9 != null)
												{
													object obj10 = obj9 + 32;
													object obj11 = default;
													obj10 = obj11;
													// not recovered: Method not found @1833880
													object obj12 = obj9 + 40;
													obj12 = _2;
													// not recovered: Method not found @1833880
													Mesh[] array2 = farShapes;
													if (farShapes != null)
													{
														bool flag2 = num < array2.Length;
														object obj13 = !flag2;
														if (obj13 != null)
														{
															goto IL_051f;
														}
														object obj14 = farShapes + num;
														object obj15 = obj9 + 48;
														// not recovered: Unmanaged memory load: [v424 @ X8_v20+20]
														obj15 = 0;
														// not recovered: Method not found @1833880
														_ = 1082130432;
														goto IL_0558;
													}
												}
											}
											goto IL_0511;
										}
									}
									goto IL_0558;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0511;
		IL_0558:
		// not recovered: Unmanaged memory load: [3CD5370]
		object obj16 = 0;
		// not recovered: Method not found @1E8AC94
		if ((object)_2 != null)
		{
			Bounds bounds = _2.bounds;
			BoxCollider boxCollider = default;
			if ((object)boxCollider != null)
			{
				// not recovered: Unmanaged memory load: [3CD5380]
				object obj17 = 0;
				object obj18 = default;
				Vector3 center = _3 * obj18;
				boxCollider.center = center;
				Bounds bounds2 = _2.bounds;
				object obj20 = default;
				object obj19 = obj20 + obj20;
				Vector3 size = _3 * obj19;
				boxCollider.size = size;
				_0024CAjAhz(boxCollider);
				// not recovered: Method not found @1E8AC94
				Rigidbody rigidbody = default;
				if ((object)rigidbody != null)
				{
					// not recovered: Unmanaged memory load: [3CD7B40]
					object obj21 = 0;
					rigidbody.mass = 2f;
					rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
					rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
					// not recovered: Method not found @1E8AC94
					VestPickup result = default;
					return result;
				}
			}
		}
		goto IL_0511;
		IL_0511:
		NullReferenceException ex = new NullReferenceException();
		goto IL_051f;
		IL_051f:
		return (VestPickup)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600117E")]
	[Address(RVA = "0x1A27764", Offset = "0x1A23764", Length = "0x164")]
	public static float _0024VcbSNE(VestPickup _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD4880]
		object obj = 0;
		// not recovered: Method not found @1E45870
		UnityEngine.Object obj2 = default;
		Vector3 vector2 = default;
		if ((bool)obj2 && ((Collider)obj2).enabled)
		{
			Vector3 vector = ((Collider)obj2).ClosestPoint(vector2);
		}
		else
		{
			Transform transform = _1.transform;
			Vector3 position = transform.position;
		}
		object obj3 = vector2 - vector2;
		object obj5 = default;
		object obj4 = obj5 - obj5;
		object obj7 = default;
		object obj6 = obj7 - obj7;
		object obj8 = obj3 * obj3;
		object obj9 = obj4 * obj4;
		object obj10 = obj8 + obj9;
		object obj11 = obj6 * obj6;
		float result = (float)obj11 + (float)obj10;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		return result;
	}

	[Token(Token = "0x600117F")]
	[Address(RVA = "0x1A278C8", Offset = "0x1A238C8", Length = "0x144")]
	public VestPickup _0024fsuNLW(Vector3 _1, float _2)
	{
		VestPickup result;
		if (~(_0024RaQtIN ? 1u : 0u) != 0)
		{
			List<VestPickup> list = _0024fLBRXz;
			if (_0024fLBRXz != null)
			{
				int num = list._size;
				if (list._size < 1)
				{
					goto IL_0005;
				}
				// not recovered: Unmanaged memory load: [3CD47C0]
				object obj = 0;
				object obj2 = 0;
				VestPickup vestPickup = null;
				float num2 = _2;
				while (_0024fLBRXz != null)
				{
					num--;
					System.__Canon _Canon = ((List<System.__Canon>)(object)_0024fLBRXz)[num];
					bool flag = obj2 == null;
					object obj3 = !flag;
					if (obj3 == null)
					{
						object obj4 = obj;
						// not recovered: Unmanaged memory load: [v243 @ X0_v15+DC]
						list = (List<VestPickup>)0;
						obj2 = 1;
					}
					if ((bool)(UnityEngine.Object)(object)_Canon)
					{
						if (_Canon == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v240 @ X0_v8 (System.__Canon)+34]
						bool flag2 = (nint)0 == 0;
						object obj5 = !flag2;
						if (obj5 == null)
						{
							// not recovered: Unmanaged memory load: [v240 @ X0_v8 (System.__Canon)+24]
							bool flag3 = (nint)0 < (nint)0;
							object obj6 = !flag3;
							// not recovered: Unmanaged memory load: [v240 @ X0_v8 (System.__Canon)+24]
							bool flag4 = (nint)0 == 0;
							object obj7 = ~obj6;
							object obj8 = obj7 | flag4;
							if (obj8 == null)
							{
								float num3 = _0024VcbSNE((VestPickup)(object)_Canon, _1);
								if (num3 < num2)
								{
									vestPickup = (VestPickup)(object)_Canon;
									num2 = num3;
								}
							}
						}
					}
					else
					{
						if (_0024fLBRXz == null)
						{
							break;
						}
						((List<System.__Canon>)(object)_0024fLBRXz).RemoveAt(num);
					}
					bool flag5 = num > 0;
					result = vestPickup;
					if (flag5)
					{
						continue;
					}
					goto IL_024d;
				}
			}
			return (VestPickup)(object)new NullReferenceException();
		}
		goto IL_0005;
		IL_0005:
		result = null;
		goto IL_024d;
		IL_024d:
		return result;
	}

	[Token(Token = "0x6001180")]
	[Address(RVA = "0x1A27A0C", Offset = "0x1A23A0C", Length = "0x2C4")]
	public bool _0024lwGYMW(VestPickup _1)
	{
		bool flag = Loadout._0024WGppCI;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && (bool)_1)
		{
			if ((object)_1 == null)
			{
				goto IL_034e;
			}
			bool flag3 = _1.armor < 0f;
			object obj2 = !flag3;
			bool flag4 = _1.armor == 0f;
			object obj3 = ~obj2;
			object obj4 = obj3 | flag4;
			if (obj4 == null)
			{
				bool flag5 = (byte)(~(_0024RaQtIN ? 1u : 0u)) != 0;
				object obj5 = !flag5;
				if (obj5 == null)
				{
					Transform transform = _1.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						Vector3 vector = _0024yOjqiO;
						float num = _1.armor - _1.armor;
						object obj7 = default;
						object obj6 = obj7 - obj7;
						object obj9 = default;
						object obj8 = obj9 - obj9;
						float num2 = num * num;
						object obj10 = obj6 * obj6;
						float num3 = num2 + (float)obj10;
						object obj11 = obj8 * obj8;
						float num4 = (float)obj11 + num3;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						if (num4 > equipDistance)
						{
							goto IL_01be;
						}
						int num5 = (int)(_0024rUEHwm & 0x80000000L);
						bool flag6 = num5 == 0;
						object obj12 = !flag6;
						if (obj12 == null)
						{
							// not recovered: Unmanaged memory load: [A1DC98]
							_0024diLujz(0f);
						}
						_0024rUEHwm = _1.variant;
						_0024jPZihm = _1.armor;
						if (_0024fLBRXz != null)
						{
							bool flag7 = ((List<System.__Canon>)(object)_0024fLBRXz).Remove((System.__Canon)(object)_1);
							GameObject obj13 = _1.gameObject;
							UnityEngine.Object.Destroy(obj13);
							_0024CbLaza(anchor, _0024rUEHwm);
							// not recovered: Unmanaged memory load: [3CD4C18]
							object obj14 = 0;
							object obj15 = obj14;
							// not recovered: Unmanaged memory load: [v318 @ X8_v22+98]
							object obj16 = 0;
							if ((bool)(UnityEngine.Object)obj16)
							{
								object obj17 = obj14;
								// not recovered: Unmanaged memory load: [v340 @ X8_v34+98]
								object obj18 = 0;
								if (obj18 == null)
								{
									goto IL_034e;
								}
								((Helmets)obj18)._0024TxPTxp();
							}
							float time = Time.time;
							// not recovered: Unmanaged memory load: [3CD63F8]
							object _2 = 0;
							_0024PwkiKr = time;
							// not recovered: Unmanaged memory load: [A1D790]
							_0024zyxqko((string)_2, 0f);
							// not recovered: Unmanaged memory load: [A1DDC8]
							GunHands._0024HuNPDX(0, 0.5f, 0f);
							// not recovered: Unmanaged memory load: [A1DDC8]
							GunHands._0024HuNPDX(1, 0.5f, 0f);
							return true;
						}
					}
					goto IL_034e;
				}
			}
		}
		goto IL_01be;
		IL_034e:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01be:
		return false;
	}

	[Token(Token = "0x6001181")]
	[Address(RVA = "0x1A280A4", Offset = "0x1A240A4", Length = "0x80")]
	public void _0024IECaKA(int _1)
	{
		bool flag = (byte)(~(_0024RaQtIN ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		Variant[] array = variants;
		if (variants != null)
		{
			if (array.Length <= _1)
			{
				return;
			}
			_0024rUEHwm = _1;
			int num = (int)(_1 & 0x80000000L);
			bool flag2 = num == 0;
			object obj2 = !flag2;
			float num2;
			if (obj2 == null)
			{
				bool flag3 = array.Length < _1;
				object obj3 = !flag3;
				object obj4 = array.Length - _1;
				bool flag4 = obj4 == null;
				object obj5 = ~obj3;
				object obj6 = obj5 | flag4;
				if (obj6 != null)
				{
					goto IL_0184;
				}
				object obj7 = variants + _1;
				// not recovered: Unmanaged memory load: [v149 @ X8_v7+20]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v149 @ X8_v7+20]
				if ((nint)0 == 0)
				{
					goto IL_0176;
				}
				// not recovered: Unmanaged memory load: [v96 @ X8_v8+28]
				num2 = 0f;
			}
			else
			{
				num2 = 0f;
			}
			_0024jPZihm = num2;
			_0024CbLaza(anchor, _1);
			float time = Time.time;
			_0024PwkiKr = time;
			return;
		}
		goto IL_0176;
		IL_0176:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0184;
		IL_0184:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001182")]
	[Address(RVA = "0x1A28124", Offset = "0x1A24124", Length = "0xA0")]
	public void _0024gDQmLH()
	{
		int num = (int)(_0024rUEHwm & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD63F8]
			object _ = 0;
			// not recovered: Unmanaged memory load: [A1DC98]
			_0024diLujz(0f);
			_0024rUEHwm = -1;
			_0024CbLaza(anchor, -1);
			float time = Time.time;
			_0024PwkiKr = time;
			// not recovered: Unmanaged memory load: [A1D960]
			_0024zyxqko((string)_, 0f);
		}
	}

	[Token(Token = "0x6001183")]
	[Address(RVA = "0x1A2699C", Offset = "0x1A2299C", Length = "0x30")]
	public void _0024cSXLNs()
	{
		_0024rUEHwm = -1;
		_0024CbLaza(anchor, -1);
		float time = Time.time;
		_0024PwkiKr = time;
	}

	[Token(Token = "0x6001184")]
	[Address(RVA = "0x1A27CD0", Offset = "0x1A23CD0", Length = "0x2CC")]
	private void _0024diLujz(float _1)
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
		// not recovered: Unmanaged memory load: [v238 @ X8_v5+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4860]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+18]
		object obj6 = num * 0;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+1C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+1C]
		object obj7 = num2 * 0;
		object obj8 = obj5;
		// not recovered: Unmanaged memory load: [v246 @ X9_v5+98]
		object obj9 = 0;
		object obj10 = obj6 + obj7;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+20]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+20]
		object obj11 = num3 * 0;
		object obj12 = obj11 + obj10;
		bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
		float num5 = default;
		float num4 = num5;
		float num7 = default;
		float num6 = num7;
		float num8 = _1;
		if (!flag2)
		{
			float num9 = _1;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+18]
			float num10 = num9 * 0f;
			float num11 = num7;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+1C]
			float num12 = num11 * 0f;
			float num13 = num5;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+20]
			float num14 = num13 * 0f;
			float num15 = num10 + num12;
			float num16 = num14 + num15;
			float num17 = num16 / (float)obj12;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+18]
			float num18 = 0f * num17;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+1C]
			float num19 = 0f * num17;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+20]
			float num20 = 0f * num17;
			num8 = _1 - num18;
			num6 = num7 - num19;
			num4 = num5 - num20;
		}
		float num21 = num8 * num8;
		float num22 = num6 * num6;
		float num23 = num21 + num22;
		float num24 = num4 * num4;
		float num25 = num23 + num24;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (num25 < 0f)
		{
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+48]
			num8 = 0f;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+4C]
			num6 = 0f;
			// not recovered: Unmanaged memory load: [v239 @ X8_v6+50]
			num4 = 0f;
		}
		float num26 = num8 * num8;
		float num27 = num6 * num6;
		float num28 = num26 + num27;
		float num29 = num4 * num4;
		float num30 = num28 + num29;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		bool flag3 = !(num30 > 0f);
		float num31 = 0f;
		if (!flag3)
		{
			num31 = num8 / num30;
		}
		Vector3 vector = _0024yOjqiO;
		float num32 = num31 * _1;
		object obj13 = obj2;
		// not recovered: Unmanaged memory load: [v340 @ X8_v13+98]
		object obj14 = 0;
		float num33 = num32 + num30;
		Vector3 forward2 = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
		int _2 = _0024rUEHwm;
		// not recovered: Unmanaged memory load: [v163 @ X8_v14+18]
		VestPickup vestPickup = _0024CkBMnJ(_2, (Vector3)num33, (Quaternion)0, _0024jPZihm);
		object obj15 = obj2;
		// not recovered: Unmanaged memory load: [v351 @ X8_v15+98]
		object obj16 = 0;
		float num34 = num31;
		// not recovered: Unmanaged memory load: [A1D994]
		float num35 = num34 * 0f;
		// not recovered: Unmanaged memory load: [v226 @ X8_v16+18]
		double num36 = 0.0 * 0.5;
		Vector3 _3 = (Vector3)((double)num35 + num36);
		vestPickup._0024tYomgm(_3);
	}

	[Token(Token = "0x6001185")]
	[Address(RVA = "0x1A2835C", Offset = "0x1A2435C", Length = "0xC4")]
	public float _0024tDaBNE(float _1, bool _2)
	{
		bool flag = !_2;
		object obj = !flag;
		float result = _1;
		if (obj == null)
		{
			int num = (int)(_0024rUEHwm & 0x80000000L);
			bool flag2 = num == 0;
			object obj2 = !flag2;
			result = _1;
			if (obj2 == null)
			{
				bool flag3 = _0024jPZihm < 0f;
				object obj3 = !flag3;
				bool flag4 = _0024jPZihm == 0f;
				object obj4 = ~obj3;
				object obj5 = obj4 | flag4;
				result = _1;
				if (obj5 == null)
				{
					float num2 = absorb * _1;
					float num3 = ((!(_0024jPZihm < num2)) ? num2 : _0024jPZihm);
					float num4 = _0024jPZihm - num3;
					_0024jPZihm = num4;
					float time = Time.time;
					// not recovered: Unmanaged memory load: [3CD66F8]
					object _3 = 0;
					_0024PwkiKr = time;
					// not recovered: Unmanaged memory load: [A1D960]
					_0024zyxqko((string)_3, 0f);
					float num5 = _0024jPZihm;
					// not recovered: Unmanaged memory load: [A1DBB4]
					bool flag5 = num5 < 0f;
					object obj6 = !flag5;
					float num6 = _0024jPZihm;
					// not recovered: Unmanaged memory load: [A1DBB4]
					float num7 = num6 - 0f;
					bool flag6 = num7 == 0f;
					object obj7 = !flag6;
					object obj8 = obj6 & obj7;
					if (obj8 == null)
					{
						_0024lVKaWX();
					}
					result = _1 - num3;
				}
			}
		}
		return result;
	}

	[Token(Token = "0x6001186")]
	[Address(RVA = "0x1A28420", Offset = "0x1A24420", Length = "0x198")]
	private void _0024lVKaWX()
	{
		Vector3 vector = _0024yOjqiO;
		Quaternion _;
		Vector3 vector2 = default;
		if ((bool)anchor)
		{
			Quaternion rotation = anchor.rotation;
			_ = (Quaternion)vector2;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v69 @ X8_v16+98]
			object obj3 = 0;
			_ = (Quaternion)obj3;
		}
		VestPickup vestPickup = _0024CkBMnJ(_0024rUEHwm, vector2, _, 0f);
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj4 = 0;
		vestPickup.despawnAfter = 6f;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v162 @ X8_v7+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD6748]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [v163 @ X8_v8+24]
		object obj7 = (nint)0 * (nint)63;
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		double num = 63.0 * 0.5;
		Vector3 _3 = (Vector3)(obj7 + num);
		vestPickup._0024tYomgm(_3);
		_0024rUEHwm = -1;
		_0024CbLaza(anchor, -1);
		_0024zyxqko((string)_2, 1f);
	}

	[Token(Token = "0x6001187")]
	[Address(RVA = "0x1A1B400", Offset = "0x1A17400", Length = "0x100")]
	public void _0024CbLaza(Transform _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+98]
		object obj3 = 0;
		bool _3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v82 @ X8_v11+98]
			object obj5 = 0;
			_3 = ((Loadout)obj5)._0024RDPaOs;
		}
		else
		{
			_3 = false;
		}
		_0024NHxANv(_1, _2, _3);
	}

	[Token(Token = "0x6001188")]
	[Address(RVA = "0x1A285B8", Offset = "0x1A245B8", Length = "0x35C")]
	public void _0024NHxANv(Transform _1, int _2, bool _3)
	{
		if (!_1)
		{
			return;
		}
		Transform transform;
		bool flag7;
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD7B58]
			object n = 0;
			transform = _1.Find((string)n);
			if (!transform)
			{
				return;
			}
			int num = (int)(_2 & 0x80000000L);
			bool flag = num == 0;
			object obj = !flag;
			if (obj == null)
			{
				Variant[] array = variants;
				if (variants == null)
				{
					goto IL_077b;
				}
				object obj2 = array.Length - _2;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				int num2 = array.Length ^ _2;
				object obj3 = array.Length ^ obj2;
				int num3 = num2 & obj3;
				bool flag4 = num3 < 0;
				bool flag5 = flag2 == flag4;
				object obj4 = !flag3;
				bool flag6 = (byte)((flag5 & obj4) ? 1 : 0) != 0;
				flag7 = flag6;
			}
			else
			{
				flag7 = false;
			}
			// not recovered: Unmanaged memory load: [3CD7B50]
			object n2 = 0;
			Transform transform2 = _1.Find((string)n2);
			if (!transform2)
			{
				goto IL_0260;
			}
			if ((object)transform2 != null)
			{
				GameObject gameObject = transform2.gameObject;
				if ((object)gameObject != null)
				{
					bool activeSelf = gameObject.activeSelf;
					bool flag8 = flag7 & _3;
					if (flag8 != activeSelf)
					{
						GameObject gameObject2 = transform2.gameObject;
						if ((object)gameObject2 == null)
						{
							goto IL_077b;
						}
						gameObject2.SetActive(flag8);
					}
					goto IL_0260;
				}
			}
		}
		goto IL_077b;
		IL_077b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0789;
		IL_0789:
		throw new IndexOutOfRangeException();
		IL_0260:
		GameObject gameObject4;
		bool active;
		if (flag7)
		{
			Variant[] array2 = variants;
			if (variants != null)
			{
				bool flag9 = array2.Length < _2;
				object obj5 = !flag9;
				object obj6 = array2.Length - _2;
				bool flag10 = obj6 == null;
				object obj7 = ~obj5;
				object obj8 = obj7 | flag10;
				if (obj8 != null)
				{
					goto IL_0789;
				}
				if ((object)transform != null)
				{
					object obj9 = variants + _2;
					// not recovered: Unmanaged memory load: [3CD4968]
					object obj10 = 0;
					// not recovered: Unmanaged memory load: [v289 @ X8_v17+20]
					object obj11 = 0;
					// not recovered: Method not found @1E45870
					// not recovered: Unmanaged memory load: [v289 @ X8_v17+20]
					Renderer renderer = default;
					if ((nint)0 != 0 && (object)renderer != null)
					{
						// not recovered: Unmanaged memory load: [v148 @ X23_v10+20]
						renderer.sharedMaterial = (Material)0;
						// not recovered: Unmanaged memory load: [3CD5610]
						object obj12 = 0;
						// not recovered: Method not found @1E45870
						UnityEngine.Object obj13 = default;
						if ((bool)obj13)
						{
							// not recovered: Unmanaged memory load: [3CD7B48]
							object obj14 = 0;
							// not recovered: Method not found @1E45870
							if ((object)obj13 != null)
							{
								// not recovered: Unmanaged memory load: [v470 @ X0_v28 (UnityEngine.Object)+20]
								object obj15 = 0;
								// not recovered: Unmanaged memory load: [v470 @ X0_v28 (UnityEngine.Object)+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v148 @ X23_v10+18]
									nint num4 = 0;
									// not recovered: Unmanaged memory load: [v291 @ X8_v29+18]
									bool flag11 = num4 < 0;
									object obj16 = !flag11;
									if (obj16 != null)
									{
										goto IL_0789;
									}
									SkinnedMeshRenderer skinnedMeshRenderer = default;
									if ((object)skinnedMeshRenderer != null)
									{
										// not recovered: Unmanaged memory load: [v470 @ X0_v28 (UnityEngine.Object)+20]
										nint num5 = 0;
										// not recovered: Unmanaged memory load: [v148 @ X23_v10+18]
										object obj17 = num5 + 0;
										// not recovered: Unmanaged memory load: [v145 @ X8_v30+20]
										skinnedMeshRenderer.sharedMesh = (Mesh)0;
										GameObject gameObject3 = transform.gameObject;
										if ((object)gameObject3 != null)
										{
											bool activeSelf2 = gameObject3.activeSelf;
											bool flag12 = !activeSelf2;
											object obj18 = !flag12;
											if (obj18 != null)
											{
												return;
											}
											gameObject4 = transform.gameObject;
											if ((object)gameObject4 != null)
											{
												active = true;
												goto IL_07e0;
											}
										}
									}
								}
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD5D98]
							object obj19 = 0;
							// not recovered: Method not found @1E45870
							Mesh[] array3 = designs;
							if (designs != null)
							{
								// not recovered: Unmanaged memory load: [v148 @ X23_v10+18]
								bool flag13 = (nint)0 < (nint)array3.Length;
								object obj20 = !flag13;
								if (obj20 != null)
								{
									goto IL_0789;
								}
								MeshFilter meshFilter = default;
								if ((object)meshFilter != null)
								{
									Mesh[] array4 = designs;
									// not recovered: Unmanaged memory load: [v148 @ X23_v10+18]
									object obj21 = array4 + 0;
									// not recovered: Unmanaged memory load: [v487 @ X8_v23+20]
									meshFilter.sharedMesh = (Mesh)0;
									float[] array5 = designOffsets;
									if (designOffsets != null)
									{
										// not recovered: Unmanaged memory load: [v148 @ X23_v10+18]
										if ((nint)0 < (nint)array5.Length)
										{
											// not recovered: Unmanaged memory load: [v148 @ X23_v10+18]
											bool flag14 = (nint)0 < (nint)array5.Length;
											object obj22 = !flag14;
											if (obj22 != null)
											{
												goto IL_0789;
											}
										}
									}
									transform.localPosition = (Vector3)0;
									transform.localScale = wornScale;
									goto IL_06f0;
								}
							}
						}
					}
				}
			}
		}
		else
		{
			bool flag15 = (object)transform == null;
			object obj23 = !flag15;
			if (obj23 != null)
			{
				goto IL_06f0;
			}
		}
		goto IL_077b;
		IL_07e0:
		gameObject4.SetActive(active);
		return;
		IL_06f0:
		GameObject gameObject5 = transform.gameObject;
		if ((object)gameObject5 != null)
		{
			bool activeSelf3 = gameObject5.activeSelf;
			if (flag7 == activeSelf3)
			{
				return;
			}
			gameObject4 = transform.gameObject;
			if ((object)gameObject4 != null)
			{
				active = flag7;
				goto IL_07e0;
			}
		}
		goto IL_077b;
	}

	[Token(Token = "0x6001189")]
	[Address(RVA = "0x1A1B500", Offset = "0x1A17500", Length = "0x108")]
	public static Transform _0024ghyaHj(GorillaBodyRig _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				if (!_1.leftUpper)
				{
					goto IL_020c;
				}
				if ((object)_1.leftUpper != null)
				{
					Transform parent = _1.leftUpper.parent;
					if (!parent)
					{
						goto IL_020c;
					}
					if ((object)_1.leftUpper != null)
					{
						Transform parent2 = _1.leftUpper.parent;
						if ((object)parent2 != null)
						{
							Transform parent3 = parent2.parent;
							if (!parent3)
							{
								goto IL_020c;
							}
							if ((object)_1.leftUpper != null)
							{
								Transform parent4 = _1.leftUpper.parent;
								if ((object)parent4 != null)
								{
									Transform parent5 = parent4.parent;
									if ((object)parent5 != null)
									{
										// not recovered: Unmanaged memory load: [3CD7968]
										object n = 0;
										return parent5.Find((string)n);
									}
								}
							}
						}
					}
				}
			}
			return (Transform)(object)new NullReferenceException();
		}
		goto IL_020c;
		IL_020c:
		return null;
	}

	[Token(Token = "0x600118A")]
	[Address(RVA = "0x1A27F9C", Offset = "0x1A23F9C", Length = "0x108")]
	public void _0024zyxqko(string _1, float _2)
	{
		if ((bool)_0024meaJTn)
		{
			// not recovered: Unmanaged memory load: [A1DB18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1E02C]
			float pitch = UnityEngine.Random.Range(num, 0f);
			_0024meaJTn.pitch = pitch;
			AudioClip clip = _0024JmxsHp._0024syCyPo(_1);
			_0024meaJTn.PlayOneShot(clip, _2);
		}
	}

	[Token(Token = "0x600118B")]
	[Address(RVA = "0x1A28914", Offset = "0x1A24914", Length = "0x4D0")]
	private unsafe void Update()
	{
		float time = Time.time;
		bool flag = _0024WmIjEt == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		float num = time;
		object obj3 = 66646016;
		object obj19 = default;
		NullReferenceException ex11 = default;
		nint num8 = default;
		NullReferenceException ex25;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj4 = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024WmIjEt).GetEnumerator();
			float num2 = default;
			Quaternion quaternion = (Quaternion)num2;
			object obj5 = 0;
			NullReferenceException ex = (NullReferenceException)(&enumerator);
			List<System.__Canon>.Enumerator enumerator4 = default;
			List<System.__Canon>.Enumerator enumerator3 = enumerator4;
			object obj6 = 10604544;
			obj3 = 66646016;
			Quaternion quaternion3 = default;
			List<System.__Canon>.Enumerator enumerator6 = default;
			float num4 = default;
			while (enumerator.MoveNext())
			{
				VestPickup vestPickup;
				List<System.__Canon>.Enumerator enumerator5;
				float num7;
				List<System.__Canon>.Enumerator enumerator7;
				List<System.__Canon>.Enumerator enumerator9;
				Quaternion quaternion4;
				Quaternion quaternion5;
				Quaternion quaternion6;
				if (obj2 != null)
				{
					obj3 = obj2 + 16;
					UnityEngine.Object obj7 = (UnityEngine.Object)obj3;
					bool flag2 = obj5 == null;
					object obj8 = !flag2;
					if (obj8 == null)
					{
						object obj9 = obj4;
						// not recovered: Unmanaged memory load: [v449 @ X0_v103+DC]
						obj6 = 0;
						obj5 = 1;
					}
					Quaternion quaternion2;
					object obj11;
					if ((bool)obj7)
					{
						bool flag3 = obj3 == null;
						vestPickup = null;
						if (flag3)
						{
							goto IL_0a94;
						}
						Transform transform = ((Component)obj3).transform;
						bool flag4 = (object)transform == null;
						vestPickup = null;
						if (flag4)
						{
							goto IL_0aa2;
						}
						Vector3 position = transform.position;
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
						bool flag5 = (nint)0 == 0;
						vestPickup = null;
						if (flag5)
						{
							goto IL_0a86;
						}
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
						Vector3 position2 = ((Transform)0).position;
						Component component = (Component)obj3;
						bool flag6 = obj3 == null;
						vestPickup = null;
						if (flag6)
						{
							goto IL_0ab0;
						}
						object obj10 = enumerator3 - enumerator3;
						float num3 = num4 - num4;
						obj11 = obj2 + 36;
						enumerator5 = (List<System.__Canon>.Enumerator)(enumerator6 - enumerator6);
						object obj12 = obj10 * obj10;
						float num5 = num3 * num3;
						float num6 = (float)obj12 + num5;
						num7 = (float)enumerator5 * (float)enumerator5;
						enumerator7 = (List<System.__Canon>.Enumerator)(num7 + num6);
						List<System.__Canon>.Enumerator enumerator8 = enumerator7;
						// not recovered: Unmanaged memory load: [A1DEAC]
						bool flag7 = enumerator8 < (object)0;
						quaternion2 = quaternion3;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v1027 @ X0_v92 (UnityEngine.Component)+34]
							obj6 = 0;
							// not recovered: Unmanaged memory load: [v1027 @ X0_v92 (UnityEngine.Component)+34]
							bool flag8 = (nint)0 == 0;
							object obj13 = !flag8;
							quaternion2 = quaternion3;
							if (obj13 == null)
							{
								num7 = returnDelay;
								enumerator9 = (List<System.__Canon>.Enumerator)(time - obj11);
								if (enumerator9 <= (object)returnDelay)
								{
									Transform transform2 = ((Component)obj3).transform;
									bool flag9 = (object)transform2 == null;
									num2 = (float)quaternion;
									num8 = unchecked((nint)null);
									if (flag9)
									{
										goto IL_0bf8;
									}
									Vector3 position3 = transform2.position;
									bool flag10 = !((double)returnDelay < -30.0);
									enumerator6 = enumerator5;
									num4 = returnDelay;
									enumerator3 = enumerator9;
									if (flag10)
									{
										continue;
									}
									component = (Component)obj3;
									bool flag11 = obj3 == null;
									num2 = (float)quaternion;
									num = (float)enumerator9;
									num8 = unchecked((nint)null);
									if (flag11)
									{
										goto IL_0c0e;
									}
								}
								Transform transform3 = component.transform;
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
								bool flag12 = (nint)0 == 0;
								quaternion4 = quaternion3;
								obj7 = transform3;
								vestPickup = null;
								if (flag12)
								{
									goto IL_0b50;
								}
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
								Vector3 position4 = ((Transform)0).position;
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
								bool flag13 = (nint)0 == 0;
								quaternion4 = quaternion3;
								obj7 = transform3;
								vestPickup = null;
								if (flag13)
								{
									goto IL_0b6c;
								}
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
								Quaternion rotation = ((Transform)0).rotation;
								bool flag14 = (object)transform3 == null;
								num2 = (float)quaternion;
								obj7 = transform3;
								num8 = unchecked((nint)null);
								if (flag14)
								{
									goto IL_0bae;
								}
								transform3.SetPositionAndRotation((Vector3)enumerator9, (Quaternion)enumerator9);
								Variant[] array = variants;
								bool flag15 = variants == null;
								quaternion5 = (Quaternion)enumerator9;
								float num9 = (float)quaternion3;
								num2 = (float)quaternion3;
								List<System.__Canon>.Enumerator enumerator10 = enumerator5;
								float num10 = num7;
								obj7 = transform3;
								num8 = unchecked((nint)null);
								if (flag15)
								{
									goto IL_0be2;
								}
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
								ex = (NullReferenceException)0;
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
								bool flag16 = (nint)0 < (nint)array.Length;
								object obj14 = !flag16;
								quaternion4 = (Quaternion)enumerator9;
								num9 = (float)quaternion3;
								quaternion = quaternion3;
								enumerator10 = enumerator5;
								num10 = num7;
								obj7 = transform3;
								vestPickup = null;
								if (obj14 != null)
								{
									goto IL_0b5e;
								}
								Variant[] array2 = variants;
								// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
								object obj15 = array2 + 0;
								// not recovered: Unmanaged memory load: [v1242 @ X8_v43+20]
								obj6 = 0;
								// not recovered: Unmanaged memory load: [v1242 @ X8_v43+20]
								bool flag17 = (nint)0 == 0;
								quaternion4 = (Quaternion)enumerator9;
								num9 = (float)quaternion3;
								num2 = (float)quaternion3;
								enumerator10 = enumerator5;
								num10 = num7;
								obj7 = transform3;
								vestPickup = null;
								if (flag17)
								{
									goto IL_0b82;
								}
								ex = (NullReferenceException)obj3;
								bool flag18 = obj3 == null;
								quaternion4 = (Quaternion)enumerator9;
								num9 = (float)quaternion3;
								num2 = (float)quaternion3;
								enumerator10 = enumerator5;
								num10 = num7;
								obj7 = transform3;
								vestPickup = null;
								if (flag18)
								{
									goto IL_0b90;
								}
								// not recovered: Unmanaged memory load: [v367 @ X8_v36+28]
								enumerator7 = (List<System.__Canon>.Enumerator)0;
								// not recovered: Unmanaged memory load: [v367 @ X8_v36+28]
								int num12 = 0;
								bool flag19 = obj3 == null;
								quaternion5 = (Quaternion)enumerator9;
								num9 = (float)quaternion3;
								num2 = (float)quaternion3;
								enumerator10 = enumerator5;
								num10 = num7;
								obj7 = transform3;
								num8 = unchecked((nint)null);
								if (flag19)
								{
									goto IL_0bcc;
								}
								((VestPickup)obj3)._0024VNvpob();
								quaternion2 = (Quaternion)enumerator9;
								num9 = (float)quaternion3;
								quaternion = quaternion3;
								enumerator10 = enumerator5;
								num10 = num7;
								obj7 = transform3;
							}
						}
					}
					else
					{
						num4 = returnDelay;
						obj11 = obj2 + 36;
						enumerator3 = (List<System.__Canon>.Enumerator)(time - obj11);
						if (enumerator3 <= (object)returnDelay)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
						bool flag20 = (nint)0 == 0;
						vestPickup = null;
						if (flag20)
						{
							goto IL_0aea;
						}
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
						obj7 = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
						Vector3 position5 = ((Transform)0).position;
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
						bool flag21 = (nint)0 == 0;
						vestPickup = null;
						if (flag21)
						{
							goto IL_0b06;
						}
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+18]
						Quaternion rotation2 = ((Transform)0).rotation;
						Variant[] array3 = variants;
						bool flag22 = variants == null;
						vestPickup = null;
						if (flag22)
						{
							goto IL_0af8;
						}
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
						ex = (NullReferenceException)0;
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
						bool flag23 = (nint)0 < (nint)array3.Length;
						object obj16 = !flag23;
						vestPickup = null;
						if (obj16 != null)
						{
							goto IL_0abe;
						}
						Variant[] array4 = variants;
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
						object obj17 = array4 + 0;
						// not recovered: Unmanaged memory load: [v857 @ X8_v38+20]
						object obj18 = 0;
						// not recovered: Unmanaged memory load: [v857 @ X8_v38+20]
						bool flag24 = (nint)0 == 0;
						quaternion4 = quaternion3;
						vestPickup = null;
						if (flag24)
						{
							goto IL_0b2a;
						}
						// not recovered: Unmanaged memory load: [v838 @ X8_v39+28]
						float num9 = 0f;
						// not recovered: Unmanaged memory load: [v136 @ stack_-A8+20]
						nint num11 = 0;
						List<System.__Canon>.Enumerator _ = enumerator3;
						List<System.__Canon>.Enumerator _2 = enumerator3;
						// not recovered: Unmanaged memory load: [v838 @ X8_v39+28]
						VestPickup vestPickup2 = _0024CkBMnJ((int)num11, (Vector3)_, (Quaternion)_2, 0f);
						obj3 = vestPickup2;
						// not recovered: Method not found @1833880
						obj6 = obj3;
						bool flag25 = obj3 == null;
						quaternion6 = (Quaternion)enumerator3;
						quaternion = quaternion3;
						List<System.__Canon>.Enumerator enumerator10 = enumerator6;
						float num10 = returnDelay;
						vestPickup = vestPickup2;
						if (flag25)
						{
							goto IL_0ad4;
						}
						int num13 = 1;
						bool flag26 = obj3 == null;
						quaternion4 = (Quaternion)enumerator3;
						quaternion = quaternion3;
						enumerator10 = enumerator6;
						num10 = returnDelay;
						vestPickup = vestPickup2;
						if (flag26)
						{
							goto IL_0b1c;
						}
						((VestPickup)obj3)._0024VNvpob();
						quaternion2 = (Quaternion)enumerator3;
						quaternion = quaternion3;
						enumerator10 = enumerator6;
						num10 = returnDelay;
						enumerator5 = enumerator6;
						num7 = returnDelay;
						enumerator7 = enumerator3;
					}
					obj11 = time;
					quaternion3 = quaternion2;
					enumerator6 = enumerator5;
					num4 = num7;
					enumerator3 = enumerator7;
					continue;
				}
				NullReferenceException ex2 = new NullReferenceException();
				vestPickup = null;
				goto IL_0a86;
				IL_0b50:
				NullReferenceException ex3 = new NullReferenceException();
				goto IL_0b5e;
				IL_0b5e:
				IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
				goto IL_0b6c;
				IL_0b82:
				NullReferenceException ex5 = new NullReferenceException();
				goto IL_0b90;
				IL_0b6c:
				NullReferenceException ex6 = new NullReferenceException();
				num2 = (float)quaternion;
				goto IL_0b82;
				IL_0bae:
				NullReferenceException ex7 = new NullReferenceException();
				quaternion5 = quaternion3;
				enumerator7 = enumerator9;
				goto IL_0bcc;
				IL_0be2:
				NullReferenceException ex8 = new NullReferenceException();
				quaternion3 = quaternion5;
				goto IL_0bf8;
				IL_0bf8:
				NullReferenceException ex9 = new NullReferenceException();
				num = (float)enumerator9;
				goto IL_0c0e;
				IL_0c0e:
				NullReferenceException ex10 = new NullReferenceException();
				enumerator6 = enumerator5;
				num4 = num7;
				obj = 0;
				enumerator = enumerator4;
				obj19 = 0;
				ex11 = (NullReferenceException)(&enumerator);
				goto IL_0c50;
				IL_0b90:
				NullReferenceException ex12 = new NullReferenceException();
				quaternion3 = quaternion4;
				num8 = (nint)vestPickup;
				goto IL_0bae;
				IL_0bcc:
				NullReferenceException ex13 = new NullReferenceException();
				enumerator9 = enumerator7;
				goto IL_0be2;
				IL_0a86:
				NullReferenceException ex14 = new NullReferenceException();
				goto IL_0a94;
				IL_0aa2:
				NullReferenceException ex15 = new NullReferenceException();
				goto IL_0ab0;
				IL_0ab0:
				NullReferenceException ex16 = new NullReferenceException();
				goto IL_0abe;
				IL_0abe:
				IndexOutOfRangeException ex17 = new IndexOutOfRangeException();
				quaternion6 = quaternion3;
				goto IL_0ad4;
				IL_0a94:
				NullReferenceException ex18 = new NullReferenceException();
				goto IL_0aa2;
				IL_0ad4:
				NullReferenceException ex19 = new NullReferenceException();
				quaternion3 = quaternion6;
				goto IL_0aea;
				IL_0aea:
				NullReferenceException ex20 = new NullReferenceException();
				goto IL_0af8;
				IL_0af8:
				NullReferenceException ex21 = new NullReferenceException();
				goto IL_0b06;
				IL_0b06:
				NullReferenceException ex22 = new NullReferenceException();
				quaternion4 = quaternion3;
				goto IL_0b1c;
				IL_0b1c:
				NullReferenceException ex23 = new NullReferenceException();
				goto IL_0b2a;
				IL_0b2a:
				NullReferenceException ex24 = new NullReferenceException();
				enumerator5 = enumerator6;
				num7 = num4;
				enumerator9 = enumerator3;
				goto IL_0b50;
			}
			// not recovered: Method not found @277284C
			num2 = (float)quaternion;
			obj = 0;
			enumerator = enumerator4;
			obj19 = 0;
			num = (float)enumerator3;
			num8 = unchecked((nint)null);
			ex11 = (NullReferenceException)(&enumerator);
			ex25 = (NullReferenceException)(&enumerator);
			goto IL_0a4a;
		}
		goto IL_0c50;
		IL_0c5e:
		// not recovered: Method not found @186C100
		object obj20;
		OutOfMemoryException ex26;
		if (num8 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj20 = obj19;
		}
		else
		{
			bool flag27 = num8 != 1;
			OutOfMemoryException ex27 = default;
			ex26 = ex27;
			if (flag27)
			{
				goto IL_0e01;
			}
			// not recovered: Method not found @3AE3D70
			object obj21 = default;
			obj20 = obj21;
			// not recovered: Method not found @3AE3D80
			obj19 = obj21;
		}
		// not recovered: Method not found @277284C
		bool flag28 = obj20 == null;
		num8 = unchecked((nint)null);
		ex25 = ex11;
		if (flag28)
		{
			goto IL_0a4a;
		}
		OutOfMemoryException ex28 = new OutOfMemoryException();
		num8 = unchecked((nint)null);
		ex26 = ex28;
		goto IL_0e01;
		IL_0a4a:
		bool flag29 = obj == null;
		object obj22 = !flag29;
		if (obj22 == null)
		{
			return;
		}
		goto IL_0c5e;
		IL_0e01:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0c50:
		ex25 = new NullReferenceException();
		goto IL_0c5e;
	}

	[Token(Token = "0x600118C")]
	[Address(RVA = "0x1A28DE4", Offset = "0x1A24DE4", Length = "0x124")]
	public VestArmor()
	{
		// not recovered: Unmanaged memory load: [3CD7B60]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6D68]
		object obj2 = 0;
		_ = 1062668861;
		// not recovered: Unmanaged memory load: [A1D368]
		wornScale = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1C9F0]
		absorb = 0f;
		equipDistance = 0.28f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 120;
		obj3 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj4 = this + 128;
		obj4 = list2;
		// not recovered: Method not found @1833880
		peopleLayer = 8;
		_0024PwkiKr = 0f / 0f;
		base._002Ector();
	}
}
