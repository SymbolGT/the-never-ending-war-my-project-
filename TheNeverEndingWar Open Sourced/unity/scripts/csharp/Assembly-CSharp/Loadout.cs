using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001BF")]
public class Loadout : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001C0")]
	public class Kit
	{
		[Token(Token = "0x400131F")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x4001320")]
		[FieldOffset(Offset = "0x18")]
		public string primary;

		[Token(Token = "0x4001321")]
		[FieldOffset(Offset = "0x20")]
		public string about;

		[Token(Token = "0x4001322")]
		[FieldOffset(Offset = "0x28")]
		public int extraGrenades;

		[Token(Token = "0x6000EFC")]
		[Address(RVA = "0x19EA658", Offset = "0x19E6658", Length = "0x8")]
		public Kit()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4001314")]
	private static Loadout _0024TdDkxH;

	[Token(Token = "0x4001315")]
	[FieldOffset(Offset = "0x20")]
	public Kit[] kits;

	[Token(Token = "0x4001316")]
	private const string _0024UdBgjv = "loadout_class";

	[Token(Token = "0x4001317")]
	private const string _0024oFMGRj = "MEDIC";

	[Token(Token = "0x4001318")]
	private const string _0024JyajST = "OFFICER";

	[Token(Token = "0x4001319")]
	[FieldOffset(Offset = "0x28")]
	private int _0024szBRKX;

	[Token(Token = "0x400131A")]
	[FieldOffset(Offset = "0x2C")]
	private int _0024ELExUG;

	[Token(Token = "0x400131B")]
	[FieldOffset(Offset = "0x30")]
	private bool _0024jGVyTQ;

	[Token(Token = "0x400131C")]
	[FieldOffset(Offset = "0x31")]
	private bool _0024GQNllK;

	[Token(Token = "0x400131D")]
	[FieldOffset(Offset = "0x34")]
	private float _0024kLueap;

	[Token(Token = "0x400131E")]
	[FieldOffset(Offset = "0x38")]
	public readonly _0024CvTYQq slots;

	[Token(Token = "0x170001F0")]
	public static Loadout _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000EE4")]
		[Address(RVA = "0x19E9F30", Offset = "0x19E5F30", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000EE5")]
		[Address(RVA = "0x19E9F78", Offset = "0x19E5F78", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170001F1")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x6000EE6")]
		[Address(RVA = "0x19E9FD0", Offset = "0x19E5FD0", Length = "0x30")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001F2")]
	private bool _0024RNniif
	{
		[Token(Token = "0x6000EE8")]
		[Address(RVA = "0x19EA09C", Offset = "0x19E609C", Length = "0x8C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001F3")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x6000EE9")]
		[Address(RVA = "0x19EA128", Offset = "0x19E6128", Length = "0x50")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001F4")]
	public bool _0024RDPaOs
	{
		[Token(Token = "0x6000EEA")]
		[Address(RVA = "0x19EA1B4", Offset = "0x19E61B4", Length = "0x8C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001F5")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x6000EEB")]
		[Address(RVA = "0x19EA240", Offset = "0x19E6240", Length = "0x50")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001F6")]
	public static bool _0024WGppCI
	{
		[Token(Token = "0x6000EEC")]
		[Address(RVA = "0x19E2A18", Offset = "0x19DEA18", Length = "0x120")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001F7")]
	public int _0024OrCBuW
	{
		[Token(Token = "0x6000EED")]
		[Address(RVA = "0x19EA290", Offset = "0x19E6290", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x170001F8")]
	public Kit _0024IVYkWz
	{
		[Token(Token = "0x6000EEE")]
		[Address(RVA = "0x19EA298", Offset = "0x19E6298", Length = "0x34")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001F9")]
	public string _0024qpRVuG
	{
		[Token(Token = "0x6000EEF")]
		[Address(RVA = "0x19EA178", Offset = "0x19E6178", Length = "0x3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000EE7")]
	[Address(RVA = "0x19EA000", Offset = "0x19E6000", Length = "0x9C")]
	public bool _0024elugrl(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000EF0")]
	[Address(RVA = "0x19EA2CC", Offset = "0x19E62CC", Length = "0x60")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000EF1")]
	[Address(RVA = "0x19EA45C", Offset = "0x19E645C", Length = "0x1F4")]
	private void _0024kVuhMs(string _1, string _2, string _3)
	{
	}

	[Token(Token = "0x6000EF2")]
	[Address(RVA = "0x19EA32C", Offset = "0x19E632C", Length = "0x130")]
	private void _0024TJShAY()
	{
	}

	[Token(Token = "0x6000EF3")]
	[Address(RVA = "0x19EA660", Offset = "0x19E6660", Length = "0x22C")]
	public static bool _0024hsXKQI()
	{
		return false;
	}

	[Token(Token = "0x6000EF4")]
	[Address(RVA = "0x19EA88C", Offset = "0x19E688C", Length = "0x84")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000EF5")]
	[Address(RVA = "0x19EA910", Offset = "0x19E6910", Length = "0x98")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000EF6")]
	[Address(RVA = "0x19EA9A8", Offset = "0x19E69A8", Length = "0x4BC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000EF7")]
	[Address(RVA = "0x19EB054", Offset = "0x19E7054", Length = "0x8")]
	public void _0024XqtKHJ()
	{
	}

	[Token(Token = "0x6000EF8")]
	[Address(RVA = "0x19EB05C", Offset = "0x19E705C", Length = "0x204")]
	public bool _0024rEnTFh(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000EF9")]
	[Address(RVA = "0x19EAE64", Offset = "0x19E6E64", Length = "0x1F0")]
	private void _0024mglqKL()
	{
	}

	[Token(Token = "0x6000EFA")]
	[Address(RVA = "0x19EB260", Offset = "0x19E7260", Length = "0xB8")]
	private static void _0024bAuTMd(GunHands _1, int _2, string _3)
	{
	}

	[Token(Token = "0x6000EFB")]
	[Address(RVA = "0x19EB318", Offset = "0x19E7318", Length = "0x468")]
	public Loadout()
	{
	}
}
