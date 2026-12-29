using System.Text;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000110")]
public class RoomComputer : MonoBehaviour
{
	[Token(Token = "0x4000953")]
	[FieldOffset(Offset = "0x20")]
	public TextMeshPro screen;

	[Token(Token = "0x4000954")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshPro playersScreen;

	[Token(Token = "0x4000955")]
	[FieldOffset(Offset = "0x30")]
	public Transform flash;

	[Token(Token = "0x4000956")]
	[FieldOffset(Offset = "0x38")]
	public float flashTime;

	[Token(Token = "0x4000957")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] pressers;

	[Token(Token = "0x4000958")]
	[FieldOffset(Offset = "0x48")]
	public int maxCodeLength;

	[Token(Token = "0x4000959")]
	[FieldOffset(Offset = "0x4C")]
	public float keyCooldown;

	[Token(Token = "0x400095A")]
	[FieldOffset(Offset = "0x50")]
	public float globalCooldown;

	[Token(Token = "0x400095B")]
	[FieldOffset(Offset = "0x58")]
	public AudioSource clickSource;

	[Token(Token = "0x400095C")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip clickClip;

	[Token(Token = "0x400095D")]
	[FieldOffset(Offset = "0x68")]
	public float clickVolume;

	[Token(Token = "0x400095E")]
	[FieldOffset(Offset = "0x6C")]
	public float hapticStrength;

	[Token(Token = "0x400095F")]
	[FieldOffset(Offset = "0x70")]
	public float hapticTime;

	[Token(Token = "0x4000960")]
	private static readonly string[] _0024GwNmDv;

	[Token(Token = "0x4000961")]
	private static readonly int[] _0024WfoKVG;

	[Token(Token = "0x4000962")]
	private const float _0024IXAgzR = 9f;

	[Token(Token = "0x4000963")]
	private const int _0024dyctaJ = 5;

	[Token(Token = "0x4000964")]
	private const int _0024TlCtnl = 8;

	[Token(Token = "0x4000965")]
	[FieldOffset(Offset = "0x74")]
	private int _0024kcdyDK;

	[Token(Token = "0x4000966")]
	[FieldOffset(Offset = "0x78")]
	private RoomKey[] _0024jTAbmn;

	[Token(Token = "0x4000967")]
	[FieldOffset(Offset = "0x80")]
	private int _0024sBCQQW;

	[Token(Token = "0x4000968")]
	[FieldOffset(Offset = "0x84")]
	private float _0024kTfThc;

	[Token(Token = "0x4000969")]
	[FieldOffset(Offset = "0x88")]
	private float _0024DiCdsy;

	[Token(Token = "0x400096A")]
	[FieldOffset(Offset = "0x90")]
	private string _0024kqStwL;

	[Token(Token = "0x400096B")]
	[FieldOffset(Offset = "0x98")]
	private string _0024MtcwCs;

	[Token(Token = "0x400096C")]
	[FieldOffset(Offset = "0xA0")]
	private string _0024ugcctD;

	[Token(Token = "0x400096D")]
	[FieldOffset(Offset = "0xA8")]
	private string _0024TwUiHl;

	[Token(Token = "0x400096E")]
	[FieldOffset(Offset = "0xB0")]
	private string _0024BHarYW;

	[Token(Token = "0x400096F")]
	[FieldOffset(Offset = "0xB8")]
	private float _0024mViUIR;

	[Token(Token = "0x4000970")]
	[FieldOffset(Offset = "0xC0")]
	private string _0024rKEeTt;

	[Token(Token = "0x4000971")]
	[FieldOffset(Offset = "0xC8")]
	private readonly StringBuilder _0024MPcdBZ;

	[Token(Token = "0x4000972")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024TuGryy;

	[Token(Token = "0x4000973")]
	[FieldOffset(Offset = "0xD4")]
	private int _0024HlcEnV;

	[Token(Token = "0x600078A")]
	[Address(RVA = "0x1AF3700", Offset = "0x1AEF700", Length = "0x304")]
	private void Start()
	{
	}

	[Token(Token = "0x600078B")]
	[Address(RVA = "0x1AF3B98", Offset = "0x1AEFB98", Length = "0x164")]
	private void Update()
	{
	}

	[Token(Token = "0x600078C")]
	[Address(RVA = "0x1AF3CFC", Offset = "0x1AEFCFC", Length = "0x128")]
	private bool _0024AwnkRO()
	{
		return false;
	}

	[Token(Token = "0x600078D")]
	[Address(RVA = "0x1AF3E24", Offset = "0x1AEFE24", Length = "0x1E4")]
	private void _0024qxMTzV()
	{
	}

	[Token(Token = "0x600078E")]
	[Address(RVA = "0x1AF4FD4", Offset = "0x1AF0FD4", Length = "0xA3C")]
	public void _0024vWXqhk(string _1)
	{
	}

	[Token(Token = "0x600078F")]
	[Address(RVA = "0x1AF638C", Offset = "0x1AF238C", Length = "0x130")]
	private void _0024EtSKYp()
	{
	}

	[Token(Token = "0x6000790")]
	[Address(RVA = "0x1AF4EB0", Offset = "0x1AF0EB0", Length = "0x124")]
	private void _0024EmUQrk(RoomKey _1)
	{
	}

	[Token(Token = "0x6000791")]
	[Address(RVA = "0x1AF5A10", Offset = "0x1AF1A10", Length = "0x140")]
	private void _0024SwSWaF(Vector3 _1, int _2)
	{
	}

	[Token(Token = "0x6000792")]
	[Address(RVA = "0x1AF4008", Offset = "0x1AF0008", Length = "0x574")]
	private void _0024gaLOuf()
	{
	}

	[Token(Token = "0x6000793")]
	[Address(RVA = "0x1AF6B4C", Offset = "0x1AF2B4C", Length = "0x62C")]
	private void _0024WzAmNf(RoomManager _1)
	{
	}

	[Token(Token = "0x6000794")]
	[Address(RVA = "0x1AF69A0", Offset = "0x1AF29A0", Length = "0x1AC")]
	private void _0024JrMUOP(RoomManager _1, char _2)
	{
	}

	[Token(Token = "0x6000795")]
	[Address(RVA = "0x1AF7A98", Offset = "0x1AF3A98", Length = "0x604")]
	private void _0024OnqNup(RoomManager _1)
	{
	}

	[Token(Token = "0x6000796")]
	[Address(RVA = "0x1AF9318", Offset = "0x1AF5318", Length = "0x470")]
	private void _0024QkndYG(int _1, string _2)
	{
	}

	[Token(Token = "0x6000797")]
	[Address(RVA = "0x1AF9A2C", Offset = "0x1AF5A2C", Length = "0x1C0")]
	private static string _0024ChooSc(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000798")]
	[Address(RVA = "0x1AF7178", Offset = "0x1AF3178", Length = "0x2A8")]
	private void _0024QyvyRF()
	{
	}

	[Token(Token = "0x6000799")]
	[Address(RVA = "0x1AF9BEC", Offset = "0x1AF5BEC", Length = "0xA8")]
	private static string _0024qypdej(int _1)
	{
		return null;
	}

	[Token(Token = "0x600079A")]
	[Address(RVA = "0x1AF5B50", Offset = "0x1AF1B50", Length = "0x168")]
	private static void _0024yUYurn(int _1)
	{
	}

	[Token(Token = "0x600079B")]
	[Address(RVA = "0x1AF672C", Offset = "0x1AF272C", Length = "0x274")]
	private void _0024GUtEga(char _1)
	{
	}

	[Token(Token = "0x600079C")]
	[Address(RVA = "0x1AF7420", Offset = "0x1AF3420", Length = "0x3E8")]
	private void _0024UYaZaH()
	{
	}

	[Token(Token = "0x600079D")]
	[Address(RVA = "0x1AF9C94", Offset = "0x1AF5C94", Length = "0x1A0")]
	private void _0024VkOXao(string _1, string _2, bool _3)
	{
	}

	[Token(Token = "0x600079E")]
	[Address(RVA = "0x1AF5CB8", Offset = "0x1AF1CB8", Length = "0x104")]
	private string _0024SehLLw()
	{
		return null;
	}

	[Token(Token = "0x600079F")]
	[Address(RVA = "0x1AF6178", Offset = "0x1AF2178", Length = "0x214")]
	private void _0024iFLoyJ(RoomManager _1)
	{
	}

	[Token(Token = "0x60007A0")]
	[Address(RVA = "0x1AF7808", Offset = "0x1AF3808", Length = "0x290")]
	private void _0024TeAxne(RoomManager _1)
	{
	}

	[Token(Token = "0x60007A1")]
	[Address(RVA = "0x1AF8B34", Offset = "0x1AF4B34", Length = "0x7E4")]
	private void _0024vgxdLO(RoomManager _1)
	{
	}

	[Token(Token = "0x60007A2")]
	[Address(RVA = "0x1AF9E34", Offset = "0x1AF5E34", Length = "0xCC")]
	private void _0024QyniRi(string _1, string _2)
	{
	}

	[Token(Token = "0x60007A3")]
	[Address(RVA = "0x1AF809C", Offset = "0x1AF409C", Length = "0xA98")]
	private void _0024Yvaqdv(SessionRules _1)
	{
	}

	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x1AF9F00", Offset = "0x1AF5F00", Length = "0xD0")]
	private void _0024PMhzxd(string _1, bool _2)
	{
	}

	[Token(Token = "0x60007A5")]
	[Address(RVA = "0x1AF457C", Offset = "0x1AF057C", Length = "0x87C")]
	private void _0024QTYMNT()
	{
	}

	[Token(Token = "0x60007A6")]
	[Address(RVA = "0x1AF9FD0", Offset = "0x1AF5FD0", Length = "0x2E4")]
	private void _0024yJzsMi(string _1, int _2, int _3, int _4, bool _5, ref int _6)
	{
	}

	[Token(Token = "0x60007A7")]
	[Address(RVA = "0x1AF97A8", Offset = "0x1AF57A8", Length = "0xB8")]
	private void _0024MyzbnF(string _1, string _2)
	{
	}

	[Token(Token = "0x60007A8")]
	[Address(RVA = "0x1AF3A04", Offset = "0x1AEFA04", Length = "0x194")]
	private AudioClip _0024aDkhel()
	{
		return null;
	}

	[Token(Token = "0x60007A9")]
	[Address(RVA = "0x1AFA2B4", Offset = "0x1AF62B4", Length = "0xE4")]
	public RoomComputer()
	{
	}
}
