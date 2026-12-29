using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x20001B6")]
public class HillZone : MonoBehaviour
{
	[Token(Token = "0x40012B0")]
	[FieldOffset(Offset = "0x20")]
	public float radius;

	[Token(Token = "0x40012B1")]
	[FieldOffset(Offset = "0x24")]
	public float height;

	[Token(Token = "0x40012B2")]
	[FieldOffset(Offset = "0x28")]
	public int segments;

	[Token(Token = "0x40012B3")]
	[FieldOffset(Offset = "0x30")]
	public TMP_FontAsset font;

	[Token(Token = "0x40012B4")]
	[FieldOffset(Offset = "0x38")]
	public Material overlay;

	[Token(Token = "0x40012B5")]
	[FieldOffset(Offset = "0x40")]
	public float nearSize;

	[Token(Token = "0x40012B6")]
	[FieldOffset(Offset = "0x44")]
	public float farSize;

	[Token(Token = "0x40012B7")]
	[FieldOffset(Offset = "0x48")]
	public float fadeNear;

	[Token(Token = "0x40012B8")]
	[FieldOffset(Offset = "0x4C")]
	public float fadeFar;

	[Range(0f, 1f)]
	[Token(Token = "0x40012B9")]
	[FieldOffset(Offset = "0x50")]
	public float farAlpha;

	[Token(Token = "0x40012BA")]
	[FieldOffset(Offset = "0x54")]
	public float hideBeyond;

	[Token(Token = "0x40012BB")]
	[FieldOffset(Offset = "0x58")]
	private LineRenderer _0024rWzBJY;

	[Token(Token = "0x40012BC")]
	[FieldOffset(Offset = "0x60")]
	private Renderer _0024FJQHHb;

	[Token(Token = "0x40012BD")]
	[FieldOffset(Offset = "0x68")]
	private Renderer _0024OfKwHV;

	[Token(Token = "0x40012BE")]
	[FieldOffset(Offset = "0x70")]
	private TextMeshPro _0024eoiPQc;

	[Token(Token = "0x40012BF")]
	[FieldOffset(Offset = "0x78")]
	private MaterialPropertyBlock _0024uaKupi;

	[Token(Token = "0x40012C0")]
	[FieldOffset(Offset = "0x80")]
	private bool _0024enaxlY;

	[Token(Token = "0x40012C1")]
	[FieldOffset(Offset = "0x81")]
	private bool _0024TTgcit;

	[Token(Token = "0x6000EAD")]
	[Address(RVA = "0x19E3FD4", Offset = "0x19DFFD4", Length = "0x98")]
	public bool _0024pDWGUj(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000EAE")]
	[Address(RVA = "0x19E406C", Offset = "0x19E006C", Length = "0x7DC")]
	private void _0024JnRunL()
	{
	}

	[Token(Token = "0x6000EAF")]
	[Address(RVA = "0x19E4848", Offset = "0x19E0848", Length = "0xA34")]
	public void _0024UaZOsn(bool _1, int _2, float _3, bool _4)
	{
	}

	[Token(Token = "0x6000EB0")]
	[Address(RVA = "0x19E527C", Offset = "0x19E127C", Length = "0xAC")]
	private void _0024yLBYgI(Renderer _1, Color _2)
	{
	}

	[Token(Token = "0x6000EB1")]
	[Address(RVA = "0x19E5328", Offset = "0x19E1328", Length = "0x34")]
	public HillZone()
	{
	}
}
