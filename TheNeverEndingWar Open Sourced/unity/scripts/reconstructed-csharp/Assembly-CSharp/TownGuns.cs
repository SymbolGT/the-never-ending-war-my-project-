using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000209")]
public class TownGuns : MonoBehaviour
{
	[Token(Token = "0x200020A")]
	private class _0024mrNcmH
	{
		[Token(Token = "0x40015AE")]
		[FieldOffset(Offset = "0x10")]
		public int _0024MxOuYj;

		[Token(Token = "0x40015AF")]
		[FieldOffset(Offset = "0x14")]
		public int _0024gRBnNR;

		[Token(Token = "0x40015B0")]
		[FieldOffset(Offset = "0x18")]
		public GameObject _0024EuoUQG;

		[Token(Token = "0x6001121")]
		[Address(RVA = "0x1A1D5E0", Offset = "0x1A195E0", Length = "0x8")]
		public _0024mrNcmH()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400159D")]
	private static TownGuns _0024aJyhko;

	[Token(Token = "0x400159E")]
	public const byte _0024NknOwF = 27;

	[Token(Token = "0x400159F")]
	public const byte _0024MyeHXs = 28;

	[Token(Token = "0x40015A0")]
	[FieldOffset(Offset = "0x20")]
	public string[] found;

	[Token(Token = "0x40015A1")]
	[FieldOffset(Offset = "0x28")]
	public Vector3[] spots;

	[Token(Token = "0x40015A2")]
	[FieldOffset(Offset = "0x30")]
	public int fewest;

	[Token(Token = "0x40015A3")]
	[FieldOffset(Offset = "0x34")]
	public int most;

	[Token(Token = "0x40015A4")]
	[FieldOffset(Offset = "0x38")]
	public float refillEvery;

	[Token(Token = "0x40015A5")]
	[FieldOffset(Offset = "0x3C")]
	public float clearOfPlayers;

	[Token(Token = "0x40015A6")]
	[FieldOffset(Offset = "0x40")]
	public float reach;

	[Token(Token = "0x40015A7")]
	[FieldOffset(Offset = "0x44")]
	public float bladeChance;

	[Token(Token = "0x40015A8")]
	[FieldOffset(Offset = "0x48")]
	private bool _0024zTxzum;

	[Token(Token = "0x40015A9")]
	[FieldOffset(Offset = "0x50")]
	private readonly List<_0024mrNcmH> _0024vUVZWk;

	[Token(Token = "0x40015AA")]
	[FieldOffset(Offset = "0x58")]
	private readonly byte[] _0024axHcUt;

	[Token(Token = "0x40015AB")]
	[FieldOffset(Offset = "0x60")]
	private byte _0024uusOEk;

	[Token(Token = "0x40015AC")]
	[FieldOffset(Offset = "0x64")]
	private float _0024FmohRy;

	[Token(Token = "0x40015AD")]
	[FieldOffset(Offset = "0x68")]
	private float _0024uFLmtC;

