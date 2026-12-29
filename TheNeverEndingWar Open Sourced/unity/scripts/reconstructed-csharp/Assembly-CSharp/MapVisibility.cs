using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001C4")]
public class MapVisibility : MonoBehaviour
{
	[Token(Token = "0x4001347")]
	[FieldOffset(Offset = "0x20")]
	public float hideBeyond;

	[Token(Token = "0x4001348")]
	[FieldOffset(Offset = "0x24")]
	public float checkEvery;

	[Token(Token = "0x4001349")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<Renderer> _0024zQbMqt;

	[Token(Token = "0x400134A")]
	[FieldOffset(Offset = "0x30")]
	private Bounds _0024QvmyUG;

	[Token(Token = "0x400134B")]
	[FieldOffset(Offset = "0x48")]
	private bool _0024PIVREI;

	[Token(Token = "0x400134C")]
	[FieldOffset(Offset = "0x49")]
	private bool _0024dYuzVA;

	[Token(Token = "0x400134D")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024MYUIWc;

	[Token(Token = "0x170001FB")]
	public bool _0024ZMneaX
	{
		[Token(Token = "0x6000F11")]
		[Address(RVA = "0x19EE9A4", Offset = "0x19EA9A4", Length = "0x8")]
		get
		{
			return _0024dYuzVA;
		}
		[Token(Token = "0x6000F12")]
		[Address(RVA = "0x19EE9AC", Offset = "0x19EA9AC", Length = "0x30")]
		set
		{
			if (_0024dYuzVA != value)
			{
				_0024dYuzVA = value;
				_0024MYUIWc = 0f;
				if (value && ~(_0024PIVREI ? 1u : 0u) == 0)
				{
					_0024slufuB(_1: true);
				}
			}
		}
	}

	[Token(Token = "0x6000F13")]
	[Address(RVA = "0x19EEB6C", Offset = "0x19EAB6C", Length = "0x314")]
	private void OnEnable()
	{
		List<Renderer> list = _0024zQbMqt;
		if (_0024zQbMqt != null)
		{
			int size = list._size;
			// not recovered: Unmanaged memory load: [3CD51F0]
			object obj = 0;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
			}
			// not recovered: Method not found @1E46204
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v187 @ X0_v8+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v187 @ X0_v8+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_0524;
				}
				// not recovered: Unmanaged memory load: [3CD7180]
				object obj4 = 0;
				object obj5 = 1;
				object obj6 = 0;
				object obj15 = default;
				object obj17 = default;
				double num4 = default;
				object obj23 = default;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj7 = !flag;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = obj2 + obj6;
					// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
						if (!((Renderer)0).enabled)
						{
							goto IL_0579;
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024zQbMqt;
						if (_0024zQbMqt != null)
						{
							System.__Canon[] items = list2._items;
							version = (int)obj4;
							int version2 = list2._version + 1;
							list2._version = version2;
							if (list2._items != null)
							{
								bool flag2 = list2._size < items.Length;
								object obj9 = !flag2;
								if (obj9 == null)
								{
									int size2 = list2._size + 1;
									list2._size = size2;
									version = items.Length;
									bool flag3 = list2._size < items.Length;
									object obj10 = !flag3;
									if (obj10 != null)
									{
										break;
									}
									object obj11 = list2._items + list2._size;
									object obj12 = obj11 + 32;
									// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
									obj12 = 0;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v422 @ X9_v7 (System.Int32)+38]
									object obj13 = 0;
									// not recovered: Unmanaged memory load: [v518 @ X8_v19+58]
									size = 0;
									List<Renderer> list3 = _0024zQbMqt;
									// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
									((List<System.__Canon>)(object)list3).AddWithResize((System.__Canon)0);
								}
								// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
								Bounds bounds = ((Renderer)0).bounds;
								object obj14 = obj15 + obj15;
								object obj16 = obj17 + obj17;
								object obj18 = obj14 * obj14;
								object obj19 = obj16 * obj16;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								double num = (double)obj18 + (double)obj19;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								double num2 = num - 1137180672.0;
								bool flag4 = num2 == 0.0;
								object obj20 = !flag4;
								bool flag5 = num > 1137180672.0;
								double num3 = 1137180672.0;
								if (!flag5)
								{
									object obj21 = obj5 & 1;
									if (obj21 != null)
									{
										// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
										Bounds bounds2 = ((Renderer)0).bounds;
										_0024QvmyUG = (Bounds)num4;
										num3 = 1137180672.0;
										num = num4;
										obj5 = 0;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v196 @ X8_v9+20]
										Bounds bounds3 = ((Renderer)0).bounds;
										object obj22 = obj23 - obj17;
										double num5 = (double)obj23 + (double)obj17;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+38]
										nint num6 = 0;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+44]
										object obj24 = num6 - 0;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+38]
										nint num7 = 0;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+44]
										object obj25 = num7 + 0;
										double num8 = num4 + (double)obj15;
										// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
										if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22))
										{
											obj24 = obj22;
										}
										object obj26 = obj25 - obj22;
										bool flag6 = (nint)obj26 < 0;
										bool flag7 = obj26 == null;
										object obj27 = obj25 ^ obj22;
										object obj28 = obj25 ^ obj26;
										object obj29 = obj27 & obj28;
										bool flag8 = (nint)obj29 < 0;
										bool flag9 = flag6 == flag8;
										object obj30 = !flag7;
										object obj31 = flag9 & obj30;
										object obj32 = ~obj31;
										if (obj32 != null)
										{
											obj25 = obj22;
										}
										// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
										// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
										object obj33 = obj25 - obj24;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+3C]
										nint num9 = 0;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+44]
										object obj34 = num9 - 0;
										double num10 = (double)obj33 * 0.5;
										object obj35 = obj34 * 63;
										double num11 = (double)obj24 + num10;
										// not recovered: Unmanaged memory load: [this @ X0 (MapVisibility)+44]
										object obj36 = 0 + obj35;
										double num12 = num11 - num10;
										double num13 = num10 + num11;
										object obj37 = obj36 - obj35;
										object obj38 = obj35 + obj36;
										// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
										if (!(num12 < num5))
										{
											num12 = num5;
										}
										double num14 = num13 - num5;
										bool flag10 = num14 < 0.0;
										bool flag11 = num14 == 0.0;
										object obj39 = num13 ^ num5;
										object obj40 = num13 ^ num14;
										object obj41 = obj39 & obj40;
										bool flag12 = (nint)obj41 < 0;
										// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
										// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
										bool flag13 = flag10 == flag12;
										obj20 = !flag11;
										object obj42 = flag13 & obj20;
										object obj43 = ~obj42;
										if (obj43 == null)
										{
											num5 = num13;
										}
										object obj44 = obj38 - obj37;
										double num15 = num5 - num12;
										object obj45 = obj44 * 63;
										num = num15 * 0.5;
										Bounds bounds4 = (Bounds)(obj37 + obj45);
										num3 = num12 + num;
										_0024QvmyUG = bounds4;
										obj5 = 0;
									}
								}
								goto IL_0579;
							}
						}
					}
					goto IL_053b;
					IL_0579:
					// not recovered: Unmanaged memory load: [v187 @ X0_v8+18]
					obj3 = 0;
					obj6++;
					object obj46 = obj6;
					// not recovered: Unmanaged memory load: [v187 @ X0_v8+18]
					if ((nint)obj46 < 0)
					{
						continue;
					}
					goto IL_0524;
				}
				goto IL_0549;
			}
		}
		goto IL_053b;
		IL_0524:
		_0024PIVREI = false;
		_0024MYUIWc = 0f;
		return;
		IL_0549:
		throw new IndexOutOfRangeException();
		IL_053b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0549;
	}

	[Token(Token = "0x6000F14")]
	[Address(RVA = "0x19EEE80", Offset = "0x19EAE80", Length = "0x14")]
	private void OnDisable()
	{
		if (~(_0024PIVREI ? 1u : 0u) == 0)
		{
			_0024slufuB(_1: true);
		}
	}

	[Token(Token = "0x6000F15")]
	[Address(RVA = "0x19EEE94", Offset = "0x19EAE94", Length = "0x114")]
	private unsafe void Update()
	{
		float time = Time.time;
		if (time < _0024MYUIWc)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + checkEvery;
		_0024MYUIWc = num;
		Camera main = Camera.main;
		if ((bool)main)
		{
			Transform transform = main.transform;
			Vector3 position = transform.position;
			Bounds bounds = (Bounds)(this + 48);
			Vector3 point = default;
			float num2 = ((Bounds*)bounds)->Internal_SqrDistance(in point);
			object obj;
			if (~(_0024dYuzVA ? 1u : 0u) == 0)
			{
				obj = 0;
			}
			else
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num3 = num2 - hideBeyond;
				bool flag = num3 < 0f;
				bool flag2 = num3 == 0f;
				object obj2 = num2 ^ hideBeyond;
				object obj3 = num2 ^ num3;
				object obj4 = obj2 & obj3;
				bool flag3 = (nint)obj4 < 0;
				bool flag4 = flag == flag3;
				object obj5 = !flag2;
				object obj6 = flag4 & obj5;
				obj = obj6;
			}
			if ((nint)obj != (_0024PIVREI ? 1 : 0))
			{
				bool _ = obj == null;
				_0024slufuB(_);
			}
		}
	}

	[Token(Token = "0x6000F16")]
	[Address(RVA = "0x19EE9DC", Offset = "0x19EA9DC", Length = "0x190")]
	private unsafe void _0024slufuB(bool _1)
	{
		bool flag = default;
		object obj = !flag;
		bool flag2 = (byte)(1 & obj) != 0;
		_0024PIVREI = flag2;
		bool flag3 = _0024zQbMqt == null;
		MapVisibility mapVisibility2 = default;
		MapVisibility mapVisibility = mapVisibility2;
		List<System.__Canon>.Enumerator enumerator2 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		List<System.__Canon>.Enumerator enumerator4;
		NullReferenceException ex2;
		if (!flag3)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024zQbMqt).GetEnumerator();
			object obj2 = 0;
			while (enumerator2.MoveNext())
			{
				bool flag4 = obj2 == null;
				object obj3 = !flag4;
				if (obj3 == null)
				{
					obj2 = 1;
				}
				if (!mapVisibility2)
				{
					continue;
				}
				if ((object)mapVisibility2 != null)
				{
					((Renderer)(object)mapVisibility2).enabled = flag;
					continue;
				}
				goto IL_00ff;
			}
			// not recovered: Method not found @277284C
			mapVisibility = null;
			enumerator2 = enumerator3;
			obj4 = 0;
			enumerator4 = enumerator3;
			flag = false;
			ex = (NullReferenceException)(&enumerator2);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00d6;
		}
		goto IL_013d;
		IL_014b:
		// not recovered: Method not found @186C100
		object obj5;
		OutOfMemoryException ex3;
		if ((flag ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			mapVisibility = (MapVisibility)1;
			obj5 = obj4;
		}
		else
		{
			bool flag5 = !flag;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag5)
			{
				goto IL_02f6;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @3AE3D80
			obj4 = obj6;
		}
		// not recovered: Method not found @277284C
		bool flag6 = obj5 == null;
		flag = false;
		ex2 = ex;
		if (flag6)
		{
			goto IL_00d6;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		flag = false;
		ex3 = ex5;
		goto IL_02f6;
		IL_00d6:
		bool flag7 = (object)mapVisibility == null;
		object obj7 = !flag7;
		if (obj7 == null)
		{
			return;
		}
		goto IL_014b;
		IL_00ff:
		NullReferenceException ex6 = new NullReferenceException();
		mapVisibility = null;
		enumerator2 = enumerator3;
		obj4 = 0;
		enumerator4 = enumerator3;
		flag = false;
		ex = (NullReferenceException)(&enumerator2);
		goto IL_013d;
		IL_013d:
		ex2 = new NullReferenceException();
		goto IL_014b;
		IL_02f6:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000F17")]
	[Address(RVA = "0x19EEFA8", Offset = "0x19EAFA8", Length = "0x94")]
	public MapVisibility()
	{
		// not recovered: Unmanaged memory load: [3CD7188]
		object obj = 0;
		// not recovered: Unmanaged memory load: [A1C650]
		hideBeyond = 0f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 40;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
