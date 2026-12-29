using System;
using System.Collections.Generic;
using UnityEngine;

[Token(Token = "0x20001FF")]
public class Stump : MonoBehaviour
{
	[Token(Token = "0x2000200")]
	private class _0024zlPwXP
	{
		[Token(Token = "0x400155A")]
		[FieldOffset(Offset = "0x10")]
		public SkinnedMeshRenderer _0024BsNOzT;

		[Token(Token = "0x400155B")]
		[FieldOffset(Offset = "0x18")]
		public Mesh _0024VYuNZy;

		[Token(Token = "0x400155C")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024axTbxm;

		[Token(Token = "0x60010C6")]
		[Address(RVA = "0x1A14CD4", Offset = "0x1A10CD4", Length = "0x8")]
		public _0024zlPwXP()
		{
		}
	}

	[Token(Token = "0x4001554")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<_0024zlPwXP> _0024lWjUmf;

	[Token(Token = "0x4001555")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<GameObject> _0024pCDcLN;

	[Token(Token = "0x4001556")]
	[FieldOffset(Offset = "0x30")]
	private readonly List<Mesh> _0024TnDkIc;

	[Token(Token = "0x4001557")]
	[FieldOffset(Offset = "0x38")]
	private readonly int[] _0024olMsHG;

	[Token(Token = "0x4001558")]
	[FieldOffset(Offset = "0x40")]
	private readonly Vector3[] _0024hQdbRr;

	[Token(Token = "0x4001559")]
	[FieldOffset(Offset = "0x48")]
	private Entrails _0024NVseJn;

	[Token(Token = "0x1700023A")]
	public Entrails _0024ZMneaX
	{
		[Token(Token = "0x60010C0")]
		[Address(RVA = "0x1A14CDC", Offset = "0x1A10CDC", Length = "0xAC")]
		get
		{
			object obj = this + 72;
			bool flag = (UnityEngine.Object)obj;
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				GameObject gameObject = base.gameObject;
				if ((object)gameObject == null)
				{
					return (Entrails)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [3CD5900]
				object obj3 = 0;
				// not recovered: Method not found @1E8AC94
				object obj4 = default;
				obj = obj4;
				// not recovered: Method not found @1833880
			}
			return (Entrails)obj;
		}
	}

	[Token(Token = "0x60010BB")]
	[Address(RVA = "0x1A14588", Offset = "0x1A10588", Length = "0x20")]
	public static int _0024PrIfcx(int _1)
	{
		object obj = _1 - 5;
		object obj2 = _1 - 2;
		bool flag = (nint)obj < 3;
		object obj3 = !flag;
		object obj4 = ~obj3;
		int result = ((obj4 != null) ? 1 : (-1));
		bool flag2 = (nint)obj2 < 3;
		object obj5 = !flag2;
		object obj6 = ~obj5;
		object obj7 = ~obj6;
		if (obj7 == null)
		{
			return 0;
		}
		return result;
	}

	[Token(Token = "0x60010BC")]
	[Address(RVA = "0x1A145A8", Offset = "0x1A105A8", Length = "0xE0")]
	public static int _0024REtIPr(GorillaBodyRig _1, int _2)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD7898]
				object obj = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj2 = default;
				if (!obj2)
				{
					goto IL_01ac;
				}
				if ((object)obj2 != null)
				{
					// not recovered: Unmanaged memory load: [v63 @ X0_v16 (UnityEngine.Object)+38]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v63 @ X0_v16 (UnityEngine.Object)+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v75 @ X8_v10+18]
						bool flag = (nint)0 < (nint)_2;
						object obj4 = !flag;
						// not recovered: Unmanaged memory load: [v75 @ X8_v10+18]
						object obj5 = -_2;
						bool flag2 = obj5 == null;
						object obj6 = ~obj4;
						object obj7 = obj6 | flag2;
						if (obj7 == null)
						{
							// not recovered: Unmanaged memory load: [v63 @ X0_v16 (UnityEngine.Object)+38]
							object obj8 = (nint)0 + (nint)_2;
							// not recovered: Unmanaged memory load: [v139 @ X8_v11+20]
							return 0;
						}
						goto IL_01c8;
					}
				}
			}
		}
		else
		{
			bool flag3 = (UnityEngine.Object)null;
			bool flag4 = !flag3;
			object obj9 = !flag4;
			if (obj9 == null)
			{
				goto IL_01ac;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01c8;
		IL_01c8:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (int)ex2;
		IL_01ac:
		return 0;
	}

	[Token(Token = "0x60010BD")]
	[Address(RVA = "0x1A14688", Offset = "0x1A10688", Length = "0xF8")]
	public static Vector3 _0024ZeFbnf(GorillaBodyRig _1, int _2)
	{
		bool flag;
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD7898]
				object obj = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj2 = default;
				flag = obj2;
				if (!flag)
				{
					goto IL_018f;
				}
				if ((object)obj2 != null)
				{
					// not recovered: Unmanaged memory load: [v63 @ X0_v15 (UnityEngine.Object)+40]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v63 @ X0_v15 (UnityEngine.Object)+40]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v75 @ X8_v14+18]
						bool flag2 = (nint)0 < (nint)_2;
						object obj4 = !flag2;
						// not recovered: Unmanaged memory load: [v75 @ X8_v14+18]
						object obj5 = -_2;
						bool flag3 = obj5 == null;
						object obj6 = ~obj4;
						object obj7 = obj6 | flag3;
						if (obj7 == null)
						{
							return (Vector3)flag;
						}
						goto IL_01aa;
					}
				}
			}
		}
		else
		{
			flag = (UnityEngine.Object)null;
			bool flag4 = !flag;
			object obj8 = !flag4;
			if (obj8 == null)
			{
				goto IL_018f;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01aa;
		IL_01aa:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Vector3)ex2;
		IL_018f:
		return (Vector3)flag;
	}

	[Token(Token = "0x60010BE")]
	[Address(RVA = "0x1A14780", Offset = "0x1A10780", Length = "0x27C")]
	public static bool _0024mRSvQd(GorillaBodyRig _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5, bool _6)
	{
		object obj = _2 - 5;
		object obj2 = _2 - 2;
		bool flag = (nint)obj < 3;
		object obj3 = !flag;
		object obj4 = ~obj3;
		int num = ((obj4 != null) ? 1 : (-1));
		bool flag2 = (nint)obj2 < 3;
		object obj5 = !flag2;
		object obj6 = ~obj5;
		object obj7 = ~obj6;
		int num2 = ((obj7 != null) ? num : 0);
		bool flag3 = _1;
		int num3 = num2 & 2;
		bool flag4 = num3 == 0;
		object obj8 = !flag4;
		bool result = false;
		if (obj8 == null)
		{
			bool flag5 = !flag3;
			result = false;
			if (!flag5)
			{
				int num4 = _0024REtIPr(_1, num2);
				if (num4 <= 0)
				{
					if ((object)_1 != null)
					{
						// not recovered: Unmanaged memory load: [3CD7898]
						object obj9 = 0;
						// not recovered: Method not found @1E45870
						UnityEngine.Object obj10 = default;
						bool flag6 = obj10;
						bool flag7 = !flag6;
						object obj11 = !flag7;
						UnityEngine.Object obj12 = obj10;
						if (obj11 == null)
						{
							GameObject gameObject = _1.gameObject;
							if ((object)gameObject == null)
							{
								goto IL_03ce;
							}
							// not recovered: Unmanaged memory load: [3CD78A0]
							object obj13 = 0;
							// not recovered: Method not found @1E8AC94
							UnityEngine.Object obj14 = default;
							obj12 = obj14;
						}
						if ((object)obj12 != null)
						{
							// not recovered: Unmanaged memory load: [v193 @ X23_v7 (UnityEngine.Object)+38]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v193 @ X23_v7 (UnityEngine.Object)+38]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v324 @ X8_v11+18]
								bool flag8 = (nint)num2 < (nint)0;
								object obj16 = !flag8;
								if (obj16 == null)
								{
									// not recovered: Unmanaged memory load: [v193 @ X23_v7 (UnityEngine.Object)+38]
									object obj17 = (nint)0 + (nint)num2;
									Transform transform = WarCorpse._0024sUTZbr(_1, _2);
									// not recovered: Unmanaged memory load: [v193 @ X23_v7 (UnityEngine.Object)+40]
									object obj18 = 0;
									if ((bool)transform)
									{
										if ((object)transform == null)
										{
											goto IL_03ce;
										}
										Vector3 vector = transform.InverseTransformPoint(_3);
										Vector3 vector2 = _3;
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CD4870]
										object obj19 = 0;
										object obj20 = obj19;
										// not recovered: Unmanaged memory load: [v361 @ X8_v20+98]
										object obj21 = 0;
										Vector3 vector2 = (Vector3)obj21;
									}
									// not recovered: Unmanaged memory load: [v193 @ X23_v7 (UnityEngine.Object)+40]
									if ((nint)0 == 0)
									{
										goto IL_03ce;
									}
									// not recovered: Unmanaged memory load: [v151 @ X25_v5+18]
									bool flag9 = (nint)num2 < (nint)0;
									object obj22 = !flag9;
									if (obj22 == null)
									{
										object obj23 = num2 * 12;
										// not recovered: Unmanaged memory load: [v193 @ X23_v7 (UnityEngine.Object)+40]
										object obj24 = 0 + obj23;
										// not recovered: Unmanaged memory load: [v362 @ X8_v21+4]
										_ = 0;
										// not recovered: Unmanaged memory load: [v362 @ X8_v21+8]
										_ = 0;
										if (WarCorpse._0024RDPaOs)
										{
											WarCorpse._0024dMImsH(_1, (Stump)obj12, _2, _3, _4, _5, _6);
											Wounds._0024CxyTrM(_1);
										}
										result = true;
										goto IL_0476;
									}
								}
								goto IL_03dc;
							}
						}
					}
					goto IL_03ce;
				}
				result = false;
			}
		}
		goto IL_0476;
		IL_0476:
		return result;
		IL_03ce:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03dc;
		IL_03dc:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x60010BF")]
	[Address(RVA = "0x1A149FC", Offset = "0x1A109FC", Length = "0x2D0")]
	public void _0024KKsIfJ(SkinnedMeshRenderer _1, Mesh _2)
	{
		// not recovered: Unmanaged memory load: [3CD78A8]
		object obj = 0;
		object obj2 = new object();
		object obj5;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD78B8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD78C0]
			object obj4 = 0;
			obj5 = obj2 + 16;
			obj5 = _1;
			// not recovered: Method not found @1833880
			Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj4);
			if (_0024lWjUmf != null)
			{
				bool flag = ((List<System.__Canon>)(object)_0024lWjUmf).Exists(match);
				bool flag2 = !flag;
				object obj6 = !flag2;
				if (obj6 != null)
				{
					goto IL_02ec;
				}
				// not recovered: Unmanaged memory load: [3CD78C8]
				object obj7 = 0;
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024lWjUmf;
				object obj8 = new object();
				if (obj8 != null)
				{
					object obj9 = obj8 + 16;
					obj9 = obj5;
					// not recovered: Method not found @1833880
					if (obj5 != null)
					{
						Mesh sharedMesh = ((SkinnedMeshRenderer)obj5).sharedMesh;
						object obj10 = obj8 + 24;
						obj10 = sharedMesh;
						// not recovered: Method not found @1833880
						if (obj5 != null)
						{
							bool flag3 = ((Renderer)obj5).enabled;
							if (_0024lWjUmf != null)
							{
								System.__Canon[] items = list._items;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									bool flag4 = list._size < items.Length;
									object obj11 = !flag4;
									if (obj11 == null)
									{
										int size = list._size + 1;
										list._size = size;
										bool flag5 = list._size < items.Length;
										object obj12 = !flag5;
										if (obj12 != null)
										{
											goto IL_04b9;
										}
										object obj13 = list._items + list._size;
										object obj14 = obj13 + 32;
										obj14 = obj8;
										// not recovered: Method not found @1833880
									}
									else
									{
										((List<System.__Canon>)(object)_0024lWjUmf).AddWithResize((System.__Canon)obj8);
									}
									goto IL_02ec;
								}
							}
						}
					}
				}
			}
		}
		goto IL_04ab;
		IL_02ec:
		if ((bool)_2)
		{
			if (obj5 != null)
			{
				((SkinnedMeshRenderer)obj5).sharedMesh = _2;
				List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024TnDkIc;
				if (_0024TnDkIc != null)
				{
					System.__Canon[] items2 = list2._items;
					int version2 = list2._version + 1;
					list2._version = version2;
					if (list2._items != null)
					{
						bool flag6 = list2._size < items2.Length;
						object obj15 = !flag6;
						if (obj15 == null)
						{
							int size2 = list2._size + 1;
							list2._size = size2;
							bool flag7 = list2._size < items2.Length;
							object obj16 = !flag7;
							if (obj16 == null)
							{
								object obj17 = list2._items + list2._size;
								object obj18 = obj17 + 32;
								obj18 = _2;
								// not recovered: Method not found @1833880
								return;
							}
							goto IL_04b9;
						}
						((List<System.__Canon>)(object)_0024TnDkIc).AddWithResize((System.__Canon)(object)_2);
						return;
					}
				}
			}
		}
		else if (obj5 != null)
		{
			((Renderer)obj5).enabled = false;
			return;
		}
		goto IL_04ab;
		IL_04b9:
		throw new IndexOutOfRangeException();
		IL_04ab:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04b9;
	}

	[Token(Token = "0x60010C1")]
	[Address(RVA = "0x1A14D88", Offset = "0x1A10D88", Length = "0xDC")]
	public void _0024vRUaeC(GameObject _1)
	{
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024pCDcLN;
		if (_0024pCDcLN != null)
		{
			System.__Canon[] items = list._items;
			int version = list._version + 1;
			list._version = version;
			if (list._items != null)
			{
				bool flag = list._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = list._size + 1;
					list._size = size;
					bool flag2 = list._size < items.Length;
					object obj2 = !flag2;
					if (obj2 != null)
					{
						goto IL_0190;
					}
					object obj3 = list._items + list._size;
					object obj4 = obj3 + 32;
					obj4 = _1;
					// not recovered: Method not found @1833880
				}
				else
				{
					((List<System.__Canon>)(object)_0024pCDcLN).AddWithResize((System.__Canon)(object)_1);
				}
				GameObject gameObject = base.gameObject;
				if ((object)gameObject != null)
				{
					int layer = gameObject.layer;
					if ((object)_1 != null)
					{
						_1.layer = layer;
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0190;
		IL_0190:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010C2")]
	[Address(RVA = "0x1A14E64", Offset = "0x1A10E64", Length = "0x148")]
	private unsafe void OnDestroy()
	{
		object obj3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		if (_0024TnDkIc != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024TnDkIc).GetEnumerator();
			object obj = 0;
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 == null)
				{
					obj = 1;
				}
				WarCorpse._0024VacRte(null);
			}
			// not recovered: Method not found @277284C
			obj3 = 0;
			obj4 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_0097;
		}
		ex2 = new NullReferenceException();
		goto IL_00cf;
		IL_0097:
		bool flag2 = obj3 == null;
		object obj5 = !flag2;
		if (obj5 == null)
		{
			return;
		}
		goto IL_00cf;
		IL_0227:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00cf:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			obj6 = obj4;
		}
		else
		{
			bool flag3 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag3)
			{
				goto IL_0227;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag4 = obj6 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag4)
		{
			goto IL_0097;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_0227;
	}

	[Token(Token = "0x60010C3")]
	[Address(RVA = "0x1A14FAC", Offset = "0x1A10FAC", Length = "0x8C")]
	private void Update()
	{
		if ((bool)_0024NVseJn)
		{
			float deltaTime = Time.deltaTime;
			_0024NVseJn._0024VQBqbi(deltaTime);
		}
	}

	[Token(Token = "0x60010C4")]
	[Address(RVA = "0x1A15038", Offset = "0x1A11038", Length = "0x520")]
	public unsafe static void _0024rMgyQk(GorillaBodyRig _1)
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		UnityEngine.Object obj = (UnityEngine.Object)0;
		List<System.__Canon>.Enumerator enumerator;
		UnityEngine.Object obj2;
		UnityEngine.Object obj3 = default;
		List<System.__Canon>.Enumerator enumerator3;
		object obj6 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		Mesh mesh;
		if ((bool)_1)
		{
			bool flag = (object)_1 == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
			obj2 = obj3;
			enumerator3 = (List<System.__Canon>.Enumerator)0;
			mesh = null;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CD7898]
				object obj4 = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj5 = default;
				if (!obj5)
				{
					return;
				}
				bool flag2 = (object)obj5 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				obj2 = obj3;
				enumerator3 = (List<System.__Canon>.Enumerator)0;
				mesh = null;
				obj = obj5;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v76 @ X0_v59 (UnityEngine.Object)+20]
					bool flag3 = (nint)0 == 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					obj2 = obj3;
					enumerator3 = (List<System.__Canon>.Enumerator)0;
					mesh = null;
					obj = obj5;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v76 @ X0_v59 (UnityEngine.Object)+20]
						List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)0).GetEnumerator();
						List<System.__Canon>.Enumerator enumerator5 = default;
						List<System.__Canon>.Enumerator enumerator6;
						while (enumerator3.MoveNext())
						{
							if ((object)obj3 != null)
							{
								if (!(UnityEngine.Object)(nint)obj3.m_CachedPtr)
								{
									continue;
								}
								bool flag4 = obj3.m_CachedPtr == (IntPtr)0;
								mesh = null;
								if (!flag4)
								{
									// not recovered: Unmanaged memory load: [v177 @ stack_-98 (UnityEngine.Object)+18]
									mesh = (Mesh)0;
									IntPtr cachedPtr = obj3.m_CachedPtr;
									// not recovered: Unmanaged memory load: [v177 @ stack_-98 (UnityEngine.Object)+18]
									((SkinnedMeshRenderer)(nint)cachedPtr).sharedMesh = (Mesh)0;
									bool flag5 = obj3.m_CachedPtr == (IntPtr)0;
									int num = 0;
									if (!flag5)
									{
										IntPtr cachedPtr2 = obj3.m_CachedPtr;
										// not recovered: Unmanaged memory load: [v177 @ stack_-98 (UnityEngine.Object)+20]
										((Renderer)(nint)cachedPtr2).enabled = false;
										num = 0;
										continue;
									}
									goto IL_091b;
								}
							}
							else
							{
								NullReferenceException ex = new NullReferenceException();
								mesh = null;
							}
							NullReferenceException ex2 = new NullReferenceException();
							goto IL_091b;
							IL_091b:
							NullReferenceException ex3 = new NullReferenceException();
							enumerator = (List<System.__Canon>.Enumerator)0;
							enumerator2 = (List<System.__Canon>.Enumerator)0;
							obj2 = null;
							enumerator3 = enumerator5;
							obj6 = 0;
							enumerator6 = enumerator5;
							ex4 = (NullReferenceException)(&enumerator3);
							obj = obj5;
							goto IL_096b;
						}
						// not recovered: Method not found @277284C
						enumerator = (List<System.__Canon>.Enumerator)0;
						enumerator2 = (List<System.__Canon>.Enumerator)0;
						obj2 = null;
						enumerator3 = enumerator5;
						obj6 = 0;
						enumerator6 = enumerator5;
						ex4 = (NullReferenceException)(&enumerator3);
						mesh = null;
						ex5 = (NullReferenceException)(&enumerator3);
						obj = obj5;
						goto IL_0979;
					}
				}
			}
		}
		else
		{
			bool flag6 = (UnityEngine.Object)null;
			bool flag7 = !flag6;
			object obj7 = !flag7;
			enumerator = (List<System.__Canon>.Enumerator)0;
			List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
			obj2 = obj3;
			enumerator3 = (List<System.__Canon>.Enumerator)0;
			mesh = null;
			if (obj7 == null)
			{
				return;
			}
		}
		goto IL_096b;
		IL_096b:
		ex5 = new NullReferenceException();
		goto IL_0979;
		IL_0979:
		object obj9 = default;
		List<System.__Canon>.Enumerator enumerator8 = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			object obj8;
			IndexOutOfRangeException ex7;
			if ((nint)mesh == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj2 = (UnityEngine.Object)1;
				obj8 = obj6;
			}
			else
			{
				if ((nint)mesh != 1)
				{
					// not recovered: Method not found @15D4A5C
					ex7 = ex6;
					goto IL_0a91;
				}
				// not recovered: Method not found @3AE3D70
				obj8 = obj9;
				// not recovered: Method not found @3AE3D80
				obj6 = obj9;
			}
			// not recovered: Method not found @277284C
			bool flag8 = obj8 == null;
			object obj10 = !flag8;
			if (obj10 == null)
			{
				Mesh mesh2 = (Mesh)obj2;
				mesh = null;
				ex5 = ex4;
				object obj11 = 0;
				bool flag9 = (object)mesh2 == null;
				object obj12 = !flag9;
				obj2 = mesh2;
				if (obj12 != null)
				{
					continue;
				}
				if ((nint)obj11 != 10)
				{
					bool flag10 = obj11 == null;
					object obj13 = !flag10;
					if (obj13 != null)
					{
						return;
					}
				}
				// not recovered: Unmanaged memory load: [v249 @ X20_v3 (UnityEngine.Object)+30]
				bool flag11 = (nint)0 == 0;
				obj2 = mesh2;
				if (flag11)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v249 @ X20_v3 (UnityEngine.Object)+30]
				List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)0).GetEnumerator();
				object obj14 = 0;
				while (enumerator.MoveNext())
				{
					bool flag12 = obj14 == null;
					object obj15 = !flag12;
					if (obj15 == null)
					{
						obj14 = 1;
					}
					WarCorpse._0024VacRte(mesh2);
				}
				// not recovered: Method not found @277284C
				enumerator = enumerator8;
				obj2 = null;
				obj6 = 0;
				List<System.__Canon>.Enumerator enumerator6 = enumerator8;
				ex4 = (NullReferenceException)(&enumerator);
				mesh = null;
				ex5 = (NullReferenceException)(&enumerator);
				continue;
			}
			OutOfMemoryException ex8 = new OutOfMemoryException();
			// not recovered: Method not found @15D4A5C
			mesh = null;
			ex7 = (IndexOutOfRangeException)(object)ex8;
			goto IL_0a91;
			IL_0a91:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		goto IL_096b;
	}

	[Token(Token = "0x60010C5")]
	[Address(RVA = "0x1A15558", Offset = "0x1A11558", Length = "0x198")]
	public Stump()
	{
		// not recovered: Unmanaged memory load: [3CD78D0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6AB0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5C20]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj5 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = this + 32;
		obj6 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj7 = this + 40;
		obj7 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj8 = this + 48;
		obj8 = list3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj9 = this + 56;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj11 = this + 64;
		object obj12 = default;
		obj11 = obj12;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
