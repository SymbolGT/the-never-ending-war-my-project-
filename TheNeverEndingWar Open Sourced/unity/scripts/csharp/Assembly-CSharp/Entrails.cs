using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000187")]
public class Entrails : MonoBehaviour
{
	[Token(Token = "0x2000188")]
	public enum Kind
	{
		[Token(Token = "0x4000F6D")]
		Gut,
		[Token(Token = "0x4000F6E")]
		Meat,
		[Token(Token = "0x4000F6F")]
		Brain,
		[Token(Token = "0x4000F70")]
		Bone
	}

	[Token(Token = "0x2000189")]
	private class _0024XYwtQj
	{
		[Token(Token = "0x4000F71")]
		[FieldOffset(Offset = "0x10")]
		public Renderer _0024pTRkGm;

		[Token(Token = "0x4000F72")]
		[FieldOffset(Offset = "0x18")]
		public float _0024eqbXlO;

		[Token(Token = "0x4000F73")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024fhqxqT;

		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0x19A2F0C", Offset = "0x199EF0C", Length = "0x8")]
		public _0024XYwtQj()
		{
		}
	}

	[Token(Token = "0x200018A")]
	private class _0024alGQRu
	{
		[Token(Token = "0x4000F74")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024iBejrK;

		[Token(Token = "0x4000F75")]
		[FieldOffset(Offset = "0x18")]
		public Vector3 _0024chFhlh;

		[Token(Token = "0x4000F76")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 _0024qTuwsN;

		[Token(Token = "0x4000F77")]
		[FieldOffset(Offset = "0x30")]
		public readonly Vector3[] _0024KwOvsV;

		[Token(Token = "0x4000F78")]
		[FieldOffset(Offset = "0x38")]
		public readonly Vector3[] _0024cmCOSN;

		[Token(Token = "0x4000F79")]
		[FieldOffset(Offset = "0x40")]
		public Kind _0024cTGhWQ;

		[Token(Token = "0x4000F7A")]
		[FieldOffset(Offset = "0x44")]
		public float _0024StjAth;

		[Token(Token = "0x4000F7B")]
		[FieldOffset(Offset = "0x48")]
		public float _0024IiYtCu;

		[Token(Token = "0x4000F7C")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024iGPSSH;

		[Token(Token = "0x4000F7D")]
		[FieldOffset(Offset = "0x50")]
		public float _0024ExqZYm;

		[Token(Token = "0x4000F7E")]
		[FieldOffset(Offset = "0x54")]
		public float _0024bANlQB;

		[Token(Token = "0x4000F7F")]
		[FieldOffset(Offset = "0x58")]
		public float _0024PmJyKj;

		[Token(Token = "0x4000F80")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024hZESaB;

		[Token(Token = "0x4000F81")]
		[FieldOffset(Offset = "0x60")]
		public int _0024woxnsx;

		[Token(Token = "0x4000F82")]
		[FieldOffset(Offset = "0x64")]
		public Vector3 _0024vWSjHf;

		[Token(Token = "0x4000F83")]
		[FieldOffset(Offset = "0x70")]
		public Vector3 _0024YIxMYG;

		[Token(Token = "0x4000F84")]
		[FieldOffset(Offset = "0x7C")]
		public float _0024vuPtSO;

		[Token(Token = "0x6000C50")]
		[Address(RVA = "0x19A2F14", Offset = "0x199EF14", Length = "0x8C")]
		public _0024alGQRu()
		{
		}
	}

	[Token(Token = "0x200018B")]
	private class _0024mizpJo
	{
		[Token(Token = "0x4000F85")]
		[FieldOffset(Offset = "0x10")]
		public Mesh _0024bIXFxl;

		[Token(Token = "0x4000F86")]
		[FieldOffset(Offset = "0x18")]
		public Renderer _0024XfiWCW;

		[Token(Token = "0x4000F87")]
		[FieldOffset(Offset = "0x20")]
		public readonly List<_0024alGQRu> _0024EXsvYd;

		[Token(Token = "0x4000F88")]
		[FieldOffset(Offset = "0x28")]
		public Vector3[] _0024YlPWiv;

		[Token(Token = "0x4000F89")]
		[FieldOffset(Offset = "0x30")]
		public Vector3[] _0024rPMTAb;

		[Token(Token = "0x4000F8A")]
		[FieldOffset(Offset = "0x38")]
		public float _0024tDqxfu;

		[Token(Token = "0x4000F8B")]
		[FieldOffset(Offset = "0x3C")]
		public Vector3 _0024QHiyYb;

		[Token(Token = "0x6000C51")]
		[Address(RVA = "0x19A2FA0", Offset = "0x199EFA0", Length = "0x88")]
		public _0024mizpJo()
		{
		}
	}

	[Token(Token = "0x4000F54")]
	private const int _0024eoRZpF = 12;

	[Token(Token = "0x4000F55")]
	private const int _0024uKhqOv = 7;

	[Token(Token = "0x4000F56")]
	private const float _0024piuiRO = 1f / 45f;

	[Token(Token = "0x4000F57")]
	public static int _0024kBGifz;

	[Token(Token = "0x4000F58")]
	private static int _0024vZKIkF;

	[Token(Token = "0x4000F59")]
	private static readonly List<Vector3> _0024csZAKx;

	[Token(Token = "0x4000F5A")]
	private static readonly List<Vector3> _0024rmsmPx;

	[Token(Token = "0x4000F5B")]
	private static readonly List<Vector2> _0024yQbkfy;

	[Token(Token = "0x4000F5C")]
	private static readonly List<Vector4> _0024KgGJqV;

	[Token(Token = "0x4000F5D")]
	private static readonly List<Color32> _0024MlFHEe;

	[Token(Token = "0x4000F5E")]
	private static readonly List<int> _0024TjpTRt;

	[Token(Token = "0x4000F5F")]
	private static Vector3[] _0024aSUQfl;

	[Token(Token = "0x4000F60")]
	private static int[] _0024hGaFjH;

	[Token(Token = "0x4000F61")]
	private static Material _0024TlEkoU;

	[Token(Token = "0x4000F62")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<_0024XYwtQj> _0024nDWIQJ;

	[Token(Token = "0x4000F63")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<_0024mizpJo> _0024JhNXSp;

	[Token(Token = "0x4000F64")]
	[FieldOffset(Offset = "0x30")]
	private readonly List<Mesh> _0024JtVfEr;

	[Token(Token = "0x4000F65")]
	[FieldOffset(Offset = "0x38")]
	private MaterialPropertyBlock _0024yAhoOv;

	[Token(Token = "0x4000F66")]
	[FieldOffset(Offset = "0x40")]
	private float _0024NupvNX;

	[Token(Token = "0x4000F67")]
	private static readonly Mesh[] _0024zXTPxt;

	[Token(Token = "0x4000F68")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<_0024alGQRu> _0024RpdaPC;

	[Token(Token = "0x4000F69")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 _0024OqsbyL;

	[Token(Token = "0x4000F6A")]
	[FieldOffset(Offset = "0x5C")]
	private Vector3 _0024tCeRix;

	[Token(Token = "0x4000F6B")]
	[FieldOffset(Offset = "0x68")]
	private float _0024nikPTM;

	[Token(Token = "0x17000182")]
	private static Material _0024ZMneaX
	{
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x199BC20", Offset = "0x1997C20", Length = "0xD8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000C35")]
	[Address(RVA = "0x199BCF8", Offset = "0x1997CF8", Length = "0x30")]
	private static Vector2 _0024LKGmyG(Kind _1)
	{
		return default;
	}

	[Token(Token = "0x6000C36")]
	[Address(RVA = "0x199BD28", Offset = "0x1997D28", Length = "0x14C")]
	private static Vector2 _0024TzCOhm(Kind _1, float _2, float _3)
	{
		return default;
	}

	[Token(Token = "0x6000C37")]
	[Address(RVA = "0x199BE74", Offset = "0x1997E74", Length = "0xE4")]
	public static void _0024ZKerVS()
	{
	}

	[Token(Token = "0x6000C38")]
	[Address(RVA = "0x199BF58", Offset = "0x1997F58", Length = "0xB3C")]
	private static void _0024vEqwvt()
	{
	}

	[Token(Token = "0x6000C39")]
	[Address(RVA = "0x199CA94", Offset = "0x1998A94", Length = "0x22C")]
	private static int _0024fEDQdV(List<Vector3> _1, Dictionary<int, int> _2, int _3, int _4)
	{
		return 0;
	}

	[Token(Token = "0x6000C3A")]
	[Address(RVA = "0x199CCC0", Offset = "0x1998CC0", Length = "0x884")]
	public static void _0024CgEJyb(Matrix4x4 _1, Kind _2, Vector3 _3, Vector3 _4, float _5, float _6, float _7)
	{
	}

	[Token(Token = "0x6000C3B")]
	[Address(RVA = "0x199D544", Offset = "0x1999544", Length = "0x598")]
	public static GameObject _0024XNXyFh(Transform _1, Vector3 _2, float _3)
	{
		return null;
	}

	[Token(Token = "0x6000C3C")]
	[Address(RVA = "0x199DC58", Offset = "0x1999C58", Length = "0xB00")]
	public static void _0024IXHmQQ(Matrix4x4 _1, Vector3 _2, Vector3 _3, float _4, float _5)
	{
	}

	[Token(Token = "0x6000C3D")]
	[Address(RVA = "0x199E758", Offset = "0x199A758", Length = "0x31C")]
	public void _0024PVPalW(Transform _1, float _2)
	{
	}

	[Token(Token = "0x6000C3E")]
	[Address(RVA = "0x199DADC", Offset = "0x1999ADC", Length = "0x17C")]
	private static Renderer _0024ifJmtq(string _1, Transform _2, Mesh _3)
	{
		return null;
	}

	[Token(Token = "0x6000C3F")]
	[Address(RVA = "0x199EA74", Offset = "0x199AA74", Length = "0x124")]
	public void _0024ArXFOF(Renderer _1, float _2)
	{
	}

	[Token(Token = "0x6000C40")]
	[Address(RVA = "0x199EB98", Offset = "0x199AB98", Length = "0xD4")]
	private void _0024hEvoxI(Renderer _1, float _2)
	{
	}

	[Token(Token = "0x6000C41")]
	[Address(RVA = "0x199EC6C", Offset = "0x199AC6C", Length = "0x78")]
	public void _0024jJPGqZ(Transform _1, Vector3 _2, Vector3 _3, float _4)
	{
	}

	[Token(Token = "0x6000C42")]
	[Address(RVA = "0x199ECE4", Offset = "0x199ACE4", Length = "0x308")]
	public void _0024ddnJzU(Transform _1, Vector3 _2, Vector3 _3, Kind _4, float _5, float _6, float _7)
	{
	}

	[Token(Token = "0x6000C43")]
	[Address(RVA = "0x199EFEC", Offset = "0x199AFEC", Length = "0x8E0")]
	public void _0024Qtdrdv()
	{
	}

	[Token(Token = "0x6000C44")]
	[Address(RVA = "0x19A0464", Offset = "0x199C464", Length = "0x69C")]
	public void _0024VQBqbi(float _1)
	{
	}

	[Token(Token = "0x6000C45")]
	[Address(RVA = "0x19A199C", Offset = "0x199D99C", Length = "0x634")]
	public void _0024QYlhGE(Entrails _1, Transform _2, Transform _3, Renderer _4, Stump _5)
	{
	}

	[Token(Token = "0x6000C46")]
	[Address(RVA = "0x19A1FD0", Offset = "0x199DFD0", Length = "0x4A4")]
	public void _0024YMVHCf(float _1)
	{
	}

	[Token(Token = "0x6000C47")]
	[Address(RVA = "0x19A0B00", Offset = "0x199CB00", Length = "0x128")]
	private static bool Awake(_0024mizpJo _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x6000C48")]
	[Address(RVA = "0x19A0C28", Offset = "0x199CC28", Length = "0xCB0")]
	private static void _0024eyLNwS(_0024alGQRu _1, float _2)
	{
	}

	[Token(Token = "0x6000C49")]
	[Address(RVA = "0x19A2474", Offset = "0x199E474", Length = "0x37C")]
	private static void _0024QXPqKD(_0024alGQRu _1, int _2, Vector3 _3, Vector3 _4)
	{
	}

	[Token(Token = "0x6000C4A")]
	[Address(RVA = "0x19A18D8", Offset = "0x199D8D8", Length = "0xC4")]
	private static void _0024ZpljxV(Transform _1)
	{
	}

	[Token(Token = "0x6000C4B")]
	[Address(RVA = "0x199F8CC", Offset = "0x199B8CC", Length = "0xB98")]
	private void _0024qLWGcg(_0024mizpJo _1)
	{
	}

	[Token(Token = "0x6000C4C")]
	[Address(RVA = "0x19A27F0", Offset = "0x199E7F0", Length = "0x2A4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000C4D")]
	[Address(RVA = "0x19A2A94", Offset = "0x199EA94", Length = "0x184")]
	public Entrails()
	{
	}
}
