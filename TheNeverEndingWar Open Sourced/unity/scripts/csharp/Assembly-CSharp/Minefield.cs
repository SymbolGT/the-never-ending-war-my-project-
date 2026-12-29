using System.Collections.Generic;
using Cpp2ILInjected;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x20001E7")]
public class Minefield : MonoBehaviour
{
	[Token(Token = "0x4001436")]
	[FieldOffset(Offset = "0x20")]
	public int map;

	[Token(Token = "0x4001437")]
	[FieldOffset(Offset = "0x28")]
	public TextAsset layout;

	[Token(Token = "0x4001438")]
	[FieldOffset(Offset = "0x30")]
	public Mesh mine;

	[Token(Token = "0x4001439")]
	[FieldOffset(Offset = "0x38")]
	public Material look;

	[Token(Token = "0x400143A")]
	[FieldOffset(Offset = "0x40")]
	public float reach;

	[Token(Token = "0x400143B")]
	[FieldOffset(Offset = "0x44")]
	public float height;

	[Token(Token = "0x400143C")]
	[FieldOffset(Offset = "0x48")]
	public float clearRadius;

	[Token(Token = "0x400143D")]
	[FieldOffset(Offset = "0x4C")]
	public float rearm;

	[Token(Token = "0x400143E")]
	[FieldOffset(Offset = "0x50")]
	public float seeRange;

	[Token(Token = "0x400143F")]
	[FieldOffset(Offset = "0x54")]
	public float hitSize;

	[Token(Token = "0x4001440")]
	[FieldOffset(Offset = "0x58")]
	public float shotGap;

	[Token(Token = "0x4001441")]
	[FieldOffset(Offset = "0x5C")]
	public Vector2 edge;

	[Token(Token = "0x4001442")]
	private static Minefield _0024vdTxhp;

	[Token(Token = "0x4001443")]
	private const float _0024oIPnAh = 4f;

	[Token(Token = "0x4001444")]
	[FieldOffset(Offset = "0x68")]
	private readonly Dictionary<Vector2Int, List<int>> _0024wSDQhM;

	[Token(Token = "0x4001445")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<int> _0024EMrdZP;

	[Token(Token = "0x4001446")]
	[FieldOffset(Offset = "0x78")]
	private readonly Vector3[] _0024IAhaZB;

	[Token(Token = "0x4001447")]
	[FieldOffset(Offset = "0x80")]
	private Vector3[] _0024WEUCnR;

	[Token(Token = "0x4001448")]
	[FieldOffset(Offset = "0x88")]
	private Quaternion[] _0024cLcZJz;

	[Token(Token = "0x4001449")]
	[FieldOffset(Offset = "0x90")]
	private float[] _0024RNbxMr;

	[Token(Token = "0x400144A")]
	[FieldOffset(Offset = "0x98")]
	private float _0024MSTufi;

	[Token(Token = "0x400144B")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024dCORgi;

	[Token(Token = "0x400144C")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024ffILEJ;

	[Token(Token = "0x400144D")]
	[FieldOffset(Offset = "0xA8")]
	private readonly Queue<int> _0024AJlmtL;

	[Token(Token = "0x17000224")]
	private bool _0024ZMneaX
	{
		[Token(Token = "0x6000FFE")]
		[Address(RVA = "0x1A01974", Offset = "0x19FD974", Length = "0xD0")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000FF6")]
	[Address(RVA = "0x1A00B6C", Offset = "0x19FCB6C", Length = "0x4E4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000FF7")]
	[Address(RVA = "0x1A01140", Offset = "0x19FD140", Length = "0x58")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0x1A01198", Offset = "0x19FD198", Length = "0xB8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000FF9")]
	[Address(RVA = "0x1A01050", Offset = "0x19FD050", Length = "0x40")]
	private static float _0024Wnazqt(string _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000FFA")]
	[Address(RVA = "0x1A01090", Offset = "0x19FD090", Length = "0xB0")]
	private static Vector2Int _0024FUElYF(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x6000FFB")]
	[Address(RVA = "0x1A01250", Offset = "0x19FD250", Length = "0x350")]
	private void _0024HSwDkG(Vector3 _1, float _2, List<int> _3)
	{
	}

	[Token(Token = "0x6000FFC")]
	[Address(RVA = "0x1A015A0", Offset = "0x19FD5A0", Length = "0x10")]
	private static float _0024qisBXB(Vector3 _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000FFD")]
	[Address(RVA = "0x1A015B0", Offset = "0x19FD5B0", Length = "0x3C4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FFF")]
	[Address(RVA = "0x1A021E0", Offset = "0x19FE1E0", Length = "0x120")]
	public static void _0024FeUxZd(Vector3 _1, Vector3 _2, float _3)
	{
	}

	[Token(Token = "0x6001000")]
	[Address(RVA = "0x1A02300", Offset = "0x19FE300", Length = "0x220")]
	private void _0024xdazwC(Vector3 _1, Vector3 _2, float _3)
	{
	}

	[Token(Token = "0x6001001")]
	[Address(RVA = "0x1A01A44", Offset = "0x19FDA44", Length = "0x22C")]
	private void _0024tKdqxd()
	{
	}

	[Token(Token = "0x6001002")]
	[Address(RVA = "0x1A01C70", Offset = "0x19FDC70", Length = "0x570")]
	private void _0024kCEXek(Player _1)
	{
	}

	[Token(Token = "0x6001003")]
	[Address(RVA = "0x1A02520", Offset = "0x19FE520", Length = "0x174")]
	private void _0024kMQJOx(Vector3 _1)
	{
	}

	[Token(Token = "0x6001004")]
	[Address(RVA = "0x1A02694", Offset = "0x19FE694", Length = "0x190")]
	public static bool _0024vPtqoV(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6001005")]
	[Address(RVA = "0x1A02824", Offset = "0x19FE824", Length = "0x370")]
	public static void _0024cxPApg(Vector3 _1)
	{
	}

	[Token(Token = "0x6001006")]
	[Address(RVA = "0x1A02B94", Offset = "0x19FEB94", Length = "0x68")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6001007")]
	[Address(RVA = "0x1A02BFC", Offset = "0x19FEBFC", Length = "0x288")]
	public Minefield()
	{
	}
}
