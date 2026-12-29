using System;
using Cpp2ILInjected;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[Token(Token = "0x20001E9")]
public class Rain : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001EA")]
	public class Cover
	{
		[Token(Token = "0x4001472")]
		[FieldOffset(Offset = "0x10")]
		public WarZone zone;

		[Token(Token = "0x4001473")]
		[FieldOffset(Offset = "0x18")]
		public Texture2D heights;

		[Token(Token = "0x4001474")]
		[FieldOffset(Offset = "0x20")]
		public Vector4 area;

		[Token(Token = "0x6001019")]
		[Address(RVA = "0x1A04DE8", Offset = "0x1A00DE8", Length = "0x8")]
		public Cover()
		{
		}
	}

	[Token(Token = "0x4001458")]
	[FieldOffset(Offset = "0x20")]
	public WarZone zone;

	[Token(Token = "0x4001459")]
	[FieldOffset(Offset = "0x28")]
	public Cover[] covers;

	[Token(Token = "0x400145A")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip clip;

	[Range(0f, 1f)]
	[Token(Token = "0x400145B")]
	[FieldOffset(Offset = "0x38")]
	public float volume;

	[Range(0f, 1f)]
	[Token(Token = "0x400145C")]
	[FieldOffset(Offset = "0x3C")]
	public float shelteredVolume;

	[Token(Token = "0x400145D")]
	[FieldOffset(Offset = "0x40")]
	public float shelteredCutoff;

	[Token(Token = "0x400145E")]
	[FieldOffset(Offset = "0x44")]
	public int drops;

	[Token(Token = "0x400145F")]
	[FieldOffset(Offset = "0x48")]
	public int sheets;

	[Token(Token = "0x4001460")]
	[FieldOffset(Offset = "0x4C")]
	public int splashes;

	[Token(Token = "0x4001461")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 wind;

	[Token(Token = "0x4001462")]
	[FieldOffset(Offset = "0x5C")]
	public float fadeTime;

	[Token(Token = "0x4001463")]
	private static readonly int _0024nXmHnV;

	[Token(Token = "0x4001464")]
	private static readonly int _0024lGBLTs;

	[Token(Token = "0x4001465")]
	private static readonly int _0024pQqBOp;

	[Token(Token = "0x4001466")]
	private static readonly int _0024tKhKjt;

	[Token(Token = "0x4001467")]
	private static readonly int _0024YgXHUV;

	[Token(Token = "0x4001468")]
	[FieldOffset(Offset = "0x60")]
	private Transform _0024ZtotNj;

	[Token(Token = "0x4001469")]
	[FieldOffset(Offset = "0x68")]
	private Renderer _0024bAqgeZ;

	[Token(Token = "0x400146A")]
	[FieldOffset(Offset = "0x70")]
	private MaterialPropertyBlock _0024KGZJAL;

	[Token(Token = "0x400146B")]
	[FieldOffset(Offset = "0x78")]
	private WarZone _0024FGQeVw;

	[Token(Token = "0x400146C")]
	[FieldOffset(Offset = "0x80")]
	private AudioSource _0024sKuidP;

	[Token(Token = "0x400146D")]
	[FieldOffset(Offset = "0x88")]
	private AudioLowPassFilter _0024PLyezO;

	[Token(Token = "0x400146E")]
	[FieldOffset(Offset = "0x90")]
	private float _0024anyXqY;

	[Token(Token = "0x400146F")]
	[FieldOffset(Offset = "0x94")]
	private float _0024CGRKzA;

	[Token(Token = "0x4001470")]
	[FieldOffset(Offset = "0x98")]
	private float _0024RbCDYO;

	[Token(Token = "0x4001471")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024PSvtlW;

	[Token(Token = "0x6001010")]
	[Address(RVA = "0x1A03C90", Offset = "0x19FFC90", Length = "0x218")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001011")]
	[Address(RVA = "0x1A0430C", Offset = "0x1A0030C", Length = "0x15C")]
	private bool _0024DGNDts(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6001012")]
	[Address(RVA = "0x1A04468", Offset = "0x1A00468", Length = "0x200")]
	private void _0024GOlEOX(WarZone _1)
	{
	}

	[Token(Token = "0x6001013")]
	[Address(RVA = "0x1A03EA8", Offset = "0x19FFEA8", Length = "0x464")]
	public static Mesh _0024WNuynb(int _1, int _2, int _3)
	{
		return null;
	}

	[Token(Token = "0x6001014")]
	[Address(RVA = "0x1A04668", Offset = "0x1A00668", Length = "0xE8")]
	public static void _0024JoZeoD(Vector3 _1, Vector3 _2, float _3, float _4)
	{
	}

	[Token(Token = "0x6001015")]
	[Address(RVA = "0x1A04750", Offset = "0x1A00750", Length = "0x260")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6001016")]
	[Address(RVA = "0x1A049B0", Offset = "0x1A009B0", Length = "0x2C8")]
	private void _0024lrFMTD()
	{
	}

	[Token(Token = "0x6001017")]
	[Address(RVA = "0x1A04C78", Offset = "0x1A00C78", Length = "0x40")]
	public Rain()
	{
	}
}
