using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200022C")]
public class ZoneMusic : MonoBehaviour
{
	[Token(Token = "0x4001760")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip clip;

	[Range(0f, 1f)]
	[Token(Token = "0x4001761")]
	[FieldOffset(Offset = "0x28")]
	public float volume;

	[Token(Token = "0x4001762")]
	[FieldOffset(Offset = "0x2C")]
	public float fadeInTime;

	[Token(Token = "0x4001763")]
	[FieldOffset(Offset = "0x30")]
	public float fadeOutTime;

	[Token(Token = "0x4001764")]
	[FieldOffset(Offset = "0x38")]
	public WindAmbience ambience;

	[Token(Token = "0x4001765")]
	[FieldOffset(Offset = "0x40")]
	public Transform viewer;

	[Token(Token = "0x4001766")]
	[FieldOffset(Offset = "0x48")]
	private AudioSource _0024IJnxQI;

	[Token(Token = "0x4001767")]
	[FieldOffset(Offset = "0x50")]
	private float _0024ukMcbE;

	[Token(Token = "0x6001285")]
	[Address(RVA = "0x1A632A0", Offset = "0x1A5F2A0", Length = "0x144")]
	private void Start()
	{
	}

	[Token(Token = "0x6001286")]
	[Address(RVA = "0x1A633E4", Offset = "0x1A5F3E4", Length = "0xB8")]
	public void _0024CLBzCD()
	{
	}

	[Token(Token = "0x6001287")]
	[Address(RVA = "0x1A6351C", Offset = "0x1A5F51C", Length = "0x1E4")]
	private void Update()
	{
	}

	[Token(Token = "0x6001288")]
	[Address(RVA = "0x1A6349C", Offset = "0x1A5F49C", Length = "0x80")]
	private bool _0024oSDJOG(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6001289")]
	[Address(RVA = "0x1A63700", Offset = "0x1A5F700", Length = "0x1C")]
	public ZoneMusic()
	{
	}
}
