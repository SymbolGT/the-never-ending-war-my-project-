using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0x19A7B58", Offset = "0x19A3B58", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x1700018E")]
	public int _0024TuhcKq
	{
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0x19A7BB0", Offset = "0x19A3BB0", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x1700018F")]
	public int _0024RNniif
	{
		[Token(Token = "0x6000C8F")]
		[Address(RVA = "0x19A7BB8", Offset = "0x19A3BB8", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000190")]
	public int _0024rBVOZE
	{
		[Token(Token = "0x6000C90")]
		[Address(RVA = "0x19A7BC0", Offset = "0x19A3BC0", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000191")]
	public int _0024RDPaOs
	{
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0x19A7BC8", Offset = "0x19A3BC8", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000192")]
	public static int _0024yOjqiO
	{
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0x19A7BD0", Offset = "0x19A3BD0", Length = "0x20")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000193")]
	public string _0024WGppCI
	{
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x19A80A8", Offset = "0x19A40A8", Length = "0x84")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000194")]
	public string _0024OrCBuW
	{
		[Token(Token = "0x6000C9D")]
		[Address(RVA = "0x19A812C", Offset = "0x19A412C", Length = "0xA0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000C93")]
	[Address(RVA = "0x19A7BF0", Offset = "0x19A3BF0", Length = "0x168")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000C94")]
	[Address(RVA = "0x19A7D58", Offset = "0x19A3D58", Length = "0x84")]
	public bool _0024AkayYn(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000C95")]
	[Address(RVA = "0x19A7DDC", Offset = "0x19A3DDC", Length = "0xF4")]
	private void _0024lZzdRm()
	{
	}

	[Token(Token = "0x6000C96")]
	[Address(RVA = "0x19A7ED0", Offset = "0x19A3ED0", Length = "0x8")]
	public void _0024XZEard(int _1)
	{
	}

	[Token(Token = "0x6000C97")]
	[Address(RVA = "0x19A7ED8", Offset = "0x19A3ED8", Length = "0x48")]
	public bool _0024wQudbj(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000C98")]
	[Address(RVA = "0x19A7F20", Offset = "0x19A3F20", Length = "0x8")]
	public void _0024zcJxEh(int _1)
	{
	}

	[Token(Token = "0x6000C99")]
	[Address(RVA = "0x19A7F28", Offset = "0x19A3F28", Length = "0x3C")]
	public bool _0024JupPAd(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000C9A")]
	[Address(RVA = "0x19A7F64", Offset = "0x19A3F64", Length = "0x98")]
	public void _0024dxNxKD()
	{
	}

	[Token(Token = "0x6000C9B")]
	[Address(RVA = "0x19A7FFC", Offset = "0x19A3FFC", Length = "0xAC")]
	public void _0024YipiAY()
	{
	}

	[Token(Token = "0x6000C9E")]
	[Address(RVA = "0x19A81CC", Offset = "0x19A41CC", Length = "0x140")]
	public int _0024ImAkVG()
	{
		return 0;
	}

	[Token(Token = "0x6000C9F")]
	[Address(RVA = "0x19A830C", Offset = "0x19A430C", Length = "0x158")]
	public int _0024nHOhZE()
	{
		return 0;
	}

	[Token(Token = "0x6000CA0")]
	[Address(RVA = "0x19A8464", Offset = "0x19A4464", Length = "0x19C")]
	public void _0024sRzGFs()
	{
	}

	[Token(Token = "0x6000CA1")]
	[Address(RVA = "0x19A8600", Offset = "0x19A4600", Length = "0x2CC")]
	public void _0024rgbDsG(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x6000CA2")]
	[Address(RVA = "0x19A88CC", Offset = "0x19A48CC", Length = "0x8")]
	public GearLocker()
	{
	}
}
