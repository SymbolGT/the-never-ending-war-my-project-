using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000182")]
public class DroneFeed : MonoBehaviour
{
	[Token(Token = "0x4000EE6")]
	[FieldOffset(Offset = "0x20")]
	public Material screenMaterial;

	[Token(Token = "0x4000EE7")]
	[FieldOffset(Offset = "0x28")]
	public TMP_FontAsset font;

	[Token(Token = "0x4000EE8")]
	[FieldOffset(Offset = "0x30")]
	public int width;

	[Token(Token = "0x4000EE9")]
	[FieldOffset(Offset = "0x34")]
	public int height;

	[Token(Token = "0x4000EEA")]
	[FieldOffset(Offset = "0x38")]
	public float lens;

	[Token(Token = "0x4000EEB")]
	[FieldOffset(Offset = "0x3C")]
	public float distance;

	[Token(Token = "0x4000EEC")]
	[FieldOffset(Offset = "0x40")]
	public float screenHeight;

	[Token(Token = "0x4000EED")]
	[FieldOffset(Offset = "0x44")]
	public Vector2 textReach;

	[Token(Token = "0x4000EEE")]
	[FieldOffset(Offset = "0x4C")]
	public Vector3 noseOffset;

	[Token(Token = "0x4000EEF")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 noseTilt;

	[Token(Token = "0x4000EF0")]
	[FieldOffset(Offset = "0x64")]
	public float fullPack;

	[Token(Token = "0x4000EF1")]
	[FieldOffset(Offset = "0x68")]
	public float drainPerMinute;

	[Token(Token = "0x4000EF2")]
	[FieldOffset(Offset = "0x6C")]
	public float sagAtFull;

	[Token(Token = "0x4000EF3")]
	private const int _0024xhpKpn = 12;

	[Token(Token = "0x4000EF4")]
	private const string _0024mUsgcC = "N..|..|..|..E..|..|..|..S..|..|..|..W..|..|..|..";

	[Token(Token = "0x4000EF5")]
	private static readonly int _0024oJorvO;

	[Token(Token = "0x4000EF6")]
	[FieldOffset(Offset = "0x70")]
	private Camera _0024zvWuTf;

	[Token(Token = "0x4000EF7")]
	[FieldOffset(Offset = "0x78")]
	private Camera _0024cEkPnQ;

	[Token(Token = "0x4000EF8")]
	[FieldOffset(Offset = "0x80")]
	private RenderTexture _0024Thtetg;

	[Token(Token = "0x4000EF9")]
	[FieldOffset(Offset = "0x88")]
	private Transform _0024dAcJdH;

	[Token(Token = "0x4000EFA")]
	[FieldOffset(Offset = "0x90")]
	private MeshRenderer _0024wHNUAG;

	[Token(Token = "0x4000EFB")]
	[FieldOffset(Offset = "0x98")]
	private MaterialPropertyBlock _0024sfFbBL;

	[Token(Token = "0x4000EFC")]
	[FieldOffset(Offset = "0xA0")]
	private TextMeshPro _0024Ivculs;

	[Token(Token = "0x4000EFD")]
	[FieldOffset(Offset = "0xA8")]
	private TextMeshPro _0024UaddDy;

	[Token(Token = "0x4000EFE")]
	[FieldOffset(Offset = "0xB0")]
	private TextMeshPro _0024bLEmNG;

	[Token(Token = "0x4000EFF")]
	[FieldOffset(Offset = "0xB8")]
	private TextMeshPro _0024tynqdt;

	[Token(Token = "0x4000F00")]
	[FieldOffset(Offset = "0xC0")]
	private TextMeshPro _0024jjIrUt;

	[Token(Token = "0x4000F01")]
	[FieldOffset(Offset = "0xC8")]
	private Transform[] _0024vwHEps;

	[Token(Token = "0x4000F02")]
	[FieldOffset(Offset = "0xD0")]
	private int _0024HBTQUV;

	[Token(Token = "0x4000F03")]
	[FieldOffset(Offset = "0xD4")]
	private CameraClearFlags _0024odnYlF;

	[Token(Token = "0x4000F04")]
	[FieldOffset(Offset = "0xD8")]
	private Color _0024TbAKCg;

	[Token(Token = "0x4000F05")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024PZqEsS;

	[Token(Token = "0x4000F06")]
	[FieldOffset(Offset = "0xEC")]
	private float _0024ziPGKz;

	[Token(Token = "0x4000F07")]
	[FieldOffset(Offset = "0xF0")]
	private float _0024gjeomE;

	[Token(Token = "0x4000F08")]
	[FieldOffset(Offset = "0xF4")]
	private float _0024oqdURf;

	[CompilerGenerated]
	[Token(Token = "0x4000F09")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024GBlPyj;

	[Token(Token = "0x1700017C")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x19927E0", Offset = "0x198E7E0", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x19927E8", Offset = "0x198E7E8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0x19927F0", Offset = "0x198E7F0", Length = "0x518")]
	public void _0024Ddqhbp(Camera _1, Camera _2, GameObject _3)
	{
	}

	[Token(Token = "0x6000BED")]
	[Address(RVA = "0x1993618", Offset = "0x198F618", Length = "0x910")]
	public void _0024tWsJkc(Vector3 _1, Vector3 _2, float _3, float _4)
	{
	}

	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0x1993FE8", Offset = "0x198FFE8", Length = "0x60")]
	public void _0024Irktnf()
	{
	}

	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0x1994048", Offset = "0x1990048", Length = "0x14C")]
	public void _0024sZunbj()
	{
	}

	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0x1994194", Offset = "0x1990194", Length = "0x80")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0x1993F28", Offset = "0x198FF28", Length = "0xC0")]
	private void _0024iLVZeN(float _1)
	{
	}

	[Token(Token = "0x6000BF2")]
	[Address(RVA = "0x1992D08", Offset = "0x198ED08", Length = "0x910")]
	private void _0024uaMXXr(GameObject _1)
	{
	}

	[Token(Token = "0x6000BF3")]
	[Address(RVA = "0x1994214", Offset = "0x1990214", Length = "0x2EC")]
	private TextMeshPro _0024kmurUg(string _1, float _2, float _3, float _4, TextAlignmentOptions _5)
	{
		return null;
	}

	[Token(Token = "0x6000BF4")]
	[Address(RVA = "0x1994500", Offset = "0x1990500", Length = "0x58")]
	public DroneFeed()
	{
	}
}
