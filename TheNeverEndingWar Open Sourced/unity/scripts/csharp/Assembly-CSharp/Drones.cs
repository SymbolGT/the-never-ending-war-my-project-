using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(900)]
[Token(Token = "0x2000184")]
public class Drones : MonoBehaviour
{
	[Token(Token = "0x2000185")]
	private class _0024vxQHJN
	{
		[Token(Token = "0x4000F34")]
		[FieldOffset(Offset = "0x10")]
		public string _0024CgXiEr;

		[Token(Token = "0x4000F35")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024ZiSyfS;

		[Token(Token = "0x4000F36")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] _0024WHKvic;

		[Token(Token = "0x4000F37")]
		[FieldOffset(Offset = "0x28")]
		public Collider _0024setoaH;

		[Token(Token = "0x4000F38")]
		[FieldOffset(Offset = "0x30")]
		public AudioSource _0024RdEWjC;

		[Token(Token = "0x4000F39")]
		[FieldOffset(Offset = "0x38")]
		public Vector3 _0024ECpsTR;

		[Token(Token = "0x4000F3A")]
		[FieldOffset(Offset = "0x44")]
		public Vector3 _0024SkeXRG;

		[Token(Token = "0x4000F3B")]
		[FieldOffset(Offset = "0x50")]
		public Vector3 _0024rCyEqt;

		[Token(Token = "0x4000F3C")]
		[FieldOffset(Offset = "0x5C")]
		public Vector3 _0024oIPYkI;

		[Token(Token = "0x4000F3D")]
		[FieldOffset(Offset = "0x68")]
		public float _0024EqAWph;

		[Token(Token = "0x6000C27")]
		[Address(RVA = "0x1998380", Offset = "0x1994380", Length = "0x8")]
		public _0024vxQHJN()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000F0E")]
	private static Drones _0024oocDMo;

	[Token(Token = "0x4000F0F")]
	public const byte _0024CqOZAc = 33;

	[Token(Token = "0x4000F10")]
	[FieldOffset(Offset = "0x20")]
	public GameObject craftPrefab;

	[Token(Token = "0x4000F11")]
	[FieldOffset(Offset = "0x28")]
	public Material[] looks;

	[Token(Token = "0x4000F12")]
	[FieldOffset(Offset = "0x30")]
	public Material frameMaterial;

	[Token(Token = "0x4000F13")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip motor;

	[Token(Token = "0x4000F14")]
	[FieldOffset(Offset = "0x40")]
	public float speed;

	[Token(Token = "0x4000F15")]
	[FieldOffset(Offset = "0x44")]
	public float reverse;

	[Token(Token = "0x4000F16")]
	[FieldOffset(Offset = "0x48")]
	public float response;

	[Token(Token = "0x4000F17")]
	[FieldOffset(Offset = "0x4C")]
	public float radius;

	[Token(Token = "0x4000F18")]
	[FieldOffset(Offset = "0x50")]
	public float touch;

	[Token(Token = "0x4000F19")]
	[FieldOffset(Offset = "0x54")]
	public float crashSpeed;

	[Token(Token = "0x4000F1A")]
	[FieldOffset(Offset = "0x58")]
	public float reach;

	[Token(Token = "0x4000F1B")]
	[FieldOffset(Offset = "0x5C")]
	public float refill;

	[Token(Token = "0x4000F1C")]
	[FieldOffset(Offset = "0x60")]
	public float trainingRefill;

	[Token(Token = "0x4000F1D")]
	[FieldOffset(Offset = "0x64")]
	public float throwSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x4000F1E")]
	[FieldOffset(Offset = "0x68")]
	public float motorVolume;

	[Token(Token = "0x4000F1F")]
	[FieldOffset(Offset = "0x6C")]
	public float sight;

	[Token(Token = "0x4000F20")]
	[FieldOffset(Offset = "0x70")]
	public float sendRate;

	[Token(Token = "0x4000F21")]
	[FieldOffset(Offset = "0x74")]
	public float spin;

	[Token(Token = "0x4000F22")]
	[FieldOffset(Offset = "0x78")]
	public Color frameColor;

	[Token(Token = "0x4000F23")]
	[FieldOffset(Offset = "0x88")]
	private readonly Dictionary<string, _0024vxQHJN> _0024JDQCSH;

	[Token(Token = "0x4000F24")]
	[FieldOffset(Offset = "0x90")]
	private readonly List<string> _0024BFXnKl;

	[Token(Token = "0x4000F25")]
	[FieldOffset(Offset = "0x98")]
	private readonly Dictionary<string, float> _0024tzpUKc;

	[Token(Token = "0x4000F26")]
	[FieldOffset(Offset = "0xA0")]
	private readonly List<Transform> _0024AdYpAH;

	[Token(Token = "0x4000F27")]
	[FieldOffset(Offset = "0xA8")]
	private readonly List<LineRenderer> _0024lXMXvH;

	[Token(Token = "0x4000F28")]
	[FieldOffset(Offset = "0xB0")]
	private readonly byte[] _0024Bfbvcd;

	[Token(Token = "0x4000F29")]
	[FieldOffset(Offset = "0xB8")]
	private _0024vxQHJN _0024qrMAwO;

	[Token(Token = "0x4000F2A")]
	[FieldOffset(Offset = "0xC0")]
	private Camera _0024HehspS;

	[Token(Token = "0x4000F2B")]
	[FieldOffset(Offset = "0xC8")]
	private Camera _0024fIRNkO;

	[Token(Token = "0x4000F2C")]
	[FieldOffset(Offset = "0xD0")]
	private DroneFeed _0024tqyxod;

	[Token(Token = "0x4000F2D")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024qIXNks;

	[Token(Token = "0x4000F2E")]
	[FieldOffset(Offset = "0xDC")]
	private float _0024DVDwFC;

	[Token(Token = "0x4000F2F")]
	[FieldOffset(Offset = "0xE0")]
	private float _0024cTRcXz;

	[Token(Token = "0x4000F30")]
	[FieldOffset(Offset = "0xE4")]
	private float _0024oSIviq;

	[Token(Token = "0x4000F31")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024ffiXtA;

	[Token(Token = "0x4000F32")]
	[FieldOffset(Offset = "0xF0")]
	private AudioSource _0024CVkeJJ;

	[Token(Token = "0x4000F33")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024eeSHRw;

	[Token(Token = "0x1700017D")]
	public static Drones _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x1994B24", Offset = "0x1990B24", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x1994B6C", Offset = "0x1990B6C", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x1700017E")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0x1994BC4", Offset = "0x1990BC4", Length = "0xD4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700017F")]
	public static string _0024RNniif
	{
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0x1994C98", Offset = "0x1990C98", Length = "0x250")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000180")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x1994EE8", Offset = "0x1990EE8", Length = "0xF0")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000C01")]
	[Address(RVA = "0x1994FD8", Offset = "0x1990FD8", Length = "0x78")]
	public static Vector3 _0024ToTwhx(Transform _1)
	{
		return default;
	}

	[Token(Token = "0x6000C02")]
	[Address(RVA = "0x1995050", Offset = "0x1991050", Length = "0xA4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000C03")]
	[Address(RVA = "0x19950F4", Offset = "0x19910F4", Length = "0xA4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000C04")]
	[Address(RVA = "0x1995198", Offset = "0x1991198", Length = "0x10C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000C05")]
	[Address(RVA = "0x19954C8", Offset = "0x19914C8", Length = "0xE0")]
	private static string _0024iSIomO()
	{
		return null;
	}

	[Token(Token = "0x6000C06")]
	[Address(RVA = "0x19955A8", Offset = "0x19915A8", Length = "0x1EC")]
	private static bool _0024gAHjbU()
	{
		return false;
	}

	[Token(Token = "0x6000C07")]
	[Address(RVA = "0x1995794", Offset = "0x1991794", Length = "0x1B8")]
	public static bool _0024qJELVR(Gun _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000C08")]
	[Address(RVA = "0x1995EFC", Offset = "0x1991EFC", Length = "0x160")]
	private static float _0024GeOpnp(int _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000C09")]
	[Address(RVA = "0x199605C", Offset = "0x199205C", Length = "0x354")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000C0A")]
	[Address(RVA = "0x199594C", Offset = "0x199194C", Length = "0x5B0")]
	private bool _0024XRKiGD(Vector3 _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000C0B")]
	[Address(RVA = "0x1997388", Offset = "0x1993388", Length = "0x178")]
	private void _0024dPwKnt()
	{
	}

	[Token(Token = "0x6000C0C")]
	[Address(RVA = "0x1998388", Offset = "0x1994388", Length = "0x1D4")]
	private void _0024iLuuaj()
	{
	}

	[BeforeRenderOrder(20000)]
	[Token(Token = "0x6000C0D")]
	[Address(RVA = "0x199726C", Offset = "0x199326C", Length = "0x11C")]
	private void _0024aypSyc()
	{
	}

	[Token(Token = "0x6000C0E")]
	[Address(RVA = "0x1996D10", Offset = "0x1992D10", Length = "0x55C")]
	private void _0024XEOENN(float _1, float _2)
	{
	}

	[Token(Token = "0x6000C0F")]
	[Address(RVA = "0x199855C", Offset = "0x199455C", Length = "0xE8")]
	private static bool _0024DzaKYe(Collider _1)
	{
		return false;
	}

	[Token(Token = "0x6000C10")]
	[Address(RVA = "0x1998EA4", Offset = "0x1994EA4", Length = "0xC4")]
	private static bool _0024KLnDxQ(Vector3 _1, Vector3 _2, Vector3 _3, float _4)
	{
		return false;
	}

	[Token(Token = "0x6000C11")]
	[Address(RVA = "0x199880C", Offset = "0x199480C", Length = "0x698")]
	private bool _0024JwFlQA(Vector3 _1, Vector3 _2, out int _3)
	{
		_3 = default;
		return false;
	}

	[Token(Token = "0x6000C12")]
	[Address(RVA = "0x1998F68", Offset = "0x1994F68", Length = "0x114")]
	private static bool _0024iNGopb(RemotePlayer _1)
	{
		return false;
	}

	[Token(Token = "0x6000C13")]
	[Address(RVA = "0x1997690", Offset = "0x1993690", Length = "0x5B8")]
	private void _0024DaTuBy()
	{
	}

	[Token(Token = "0x6000C14")]
	[Address(RVA = "0x199907C", Offset = "0x199507C", Length = "0x21C")]
	private void _0024KMLQpC(Transform _1)
	{
	}

	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x1997C48", Offset = "0x1993C48", Length = "0x738")]
	private void _0024pRHyLd()
	{
	}

	[Token(Token = "0x6000C16")]
	[Address(RVA = "0x1999298", Offset = "0x1995298", Length = "0x16C")]
	private LineRenderer _0024PDJidM()
	{
		return null;
	}

	[Token(Token = "0x6000C17")]
	[Address(RVA = "0x1998644", Offset = "0x1994644", Length = "0x1C8")]
	private void _0024JagUXk(int _1 = -1)
	{
	}

	[Token(Token = "0x6000C18")]
	[Address(RVA = "0x1996CAC", Offset = "0x1992CAC", Length = "0x64")]
	private void _0024iJIUzs()
	{
	}

	[Token(Token = "0x6000C19")]
	[Address(RVA = "0x1999404", Offset = "0x1995404", Length = "0x50")]
	private void _0024tdGbxF()
	{
	}

	[Token(Token = "0x6000C1A")]
	[Address(RVA = "0x19952A4", Offset = "0x19912A4", Length = "0x224")]
	private void _0024UWUIcN()
	{
	}

	[Token(Token = "0x6000C1B")]
	[Address(RVA = "0x1996B48", Offset = "0x1992B48", Length = "0x164")]
	private void _0024LMmINR()
	{
	}

	[Token(Token = "0x6000C1C")]
	[Address(RVA = "0x1997500", Offset = "0x1993500", Length = "0x190")]
	private void _0024FvceXU()
	{
	}

	[Token(Token = "0x6000C1D")]
	[Address(RVA = "0x1999454", Offset = "0x1995454", Length = "0x19C")]
	private void _0024SeNvVP(byte _1, Vector3 _2, int _3 = -1)
	{
	}

	[Token(Token = "0x6000C1E")]
	[Address(RVA = "0x199972C", Offset = "0x199572C", Length = "0x32C")]
	public static bool _0024JKlNCh(Collider _1)
	{
		return false;
	}

	[Token(Token = "0x6000C1F")]
	[Address(RVA = "0x1999A58", Offset = "0x1995A58", Length = "0x3AC")]
	public void _0024FlOPdp(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000C20")]
	[Address(RVA = "0x1999E7C", Offset = "0x1995E7C", Length = "0x2A8")]
	private void _0024TBLdot(string _1, Vector3 _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000C21")]
	[Address(RVA = "0x199A24C", Offset = "0x199624C", Length = "0x540")]
	private _0024vxQHJN _0024CZjpjO(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000C22")]
	[Address(RVA = "0x19963B0", Offset = "0x19923B0", Length = "0x798")]
	private void _0024CULyLB(float _1)
	{
	}

	[Token(Token = "0x6000C23")]
	[Address(RVA = "0x199A124", Offset = "0x1996124", Length = "0x128")]
	private void _0024IxGExq(string _1)
	{
	}

	[Token(Token = "0x6000C24")]
	[Address(RVA = "0x19995F0", Offset = "0x19955F0", Length = "0x13C")]
	private void _0024kbONog(ref int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000C25")]
	[Address(RVA = "0x1999E04", Offset = "0x1995E04", Length = "0x78")]
	private static Vector3 _0024qYKfFe(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000C26")]
	[Address(RVA = "0x199A78C", Offset = "0x199678C", Length = "0x234")]
	public Drones()
	{
	}
}
