using Cpp2ILInjected;
using UnityEngine;

[RequireComponent(typeof(Light))]
[Token(Token = "0x2000105")]
public class PersonalLight : MonoBehaviour
{
	[Token(Token = "0x40008F4")]
	[FieldOffset(Offset = "0x20")]
	public float intensity;

	[Token(Token = "0x40008F5")]
	[FieldOffset(Offset = "0x24")]
	public float fadeSpeed;

	[Token(Token = "0x40008F6")]
	[FieldOffset(Offset = "0x28")]
	public bool onlyInDarkAreas;

	[Token(Token = "0x40008F7")]
	[FieldOffset(Offset = "0x30")]
	private Light _0024nuqtXv;

	[Token(Token = "0x40008F8")]
	[FieldOffset(Offset = "0x38")]
	private NightZone[] _0024BcfdfY;

	[Token(Token = "0x40008F9")]
	[FieldOffset(Offset = "0x40")]
	private float _0024muBdLj;

	[Token(Token = "0x600073C")]
	[Address(RVA = "0x1AEDA88", Offset = "0x1AE9A88", Length = "0x14C")]
	public static PersonalLight _0024OVNgyJ(Transform _1)
	{
		return null;
	}

	[Token(Token = "0x600073D")]
	[Address(RVA = "0x1AEDBD4", Offset = "0x1AE9BD4", Length = "0xB0")]
	private void Awake()
	{
	}

	[Token(Token = "0x600073E")]
	[Address(RVA = "0x1AEDC84", Offset = "0x1AE9C84", Length = "0x7C")]
	private void Start()
	{
	}

	[Token(Token = "0x600073F")]
	[Address(RVA = "0x1AEDD00", Offset = "0x1AE9D00", Length = "0x68")]
	public void _0024gzKoHw()
	{
	}

	[Token(Token = "0x6000740")]
	[Address(RVA = "0x1AEDD68", Offset = "0x1AE9D68", Length = "0x168")]
	private bool _0024iYkSOG()
	{
		return false;
	}

	[Token(Token = "0x6000741")]
	[Address(RVA = "0x1AEDED0", Offset = "0x1AE9ED0", Length = "0xAC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000742")]
	[Address(RVA = "0x1AEDF7C", Offset = "0x1AE9F7C", Length = "0x1C")]
	public PersonalLight()
	{
	}
}
