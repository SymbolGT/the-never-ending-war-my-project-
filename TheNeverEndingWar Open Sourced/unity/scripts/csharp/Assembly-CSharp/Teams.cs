using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000206")]
public class Teams : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000207")]
	public class Side
	{
		[Token(Token = "0x4001588")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x4001589")]
		[FieldOffset(Offset = "0x18")]
		public GorillaBodyRig rig;

		[Token(Token = "0x400158A")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] spawns;

		[Token(Token = "0x400158B")]
		[FieldOffset(Offset = "0x28")]
		public BoxCollider safeZone;

		[Token(Token = "0x400158C")]
		[FieldOffset(Offset = "0x30")]
		public Color color;

		[NonSerialized]
		[Token(Token = "0x400158D")]
		[FieldOffset(Offset = "0x40")]
		public GameObject template;

		[Token(Token = "0x6001103")]
		[Address(RVA = "0x1A1BC5C", Offset = "0x1A17C5C", Length = "0x60")]
		public Side()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400157D")]
	private static Teams _0024TFCOls;

	[CompilerGenerated]
	[Token(Token = "0x400157E")]
	private static Action<int> _0024PNnzJi;

	[Token(Token = "0x400157F")]
	[FieldOffset(Offset = "0x20")]
	public Side[] sides;

	[Token(Token = "0x4001580")]
	[FieldOffset(Offset = "0x28")]
	public float enemyPush;

	[Token(Token = "0x4001581")]
	[FieldOffset(Offset = "0x2C")]
	public float spawnSpread;

	[Token(Token = "0x4001582")]
	[FieldOffset(Offset = "0x30")]
	public int barrierLayer;

	[Token(Token = "0x4001583")]
	[FieldOffset(Offset = "0x38")]
	public GameObject[] baseWalls;

	[CompilerGenerated]
	[Token(Token = "0x4001584")]
	private static int _0024rrbueJ;

	[Token(Token = "0x4001585")]
	[FieldOffset(Offset = "0x40")]
	private GorillaBodyRig _0024TuHsai;

	[Token(Token = "0x4001586")]
	[FieldOffset(Offset = "0x48")]
	private float _0024gQKioV;

	[Token(Token = "0x4001587")]
	[FieldOffset(Offset = "0x4C")]
	private bool _0024bHthax;

	[Token(Token = "0x17000240")]
	public static Teams _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EA")]
		[Address(RVA = "0x1A19694", Offset = "0x1A15694", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010EB")]
		[Address(RVA = "0x1A196EC", Offset = "0x1A156EC", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x17000241")]
	public static int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EE")]
		[Address(RVA = "0x1A1993C", Offset = "0x1A1593C", Length = "0x58")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010EF")]
		[Address(RVA = "0x1A19994", Offset = "0x1A15994", Length = "0x5C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000242")]
	public GorillaBodyRig _0024RNniif
	{
		[Token(Token = "0x60010F0")]
		[Address(RVA = "0x1A199F0", Offset = "0x1A159F0", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000243")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x60010F1")]
		[Address(RVA = "0x1A199F8", Offset = "0x1A159F8", Length = "0x24")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x14000003")]
	public static event Action<int> _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EC")]
		[Address(RVA = "0x1A19754", Offset = "0x1A15754", Length = "0xF4")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60010ED")]
		[Address(RVA = "0x1A19848", Offset = "0x1A15848", Length = "0xF4")]
		remove
		{
		}
	}

	[Token(Token = "0x60010F2")]
	[Address(RVA = "0x1A19A1C", Offset = "0x1A15A1C", Length = "0x4EC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60010F3")]
	[Address(RVA = "0x1A19F08", Offset = "0x1A15F08", Length = "0x70")]
	public GameObject _0024pGJhbq(int _1)
	{
		return null;
	}

	[Token(Token = "0x60010F4")]
	[Address(RVA = "0x1A19F78", Offset = "0x1A15F78", Length = "0x118")]
	public static string _0024MVTLNc(int _1)
	{
		return null;
	}

	[Token(Token = "0x60010F5")]
	[Address(RVA = "0x1A19568", Offset = "0x1A15568", Length = "0x118")]
	public static Color _0024puazkm(int _1)
	{
		return default;
	}

	[Token(Token = "0x60010F6")]
	[Address(RVA = "0x1A1A090", Offset = "0x1A16090", Length = "0x118")]
	public static int _0024ZLvRZY(string _1)
	{
		return 0;
	}

	[Token(Token = "0x60010F7")]
	[Address(RVA = "0x1A1A1A8", Offset = "0x1A161A8", Length = "0xE8")]
	public static bool _0024pbHbyH(string _1)
	{
		return false;
	}

	[Token(Token = "0x60010F8")]
	[Address(RVA = "0x1A1A290", Offset = "0x1A16290", Length = "0x178")]
	public bool _0024Mxemte(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x60010F9")]
	[Address(RVA = "0x1A1A408", Offset = "0x1A16408", Length = "0x198")]
	public static bool _0024vcDYkx(int _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x60010FA")]
	[Address(RVA = "0x1A1A5A0", Offset = "0x1A165A0", Length = "0x21C")]
	public static bool _0024UkJxAf()
	{
		return false;
	}

	[Token(Token = "0x60010FB")]
	[Address(RVA = "0x1A1A83C", Offset = "0x1A1683C", Length = "0x1E8")]
	public static bool _0024sHvKvU(RemotePlayer _1)
	{
		return false;
	}

	[Token(Token = "0x60010FC")]
	[Address(RVA = "0x1A1AAA8", Offset = "0x1A16AA8", Length = "0x70")]
	public Transform _0024iyJeqF(int _1)
	{
		return null;
	}

	[Token(Token = "0x60010FD")]
	[Address(RVA = "0x1A1AB18", Offset = "0x1A16B18", Length = "0x384")]
	public Vector3 _0024FBQaWr(Transform _1)
	{
		return default;
	}

	[Token(Token = "0x60010FE")]
	[Address(RVA = "0x1A1AE9C", Offset = "0x1A16E9C", Length = "0x564")]
	public void _0024IBRtwS(int _1)
	{
	}

	[Token(Token = "0x60010FF")]
	[Address(RVA = "0x1A1B608", Offset = "0x1A17608", Length = "0xEC")]
	private void _0024qEJIHU()
	{
	}

	[Token(Token = "0x6001100")]
	[Address(RVA = "0x1A1B6F4", Offset = "0x1A176F4", Length = "0x4A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6001101")]
	[Address(RVA = "0x1A1BB98", Offset = "0x1A17B98", Length = "0x78")]
	public Teams()
	{
	}
}
