using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000191")]
public class GearLocker : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000192")]
	public class Skin
	{
		[Token(Token = "0x4000FCE")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x4000FCF")]
		[FieldOffset(Offset = "0x18")]
		public int kills;

		[Token(Token = "0x4000FD0")]
		[FieldOffset(Offset = "0x20")]
		public Material material;

		[Token(Token = "0x6000CA3")]
		[Address(RVA = "0x19A88D4", Offset = "0x19A48D4", Length = "0x8")]
		public Skin()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000FC4")]
	private static GearLocker _0024zBkPrj;

	[Token(Token = "0x4000FC5")]
	[FieldOffset(Offset = "0x20")]
	public Skin[] skins;

	[Token(Token = "0x4000FC6")]
	public const int _0024SFKEtI = 2;

	[Token(Token = "0x4000FC7")]
	public const int _0024SRKSon = 0;

	[Token(Token = "0x4000FC8")]
	public const int _0024xbHAUU = 1;

	[Token(Token = "0x4000FC9")]
	public const int _0024eOObgb = 2;

	[Token(Token = "0x4000FCA")]
	[FieldOffset(Offset = "0x28")]
	private int _0024jHyLGs;

	[Token(Token = "0x4000FCB")]
	[FieldOffset(Offset = "0x2C")]
	private int _0024MOHsEP;

	[Token(Token = "0x4000FCC")]
	[FieldOffset(Offset = "0x30")]
	private int _0024Laneqt;

	[Token(Token = "0x4000FCD")]
	[FieldOffset(Offset = "0x34")]
	private int _0024TksbRL;

	[Token(Token = "0x1700018D")]
	public static GearLocker _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C8C")]
		[Address(RVA = "0x19A7B10", Offset = "0x19A3B10", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5DC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (GearLocker)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0x19A7B58", Offset = "0x19A3B58", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5DC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700018E")]
	public int _0024TuhcKq
	{
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0x19A7BB0", Offset = "0x19A3BB0", Length = "0x8")]
		get
		{
			return _0024jHyLGs;
		}
	}

	[Token(Token = "0x1700018F")]
	public int _0024RNniif
	{
		[Token(Token = "0x6000C8F")]
		[Address(RVA = "0x19A7BB8", Offset = "0x19A3BB8", Length = "0x8")]
		get
		{
			return _0024MOHsEP;
		}
	}

	[Token(Token = "0x17000190")]
	public int _0024rBVOZE
	{
		[Token(Token = "0x6000C90")]
		[Address(RVA = "0x19A7BC0", Offset = "0x19A3BC0", Length = "0x8")]
		get
		{
			return _0024Laneqt;
		}
	}

	[Token(Token = "0x17000191")]
	public int _0024RDPaOs
	{
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0x19A7BC8", Offset = "0x19A3BC8", Length = "0x8")]
		get
		{
			return _0024TksbRL;
		}
	}

	[Token(Token = "0x17000192")]
	public static int _0024yOjqiO
	{
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0x19A7BD0", Offset = "0x19A3BD0", Length = "0x20")]
		get
		{
			PlayerStats.Record record = PlayerStats._0024TuhcKq;
			if (record != null)
			{
				return record.kills;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[Token(Token = "0x17000193")]
	public string _0024WGppCI
	{
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x19A80A8", Offset = "0x19A40A8", Length = "0x84")]
		get
		{
			if (_0024jHyLGs == 2)
			{
				// not recovered: Unmanaged memory load: [3CD5DB8]
				return (string)0;
			}
			Skin[] array = skins;
			if (skins != null)
			{
				bool flag = _0024MOHsEP < array.Length;
				object obj = !flag;
				if (obj != null)
				{
					goto IL_00cd;
				}
				object obj2 = skins + _0024MOHsEP;
				// not recovered: Unmanaged memory load: [v123 @ X8_v8+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v123 @ X8_v8+20]
					return (string)((nint)0 + (nint)16);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			goto IL_00cd;
			IL_00cd:
			return (string)(object)new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x17000194")]
	public string _0024OrCBuW
	{
		[Token(Token = "0x6000C9D")]
		[Address(RVA = "0x19A812C", Offset = "0x19A412C", Length = "0xA0")]
		get
		{
			if (_0024Laneqt != 0)
			{
				if (_0024Laneqt == 2)
				{
					// not recovered: Unmanaged memory load: [3CD5DB8]
					return (string)0;
				}
				Skin[] array = skins;
				if (skins != null)
				{
					bool flag = _0024TksbRL < array.Length;
					object obj = !flag;
					if (obj != null)
					{
						goto IL_0104;
					}
					object obj2 = skins + _0024TksbRL;
					// not recovered: Unmanaged memory load: [v140 @ X8_v10+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v140 @ X8_v10+20]
						return (string)((nint)0 + (nint)16);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				goto IL_0104;
			}
			// not recovered: Unmanaged memory load: [3CD6398]
			return (string)0;
			IL_0104:
			return (string)(object)new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x6000C93")]
	[Address(RVA = "0x19A7BF0", Offset = "0x19A3BF0", Length = "0x168")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6390]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CD6380]
		object key2 = 0;
		// not recovered: Unmanaged memory load: [3CD6388]
		object key3 = 0;
		// not recovered: Unmanaged memory load: [3CD6378]
		object key4 = 0;
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		int num = PlayerPrefs.GetInt((string)key, 0);
		object obj5 = num - 2;
		bool flag = (nint)obj5 < 0;
		int num2 = num ^ 2;
		int num3 = num ^ obj5;
		int num4 = num2 & num3;
		bool flag2 = num4 < 0;
		bool flag3 = flag == flag2;
		object obj6 = !flag3;
		object obj7 = ~obj6;
		int num5 = ((obj7 != null) ? 2 : num);
		int num6 = ~num5;
		int num7 = num5 & num6;
		_0024jHyLGs = num7;
		int num8 = PlayerPrefs.GetInt((string)key2, 0);
		_0024MOHsEP = num8;
		int num9 = PlayerPrefs.GetInt((string)key3, 0);
		object obj8 = num9 - 2;
		bool flag4 = (nint)obj8 < 0;
		int num10 = num9 ^ 2;
		int num11 = num9 ^ obj8;
		int num12 = num10 & num11;
		bool flag5 = num12 < 0;
		bool flag6 = flag4 == flag5;
		object obj9 = !flag6;
		object obj10 = ~obj9;
		int num13 = ((obj10 != null) ? 2 : num9);
		int num14 = ~num13;
		int num15 = num13 & num14;
		_0024Laneqt = num15;
		int num16 = PlayerPrefs.GetInt((string)key4, 0);
		_0024TksbRL = num16;
		bool flag7 = _0024AkayYn(_0024MOHsEP);
		bool flag8 = !flag7;
		object obj11 = !flag8;
		if (obj11 == null)
		{
			_0024MOHsEP = 0;
		}
		bool flag9 = _0024AkayYn(_0024TksbRL);
		bool flag10 = !flag9;
		object obj12 = !flag10;
		if (obj12 == null)
		{
			_0024TksbRL = 0;
		}
	}

	[Token(Token = "0x6000C94")]
	[Address(RVA = "0x19A7D58", Offset = "0x19A3D58", Length = "0x84")]
	public bool _0024AkayYn(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		bool result = false;
		if (obj == null)
		{
			Skin[] array = skins;
			bool flag2 = skins == null;
			result = false;
			if (!flag2)
			{
				if (array.Length > _1)
				{
					PlayerStats.Record record = PlayerStats._0024TuhcKq;
					if (record != null)
					{
						Skin[] array2 = skins;
						if (skins != null)
						{
							bool flag3 = array2.Length < _1;
							object obj2 = !flag3;
							object obj3 = array2.Length - _1;
							bool flag4 = obj3 == null;
							object obj4 = ~obj2;
							object obj5 = obj4 | flag4;
							if (obj5 != null)
							{
								goto IL_022e;
							}
							object obj6 = skins + _1;
							// not recovered: Unmanaged memory load: [v146 @ X8_v7+20]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v146 @ X8_v7+20]
							if ((nint)0 != 0)
							{
								int kills = record.kills;
								// not recovered: Unmanaged memory load: [v126 @ X8_v8+18]
								object obj8 = (nint)kills - (nint)0;
								bool flag5 = (nint)obj8 < 0;
								int kills2 = record.kills;
								// not recovered: Unmanaged memory load: [v126 @ X8_v8+18]
								int num2 = (int)((nint)kills2 ^ (nint)0);
								int num3 = record.kills ^ obj8;
								int num4 = num2 & num3;
								bool flag6 = num4 < 0;
								bool flag7 = flag5 == flag6;
								result = flag7;
								goto IL_023c;
							}
						}
					}
					NullReferenceException ex = new NullReferenceException();
					goto IL_022e;
				}
				result = false;
			}
		}
		goto IL_023c;
		IL_022e:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_023c:
		return result;
	}

	[Token(Token = "0x6000C95")]
	[Address(RVA = "0x19A7DDC", Offset = "0x19A3DDC", Length = "0xF4")]
	private void _0024lZzdRm()
	{
		// not recovered: Unmanaged memory load: [3CD6390]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CD6380]
		object key2 = 0;
		// not recovered: Unmanaged memory load: [3CD6388]
		object key3 = 0;
		// not recovered: Unmanaged memory load: [3CD6378]
		object key4 = 0;
		PlayerPrefs.SetInt((string)key, _0024jHyLGs);
		PlayerPrefs.SetInt((string)key2, _0024MOHsEP);
		PlayerPrefs.SetInt((string)key3, _0024Laneqt);
		PlayerPrefs.SetInt((string)key4, _0024TksbRL);
		Saves._0024BwxHZw();
	}

	[Token(Token = "0x6000C96")]
	[Address(RVA = "0x19A7ED0", Offset = "0x19A3ED0", Length = "0x8")]
	public void _0024XZEard(int _1)
	{
		_0024jHyLGs = _1;
		_0024lZzdRm();
	}

	[Token(Token = "0x6000C97")]
	[Address(RVA = "0x19A7ED8", Offset = "0x19A3ED8", Length = "0x48")]
	public bool _0024wQudbj(int _1)
	{
		bool flag = _0024AkayYn(_1);
		if (flag)
		{
			_0024MOHsEP = _1;
			if (_0024jHyLGs == 2)
			{
				_0024jHyLGs = 0;
			}
			_0024lZzdRm();
		}
		return flag;
	}

	[Token(Token = "0x6000C98")]
	[Address(RVA = "0x19A7F20", Offset = "0x19A3F20", Length = "0x8")]
	public void _0024zcJxEh(int _1)
	{
		_0024Laneqt = _1;
		_0024lZzdRm();
	}

	[Token(Token = "0x6000C99")]
	[Address(RVA = "0x19A7F28", Offset = "0x19A3F28", Length = "0x3C")]
	public bool _0024JupPAd(int _1)
	{
		bool flag = _0024AkayYn(_1);
		if (flag)
		{
			_0024Laneqt = 1;
			_0024TksbRL = _1;
			_0024lZzdRm();
		}
		return flag;
	}

	[Token(Token = "0x6000C9A")]
	[Address(RVA = "0x19A7F64", Offset = "0x19A3F64", Length = "0x98")]
	public void _0024dxNxKD()
	{
		int num = ((_0024jHyLGs != 2) ? (_0024MOHsEP + 1) : 0);
		Skin[] array = skins;
		bool flag = skins == null;
		int num2 = num;
		Skin[] array2 = skins;
		if (flag)
		{
			goto IL_010d;
		}
		while (num < array.Length)
		{
			bool flag2 = _0024AkayYn(num);
			array2 = skins;
			bool flag3 = !flag2;
			object obj = !flag3;
			num2 = num;
			if (obj == null)
			{
				num2 = num + 1;
				bool flag4 = skins == null;
				object obj2 = !flag4;
				num = num2;
				array = skins;
				if (obj2 != null)
				{
					continue;
				}
				goto IL_010d;
			}
			goto IL_011b;
		}
		goto IL_0149;
		IL_0149:
		if (num < array.Length)
		{
			bool flag5 = _0024wQudbj(num);
			return;
		}
		_0024jHyLGs = 2;
		_0024lZzdRm();
		return;
		IL_011b:
		bool flag6 = array2 == null;
		num = num2;
		array = array2;
		if (flag6)
		{
			goto IL_010d;
		}
		goto IL_0149;
		IL_010d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_011b;
	}

	[Token(Token = "0x6000C9B")]
	[Address(RVA = "0x19A7FFC", Offset = "0x19A3FFC", Length = "0xAC")]
	public void _0024YipiAY()
	{
		int num = _0024Laneqt;
		Skin[] array2;
		int num2;
		if (_0024Laneqt != 0)
		{
			int num3;
			if (_0024Laneqt == 2)
			{
				Skin[] array = skins;
				bool flag = skins == null;
				array2 = skins;
				num2 = _0024Laneqt;
				if (flag)
				{
					goto IL_016f;
				}
				num3 = array.Length;
			}
			else
			{
				num3 = _0024TksbRL;
			}
			num = num3 + 1;
		}
		Skin[] array3 = skins;
		bool flag2 = skins == null;
		array2 = skins;
		num2 = num;
		if (flag2)
		{
			goto IL_016f;
		}
		while (num < array3.Length)
		{
			bool flag3 = _0024AkayYn(num);
			array2 = skins;
			bool flag4 = !flag3;
			object obj = !flag4;
			num2 = num;
			if (obj == null)
			{
				num2 = num + 1;
				bool flag5 = skins == null;
				object obj2 = !flag5;
				array3 = skins;
				num = num2;
				if (obj2 != null)
				{
					continue;
				}
				goto IL_016f;
			}
			goto IL_017d;
		}
		goto IL_01ab;
		IL_01ab:
		if (num < array3.Length)
		{
			bool flag6 = _0024JupPAd(num);
			return;
		}
		object obj3 = array3.Length - num;
		bool flag7 = obj3 == null;
		int num4 = (int)((flag7 ? 1u : 0u) << 1);
		_0024Laneqt = num4;
		_0024lZzdRm();
		return;
		IL_017d:
		bool flag8 = array2 == null;
		array3 = array2;
		num = num2;
		if (flag8)
		{
			goto IL_016f;
		}
		goto IL_01ab;
		IL_016f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_017d;
	}

	[Token(Token = "0x6000C9E")]
	[Address(RVA = "0x19A81CC", Offset = "0x19A41CC", Length = "0x140")]
	public int _0024ImAkVG()
	{
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		int num;
		if ((bool)(UnityEngine.Object)obj3 && _0024jHyLGs != 2 && _0024AkayYn(_0024MOHsEP))
		{
			// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+50]
			object obj5 = 0;
			num = 0;
			while (true)
			{
				int num2 = num;
				// not recovered: Unmanaged memory load: [v141 @ X8_v14+18]
				bool flag = (nint)num2 < (nint)0;
				object obj6 = !flag;
				int num3 = num;
				// not recovered: Unmanaged memory load: [v141 @ X8_v14+18]
				if ((nint)num3 >= (nint)0)
				{
					break;
				}
				if (obj6 == null)
				{
					object obj7 = obj5 + num;
					// not recovered: Unmanaged memory load: [v267 @ X8_v16+20]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v178 @ X8_v17+18]
					if ((nint)0 == _0024jHyLGs)
					{
						Skin[] array = skins;
						bool flag2 = _0024MOHsEP < array.Length;
						object obj9 = !flag2;
						if (obj9 != null)
						{
							goto IL_020a;
						}
						object obj10 = array + _0024MOHsEP;
						// not recovered: Unmanaged memory load: [v273 @ X9_v11+20]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v178 @ X8_v17+20]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v153 @ X9_v12+20]
						bool flag3 = (UnityEngine.Object)num4 == (UnityEngine.Object)0;
						bool flag4 = !flag3;
						object obj12 = !flag4;
						if (obj12 != null)
						{
							goto IL_021d;
						}
					}
					// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+50]
					obj5 = 0;
					num++;
					// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+50]
					bool flag5 = (nint)0 == 0;
					object obj13 = !flag5;
					if (obj13 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				goto IL_020a;
				IL_020a:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (int)ex;
			}
		}
		num = -1;
		goto IL_021d;
		IL_021d:
		return num;
	}

	[Token(Token = "0x6000C9F")]
	[Address(RVA = "0x19A830C", Offset = "0x19A430C", Length = "0x158")]
	public int _0024nHOhZE()
	{
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		int num;
		if (!(UnityEngine.Object)obj3 || _0024Laneqt == 2)
		{
			num = -1;
			goto IL_026e;
		}
		Skin[] array = skins;
		object obj5;
		object obj6;
		if (_0024Laneqt == 1)
		{
			obj5 = this + 52;
		}
		else
		{
			if (_0024jHyLGs == 2)
			{
				obj6 = 0;
				goto IL_00df;
			}
			obj5 = this + 44;
		}
		obj6 = obj5;
		goto IL_00df;
		IL_00df:
		bool flag = (nint)obj6 < array.Length;
		object obj7 = !flag;
		if (obj7 == null)
		{
			object obj8 = (object)array + obj6;
			// not recovered: Unmanaged memory load: [v275 @ X8_v14+20]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X19_v4 (UnityEngine.Object)+28]
			object obj10 = 0;
			num = 0;
			while (true)
			{
				int num2 = num;
				// not recovered: Unmanaged memory load: [v282 @ X8_v16+18]
				if ((nint)num2 < (nint)0)
				{
					int num3 = num;
					// not recovered: Unmanaged memory load: [v282 @ X8_v16+18]
					bool flag2 = (nint)num3 < (nint)0;
					object obj11 = !flag2;
					if (obj11 != null)
					{
						break;
					}
					object obj12 = obj10 + num;
					// not recovered: Unmanaged memory load: [v305 @ X8_v17+20]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v156 @ X8_v18+18]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v262 @ X9_v9+20]
					bool flag3 = (UnityEngine.Object)num4 == (UnityEngine.Object)0;
					bool flag4 = !flag3;
					object obj14 = !flag4;
					if (obj14 == null)
					{
						// not recovered: Unmanaged memory load: [v54 @ X19_v4 (UnityEngine.Object)+28]
						obj10 = 0;
						num++;
						// not recovered: Unmanaged memory load: [v54 @ X19_v4 (UnityEngine.Object)+28]
						bool flag5 = (nint)0 == 0;
						object obj15 = !flag5;
						if (obj15 == null)
						{
							throw new NullReferenceException();
						}
						continue;
					}
				}
				else
				{
					num = 0;
				}
				goto IL_026e;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
		IL_026e:
		return num;
	}

	[Token(Token = "0x6000CA0")]
	[Address(RVA = "0x19A8464", Offset = "0x19A4464", Length = "0x19C")]
	public void _0024sRzGFs()
	{
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v91 @ X8_v21+98]
			object obj5 = 0;
			int _;
			if (Loadout._0024WGppCI)
			{
				_ = -1;
			}
			else
			{
				int num = _0024ImAkVG();
				_ = num;
			}
			((VestArmor)obj5)._0024IECaKA(_);
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v103 @ X8_v11+98]
		object obj8 = 0;
		if ((bool)(UnityEngine.Object)obj8)
		{
			object obj9 = obj6;
			// not recovered: Unmanaged memory load: [v130 @ X8_v15+98]
			object obj10 = 0;
			int _2;
			if (Loadout._0024WGppCI)
			{
				_2 = -1;
			}
			else
			{
				int num2 = _0024nHOhZE();
				_2 = num2;
			}
			((Helmets)obj10)._0024ZPtZjJ(_2);
		}
	}

	[Token(Token = "0x6000CA1")]
	[Address(RVA = "0x19A8600", Offset = "0x19A4600", Length = "0x2CC")]
	public void _0024rgbDsG(GorillaBodyRig _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v5+98]
		object obj3 = 0;
		bool flag;
		if (!(UnityEngine.Object)obj3)
		{
			flag = false;
		}
		else
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v85 @ X8_v43+98]
			object obj5 = 0;
			bool flag2 = ((Loadout)obj5)._0024yOjqiO;
			flag = flag2;
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v145 @ X8_v10+98]
		object obj8 = 0;
		if ((bool)(UnityEngine.Object)obj8)
		{
			object obj9 = obj6;
			// not recovered: Unmanaged memory load: [v218 @ X8_v25+98]
			object obj10 = 0;
			Transform _2 = VestArmor._0024ghyaHj(_1);
			int _3;
			if (flag)
			{
				_3 = -1;
			}
			else
			{
				int num = _0024ImAkVG();
				_3 = num;
			}
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v261 @ X8_v29+98]
			object obj12 = 0;
			bool _4;
			if ((bool)(UnityEngine.Object)obj12)
			{
				object obj13 = obj;
				// not recovered: Unmanaged memory load: [v283 @ X8_v34+98]
				object obj14 = 0;
				_4 = ((Loadout)obj14)._0024rBVOZE;
			}
			else
			{
				_4 = false;
			}
			((VestArmor)obj10)._0024NHxANv(_2, _3, _4);
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj15 = 0;
		object obj16 = obj15;
		// not recovered: Unmanaged memory load: [v230 @ X8_v15+98]
		object obj17 = 0;
		if ((bool)(UnityEngine.Object)obj17)
		{
			object obj18 = obj15;
			// not recovered: Unmanaged memory load: [v252 @ X8_v19+98]
			object obj19 = 0;
			Transform _5 = Helmets._0024gtIWNV(_1);
			int _6;
			if (flag)
			{
				_6 = -1;
			}
			else
			{
				int num2 = _0024nHOhZE();
				_6 = num2;
			}
			((Helmets)obj19)._0024ZRYxtq(_5, _6, flag);
		}
	}

	[Token(Token = "0x6000CA2")]
	[Address(RVA = "0x19A88CC", Offset = "0x19A48CC", Length = "0x8")]
	public GearLocker()
	{
	}
}