	[Token(Token = "0x17000246")]
	public static TownGuns _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001110")]
		[Address(RVA = "0x1A1C914", Offset = "0x1A18914", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6C68]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (TownGuns)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001111")]
		[Address(RVA = "0x1A1C95C", Offset = "0x1A1895C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6C68]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001112")]
	[Address(RVA = "0x1A1C9B4", Offset = "0x1A189B4", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6C68]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001113")]
	[Address(RVA = "0x1A1CA0C", Offset = "0x1A18A0C", Length = "0xCC")]
	private static int _0024EYtABC(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD6C68]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v5+98]
		object obj3 = 0;
		object obj4 = obj3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v37 @ X8_v7+58]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v37 @ X8_v7+58]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v37 @ X8_v7+28]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v37 @ X8_v7+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v37 @ X8_v7+30]
					int num = 0;
					// not recovered: Unmanaged memory load: [v124 @ X8_v9 (System.Int32)+34]
					int num2 = 0;
					// not recovered: Unmanaged memory load: [v124 @ X8_v9 (System.Int32)+34]
					object obj7 = (nint)0 * (nint)_1;
					object obj8 = obj7 * 954437177;
					object obj9 = obj8 >> 63;
					object obj10 = obj8 >> 34;
					int num3 = (int)(obj10 + obj9);
					// not recovered: Unmanaged memory load: [v39 @ X10_v2+18]
					object obj11 = -4;
					// not recovered: Unmanaged memory load: [v39 @ X10_v2+18]
					object obj12 = -3;
					// not recovered: Unmanaged memory load: [v124 @ X8_v9 (System.Int32)+34]
					object obj13 = -num3;
					bool flag = (nint)obj13 < 0;
					bool flag2 = obj13 == null;
					// not recovered: Unmanaged memory load: [v124 @ X8_v9 (System.Int32)+34]
					int num4 = (int)((nint)0 ^ (nint)num3);
					// not recovered: Unmanaged memory load: [v124 @ X8_v9 (System.Int32)+34]
					int num5 = 0 ^ obj13;
					int num6 = num4 & num5;
					bool flag3 = num6 < 0;
					bool flag4 = flag == flag3;
					object obj14 = !flag2;
					object obj15 = flag4 & obj14;
					object obj16 = ~obj15;
					if (obj16 != null)
					{
						num2 = num3;
					}
					bool flag5 = (nint)obj11 < 0;
					object obj17 = obj11 ^ obj11;
					object obj18 = obj11 & obj17;
					bool flag6 = (nint)obj18 < 0;
					bool flag7 = flag5 == flag6;
					object obj19 = !flag7;
					object obj20 = ~obj19;
					if (obj20 != null)
					{
						obj12 = obj11;
					}
					int num7 = obj12 >> 1;
					object obj21 = num2 - obj12;
					bool flag8 = (nint)obj21 < 0;
					int num8 = num2 ^ obj12;
					int num9 = num2 ^ obj21;
					int num10 = num8 & num9;
					bool flag9 = num10 < 0;
					int num11 = _1 + 2;
					bool flag10 = flag8 == flag9;
					object obj22 = !flag10;
					object obj23 = ~obj22;
					if (obj23 != null)
					{
						num2 = num7;
					}
					object obj24 = num11 - num2;
					bool flag11 = (nint)obj24 < 0;
					int num12 = num11 ^ num2;
					int num13 = num11 ^ obj24;
					int num14 = num12 & num13;
					bool flag12 = num14 < 0;
					bool flag13 = flag11 == flag12;
					object obj25 = !flag13;
					object obj26 = ~obj25;
					if (obj26 == null)
					{
						num2 = num11;
					}
					object obj27 = num11 - num;
					bool flag14 = (nint)obj27 < 0;
					int num15 = num11 ^ num;
					int num16 = num11 ^ obj27;
					int num17 = num15 & num16;
					bool flag15 = num17 < 0;
					bool flag16 = flag14 == flag15;
					object obj28 = !flag16;
					object obj29 = ~obj28;
					if (obj29 != null)
					{
						num = num2;
					}
					int num18 = num;
					// not recovered: Unmanaged memory load: [v43 @ X9_v2+18]
					object obj30 = (nint)num18 - (nint)0;
					bool flag17 = (nint)obj30 < 0;
					int num19 = num;
					// not recovered: Unmanaged memory load: [v43 @ X9_v2+18]
					int num20 = (int)((nint)num19 ^ (nint)0);
					int num21 = num ^ obj30;
					int num22 = num20 & num21;
					bool flag18 = num22 < 0;
					bool flag19 = flag17 == flag18;
					object obj31 = !flag19;
					object obj32 = ~obj31;
					if (obj32 == null)
					{
						return num;
					}
					// not recovered: Unmanaged memory load: [v43 @ X9_v2+18]
					return 0;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6001114")]
	[Address(RVA = "0x1A1CAD8", Offset = "0x1A18AD8", Length = "0x178")]
	public void _0024JeXmag(int _1)
	{
		_0024MFaQcv();
		Vector3[] array = spots;
		if (spots == null || array.Length == 0)
		{
			return;
		}
		int num = _0024EYtABC(_1);
		// not recovered: Unmanaged memory load: [3CD54A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v152 @ X0_v8+98]
		object obj3 = 0;
		bool flag2;
		if ((bool)(UnityEngine.Object)obj3)
		{
			float value = UnityEngine.Random.value;
			float num2 = value - bladeChance;
			bool flag = num2 < 0f;
			flag2 = flag;
		}
		else
		{
			flag2 = false;
		}
		_0024zTxzum = flag2;
		object obj4;
		do
		{
			List<_0024mrNcmH> list = _0024vUVZWk;
			if (list._size >= num)
			{
				break;
			}
			bool flag3 = _0024tryCFo(_1: false);
			bool flag4 = !flag3;
			obj4 = !flag4;
		}
		while (obj4 != null);
		float time = Time.time;
		float num3 = time + refillEvery;
		byte b = (byte)(_0024uusOEk + 1);
		_0024uusOEk = b;
		_0024uFLmtC = num3;
		_0024MXvSPm(_1: true);
	}

	[Token(Token = "0x6001115")]
	[Address(RVA = "0x1A1CDFC", Offset = "0x1A18DFC", Length = "0x248")]
	private bool _0024tryCFo(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v65 @ X0_v3+DC]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X8_v7+98]
		object obj6 = 0;
		if ((bool)(UnityEngine.Object)obj6)
		{
			object obj7 = 40;
			object obj14 = default;
			object obj16 = default;
			Vector3 vector2 = default;
			do
			{
				Vector3[] array = spots;
				if (spots != null)
				{
					object obj8 = array.Length - 255;
					bool flag = (nint)obj8 < 0;
					int num = array.Length ^ 0xFF;
					int num2 = array.Length ^ obj8;
					int num3 = num & num2;
					bool flag2 = num3 < 0;
					bool flag3 = flag == flag2;
					object obj9 = !flag3;
					object obj10 = ~obj9;
					int maxExclusive = ((obj10 != null) ? 255 : array.Length);
					int num4 = UnityEngine.Random.Range(0, maxExclusive);
					_0024mrNcmH obj11 = _0024bNSnyG(num4);
					bool flag4 = obj11 == null;
					object obj12 = !flag4;
					if (obj12 != null)
					{
						goto IL_036b;
					}
					bool flag5 = !_1;
					object obj13 = obj14;
					object obj15 = obj16;
					Vector3 vector = vector2;
					object obj17 = obj5;
					if (!flag5)
					{
						Vector3[] array2 = spots;
						if (spots == null)
						{
							goto IL_0534;
						}
						obj17 = array2.Length;
						bool flag6 = num4 < array2.Length;
						object obj18 = !flag6;
						if (obj18 != null)
						{
							goto IL_0542;
						}
						object obj19 = num4 * 12;
						object obj20 = (object)spots + obj19;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+20]
						vector = (Vector3)0;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+24]
						obj15 = 0;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+28]
						obj13 = 0;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+20]
						bool flag7 = _0024WTJpHD((Vector3)0);
						bool flag8 = !flag7;
						object obj21 = !flag8;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+28]
						obj14 = 0;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+24]
						obj16 = 0;
						// not recovered: Unmanaged memory load: [v413 @ X8_v28+20]
						vector2 = (Vector3)0;
						obj5 = array2.Length;
						if (obj21 != null)
						{
							goto IL_036b;
						}
					}
					bool flag9 = (byte)(~(_0024zTxzum ? 1u : 0u)) != 0;
					object obj22 = !flag9;
					if (obj22 != null)
					{
						_0024zTxzum = false;
						int num5 = 250;
						object obj23 = 0;
						goto IL_05d6;
					}
					string[] array3 = found;
					if (found != null)
					{
						int num6 = UnityEngine.Random.Range(0, array3.Length);
						bool flag10 = num6 < array3.Length;
						object obj24 = !flag10;
						if (obj24 != null)
						{
							goto IL_0542;
						}
						if (obj6 != null)
						{
							object obj25 = found + num6;
							// not recovered: Unmanaged memory load: [v412 @ X8_v26+20]
							int num7 = ((Armory)obj6)._0024FSEhaq((string)0);
							_0024zTxzum = false;
							int num8 = (int)(num7 & 0x80000000L);
							bool flag11 = num8 == 0;
							obj14 = obj13;
							obj16 = obj15;
							vector2 = vector;
							obj5 = obj17;
							if (!flag11)
							{
								goto IL_036b;
							}
							int num5 = num7;
							object obj23 = 0;
							goto IL_05d6;
						}
					}
				}
				goto IL_0534;
				IL_0534:
				NullReferenceException ex = new NullReferenceException();
				goto IL_0542;
				IL_036b:
				obj7--;
				continue;
				IL_0542:
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
				return (byte)(int)ex2 != 0;
				IL_05d6:
				// not recovered: Unmanaged memory load: [3CD79A8]
				object obj26 = 0;
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024vUVZWk;
				object obj27 = new object();
				if (obj27 != null && _0024vUVZWk != null)
				{
					System.__Canon[] items = list._items;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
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
								goto IL_0542;
							}
							object obj30 = list._items + list._size;
							object obj31 = obj30 + 32;
							obj31 = obj27;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)_0024vUVZWk).AddWithResize((System.__Canon)obj27);
						}
						return true;
					}
				}
				goto IL_0534;
			}
			while ((nint)obj7 != 1);
		}
		return false;
	}

	[Token(Token = "0x6001116")]
	[Address(RVA = "0x1A1D16C", Offset = "0x1A1916C", Length = "0x474")]
	private unsafe bool _0024WTJpHD(Vector3 _1)
	{
		Camera main = Camera.main;
		float num = clearOfPlayers * clearOfPlayers;
		bool flag = main;
		bool flag2 = !flag;
		object obj2 = default;
		object obj = obj2;
		object obj4 = default;
		object obj3 = obj4;
		Vector3 vector = _1;
		if (flag2)
		{
			goto IL_01c3;
		}
		Camera main2 = Camera.main;
		bool flag3 = (object)main2 == null;
		obj = obj2;
		obj3 = obj4;
		vector = _1;
		object obj5 = 0;
		bool flag7 = default;
		object obj11;
		if (!flag3)
		{
			Transform transform = main2.transform;
			bool flag4 = (object)transform == null;
			obj = obj2;
			obj3 = obj4;
			vector = _1;
			obj5 = 0;
			if (!flag4)
			{
				Vector3 position = transform.position;
				object obj6 = _1 - _1;
				object obj7 = obj4 - obj4;
				obj = obj2 - obj2;
				object obj8 = obj6 * obj6;
				object obj9 = obj7 * obj7;
				object obj10 = obj8 + obj9;
				obj3 = obj * obj;
				vector = (Vector3)(obj3 + obj10);
				float num2 = (float)vector - num;
				bool flag5 = num2 < 0f;
				bool flag6 = num2 == 0f;
				flag7 = vector >= (object)num;
				if (flag7)
				{
					goto IL_01c3;
				}
				obj11 = 1;
				goto IL_0a4d;
			}
		}
		goto IL_0895;
		IL_0863:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0871;
		IL_0847:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0855;
		IL_0855:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0863;
		IL_01c3:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v220 @ X0_v41+98]
		object obj14 = 0;
		UnityEngine.Object obj15 = (UnityEngine.Object)obj14;
		if ((bool)(UnityEngine.Object)obj14)
		{
			bool flag8 = obj14 == null;
			obj5 = 0;
			if (!flag8)
			{
				// not recovered: Unmanaged memory load: [v199 @ X19_v14 (UnityEngine.Object)+50]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v199 @ X19_v14 (UnityEngine.Object)+50]
				bool flag9 = (nint)0 == 0;
				obj5 = 0;
				if (!flag9)
				{
					object obj17 = obj16;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v367 @ X8_v24+126]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [v367 @ X8_v24+126]
					if ((nint)0 == 0)
					{
						goto IL_0333;
					}
					// not recovered: Unmanaged memory load: [v367 @ X8_v24+90]
					object obj20 = (nint)0 + (nint)8;
					bool flag10 = flag7;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v530 @ X10_v38-8]
						float num2 = 0f - (float)obj18;
						bool flag5 = num2 < 0f;
						// not recovered: Unmanaged memory load: [v530 @ X10_v38-8]
						if (0 == (nint)obj18)
						{
							break;
						}
						obj19--;
						num2 = (float)obj19 - 1f;
						flag5 = num2 < 0f;
						bool flag6 = num2 == 0f;
						obj18 = obj20 + 16;
						flag7 = (nint)obj19 != 1;
						obj20 = obj18;
						flag10 = flag7;
						if (flag7)
						{
							continue;
						}
						goto IL_0333;
					}
					object obj21 = obj17 + obj20;
					object obj22 = obj21 + 304;
					obj18 = obj20;
					flag7 = flag10;
					goto IL_0afc;
				}
			}
			goto IL_0895;
		}
		obj11 = 0;
		goto IL_0a4d;
		IL_0d90:
		OutOfMemoryException ex4 = default;
		bool flag11 = ex4 == null;
		object obj23 = !flag11;
		object obj24 = default;
		if (obj23 == null)
		{
			bool flag12 = obj24 == null;
			object obj25 = !flag12;
			OutOfMemoryException ex5 = ex4;
			if (obj25 == null)
			{
				goto IL_0a4d;
			}
		}
		else
		{
			OutOfMemoryException ex5 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex7 = default;
		NullReferenceException ex6 = ex7;
		goto IL_0ce8;
		IL_0ce8:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0d2f:
		// not recovered: Unmanaged memory load: [v751 @ X0_v19+8]
		obj5 = 0;
		// not recovered: Indirect call: [v751 @ X0_v19] (should have been resolved before IL gen)
		goto IL_0d90;
		IL_09e5:
		// not recovered: Method not found @186D9C8
		object obj26 = 0;
		goto IL_0d2f;
		IL_0a4d:
		return (byte)(obj11 & 1) != 0;
		IL_0895:
		NullReferenceException ex8 = new NullReferenceException();
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj24 = 1;
		}
		else
		{
			bool flag13 = (nint)obj5 != 1;
			ex6 = ex8;
			if (flag13)
			{
				goto IL_0ce8;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj27 = default;
			ex4 = (OutOfMemoryException)obj27;
		}
		goto IL_0933;
		IL_0c86:
		object obj29 = default;
		object obj28 = obj29;
		if (obj29 != null)
		{
			object obj30 = obj28;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v551 @ X8_v10+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v551 @ X8_v10+126]
			if ((nint)0 == 0)
			{
				goto IL_09e5;
			}
			// not recovered: Unmanaged memory load: [v551 @ X8_v10+90]
			object obj33 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v677 @ X10_v10-8]
				if (0 == (nint)obj31)
				{
					break;
				}
				obj32--;
				obj33 += 16;
				if ((nint)obj32 != 1)
				{
					continue;
				}
				goto IL_09e5;
			}
			object obj34 = obj30 + obj33;
			object obj35 = obj34 + 304;
			goto IL_0d2f;
		}
		goto IL_0d90;
		IL_0871:
		NullReferenceException ex9 = new NullReferenceException();
		object obj36 = default;
		obj29 = (object)(&obj36);
		ex4 = null;
		obj24 = 0;
		goto IL_0895;
		IL_0333:
		// not recovered: Method not found @186D9C8
		obj26 = 0;
		goto IL_0afc;
		IL_0afc:
		// not recovered: Unmanaged memory load: [v594 @ X0_v44+8]
		obj5 = 0;
		// not recovered: Indirect call: [v594 @ X0_v44] (should have been resolved before IL gen)
		object obj37 = default;
		if (obj37 == null)
		{
			goto IL_0847;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj38 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj39 = 0;
		object obj40 = obj26;
		object obj41 = obj;
		object obj42 = obj3;
		Vector3 vector2 = vector;
		object obj43 = obj37;
		object obj50 = default;
		UnityEngine.Object obj56 = default;
		while (true)
		{
			object obj44 = obj43;
			// not recovered: Unmanaged memory load: [v716 @ X8_v33+126]
			object obj45 = 0;
			// not recovered: Unmanaged memory load: [v716 @ X8_v33+126]
			if ((nint)0 == 0)
			{
				goto IL_047b;
			}
			// not recovered: Unmanaged memory load: [v716 @ X8_v33+90]
			object obj46 = (nint)0 + (nint)8;
			bool flag14 = flag7;
			object obj18;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v820 @ X10_v33-8]
				float num2 = 0f - (float)obj38;
				bool flag5 = num2 < 0f;
				// not recovered: Unmanaged memory load: [v820 @ X10_v33-8]
				if (0 == (nint)obj38)
				{
					break;
				}
				obj45--;
				num2 = (float)obj45 - 1f;
				flag5 = num2 < 0f;
				bool flag6 = num2 == 0f;
				obj18 = obj46 + 16;
				flag7 = (nint)obj45 != 1;
				obj46 = obj18;
				flag14 = flag7;
				if (flag7)
				{
					continue;
				}
				goto IL_047b;
			}
			object obj47 = obj44 + obj46;
			object obj48 = obj47 + 304;
			obj26 = obj40;
			obj18 = obj46;
			flag7 = flag14;
			goto IL_0b85;
			IL_0b85:
			// not recovered: Unmanaged memory load: [v847 @ X0_v56+8]
			obj5 = 0;
			// not recovered: Indirect call: [v847 @ X0_v56] (should have been resolved before IL gen)
			object obj49 = obj50 & 1;
			bool flag15 = obj49 == null;
			obj29 = (object)(&obj36);
			ex4 = null;
			obj24 = 0;
			obj = obj41;
			obj3 = obj42;
			vector = vector2;
			if (flag15)
			{
				break;
			}
			bool flag16 = obj37 == null;
			obj = obj41;
			obj3 = obj42;
			vector = vector2;
			if (flag16)
			{
				goto IL_0855;
			}
			object obj51 = obj37;
			// not recovered: Unmanaged memory load: [v851 @ X8_v36+126]
			object obj52 = 0;
			// not recovered: Unmanaged memory load: [v851 @ X8_v36+126]
			if ((nint)0 == 0)
			{
				goto IL_05e2;
			}
			// not recovered: Unmanaged memory load: [v851 @ X8_v36+90]
			object obj53 = (nint)0 + (nint)8;
			bool flag17 = flag7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v885 @ X10_v28-8]
				float num2 = 0f - (float)obj39;
				bool flag5 = num2 < 0f;
				// not recovered: Unmanaged memory load: [v885 @ X10_v28-8]
				if (0 == (nint)obj39)
				{
					break;
				}
				obj52--;
				num2 = (float)obj52 - 1f;
				flag5 = num2 < 0f;
				bool flag6 = num2 == 0f;
				obj18 = obj53 + 16;
				flag7 = (nint)obj52 != 1;
				obj53 = obj18;
				flag17 = flag7;
				if (flag7)
				{
					continue;
				}
				goto IL_05e2;
			}
			object obj54 = obj51 + obj53;
			object obj55 = obj54 + 304;
			obj18 = obj53;
			flag7 = flag17;
			goto IL_0c49;
			IL_0c49:
			// not recovered: Indirect call: [v909 @ X0_v59] (should have been resolved before IL gen)
			bool flag18 = obj56;
			bool flag19 = !flag18;
			object obj57 = 0;
			if (!flag19)
			{
				bool flag20 = (object)obj56 == null;
				obj = obj41;
				obj3 = obj42;
				vector = vector2;
				obj5 = 0;
				if (flag20)
				{
					goto IL_0863;
				}
				// not recovered: Unmanaged memory load: [v913 @ X0_v61 (UnityEngine.Object)+38]
				bool flag21 = (UnityEngine.Object)0;
				bool flag22 = !flag21;
				obj57 = 0;
				if (!flag22)
				{
					// not recovered: Unmanaged memory load: [v913 @ X0_v61 (UnityEngine.Object)+38]
					bool flag23 = (nint)0 == 0;
					obj = obj41;
					obj3 = obj42;
					vector = vector2;
					obj5 = 0;
					if (flag23)
					{
						goto IL_0871;
					}
					// not recovered: Unmanaged memory load: [v913 @ X0_v61 (UnityEngine.Object)+38]
					Vector3 position2 = ((Transform)0).position;
					object obj58 = vector2 - _1;
					object obj59 = obj42 - obj4;
					obj41 -= obj2;
					object obj60 = obj58 * obj58;
					object obj61 = obj59 * obj59;
					object obj62 = obj60 + obj61;
					obj42 = obj41 * obj41;
					vector2 = (Vector3)(obj42 + obj62);
					float num2 = (float)vector2 - num;
					bool flag5 = vector2 < (object)num;
					bool flag6 = num2 == 0f;
					obj57 = 0;
					obj29 = (object)(&obj36);
					ex4 = null;
					obj24 = 0;
					obj = obj41;
					obj3 = obj42;
					vector = vector2;
					obj5 = 0;
					obj11 = obj50;
					if (flag5)
					{
						goto IL_0c86;
					}
				}
			}
			bool flag24 = obj37 == null;
			object obj63 = !flag24;
			obj = obj41;
			obj3 = obj42;
			vector = vector2;
			obj5 = obj57;
			obj40 = obj26;
			obj43 = obj37;
			if (obj63 != null)
			{
				continue;
			}
			goto IL_0847;
			IL_05e2:
			// not recovered: Method not found @186D9C8
			obj26 = 0;
			goto IL_0c49;
			IL_047b:
			// not recovered: Method not found @186D9C8
			obj26 = 0;
			goto IL_0b85;
		}
		goto IL_0933;
		IL_0933:
		obj11 = 0;
		goto IL_0c86;
	}

	[Token(Token = "0x6001117")]
	[Address(RVA = "0x1A1D058", Offset = "0x1A19058", Length = "0x114")]
	private unsafe _0024mrNcmH _0024bNSnyG(int _1)
	{
		_0024mrNcmH result;
		object obj = default;
		object obj2 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		int num = default;
		if (_0024vUVZWk != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024vUVZWk).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			if (!enumerator2.MoveNext())
			{
				result = null;
				// not recovered: Method not found @277284C
				obj = 0;
				obj2 = 0;
				ex = (NullReferenceException)(&enumerator2);
				num = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_0075;
			}
			_0024mrNcmH obj3 = null;
			NullReferenceException ex3 = new NullReferenceException();
			obj = 0;
			obj2 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num = 0;
		}
		ex2 = new NullReferenceException();
		goto IL_00e1;
		IL_00e1:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex4;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj2;
		}
		else
		{
			bool flag = num != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag)
			{
				goto IL_025a;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj2 = obj5;
		}
		// not recovered: Method not found @277284C
		bool flag2 = obj4 == null;
		result = null;
		num = 0;
		ex2 = ex;
		if (flag2)
		{
			goto IL_0075;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num = 0;
		ex4 = ex6;
		goto IL_025a;
		IL_025a:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		_0024mrNcmH result2 = default;
		return result2;
		IL_0075:
		bool flag3 = obj == null;
		object obj6 = !flag3;
		if (obj6 == null)
		{
			return result;
		}
		goto IL_00e1;
	}

	[Token(Token = "0x6001118")]
	[Address(RVA = "0x1A1CC50", Offset = "0x1A18C50", Length = "0x1AC")]
	public unsafe void _0024MFaQcv()
	{
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj2 = default;
		object obj4 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		List<System.__Canon>.Enumerator enumerator4;
		if (_0024vUVZWk != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024vUVZWk).GetEnumerator();
			object obj = 0;
			while (enumerator2.MoveNext())
			{
				if (obj2 != null)
				{
					bool flag = obj == null;
					object obj3 = !flag;
					if (obj3 == null)
					{
						obj = 1;
					}
					// not recovered: Unmanaged memory load: [v208 @ stack_-58_v3+18]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v208 @ stack_-58_v3+18]
						UnityEngine.Object.Destroy((UnityEngine.Object)0);
					}
					continue;
				}
				goto IL_019d;
			}
			// not recovered: Method not found @277284C
			obj4 = 0;
			enumerator2 = enumerator3;
			obj2 = 0;
			enumerator4 = enumerator3;
			num = unchecked((nint)null);
			ex = (NullReferenceException)(&enumerator2);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00da;
		}
		goto IL_01db;
		IL_01db:
		ex2 = new NullReferenceException();
		goto IL_01e9;
		IL_01e9:
		// not recovered: Method not found @186C100
		object obj5;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj5 = obj4;
		}
		else
		{
			bool flag2 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_0368;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @3AE3D80
			obj4 = obj6;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj5 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag3)
		{
			goto IL_00da;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_0368;
		IL_00da:
		bool flag4 = obj2 == null;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			List<_0024mrNcmH> list = _0024vUVZWk;
			if (_0024vUVZWk != null)
			{
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				if (list._size >= 1)
				{
					Array.Clear(list._items, 0, list._size);
				}
				return;
			}
			goto IL_01db;
		}
		goto IL_01e9;
		IL_0368:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_019d:
		NullReferenceException ex6 = new NullReferenceException();
		obj4 = 0;
		enumerator2 = enumerator3;
		obj2 = 0;
		enumerator4 = enumerator3;
		num = unchecked((nint)null);
		ex = (NullReferenceException)(&enumerator2);
		goto IL_01db;
	}

	[Token(Token = "0x6001119")]
	[Address(RVA = "0x1A1D044", Offset = "0x1A19044", Length = "0x14")]
	private void _0024AhOwlI()
	{
		byte b = (byte)(_0024uusOEk + 1);
		_0024uusOEk = b;
		_0024MXvSPm(_1: true);
	}

	[Token(Token = "0x600111A")]
	[Address(RVA = "0x1A1D5E8", Offset = "0x1A195E8", Length = "0x360")]
	private unsafe void _0024MXvSPm(bool _1)
	{
		float time = Time.time;
		byte[] array = _0024axHcUt;
		float num = time + 3f;
		_0024FmohRy = num;
		bool flag = _0024axHcUt == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		bool flag2 = _1;
		object obj13 = default;
		int num2;
		int num3 = default;
		object obj17 = default;
		IndexOutOfRangeException ex8 = default;
		IndexOutOfRangeException ex9;
		if (!flag)
		{
			IndexOutOfRangeException ex = (IndexOutOfRangeException)array.Length;
			bool flag3 = array.Length == 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			flag2 = _1;
			if (flag3)
			{
				goto IL_05ff;
			}
			array[0] = 27;
			byte[] array2 = _0024axHcUt;
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v226 @ X8_v28+98]
			object obj5 = 0;
			object obj6 = obj5;
			bool flag4 = obj5 == null;
			obj = obj2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			flag2 = _1;
			ex = (IndexOutOfRangeException)27;
			if (!flag4)
			{
				bool flag5 = _0024axHcUt == null;
				obj = obj2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				flag2 = _1;
				ex = (IndexOutOfRangeException)27;
				if (!flag5)
				{
					ex = (IndexOutOfRangeException)array2.Length;
					object obj7 = array2.Length & 0xFFFFFFFEL;
					bool flag6 = obj7 == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					flag2 = _1;
					if (flag6)
					{
						goto IL_05ff;
					}
					// not recovered: Unmanaged memory load: [v176 @ X8_v30+90]
					array2[1] = 0;
					byte[] array3 = _0024axHcUt;
					bool flag7 = _0024axHcUt == null;
					obj = obj2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					flag2 = _1;
					if (!flag7)
					{
						ex = (IndexOutOfRangeException)array3.Length;
						bool flag8 = array3.Length < 2;
						object obj8 = !flag8;
						object obj9 = array3.Length - 2;
						bool flag9 = obj9 == null;
						object obj10 = ~obj8;
						object obj11 = obj10 | flag9;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag2 = _1;
						if (obj11 != null)
						{
							goto IL_05ff;
						}
						array3[2] = _0024uusOEk;
						List<_0024mrNcmH> list = _0024vUVZWk;
						bool flag10 = _0024vUVZWk == null;
						obj = obj2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag2 = _1;
						ex = (IndexOutOfRangeException)_0024uusOEk;
						if (!flag10)
						{
							byte[] array4 = _0024axHcUt;
							bool flag11 = _0024axHcUt == null;
							obj = obj2;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag2 = _1;
							ex = (IndexOutOfRangeException)(object)_0024axHcUt;
							if (!flag11)
							{
								object obj12 = array4.Length & 0xFFFFFFFCL;
								bool flag12 = obj12 == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								flag2 = _1;
								ex = (IndexOutOfRangeException)(object)_0024axHcUt;
								if (flag12)
								{
									goto IL_05ff;
								}
								array4[3] = (byte)list._size;
								bool flag13 = _0024vUVZWk == null;
								obj = obj2;
								enumerator = (List<System.__Canon>.Enumerator)0;
								flag2 = _1;
								ex = (IndexOutOfRangeException)(object)_0024axHcUt;
								if (!flag13)
								{
									// not recovered: Unmanaged memory load: [3CD4C58]
									obj13 = 0;
									List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024vUVZWk).GetEnumerator();
									ex = (IndexOutOfRangeException)(&enumerator);
									num2 = 4;
									float num4 = default;
									while (enumerator.MoveNext())
									{
										num3 = num2 + 1;
										if (obj2 == null)
										{
											goto IL_059a;
										}
										byte[] array5 = _0024axHcUt;
										bool flag14 = _0024axHcUt == null;
										ex = (IndexOutOfRangeException)(object)_0024axHcUt;
										if (!flag14)
										{
											bool flag15 = num2 < array5.Length;
											object obj14 = !flag15;
											if (obj14 == null)
											{
												object obj15 = _0024axHcUt + num2;
												// not recovered: Unmanaged memory load: [v296 @ stack_-68_v3+10]
												_ = 0;
												byte[] array6 = _0024axHcUt;
												bool flag16 = _0024axHcUt == null;
												array5 = _0024axHcUt;
												if (!flag16)
												{
													bool flag17 = num3 < array6.Length;
													object obj16 = !flag17;
													ex = (IndexOutOfRangeException)(object)_0024axHcUt;
													if (obj16 == null)
													{
														ex = (IndexOutOfRangeException)(_0024axHcUt + num3);
														num2 += 2;
														IndexOutOfRangeException ex2 = ex;
														// not recovered: Unmanaged memory load: [v296 @ stack_-68_v3+14]
														((Exception)ex2)._data = (IDictionary)0;
														continue;
													}
													goto IL_058c;
												}
											}
											else
											{
												IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
											}
											NullReferenceException ex4 = new NullReferenceException();
											ex = (IndexOutOfRangeException)(object)array5;
											goto IL_058c;
										}
										goto IL_05a8;
										IL_058c:
										IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
										goto IL_059a;
										IL_059a:
										NullReferenceException ex6 = new NullReferenceException();
										goto IL_05a8;
										IL_05a8:
										NullReferenceException ex7 = new NullReferenceException();
										obj = 0;
										enumerator = (List<System.__Canon>.Enumerator)num4;
										obj17 = 0;
										flag2 = false;
										ex8 = (IndexOutOfRangeException)(&enumerator);
										num = num4;
										goto IL_05e9;
									}
									// not recovered: Method not found @277284C
									obj = 0;
									enumerator = (List<System.__Canon>.Enumerator)num4;
									obj17 = 0;
									flag2 = false;
									ex8 = (IndexOutOfRangeException)(&enumerator);
									num = num4;
									ex9 = (IndexOutOfRangeException)(&enumerator);
									goto IL_04e2;
								}
							}
						}
					}
				}
			}
		}
		goto IL_05e9;
		IL_05ff:
		ex9 = new IndexOutOfRangeException();
		goto IL_060d;
		IL_04e2:
		bool flag18 = obj == null;
		object obj18 = !flag18;
		obj2 = obj;
		if (obj18 == null)
		{
			object obj19 = obj13;
			// not recovered: Unmanaged memory load: [v453 @ X0_v30+98]
			IndexOutOfRangeException ex = (IndexOutOfRangeException)0;
			if (!(UnityEngine.Object)(object)ex)
			{
				return;
			}
			object obj20 = obj13;
			// not recovered: Unmanaged memory load: [v532 @ X0_v37+98]
			object obj21 = 0;
			bool flag19 = obj21 == null;
			num3 = 66646016;
			flag2 = false;
			if (!flag19)
			{
				((PlayerNetwork)obj21)._0024JyIUcS(_0024axHcUt, num2, _1);
				return;
			}
			goto IL_05e9;
		}
		goto IL_060d;
		IL_060d:
		// not recovered: Method not found @186C100
		object obj22;
		OutOfMemoryException ex10;
		if ((flag2 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj22 = obj17;
		}
		else
		{
			bool flag20 = !flag2;
			OutOfMemoryException ex11 = default;
			ex10 = ex11;
			if (flag20)
			{
				goto IL_0847;
			}
			// not recovered: Method not found @3AE3D70
			object obj23 = default;
			obj22 = obj23;
			// not recovered: Method not found @3AE3D80
			obj17 = obj23;
		}
		// not recovered: Method not found @277284C
		bool flag21 = obj22 == null;
		obj = obj2;
		flag2 = false;
		ex9 = ex8;
		num2 = num3;
		if (flag21)
		{
			goto IL_04e2;
		}
		OutOfMemoryException ex12 = new OutOfMemoryException();
		flag2 = false;
		ex10 = ex12;
		goto IL_0847;
		IL_05e9:
		NullReferenceException ex13 = new NullReferenceException();
		obj2 = obj;
		goto IL_05ff;
		IL_0847:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x600111B")]
	[Address(RVA = "0x1A1D948", Offset = "0x1A19948", Length = "0x404")]
	public void _0024eRlIJj(byte[] _1, int _2)
	{
		int num = default;
		if (num < 4)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v239 @ X8_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		byte b2;
		if (_1 != null)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v538 @ X8_v13+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				byte b = _1[1];
				// not recovered: Unmanaged memory load: [v446 @ X8_v15+90]
				if ((nint)(int)b != 0)
				{
					return;
				}
				if (_1[0] == 28)
				{
					bool flag = num < 8;
					object obj7 = !flag;
					object obj8 = ~obj7;
					if (obj8 != null)
					{
						return;
					}
					bool flag2 = _1.Length < 4;
					object obj9 = !flag2;
					object obj10 = _1.Length - 4;
					bool flag3 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag3;
					if (obj12 == null)
					{
						bool flag4 = _1.Length < 6;
						object obj13 = !flag4;
						object obj14 = _1.Length - 6;
						bool flag5 = obj14 == null;
						object obj15 = ~obj13;
						object obj16 = obj15 | flag5;
						if (obj16 == null)
						{
							int num2 = _1[4] | _1[5];
							int num3 = num2 | _1[6];
							int num4 = num3 | _1[7];
							string _3 = Traitors._0024nsvnMH();
							uint num5 = Traitors._0024uQCQau(_3);
							if (num5 == (uint)num4)
							{
								object obj17 = obj;
								// not recovered: Unmanaged memory load: [v690 @ X8_v51+98]
								object obj18 = 0;
								if (obj18 != null)
								{
									((Traitors)obj18)._0024hTfbEL((int)_1[3]);
									return;
								}
								goto IL_0a7d;
							}
							return;
						}
					}
				}
				else
				{
					bool flag6 = _1.Length < 3;
					object obj19 = !flag6;
					object obj20 = _1.Length - 3;
					bool flag7 = obj20 == null;
					object obj21 = ~obj19;
					object obj22 = obj21 | flag7;
					if (obj22 == null)
					{
						b2 = _1[3];
						int num6 = _1[3] << 1;
						object obj23 = num6 + 4;
						bool flag8 = (nint)obj23 < num;
						object obj24 = !flag8;
						object obj25 = obj23 - num;
						bool flag9 = obj25 == null;
						object obj26 = !flag9;
						object obj27 = obj24 & obj26;
						if (obj27 != null)
						{
							return;
						}
						List<_0024mrNcmH> list = _0024vUVZWk;
						if (_0024vUVZWk == null)
						{
							goto IL_0a7d;
						}
						int size = list._size;
						byte b3 = _1[2];
						if (list._size >= 1)
						{
							size = _1[2] - _0024uusOEk;
							int num7 = size & 0x80;
							bool flag10 = num7 == 0;
							object obj28 = !flag10;
							if (obj28 != null)
							{
								return;
							}
						}
						_0024uusOEk = b3;
						int num8 = list._size;
						int num9 = list._size - 1;
						if (list._size < 1)
						{
							goto IL_0768;
						}
						int num10 = b2 << 1;
						byte b4 = b3;
						object obj29 = default;
						object obj32 = default;
						while (true)
						{
							bool flag11 = b2 == 0;
							bool flag12 = (byte)num8 != 0;
							if (!flag11)
							{
								obj29 = 0;
								obj = 0;
								while (true)
								{
									b4 = (byte)(obj29 + 4);
									bool flag13 = b4 < _1.Length;
									object obj30 = !flag13;
									if (obj30 != null)
									{
										break;
									}
									if (_0024vUVZWk != null)
									{
										object obj31 = (object)_1 + obj29;
										// not recovered: Unmanaged memory load: [v439 @ X8_v38+24]
										obj32 = 0;
										System.__Canon _Canon = ((List<System.__Canon>)(object)_0024vUVZWk)[num9];
										if (_Canon != null)
										{
											// not recovered: Unmanaged memory load: [v421 @ X0_v32 (System.__Canon)+10]
											flag12 = false;
											// not recovered: Unmanaged memory load: [v421 @ X0_v32 (System.__Canon)+10]
											nint num11 = 0;
											// not recovered: Unmanaged memory load: [v439 @ X8_v38+24]
											bool flag14 = num11 != 0;
											num = 0;
											if (flag14)
											{
												goto IL_0b19;
											}
											b4 = (byte)(obj29 + 5);
											bool flag15 = b4 < _1.Length;
											object obj33 = !flag15;
											if (obj33 != null)
											{
												break;
											}
											if (_0024vUVZWk != null)
											{
												object obj34 = (object)_1 + obj29;
												// not recovered: Unmanaged memory load: [v441 @ X8_v42+25]
												obj32 = 0;
												System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024vUVZWk)[num9];
												if (_Canon2 != null)
												{
													// not recovered: Unmanaged memory load: [v423 @ X0_v35 (System.__Canon)+14]
													nint num12 = 0;
													// not recovered: Unmanaged memory load: [v441 @ X8_v42+25]
													object obj35 = num12 - 0;
													bool flag16 = obj35 == null;
													obj = flag16 | obj;
													num = 0;
													flag12 = flag16;
													goto IL_0b19;
												}
											}
										}
									}
									goto IL_0a7d;
									IL_0b19:
									obj29 += 2;
									if (num10 != (nint)obj29)
									{
										continue;
									}
									goto IL_064a;
								}
								break;
							}
							goto IL_06a8;
							IL_06a8:
							object obj36;
							object obj37;
							object obj38;
							if (_0024vUVZWk != null)
							{
								System.__Canon _4 = ((List<System.__Canon>)(object)_0024vUVZWk)[num9];
								_0024bEUNGr((_0024mrNcmH)(object)_4);
								num = 0;
								obj36 = obj29;
								obj37 = obj32;
								obj38 = obj;
								b3 = b4;
								num8 = (flag12 ? 1 : 0);
								goto IL_071a;
							}
							goto IL_0a7d;
							IL_071a:
							num9--;
							bool flag17 = num9 >= 1;
							obj29 = obj36;
							obj32 = obj37;
							obj = obj38;
							b4 = b3;
							if (flag17)
							{
								continue;
							}
							goto IL_0768;
							IL_064a:
							object obj39 = obj & 1;
							bool flag18 = obj39 == null;
							object obj40 = !flag18;
							obj36 = obj29;
							obj37 = obj32;
							obj38 = obj;
							b3 = b4;
							num8 = (flag12 ? 1 : 0);
							if (obj40 == null)
							{
								goto IL_06a8;
							}
							goto IL_071a;
						}
					}
				}
				goto IL_0a8b;
			}
		}
		goto IL_0a7d;
		IL_0a7d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0a8b;
		IL_0a8b:
		throw new IndexOutOfRangeException();
		IL_0768:
		if (b2 == 0)
		{
			return;
		}
		int num13 = b2 << 1;
		// not recovered: Unmanaged memory load: [3CD79A8]
		object obj41 = 0;
		// not recovered: Unmanaged memory load: [3CD79A0]
		object obj42 = 0;
		object obj43 = 0;
		while (true)
		{
			object obj44 = obj43 + 4;
			bool flag19 = (nint)obj44 < _1.Length;
			object obj45 = !flag19;
			if (obj45 != null)
			{
				break;
			}
			object obj46 = (object)_1 + obj43;
			// not recovered: Unmanaged memory load: [v80 @ X27_v6+24]
			_0024mrNcmH obj47 = _0024bNSnyG(0);
			bool flag20 = obj47 == null;
			object obj48 = !flag20;
			if (obj48 != null)
			{
				goto IL_0a4f;
			}
			b2 = (byte)(int)_0024vUVZWk;
			object obj49 = new object();
			bool flag21 = (nint)obj44 < _1.Length;
			object obj50 = !flag21;
			if (obj50 != null)
			{
				break;
			}
			if (obj49 != null)
			{
				object obj51 = obj43 + 5;
				// not recovered: Unmanaged memory load: [v80 @ X27_v6+24]
				_ = 0;
				bool flag22 = (nint)obj51 < _1.Length;
				object obj52 = !flag22;
				if (obj52 != null)
				{
					break;
				}
				object obj53 = (object)_1 + obj43;
				// not recovered: Unmanaged memory load: [v760 @ X8_v29+25]
				_ = 0;
				if (_0024vUVZWk != null)
				{
					// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+10]
					object obj54 = 0;
					byte b3 = (byte)(int)obj42;
					// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+1C]
					object obj55 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+18]
						nint num14 = 0;
						// not recovered: Unmanaged memory load: [v445 @ X8_v31+18]
						bool flag23 = num14 < 0;
						object obj56 = !flag23;
						if (obj56 == null)
						{
							// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+18]
							object obj57 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v445 @ X8_v31+18]
							b3 = 0;
							// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+18]
							nint num15 = 0;
							// not recovered: Unmanaged memory load: [v445 @ X8_v31+18]
							bool flag24 = num15 < 0;
							object obj58 = !flag24;
							if (obj58 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+10]
							nint num16 = 0;
							// not recovered: Unmanaged memory load: [v214 @ X22_v12 (System.Byte)+18]
							object obj59 = num16 + 0;
							object obj60 = obj59 + 32;
							obj60 = obj49;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Unmanaged memory load: [v100 @ X9_v9 (System.Byte)+38]
							object obj61 = 0;
							// not recovered: Unmanaged memory load: [v723 @ X8_v32+58]
							num = 0;
							((List<System.__Canon>)(object)_0024vUVZWk).AddWithResize((System.__Canon)obj49);
						}
						goto IL_0a4f;
					}
				}
			}
			goto IL_0a7d;
			IL_0a4f:
			obj43 += 2;
			if (num13 == (nint)obj43)
			{
				return;
			}
		}
		goto IL_0a8b;
	}

	[Token(Token = "0x600111C")]
	[Address(RVA = "0x1A1DEEC", Offset = "0x1A19EEC", Length = "0xA0")]
	private void _0024bEUNGr(_0024mrNcmH _1)
	{
		if ((bool)_1._0024EuoUQG)
		{
			UnityEngine.Object.Destroy(_1._0024EuoUQG);
		}
		bool flag = ((List<System.__Canon>)(object)_0024vUVZWk).Remove((System.__Canon)(object)_1);
	}

	[Token(Token = "0x600111D")]
	[Address(RVA = "0x1A1DF8C", Offset = "0x1A19F8C", Length = "0x234")]
	public void _0024yXPsUc(uint _1, int _2)
	{
		int num = default;
		_0024mrNcmH obj = _0024bNSnyG(num);
		if (obj == null)
		{
			return;
		}
		_0024bEUNGr(obj);
		string _3 = Traitors._0024nsvnMH();
		uint num2 = Traitors._0024uQCQau(_3);
		if (num2 != _1)
		{
			if (_0024axHcUt != null)
			{
				byte[] array = default;
				array[0] = 28;
				// not recovered: Unmanaged memory load: [3CD6238]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v284 @ X8_v13+98]
				object obj4 = 0;
				object obj5 = obj4;
				if (obj4 != null && _0024axHcUt != null)
				{
					// not recovered: Unmanaged memory load: [v246 @ X8_v15+90]
					byte[] array2 = default;
					array2[1] = 0;
					byte[] array3 = _0024axHcUt;
					if (_0024axHcUt != null)
					{
						bool flag = array3.Length < 2;
						object obj6 = !flag;
						object obj7 = array3.Length - 2;
						bool flag2 = obj7 == null;
						object obj8 = ~obj6;
						object obj9 = obj8 | flag2;
						if (obj9 != null)
						{
							goto IL_02b8;
						}
						array3[2] = (byte)num;
						byte[] array4 = _0024axHcUt;
						if (_0024axHcUt != null)
						{
							array4[3] = (byte)obj._0024gRBnNR;
							object obj10 = 36;
							object obj11 = 0;
							while (true)
							{
								byte[] array5 = _0024axHcUt;
								if (_0024axHcUt == null)
								{
									break;
								}
								object obj12 = obj10 - 32;
								bool flag3 = (nint)obj12 < array5.Length;
								object obj13 = !flag3;
								if (obj13 == null)
								{
									int num3 = (int)_1 >> (int)obj11;
									obj11 += 8;
									obj10++;
									if ((nint)obj11 != 32)
									{
										continue;
									}
									goto IL_024c;
								}
								goto IL_02b8;
							}
						}
					}
				}
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj14 = 0;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [v171 @ X8_v33+98]
			object obj16 = 0;
			if (obj16 != null)
			{
				((Traitors)obj16)._0024hTfbEL(obj._0024gRBnNR);
				goto IL_0284;
			}
		}
		goto IL_02aa;
		IL_024c:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj17 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v329 @ X0_v18+98]
		object obj19 = 0;
		if (obj19 != null)
		{
			((PlayerNetwork)obj19)._0024JyIUcS(_0024axHcUt, 8, true);
			goto IL_0284;
		}
		goto IL_02aa;
		IL_02b8:
		throw new IndexOutOfRangeException();
		IL_02aa:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02b8;
		IL_0284:
		byte b = (byte)(_0024uusOEk + 1);
		_0024uusOEk = b;
		_0024MXvSPm(_1: true);
	}

	[Token(Token = "0x600111E")]
	[Address(RVA = "0x1A1E1C0", Offset = "0x1A1A1C0", Length = "0x1D4")]
	public unsafe int _0024ahlndd(Vector3 _1, float _2, out Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v26 @ X8_v3+98]
		object obj3 = 0;
		float num = (float)obj3;
		// not recovered: Unmanaged memory load: [v27 @ X8_v4+8]
		float num2 = 0f;
		ref Vector3 reference = default;
		reference.x = (float)obj3;
		ref Vector3 reference2 = ref reference;
		// not recovered: Unmanaged memory load: [v27 @ X8_v4+8]
		reference2.z = 0f;
		bool flag = _0024vUVZWk == null;
		object obj5 = default;
		object obj4 = obj5;
		Vector3 vector = _1;
		int result = default;
		object obj12 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			float num4 = default;
			float num3 = num4 * num4;
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024vUVZWk).GetEnumerator();
			result = -1;
			List<System.__Canon>.Enumerator enumerator2 = default;
			Vector3[] array = (Vector3[])(&enumerator2);
			List<System.__Canon>.Enumerator enumerator3 = default;
			vector = (Vector3)enumerator3;
			object obj8 = default;
			object obj10 = default;
			while (enumerator2.MoveNext())
			{
				if (obj5 != null)
				{
					array = spots;
					if (spots != null)
					{
						// not recovered: Unmanaged memory load: [v82 @ stack_-78+10]
						bool flag2 = (nint)0 < (nint)array.Length;
						object obj6 = !flag2;
						// not recovered: Unmanaged memory load: [v82 @ stack_-78+10]
						if ((nint)0 >= (nint)array.Length)
						{
							continue;
						}
						if (obj6 == null)
						{
							// not recovered: Unmanaged memory load: [v82 @ stack_-78+10]
							object obj7 = (nint)0 * (nint)12;
							array = (Vector3[])(object)((object)array + obj7);
							// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+20]
							vector = (Vector3)0;
							// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+24]
							num = 0f;
							// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+28]
							num2 = 0f;
							// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+28]
							float num5 = 0f - (float)obj8;
							// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+20]
							object obj9 = 0 - _1;
							// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+24]
							float num6 = 0f - (float)obj10;
							object obj11 = obj9 * obj9;
							float num7 = num6 * num6;
							float num8 = (float)obj11 + num7;
							float num9 = num5 * num5;
							num4 = num8 + num9;
							if (num4 < num3)
							{
								ref Vector3 reference3 = ref reference;
								// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+20]
								reference3.x = 0f;
								ref Vector3 reference4 = ref reference;
								// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+24]
								reference4.y = 0f;
								ref Vector3 reference5 = ref reference;
								// not recovered: Unmanaged memory load: [v97 @ X9_v6 (UnityEngine.Vector3[])+28]
								reference5.z = 0f;
								// not recovered: Unmanaged memory load: [v82 @ stack_-78+10]
								result = 0;
								num3 = num4;
							}
							continue;
						}
						goto IL_0356;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_0356;
				IL_0356:
				IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
				obj4 = 0;
				enumerator2 = enumerator3;
				obj12 = 0;
				reference = ref *(Vector3*)null;
				ex4 = (NullReferenceException)(&enumerator2);
				goto IL_038c;
			}
			// not recovered: Method not found @277284C
			obj4 = 0;
			enumerator2 = enumerator3;
			obj12 = 0;
			reference = ref *(Vector3*)null;
			ex4 = (NullReferenceException)(&enumerator2);
			ex5 = (NullReferenceException)(&enumerator2);
			goto IL_030d;
		}
		goto IL_038c;
		IL_04cc:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result2 = default;
		return result2;
		IL_038c:
		ex5 = new NullReferenceException();
		goto IL_039a;
		IL_039a:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex6;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			obj13 = obj12;
		}
		else
		{
			bool flag3 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != (void*)1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag3)
			{
				goto IL_04cc;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj12 = obj14;
		}
		// not recovered: Method not found @277284C
		bool flag4 = obj13 == null;
		reference = ref *(Vector3*)null;
		ex5 = ex4;
		if (flag4)
		{
			goto IL_030d;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		reference = ref *(Vector3*)null;
		ex6 = ex8;
		goto IL_04cc;
		IL_030d:
		bool flag5 = obj4 == null;
		object obj15 = !flag5;
		if (obj15 == null)
		{
			return result;
		}
		goto IL_039a;
	}

	[Token(Token = "0x600111F")]
	[Address(RVA = "0x1A1E394", Offset = "0x1A1A394", Length = "0x90C")]
	private unsafe void Update()
	{
		object obj;
		object obj3 = default;
		List<System.__Canon>.Enumerator enumerator;
		object obj11;
		object obj5 = default;
		object obj30;
		object obj9;
		object obj2;
		NullReferenceException ex;
		NullReferenceException ex2;
		nint num5;
		object obj13;
		object obj22;
		NullReferenceException ex5;
		object obj4;
		float num;
		bool flag3;
		int num3;
		bool flag5;
		int num4;
		int num2;
		bool flag4;
		if (!Traitors._0024RNniif)
		{
			List<System.__Canon> list = (List<System.__Canon>)(object)_0024vUVZWk;
			bool flag = _0024vUVZWk == null;
			obj = 0;
			obj2 = obj3;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag)
			{
				bool flag2 = list._size < 1;
				obj4 = !flag2;
				num = (float)list._size - 1f;
				flag3 = num < 0f;
				flag4 = num == 0f;
				num2 = list._size ^ 1;
				num3 = list._size ^ num;
				num4 = num2 & num3;
				flag5 = num4 < 0;
				if (list._size < 1)
				{
					return;
				}
				System.__Canon _Canon = ((List<System.__Canon>)(object)_0024vUVZWk)[0];
				bool flag6 = _Canon == null;
				obj = 0;
				obj5 = 0;
				obj2 = obj3;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num5 = unchecked((nint)null);
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [v326 @ X0_v104 (System.__Canon)+18]
					if ((bool)(UnityEngine.Object)0)
					{
						_0024MFaQcv();
					}
					return;
				}
			}
		}
		else
		{
			bool flag7 = _0024vUVZWk == null;
			obj = 0;
			obj2 = obj3;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag7)
			{
				// not recovered: Unmanaged memory load: [3CD52E0]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v355 @ X8_v73+98]
				object obj8 = 0;
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024vUVZWk).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD47C0]
				obj9 = 0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [3CD54A0]
				object obj10 = 0;
				obj11 = 0;
				object obj12 = 0;
				obj13 = 10604544;
				List<System.__Canon>.Enumerator enumerator4 = default;
				List<System.__Canon>.Enumerator enumerator3 = enumerator4;
				object obj14 = 10604544;
				Vector3 euler = default;
				object obj27 = default;
				float num9 = default;
				while (enumerator.MoveNext())
				{
					if (obj3 != null)
					{
						bool flag8 = obj11 == null;
						object obj15 = !flag8;
						if (obj15 == null)
						{
							object obj16 = obj9;
							// not recovered: Unmanaged memory load: [v1138 @ X0_v160+DC]
							obj14 = 0;
							obj11 = 1;
						}
						// not recovered: Unmanaged memory load: [v258 @ stack_-D8+18]
						bool flag9 = (UnityEngine.Object)0;
						bool flag10 = !flag9;
						object obj17 = !flag10;
						if (obj17 != null || !(UnityEngine.Object)obj8)
						{
							continue;
						}
						Vector3[] array = spots;
						bool flag11 = spots == null;
						num5 = unchecked((nint)null);
						if (!flag11)
						{
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							obj13 = 0;
							obj14 = array.Length;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							bool flag12 = (nint)0 < (nint)array.Length;
							obj4 = !flag12;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							num = 0f - (float)array.Length;
							flag3 = num < 0f;
							flag4 = num == 0f;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							num2 = (int)((nint)0 ^ (nint)array.Length);
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							num3 = 0 ^ num;
							num4 = num2 & num3;
							flag5 = num4 < 0;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							if ((nint)0 >= (nint)array.Length)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
							bool flag13 = (nint)0 < (nint)250;
							obj4 = !flag13;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
							num = 0f - 250f;
							flag3 = num < 0f;
							flag4 = num == 0f;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
							num2 = (int)((nint)0 ^ (nint)0xFA);
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
							num3 = 0 ^ num;
							num4 = num2 & num3;
							flag5 = num4 < 0;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
							if ((nint)0 == 250)
							{
								bool flag14 = obj12 == null;
								object obj18 = !flag14;
								if (obj18 == null)
								{
									obj12 = 1;
								}
								object obj19 = obj10;
								// not recovered: Unmanaged memory load: [v1599 @ X0_v141+98]
								obj14 = 0;
								if (!(UnityEngine.Object)obj14)
								{
									GameObject gameObject = null;
								}
								else
								{
									object obj20 = obj10;
									// not recovered: Unmanaged memory load: [v1697 @ X0_v146+98]
									obj14 = 0;
									bool flag15 = obj14 == null;
									obj = 0;
									obj2 = 0;
									ex = null;
									enumerator = enumerator4;
									ex2 = (NullReferenceException)(&enumerator);
									num5 = unchecked((nint)null);
									if (flag15)
									{
										goto IL_1564;
									}
									GameObject gameObject2 = ((Blades)obj14)._0024gBGSlK();
									GameObject gameObject = gameObject2;
								}
							}
							else
							{
								bool flag16 = obj8 == null;
								obj = 0;
								obj2 = 0;
								ex = null;
								enumerator = enumerator4;
								ex2 = (NullReferenceException)(&enumerator);
								// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
								num5 = 0;
								if (flag16)
								{
									goto IL_1502;
								}
								// not recovered: Unmanaged memory load: [v258 @ stack_-D8+14]
								GameObject gameObject3 = ((Armory)obj8)._0024sjBZFZ(0);
								obj5 = 0;
								GameObject gameObject = gameObject3;
							}
							object obj21 = obj3 + 24;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+18]
							if (!(UnityEngine.Object)0)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+18]
							bool flag17 = (nint)0 == 0;
							obj = 0;
							obj2 = 0;
							ex = null;
							enumerator = enumerator4;
							ex2 = (NullReferenceException)(&enumerator);
							num5 = unchecked((nint)null);
							if (flag17)
							{
								goto IL_1510;
							}
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+18]
							Transform transform = ((GameObject)0).transform;
							Vector3[] array2 = spots;
							bool flag18 = spots == null;
							obj = 0;
							obj2 = 0;
							ex = null;
							enumerator = enumerator4;
							ex2 = (NullReferenceException)(&enumerator);
							num5 = unchecked((nint)null);
							if (flag18)
							{
								goto IL_151e;
							}
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							obj13 = 0;
							obj22 = array2.Length;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							bool flag19 = (nint)0 < (nint)array2.Length;
							obj4 = !flag19;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							num = 0f - (float)array2.Length;
							flag3 = num < 0f;
							flag4 = num == 0f;
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							num2 = (int)((nint)0 ^ (nint)array2.Length);
							// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
							num3 = 0 ^ num;
							num4 = num2 & num3;
							flag5 = num4 < 0;
							obj = 0;
							obj2 = 0;
							ex = null;
							enumerator = enumerator4;
							ex2 = (NullReferenceException)(&enumerator);
							num5 = unchecked((nint)null);
							if (obj4 == null)
							{
								// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
								object obj23 = (nint)0 * (nint)12;
								obj14 = (object)spots + obj23;
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj24 = 0;
								// not recovered: Unmanaged memory load: [v258 @ stack_-D8+10]
								float num6 = 0f * 1.1128013E+09f;
								object obj25 = obj24;
								// not recovered: Unmanaged memory load: [v1715 @ X9_v52+98]
								obj13 = 0;
								// not recovered: Unmanaged memory load: [A1DFD0]
								enumerator3 = (List<System.__Canon>.Enumerator)(num6 * 0);
								Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
								bool flag20 = (object)transform == null;
								obj = 0;
								euler = (Vector3)0;
								float num7 = 1.1128013E+09f;
								obj22 = 12;
								obj2 = 0;
								ex = null;
								enumerator = enumerator4;
								ex2 = (NullReferenceException)(&enumerator);
								num5 = unchecked((nint)null);
								if (!flag20)
								{
									// not recovered: Unmanaged memory load: [v307 @ X9_v34+18]
									object obj26 = 0 * obj27;
									// not recovered: Unmanaged memory load: [v307 @ X9_v34+20]
									nint num8 = 0;
									// not recovered: Unmanaged memory load: [A1D7F0]
									object obj28 = num8 * 0;
									// not recovered: Unmanaged memory load: [v899 @ X8_v86+20]
									Vector3 vector = (Vector3)(0 + obj26);
									// not recovered: Unmanaged memory load: [v899 @ X8_v86+28]
									object obj29 = 0 + obj28;
									transform.SetPositionAndRotation(vector, (Quaternion)enumerator3);
									euler = (Vector3)0;
									num7 = num9;
									obj22 = 12;
									enumerator3 = (List<System.__Canon>.Enumerator)vector;
									continue;
								}
								goto IL_152c;
							}
							goto IL_153a;
						}
					}
					else
					{
						NullReferenceException ex3 = new NullReferenceException();
						num5 = unchecked((nint)null);
					}
					NullReferenceException ex4 = new NullReferenceException();
					obj = 0;
					obj2 = 0;
					ex = null;
					enumerator = enumerator4;
					ex2 = (NullReferenceException)(&enumerator);
					goto IL_14d7;
				}
				// not recovered: Method not found @277284C
				obj = 0;
				obj2 = 0;
				ex = null;
				enumerator = enumerator4;
				ex2 = (NullReferenceException)(&enumerator);
				num5 = unchecked((nint)null);
				ex5 = (NullReferenceException)(&enumerator);
				obj30 = 9;
				goto IL_1f11;
			}
		}
		goto IL_14d7;
		IL_1e09:
		// not recovered: Unmanaged memory load: [v1573 @ X0_v95+8]
		num5 = 0;
		// not recovered: Indirect call: [v1573 @ X0_v95] (should have been resolved before IL gen)
		goto IL_1d1f;
		IL_151e:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_152c;
		IL_1f11:
		bool flag21 = obj2 == null;
		object obj31 = !flag21;
		obj13 = obj2;
		int _;
		object obj45 = default;
		bool flag26;
		if (obj31 == null)
		{
			bool flag22 = (nint)obj30 < 9;
			obj4 = !flag22;
			num = (float)obj30 - 9f;
			flag3 = num < 0f;
			flag4 = (nint)obj30 == 9;
			num2 = obj30 ^ 9;
			num3 = obj30 ^ num;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			if (!flag4)
			{
				bool flag23 = obj30 == null;
				object obj32 = !flag23;
				if (obj32 != null)
				{
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj33 = 0;
			object obj34 = obj33;
			// not recovered: Unmanaged memory load: [v1378 @ X8_v8+98]
			object obj35 = 0;
			object obj36 = obj35;
			bool flag24 = obj35 == null;
			obj13 = obj2;
			if (!flag24)
			{
				// not recovered: Unmanaged memory load: [v341 @ X8_v10+130]
				if ((nint)0 == 0)
				{
					return;
				}
				float time = Time.time;
				bool flag25 = time < _0024uFLmtC;
				obj4 = !flag25;
				num = time - _0024uFLmtC;
				flag3 = num < 0f;
				flag4 = num == 0f;
				num2 = time ^ _0024uFLmtC;
				num3 = time ^ num;
				num4 = num2 & num3;
				flag5 = num4 < 0;
				flag26 = time < _0024uFLmtC;
				if (flag26)
				{
					goto IL_1454;
				}
				float time2 = Time.time;
				float num7 = refillEvery;
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj37 = 0;
				List<System.__Canon>.Enumerator enumerator3 = (List<System.__Canon>.Enumerator)(time2 + refillEvery);
				_0024uFLmtC = (float)enumerator3;
				object obj38 = obj37;
				// not recovered: Unmanaged memory load: [v1637 @ X0_v11+98]
				object obj39 = 0;
				UnityEngine.Object obj40 = (UnityEngine.Object)obj39;
				bool flag27 = obj11 == null;
				object obj41 = !flag27;
				if (obj41 == null)
				{
				}
				if (!(UnityEngine.Object)obj39)
				{
					obj13 = obj2;
					num5 = unchecked((nint)null);
					_ = 1;
					goto IL_13a4;
				}
				bool flag28 = obj39 == null;
				obj13 = obj2;
				num5 = unchecked((nint)null);
				if (!flag28)
				{
					// not recovered: Unmanaged memory load: [v344 @ X20_v6 (UnityEngine.Object)+50]
					object obj42 = 0;
					// not recovered: Unmanaged memory load: [v344 @ X20_v6 (UnityEngine.Object)+50]
					bool flag29 = (nint)0 == 0;
					obj13 = obj2;
					num5 = unchecked((nint)null);
					if (!flag29)
					{
						object obj43 = obj42;
						// not recovered: Unmanaged memory load: [3CD5130]
						obj22 = 0;
						// not recovered: Unmanaged memory load: [v1704 @ X8_v18+126]
						obj13 = 0;
						// not recovered: Unmanaged memory load: [v1704 @ X8_v18+126]
						if ((nint)0 == 0)
						{
							goto IL_0cd1;
						}
						// not recovered: Unmanaged memory load: [v1704 @ X8_v18+90]
						object obj44 = (nint)0 + (nint)8;
						bool flag30 = flag26;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1747 @ X10_v21-8]
							obj45 = 0;
							// not recovered: Unmanaged memory load: [v1747 @ X10_v21-8]
							bool flag31 = 0 < (nint)obj22;
							obj4 = !flag31;
							// not recovered: Unmanaged memory load: [v1747 @ X10_v21-8]
							num = 0f - (float)obj22;
							flag3 = num < 0f;
							// not recovered: Unmanaged memory load: [v1747 @ X10_v21-8]
							flag4 = 0 == (nint)obj22;
							// not recovered: Unmanaged memory load: [v1747 @ X10_v21-8]
							num2 = 0 ^ obj22;
							// not recovered: Unmanaged memory load: [v1747 @ X10_v21-8]
							num3 = 0 ^ num;
							num4 = num2 & num3;
							flag5 = num4 < 0;
							if (flag4)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v1704 @ X8_v18+126]
							obj13 = -1;
							bool flag32 = (nint)obj13 < 1;
							obj4 = !flag32;
							num = (float)obj13 - 1f;
							flag3 = num < 0f;
							flag4 = num == 0f;
							num2 = obj13 ^ 1;
							num3 = obj13 ^ num;
							num4 = num2 & num3;
							flag5 = num4 < 0;
							obj22 = obj44 + 16;
							flag26 = (nint)obj13 != 1;
							obj44 = obj22;
							flag30 = flag26;
							if (flag26)
							{
								continue;
							}
							goto IL_0cd1;
						}
						obj13 = obj44;
						object obj46 = obj43 + obj44;
						object obj47 = obj46 + 304;
						obj22 = obj44;
						flag26 = flag30;
						goto IL_1967;
					}
				}
			}
			goto IL_14d7;
		}
		goto IL_14f3;
		IL_1564:
		NullReferenceException ex7 = new NullReferenceException();
		bool flag33 = num5 < 2;
		obj4 = !flag33;
		num = (float)num5 - 2f;
		flag3 = num < 0f;
		flag4 = num == 0f;
		num2 = (int)(num5 ^ 2);
		num3 = num5 ^ num;
		num4 = num2 & num3;
		flag5 = num4 < 0;
		NullReferenceException ex8;
		NullReferenceException ex9;
		if (num5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			ex8 = ex;
		}
		else
		{
			bool flag34 = num5 < 1;
			obj4 = !flag34;
			num = (float)num5 - 1f;
			flag3 = num < 0f;
			flag4 = num == 0f;
			num2 = (int)(num5 ^ 1);
			num3 = num5 ^ num;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			flag26 = num5 != 1;
			ex9 = ex7;
			if (flag26)
			{
				goto IL_1eee;
			}
			// not recovered: Method not found @3AE3D70
			object obj48 = default;
			ex8 = (NullReferenceException)obj48;
			// not recovered: Method not found @3AE3D80
			ex = (NullReferenceException)obj48;
		}
		// not recovered: Method not found @277284C
		bool flag35 = ex8 == null;
		object obj49 = !flag35;
		if (obj49 == null)
		{
			num5 = unchecked((nint)null);
			ex5 = ex2;
			obj30 = 0;
			goto IL_1f11;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		ex9 = (NullReferenceException)(object)ex10;
		num5 = unchecked((nint)null);
		goto IL_1eee;
		IL_113a:
		throw new NullReferenceException();
		IL_153a:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_1548;
		IL_1454:
		float time3 = Time.time;
		if (!(time3 < _0024FmohRy))
		{
			_0024MXvSPm(_1: false);
		}
		return;
		IL_1548:
		_ = 1;
		goto IL_113a;
		IL_14d7:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_14e5;
		IL_152c:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_153a;
		IL_1967:
		// not recovered: Unmanaged memory load: [v1777 @ X0_v15+8]
		num5 = 0;
		// not recovered: Indirect call: [v1777 @ X0_v15] (should have been resolved before IL gen)
		object obj50 = default;
		bool flag36 = obj50 == null;
		obj = obj50;
		obj2 = 0;
		ex = null;
		ex2 = (NullReferenceException)(&obj);
		if (flag36)
		{
			goto IL_1548;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj51 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj9 = 0;
		object obj52 = obj45;
		object obj53 = obj22;
		object obj54 = obj5;
		bool flag37 = flag26;
		bool flag38 = flag5;
		int num10 = num4;
		int num11 = num3;
		int num12 = num2;
		bool flag39 = flag4;
		bool flag40 = flag3;
		float num13 = num;
		object obj55 = obj4;
		object obj56 = obj50;
		int num14 = 1;
		object obj62 = default;
		UnityEngine.Object obj67 = default;
		while (true)
		{
			object obj57 = obj56;
			// not recovered: Unmanaged memory load: [v1802 @ X8_v23+126]
			obj13 = 0;
			// not recovered: Unmanaged memory load: [v1802 @ X8_v23+126]
			if ((nint)0 == 0)
			{
				goto IL_0eca;
			}
			// not recovered: Unmanaged memory load: [v1802 @ X8_v23+90]
			object obj58 = (nint)0 + (nint)8;
			bool flag41 = flag37;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1836 @ X10_v16-8]
				obj52 = 0;
				// not recovered: Unmanaged memory load: [v1836 @ X10_v16-8]
				bool flag42 = 0 < (nint)obj51;
				obj55 = !flag42;
				// not recovered: Unmanaged memory load: [v1836 @ X10_v16-8]
				num13 = 0f - (float)obj51;
				flag40 = num13 < 0f;
				// not recovered: Unmanaged memory load: [v1836 @ X10_v16-8]
				flag39 = 0 == (nint)obj51;
				// not recovered: Unmanaged memory load: [v1836 @ X10_v16-8]
				num12 = 0 ^ obj51;
				// not recovered: Unmanaged memory load: [v1836 @ X10_v16-8]
				num11 = 0 ^ num13;
				num10 = num12 & num11;
				flag38 = num10 < 0;
				if (flag39)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1802 @ X8_v23+126]
				obj13 = -1;
				bool flag43 = (nint)obj13 < 1;
				obj55 = !flag43;
				num13 = (float)obj13 - 1f;
				flag40 = num13 < 0f;
				flag39 = num13 == 0f;
				num12 = obj13 ^ 1;
				num11 = obj13 ^ num13;
				num10 = num12 & num11;
				flag38 = num10 < 0;
				obj53 = obj58 + 16;
				flag37 = (nint)obj13 != 1;
				obj58 = obj53;
				flag41 = flag37;
				if (flag37)
				{
					continue;
				}
				goto IL_0eca;
			}
			obj13 = obj58;
			object obj59 = obj57 + obj58;
			object obj60 = obj59 + 304;
			obj53 = obj58;
			obj5 = obj54;
			flag37 = flag41;
			goto IL_1a7e;
			IL_1a7e:
			// not recovered: Unmanaged memory load: [v1860 @ X0_v19+8]
			num5 = 0;
			// not recovered: Indirect call: [v1860 @ X0_v19] (should have been resolved before IL gen)
			object obj61 = obj62 & 1;
			bool flag44 = obj61 == null;
			obj45 = obj52;
			obj = obj50;
			obj22 = obj53;
			flag26 = flag37;
			flag5 = flag38;
			num4 = num10;
			num3 = num11;
			num2 = num12;
			flag4 = flag39;
			flag3 = flag40;
			num = num13;
			obj4 = obj55;
			obj2 = 0;
			ex = null;
			ex2 = (NullReferenceException)(&obj);
			_ = num14;
			if (flag44)
			{
				break;
			}
			bool flag45 = obj50 == null;
			obj45 = obj52;
			obj = obj50;
			obj22 = obj53;
			flag26 = flag37;
			flag5 = flag38;
			num4 = num10;
			num3 = num11;
			num2 = num12;
			flag4 = flag39;
			flag3 = flag40;
			num = num13;
			obj4 = obj55;
			obj2 = 0;
			ex = null;
			ex2 = (NullReferenceException)(&obj);
			if (flag45)
			{
				goto IL_14e5;
			}
			object obj63 = obj50;
			// not recovered: Unmanaged memory load: [v1864 @ X8_v26+126]
			obj13 = 0;
			// not recovered: Unmanaged memory load: [v1864 @ X8_v26+126]
			if ((nint)0 == 0)
			{
				goto IL_10ea;
			}
			// not recovered: Unmanaged memory load: [v1864 @ X8_v26+90]
			object obj64 = (nint)0 + (nint)8;
			bool flag46 = flag37;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1898 @ X10_v11-8]
				obj52 = 0;
				// not recovered: Unmanaged memory load: [v1898 @ X10_v11-8]
				bool flag47 = 0 < (nint)obj9;
				obj55 = !flag47;
				// not recovered: Unmanaged memory load: [v1898 @ X10_v11-8]
				num13 = 0f - (float)obj9;
				flag40 = num13 < 0f;
				// not recovered: Unmanaged memory load: [v1898 @ X10_v11-8]
				flag39 = 0 == (nint)obj9;
				// not recovered: Unmanaged memory load: [v1898 @ X10_v11-8]
				num12 = 0 ^ obj9;
				// not recovered: Unmanaged memory load: [v1898 @ X10_v11-8]
				num11 = 0 ^ num13;
				num10 = num12 & num11;
				flag38 = num10 < 0;
				if (flag39)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1864 @ X8_v26+126]
				obj13 = -1;
				bool flag48 = (nint)obj13 < 1;
				obj55 = !flag48;
				num13 = (float)obj13 - 1f;
				flag40 = num13 < 0f;
				flag39 = num13 == 0f;
				num12 = obj13 ^ 1;
				num11 = obj13 ^ num13;
				num10 = num12 & num11;
				flag38 = num10 < 0;
				obj53 = obj64 + 16;
				flag37 = (nint)obj13 != 1;
				obj64 = obj53;
				flag46 = flag37;
				if (flag37)
				{
					continue;
				}
				goto IL_10ea;
			}
			obj13 = obj64;
			object obj65 = obj63 + obj64;
			object obj66 = obj65 + 304;
			obj53 = obj64;
			flag37 = flag46;
			goto IL_1c03;
			IL_1c03:
			// not recovered: Indirect call: [v1922 @ X0_v22] (should have been resolved before IL gen)
			bool flag49 = obj67;
			_ = num14 + (flag49 ? 1 : 0);
			bool flag50 = obj50 == null;
			object obj68 = !flag50;
			obj45 = obj52;
			obj = obj50;
			obj22 = obj53;
			flag26 = flag37;
			flag5 = flag38;
			num4 = num10;
			num3 = num11;
			num2 = num12;
			flag4 = flag39;
			flag3 = flag40;
			num = num13;
			obj4 = obj55;
			obj2 = 0;
			ex = null;
			ex2 = (NullReferenceException)(&obj);
			num5 = unchecked((nint)null);
			obj54 = obj5;
			obj56 = obj50;
			num14 = _;
			if (obj68 != null)
			{
				continue;
			}
			goto IL_113a;
			IL_10ea:
			// not recovered: Method not found @186D9C8
			obj5 = 0;
			goto IL_1c03;
			IL_0eca:
			// not recovered: Method not found @186D9C8
			obj5 = 0;
			goto IL_1a7e;
		}
		nint num15 = (nint)ex2;
		if (ex2 == null)
		{
			goto IL_1d1f;
		}
		object obj69 = num15;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj22 = 0;
		// not recovered: Unmanaged memory load: [v1407 @ X8_v60+126]
		obj13 = 0;
		// not recovered: Unmanaged memory load: [v1407 @ X8_v60+126]
		if ((nint)0 == 0)
		{
			goto IL_128a;
		}
		// not recovered: Unmanaged memory load: [v1407 @ X8_v60+90]
		object obj70 = (nint)0 + (nint)8;
		bool flag51 = flag26;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1502 @ X10_v44-8]
			obj45 = 0;
			// not recovered: Unmanaged memory load: [v1502 @ X10_v44-8]
			bool flag52 = 0 < (nint)obj22;
			obj4 = !flag52;
			// not recovered: Unmanaged memory load: [v1502 @ X10_v44-8]
			num = 0f - (float)obj22;
			flag3 = num < 0f;
			// not recovered: Unmanaged memory load: [v1502 @ X10_v44-8]
			flag4 = 0 == (nint)obj22;
			// not recovered: Unmanaged memory load: [v1502 @ X10_v44-8]
			num2 = 0 ^ obj22;
			// not recovered: Unmanaged memory load: [v1502 @ X10_v44-8]
			num3 = 0 ^ num;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			if (flag4)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1407 @ X8_v60+126]
			obj13 = -1;
			bool flag53 = (nint)obj13 < 1;
			obj4 = !flag53;
			num = (float)obj13 - 1f;
			flag3 = num < 0f;
			flag4 = num == 0f;
			num2 = obj13 ^ 1;
			num3 = obj13 ^ num;
			num4 = num2 & num3;
			flag5 = num4 < 0;
			obj22 = obj70 + 16;
			flag26 = (nint)obj13 != 1;
			obj70 = obj22;
			flag51 = flag26;
			if (flag26)
			{
				continue;
			}
			goto IL_128a;
		}
		obj13 = obj70;
		object obj71 = obj69 + obj70;
		object obj72 = obj71 + 304;
		obj22 = obj70;
		flag26 = flag51;
		goto IL_1e09;
		IL_1eee:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_128a:
		// not recovered: Method not found @186D9C8
		obj5 = 0;
		goto IL_1e09;
		IL_1510:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_151e;
		IL_1502:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_1510;
		IL_14f3:
		// not recovered: Method not found @186C100
		goto IL_1502;
		IL_0cd1:
		// not recovered: Method not found @186D9C8
		obj5 = 0;
		goto IL_1967;
		IL_14e5:
		ex5 = new NullReferenceException();
		goto IL_14f3;
		IL_1d1f:
		bool flag54 = ex == null;
		object obj73 = !flag54;
		if (obj73 == null)
		{
			bool flag55 = obj2 == null;
			object obj74 = !flag55;
			ex5 = ex;
			if (obj74 == null)
			{
				bool flag56 = 12 < 12;
				obj4 = !flag56;
				num = 12f - 12f;
				flag3 = num < 0f;
				num3 = 0xC ^ num;
				flag5 = 0 < 0;
				num4 = 0;
				num2 = 0;
				flag4 = true;
				goto IL_13a4;
			}
			goto IL_14f3;
		}
		OutOfMemoryException ex16 = new OutOfMemoryException();
		goto IL_1564;
		IL_13a4:
		List<_0024mrNcmH> list2 = _0024vUVZWk;
		if (_0024vUVZWk != null)
		{
			int num16 = _0024EYtABC(_);
			if (list2._size < num16 && _0024tryCFo(_1: true))
			{
				byte b = (byte)(_0024uusOEk + 1);
				_0024uusOEk = b;
				_0024MXvSPm(_1: true);
			}
			goto IL_1454;
		}
		goto IL_14d7;
	}

	[Token(Token = "0x6001120")]
	[Address(RVA = "0x1A1ECA0", Offset = "0x1A1ACA0", Length = "0x1A4")]
	public TownGuns()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v45 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD7080]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v102 @ X21_v6-8]
			if ((object)(0 & 0xFFFFFFFEL) != null)
			{
				// not recovered: Unmanaged memory load: [3CD6FB0]
				object obj5 = 0;
				object obj6 = obj4 + 40;
				obj6 = obj5;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v124 @ X21_v8-10]
				object obj7 = (nint)0 >= (nint)2;
				// not recovered: Unmanaged memory load: [v124 @ X21_v8-10]
				if ((object)(~obj7 | ((object)(-2) == null)) == null)
				{
					// not recovered: Unmanaged memory load: [3CD6FC0]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [3CD79C0]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CD48C8]
					object obj10 = 0;
					object obj11 = obj4 + 48;
					obj11 = obj8;
					// not recovered: Method not found @1833880
					object obj12 = this + 32;
					obj12 = obj4;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [A1D438]
					fewest = 0;
					// not recovered: Unmanaged memory load: [A1FD80]
					refillEvery = 0f;
					List<System.__Canon> list = new List<System.__Canon>();
					object obj13 = this + 80;
					obj13 = list;
					// not recovered: Method not found @1833880
					// not recovered: Unknown call target operand: "SzArrayNew"
					object obj14 = this + 88;
					object obj15 = default;
					obj14 = obj15;
					// not recovered: Method not found @1833880
					base._002Ector();
					return;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
