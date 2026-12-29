using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200010A")]
public class RoofReset : MonoBehaviour
{
	[Token(Token = "0x400090F")]
	[FieldOffset(Offset = "0x20")]
	public Collider roof;

	[Token(Token = "0x4000910")]
	[FieldOffset(Offset = "0x28")]
	public Transform home;

	[Token(Token = "0x4000911")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x4000912")]
	[FieldOffset(Offset = "0x38")]
	public float touchDistance;

	[Token(Token = "0x4000913")]
	[FieldOffset(Offset = "0x3C")]
	public float fadeOutTime;

	[Token(Token = "0x4000914")]
	[FieldOffset(Offset = "0x40")]
	public float blackHold;

	[Token(Token = "0x4000915")]
	[FieldOffset(Offset = "0x44")]
	public float fadeInTime;

	[Token(Token = "0x4000916")]
	[FieldOffset(Offset = "0x48")]
	private Vector3 _0024gNWkeu;

	[Token(Token = "0x4000917")]
	[FieldOffset(Offset = "0x54")]
	private float _0024qXKWUg;

	[Token(Token = "0x6000763")]
	[Address(RVA = "0x1AEFC0C", Offset = "0x1AEBC0C", Length = "0x150")]
	private void Start()
	{
	}

	[Token(Token = "0x6000764")]
	[Address(RVA = "0x1AEFD5C", Offset = "0x1AEBD5C", Length = "0x1C4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000765")]
	[Address(RVA = "0x1AEFF28", Offset = "0x1AEBF28", Length = "0x14")]
	public RoofReset()
	{
	}
}
