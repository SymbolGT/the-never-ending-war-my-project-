using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000159")]
public class Armory : MonoBehaviour
{
	[Token(Token = "0x200015A")]
	private class _0024yDFFzA
	{
		[Token(Token = "0x4000D09")]
		[FieldOffset(Offset = "0x10")]
		public Gun _0024ZKerVS;

		[Token(Token = "0x4000D0A")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024vEqwvt;

		[Token(Token = "0x4000D0B")]
		[FieldOffset(Offset = "0x20")]
		public int _0024fEDQdV;

		[Token(Token = "0x4000D0C")]
		[FieldOffset(Offset = "0x24")]
		public int _0024CgEJyb;

		[Token(Token = "0x4000D0D")]
		[FieldOffset(Offset = "0x28")]
		public int _0024XNXyFh;

		[Token(Token = "0x4000D0E")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024IXHmQQ;

		[Token(Token = "0x4000D0F")]
		[FieldOffset(Offset = "0x30")]
		public float _0024PVPalW;

		[Token(Token = "0x6000A79")]
		[Address(RVA = "0x194E14C", Offset = "0x194A14C", Length = "0x10")]
		public _0024yDFFzA()
		{
		}
	}

	[Token(Token = "0x200015B")]
	private class _0024hsSbaN
	{
		[Token(Token = "0x4000D10")]
		[FieldOffset(Offset = "0x10")]
		public Gun _0024ifJmtq;

		[Token(Token = "0x4000D11")]
		[FieldOffset(Offset = "0x18")]
		public float _0024ArXFOF;

		[Token(Token = "0x4000D12")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024hEvoxI;

		[Token(Token = "0x4000D13")]
		[FieldOffset(Offset = "0x20")]
		public Renderer[] _0024jJPGqZ;

		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x194EA64", Offset = "0x194AA64", Length = "0x10")]
		public _0024hsSbaN()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000CF3")]
	private static Armory _0024ZfbvOQ;

	[Token(Token = "0x4000CF4")]
	public const int _0024QwwFbW = 162;

	[Token(Token = "0x4000CF5")]
	[FieldOffset(Offset = "0x20")]
	public Gun[] guns;

	[Token(Token = "0x4000CF6")]
	[FieldOffset(Offset = "0x28")]
	public GunMag[] mags;

	[Token(Token = "0x4000CF7")]
	[FieldOffset(Offset = "0x30")]
	public Transform[] slots;

	[Token(Token = "0x4000CF8")]
	[FieldOffset(Offset = "0x38")]
	public int[] slotTypes;

	[Token(Token = "0x4000CF9")]
	[FieldOffset(Offset = "0x40")]
	public float returnDelay;

	[Token(Token = "0x4000CFA")]
	[FieldOffset(Offset = "0x44")]
	public float returnDistance;

	[Token(Token = "0x4000CFB")]
	[FieldOffset(Offset = "0x48")]
	public bool spawnOnStart;

	[Token(Token = "0x4000CFC")]
	[FieldOffset(Offset = "0x4C")]
	public float respawnDelay;

	[Token(Token = "0x4000CFD")]
	[FieldOffset(Offset = "0x50")]
	public float droppedLifetime;

	[Token(Token = "0x4000CFE")]
	[FieldOffset(Offset = "0x54")]
	public float fadeTime;

	[Token(Token = "0x4000CFF")]
	[FieldOffset(Offset = "0x58")]
	public int maxDropped;

	[Token(Token = "0x4000D00")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip dropClip;

	[Token(Token = "0x4000D01")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<_0024yDFFzA> _0024ZDMcSa;

	[Token(Token = "0x4000D02")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<Gun> _0024ZTGBem;

	[Token(Token = "0x4000D03")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024hsSbaN> _0024Evhrbn;

	[Token(Token = "0x4000D04")]
	[FieldOffset(Offset = "0x80")]
	private readonly Dictionary<int, Gun> _0024LXjTeY;

	[Token(Token = "0x4000D05")]
	[FieldOffset(Offset = "0x88")]
	private readonly Dictionary<int, _0024yDFFzA> _0024OEZkBs;

	[Token(Token = "0x4000D06")]
	[FieldOffset(Offset = "0x90")]
	private MaterialPropertyBlock _0024AYpCYe;

	[CompilerGenerated]
	[Token(Token = "0x4000D07")]
	[FieldOffset(Offset = "0x98")]
	private bool _0024LKGmyG;

	[Token(Token = "0x4000D08")]
	[FieldOffset(Offset = "0x99")]
	private bool _0024TzCOhm;

	[Token(Token = "0x17000156")]
	public static Armory _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A5C")]
		[Address(RVA = "0x194D8CC", Offset = "0x19498CC", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A5D")]
		[Address(RVA = "0x194D914", Offset = "0x1949914", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x17000157")]
	public IReadOnlyList<Gun> _0024TuhcKq
	{
		[Token(Token = "0x6000A5E")]
		[Address(RVA = "0x194D96C", Offset = "0x194996C", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000158")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x194D974", Offset = "0x1949974", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x194D97C", Offset = "0x194997C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000A61")]
	[Address(RVA = "0x194D984", Offset = "0x1949984", Length = "0x314")]
	public void _0024DGxZtE(bool _1)
	{
	}

	[Token(Token = "0x6000A62")]
	[Address(RVA = "0x194DC98", Offset = "0x1949C98", Length = "0x100")]
	private void _0024VuaIjd(Gun _1)
	{
	}

	[Token(Token = "0x6000A63")]
	[Address(RVA = "0x194DD98", Offset = "0x1949D98", Length = "0xB0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0x194DE48", Offset = "0x1949E48", Length = "0x10")]
	private void Start()
	{
	}

	[Token(Token = "0x6000A65")]
	[Address(RVA = "0x194DE58", Offset = "0x1949E58", Length = "0x284")]
	public void _0024wjSFIF()
	{
	}

	[Token(Token = "0x6000A66")]
	[Address(RVA = "0x194E0DC", Offset = "0x194A0DC", Length = "0x70")]
	public int _0024sbKbcR(int _1)
	{
		return 0;
	}

	[Token(Token = "0x6000A67")]
	[Address(RVA = "0x194E15C", Offset = "0x194A15C", Length = "0xC")]
	private static int _0024kFLhKS(int _1, int _2)
	{
		return 0;
	}

	[Token(Token = "0x6000A68")]
	[Address(RVA = "0x194E168", Offset = "0x194A168", Length = "0x224")]
	private Gun _0024fluIAw(int _1, Transform _2, int _3)
	{
		return null;
	}

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0x194E4F8", Offset = "0x194A4F8", Length = "0x110")]
	private void _0024dupwuD(Gun _1, int _2)
	{
	}

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0x194E608", Offset = "0x194A608", Length = "0xDC")]
	public Gun _0024EQNKxJ(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0x194E6E4", Offset = "0x194A6E4", Length = "0x380")]
	public Gun _0024sCLTGK(int _1, Vector3 _2, Quaternion _3)
	{
		return null;
	}

	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0x194E38C", Offset = "0x194A38C", Length = "0x16C")]
	private void _0024SBITTe(Gun _1, Transform _2)
	{
	}

	[Token(Token = "0x6000A6D")]
	[Address(RVA = "0x194EA74", Offset = "0x194AA74", Length = "0x398")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A6E")]
	[Address(RVA = "0x194EE0C", Offset = "0x194AE0C", Length = "0x36C")]
	private void _0024mfgVva(float _1)
	{
	}

	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0x194F348", Offset = "0x194B348", Length = "0x234")]
	public void _0024ynkkdR(Transform _1)
	{
	}

	[Token(Token = "0x6000A70")]
	[Address(RVA = "0x194F178", Offset = "0x194B178", Length = "0x1D0")]
	private void _0024niwDsg(_0024hsSbaN _1, float _2)
	{
	}

	[Token(Token = "0x6000A71")]
	[Address(RVA = "0x194F57C", Offset = "0x194B57C", Length = "0x310")]
	public Gun _0024HzxQsj(int _1, Vector3 _2, Quaternion _3)
	{
		return null;
	}

	[Token(Token = "0x6000A72")]
	[Address(RVA = "0x194F88C", Offset = "0x194B88C", Length = "0x124")]
	public void _0024xtDVgV(Gun _1)
	{
	}

	[Token(Token = "0x6000A73")]
	[Address(RVA = "0x194F9B0", Offset = "0x194B9B0", Length = "0xF8")]
	public int _0024FSEhaq(string _1)
	{
		return 0;
	}

	[Token(Token = "0x6000A74")]
	[Address(RVA = "0x194FAA8", Offset = "0x194BAA8", Length = "0x14C")]
	public GunMag _0024MekUZw(int _1, Vector3 _2, Quaternion _3, int _4)
	{
		return null;
	}

	[Token(Token = "0x6000A75")]
	[Address(RVA = "0x194FBF4", Offset = "0x194BBF4", Length = "0x22C")]
	public GunMag _0024iMDzoc(Gun _1, Vector3 _2, Quaternion _3)
	{
		return null;
	}

	[Token(Token = "0x6000A76")]
	[Address(RVA = "0x194FE20", Offset = "0x194BE20", Length = "0x2A0")]
	private GunMag _0024YSVofW(AmmoKind _1, int _2, int _3, Vector3 _4, Quaternion _5, Vector3 _6)
	{
		return null;
	}

	[Token(Token = "0x6000A77")]
	[Address(RVA = "0x19500C0", Offset = "0x194C0C0", Length = "0x2AC")]
	public GameObject _0024sjBZFZ(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x195036C", Offset = "0x194C36C", Length = "0x1FC")]
	public Armory()
	{
	}
}
