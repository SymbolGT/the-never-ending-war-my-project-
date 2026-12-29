using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200020B")]
public class TownPing : MonoBehaviour
{
	[Token(Token = "0x40015B1")]
	[FieldOffset(Offset = "0x20")]
	public Material glow;

	[Token(Token = "0x40015B2")]
	[FieldOffset(Offset = "0x28")]
	public float every;

	[Token(Token = "0x40015B3")]
	[FieldOffset(Offset = "0x2C")]
	public float lasts;

	[Token(Token = "0x40015B4")]
	[FieldOffset(Offset = "0x30")]
	public int flashes;

	[Token(Token = "0x40015B5")]
	[FieldOffset(Offset = "0x34")]
	public Color color;

	[Token(Token = "0x40015B6")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip beep;

	[Range(0f, 1f)]
	[Token(Token = "0x40015B7")]
	[FieldOffset(Offset = "0x50")]
	public float beepVolume;

	[Token(Token = "0x40015B8")]
	private const string _0024bfYimS = "Ping";

	[Token(Token = "0x40015B9")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<GameObject> _0024fduHHB;

	[Token(Token = "0x40015BA")]
	[FieldOffset(Offset = "0x60")]
	private Material _0024pwaFyX;

	[Token(Token = "0x40015BB")]
	[FieldOffset(Offset = "0x68")]
	private int _0024pbAmlB;

	[Token(Token = "0x40015BC")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024pSQPsv;

	[Token(Token = "0x40015BD")]
	[FieldOffset(Offset = "0x70")]
	private AudioSource _0024NWdPmK;

	[Token(Token = "0x6001122")]
	[Address(RVA = "0x1A1EE44", Offset = "0x1A1AE44", Length = "0xA8")]
	private void Start()
	{
	}

	[Token(Token = "0x6001123")]
	[Address(RVA = "0x1A1EEEC", Offset = "0x1A1AEEC", Length = "0x2A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6001124")]
	[Address(RVA = "0x1A1F384", Offset = "0x1A1B384", Length = "0x6C8")]
	private void _0024UJkoAc(Traitors _1)
	{
	}

	[Token(Token = "0x6001125")]
	[Address(RVA = "0x1A1FA80", Offset = "0x1A1BA80", Length = "0x1BC")]
	private GameObject _0024EeLiDX(SkinnedMeshRenderer _1)
	{
		return null;
	}

	[Token(Token = "0x6001126")]
	[Address(RVA = "0x1A1F1C8", Offset = "0x1A1B1C8", Length = "0x1BC")]
	private void _0024VjcOwg()
	{
	}

	[Token(Token = "0x6001127")]
	[Address(RVA = "0x1A1FC3C", Offset = "0x1A1BC3C", Length = "0x124")]
	public static void _0024tzKinL(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x6001128")]
	[Address(RVA = "0x1A1FD60", Offset = "0x1A1BD60", Length = "0xB4")]
	public TownPing()
	{
	}
}
