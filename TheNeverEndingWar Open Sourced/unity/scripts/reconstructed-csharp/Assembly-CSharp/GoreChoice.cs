using System;
using UnityEngine;

[Token(Token = "0x2000193")]
public class GoreChoice : ScriptableObject
{
	[Token(Token = "0x4000FD1")]
	[FieldOffset(Offset = "0x18")]
	public bool pack = true;

	[Token(Token = "0x4000FD2")]
	[FieldOffset(Offset = "0x20")]
	public Material meat;

	[Token(Token = "0x4000FD3")]
	[FieldOffset(Offset = "0x28")]
	public Material section;

	[Token(Token = "0x4000FD4")]
	[FieldOffset(Offset = "0x30")]
	public Material flesh;

	[Token(Token = "0x4000FD5")]
	[FieldOffset(Offset = "0x38")]
	public Material sinew;

	[Token(Token = "0x4000FD6")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip[] rips;

	[Token(Token = "0x4000FD7")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip[] stretches;

	[Token(Token = "0x4000FD8")]
	[FieldOffset(Offset = "0x50")]
	public AudioClip[] snaps;

	[Token(Token = "0x4000FD9")]
	[FieldOffset(Offset = "0x58")]
	public AudioClip[] cracks;

	[Token(Token = "0x4000FDA")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip[] squelches;

	[Token(Token = "0x4000FDB")]
	[FieldOffset(Offset = "0x68")]
	public AudioClip[] splats;

	[Token(Token = "0x4000FDC")]
	[FieldOffset(Offset = "0x70")]
	public AudioClip[] gushes;

	[Token(Token = "0x4000FDD")]
	[FieldOffset(Offset = "0x78")]
	public AudioClip[] grabs;

	[Token(Token = "0x4000FDE")]
	private static GoreChoice _0024CnGSKj;

	[Token(Token = "0x4000FDF")]
	private static bool _0024DCsqaw;

	[Token(Token = "0x17000195")]
	public static GoreChoice _0024ZMneaX
	{
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x19A88DC", Offset = "0x19A48DC", Length = "0x138")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD63A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v62 @ X8_v5+8]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CD63B0]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD63A8]
				object obj6 = 0;
				// not recovered: Method not found @1FC30BC
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v72 @ X8_v17+98]
				object obj8 = 0;
				object obj9 = default;
				obj8 = obj9;
				object obj10 = obj;
				// not recovered: Method not found @1833880
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v83 @ X8_v20+98]
				object obj12 = 0;
				_ = 1;
				// not recovered: Unmanaged memory load: [v83 @ X8_v20+98]
				obj3 = 0;
			}
			bool flag2 = (UnityEngine.Object)obj3;
			bool flag3 = !flag2;
			GoreChoice result = null;
			if (!flag3)
			{
				object obj13 = obj;
				// not recovered: Unmanaged memory load: [v88 @ X8_v8+98]
				object obj14 = 0;
				object obj15 = obj14;
				if (obj14 == null)
				{
					return (GoreChoice)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v90 @ X8_v10+18]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v90 @ X8_v10+20]
					bool flag4 = (UnityEngine.Object)0;
					bool flag5 = !flag4;
					result = null;
					if (!flag5)
					{
						object obj16 = obj;
						// not recovered: Unmanaged memory load: [v121 @ X8_v12+98]
						object obj17 = 0;
						result = (GoreChoice)obj17;
					}
				}
				else
				{
					result = null;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x6000CA5")]
	[Address(RVA = "0x19A8A14", Offset = "0x19A4A14", Length = "0x150")]
	public static Material _0024gENWee(string _1)
	{
		GoreChoice goreChoice = _0024ZMneaX;
		bool flag = goreChoice;
		bool flag2 = !flag;
		UnityEngine.Object obj = null;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD6128]
			object obj2 = 0;
			string text = default;
			object obj3;
			if (text == (string)obj2)
			{
				if ((object)goreChoice == null)
				{
					goto IL_01a7;
				}
				obj3 = goreChoice + 32;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD5698]
				object obj4 = 0;
				if (text == (string)obj4)
				{
					if ((object)goreChoice == null)
					{
						goto IL_01a7;
					}
					obj3 = goreChoice + 40;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD5B98]
					object obj5 = 0;
					bool flag3 = text == (string)obj5;
					bool flag4 = !flag3;
					obj = null;
					if (flag4)
					{
						goto IL_01c3;
					}
					if ((object)goreChoice == null)
					{
						goto IL_01a7;
					}
					obj3 = goreChoice + 48;
				}
			}
			obj = (UnityEngine.Object)obj3;
		}
		goto IL_01c3;
		IL_01a7:
		return (Material)(object)new NullReferenceException();
		IL_01c3:
		if ((bool)obj)
		{
			return (Material)obj;
		}
		// not recovered: Unmanaged memory load: [3CD63B8]
		object obj6 = 0;
		// not recovered: Method not found @1FC30BC
		Material result = default;
		return result;
	}

	[Token(Token = "0x6000CA6")]
	[Address(RVA = "0x19A8B64", Offset = "0x19A4B64", Length = "0x48")]
	public static void _0024YwbQAO()
	{
		// not recovered: Unmanaged memory load: [3CD63A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		_ = 0;
	}

	[Token(Token = "0x6000CA7")]
	[Address(RVA = "0x19A8BAC", Offset = "0x19A4BAC", Length = "0x160")]
	public static bool _0024MQXyVF(AudioClip[] _1, Vector3 _2, float _3, float _4 = 18f)
	{
		if (_1 != null && _1.Length != 0 && WarCorpse._0024RDPaOs)
		{
			bool flag = Traitors._0024RNniif;
			bool flag2 = !flag;
			float num = _4;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num2 = num * 0f;
			float num3 = _3;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num4 = num3 * 0f;
			object obj = !flag2;
			object obj2 = ~obj;
			float _5 = ((obj2 != null) ? _4 : num2);
			object obj3 = !flag2;
			object obj4 = ~obj3;
			float _6 = ((obj4 != null) ? _3 : num4);
			int num5 = UnityEngine.Random.Range(0, _1.Length);
			bool flag3 = num5 < _1.Length;
			object obj5 = !flag3;
			if (obj5 == null)
			{
				object obj6 = _1 + num5;
				// not recovered: Unmanaged memory load: [A1DCFC]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [A1DE68]
				float _7 = UnityEngine.Random.Range(num6, 0f);
				// not recovered: Unmanaged memory load: [v204 @ X8_v11+20]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [A1D960]
				GunFX._0024kVGREa((AudioClip)num7, _2, _6, _7, 0f, _5);
				return true;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000CA8")]
	[Address(RVA = "0x19A8D0C", Offset = "0x19A4D0C", Length = "0x10")]
	public GoreChoice()
	{
	}
}
