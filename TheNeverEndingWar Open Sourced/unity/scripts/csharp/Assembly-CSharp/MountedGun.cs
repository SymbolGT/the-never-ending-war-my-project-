using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000145")]
public class MountedGun : MonoBehaviour
{
	[Token(Token = "0x4000B3C")]
	[FieldOffset(Offset = "0x20")]
	public string title;

	[Token(Token = "0x4000B3D")]
	[FieldOffset(Offset = "0x28")]
	public Transform swivel;

	[Token(Token = "0x4000B3E")]
	[FieldOffset(Offset = "0x30")]
	public Transform cradle;

	[Token(Token = "0x4000B3F")]
	[FieldOffset(Offset = "0x38")]
	public Transform muzzle;

	[Token(Token = "0x4000B40")]
	[FieldOffset(Offset = "0x40")]
	public Transform eject;

	[Token(Token = "0x4000B41")]
	[FieldOffset(Offset = "0x48")]
	public Transform leftHandle;

	[Token(Token = "0x4000B42")]
	[FieldOffset(Offset = "0x50")]
	public Transform rightHandle;

	[Token(Token = "0x4000B43")]
	[FieldOffset(Offset = "0x58")]
	public Transform bolt;

	[Token(Token = "0x4000B44")]
	[FieldOffset(Offset = "0x60")]
	public float boltTravel;

	[Token(Token = "0x4000B45")]
	[FieldOffset(Offset = "0x64")]
	public Vector2 yawLimit;

	[Token(Token = "0x4000B46")]
	[FieldOffset(Offset = "0x6C")]
	public Vector2 pitchLimit;

	[Token(Token = "0x4000B47")]
	[FieldOffset(Offset = "0x74")]
	public float fireRate;

	[Token(Token = "0x4000B48")]
	[FieldOffset(Offset = "0x78")]
	public float damage;

	[Token(Token = "0x4000B49")]
	[FieldOffset(Offset = "0x7C")]
	public float armorDamage;

	[Token(Token = "0x4000B4A")]
	[FieldOffset(Offset = "0x80")]
	public float spread;

	[Token(Token = "0x4000B4B")]
	[FieldOffset(Offset = "0x84")]
	public float range;

	[Token(Token = "0x4000B4C")]
	[FieldOffset(Offset = "0x88")]
	public float assist;

	[Token(Token = "0x4000B4D")]
	[FieldOffset(Offset = "0x8C")]
	public float kick;

	[Token(Token = "0x4000B4E")]
	[FieldOffset(Offset = "0x90")]
	public float flashSize;

	[Token(Token = "0x4000B4F")]
	[FieldOffset(Offset = "0x94")]
	public float casingSize;

	[Token(Token = "0x4000B50")]
	[FieldOffset(Offset = "0x98")]
	public int soundKind;

	[Token(Token = "0x4000B51")]
	[FieldOffset(Offset = "0xA0")]
	public AudioClip shotClip;

	[Token(Token = "0x4000B52")]
	[FieldOffset(Offset = "0xA8")]
	public float shotPitch;

	[Range(0f, 2f)]
	[Token(Token = "0x4000B53")]
	[FieldOffset(Offset = "0xAC")]
	public float volume;

	[Token(Token = "0x4000B54")]
	[FieldOffset(Offset = "0xB0")]
	public float heatPerShot;

	[Token(Token = "0x4000B55")]
	[FieldOffset(Offset = "0xB4")]
	public float coolRate;

	[Token(Token = "0x4000B56")]
	[FieldOffset(Offset = "0xB8")]
	public float follow;

	[CompilerGenerated]
	[Token(Token = "0x4000B57")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024tBdniA;

	[CompilerGenerated]
	[Token(Token = "0x4000B58")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024kdnyfC;

	[CompilerGenerated]
	[Token(Token = "0x4000B59")]
	[FieldOffset(Offset = "0xC4")]
	private bool _0024hnxZor;

	[CompilerGenerated]
	[Token(Token = "0x4000B5A")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024ayYGKe;

	[CompilerGenerated]
	[Token(Token = "0x4000B5B")]
	[FieldOffset(Offset = "0xCC")]
	private bool _0024rUBKVh;

	[Token(Token = "0x4000B5C")]
	[FieldOffset(Offset = "0xD0")]
	private Quaternion _0024sMUJLK;

	[Token(Token = "0x4000B5D")]
	[FieldOffset(Offset = "0xE0")]
	private Quaternion _0024oMtmrm;

	[Token(Token = "0x4000B5E")]
	[FieldOffset(Offset = "0xF0")]
	private Vector3 _0024bPkPBR;

	[Token(Token = "0x4000B5F")]
	[FieldOffset(Offset = "0xFC")]
	private Vector3 _0024zsZEQD;

	[Token(Token = "0x4000B60")]
	[FieldOffset(Offset = "0x108")]
	private float _0024yVCIWk;

	[Token(Token = "0x4000B61")]
	[FieldOffset(Offset = "0x10C")]
	private float _0024SdJKhc;

	[Token(Token = "0x4000B62")]
	[FieldOffset(Offset = "0x110")]
	private float _0024oODdZt;

	[Token(Token = "0x4000B63")]
	[FieldOffset(Offset = "0x114")]
	private float _0024NEjUMo;

	[Token(Token = "0x4000B64")]
	[FieldOffset(Offset = "0x118")]
	private float _0024MsZSbm;

	[Token(Token = "0x4000B65")]
	[FieldOffset(Offset = "0x120")]
	private AudioSource[] _0024sUTZbr;

	[Token(Token = "0x4000B66")]
	[FieldOffset(Offset = "0x128")]
	private int _0024bNdGcU;

	[Token(Token = "0x17000128")]
	public float _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60008FB")]
		[Address(RVA = "0x1B122B4", Offset = "0x1B0E2B4", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008FC")]
		[Address(RVA = "0x1B122BC", Offset = "0x1B0E2BC", Length = "0x8")]
		protected set
		{
		}
	}

	[Token(Token = "0x17000129")]
	public float _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60008FD")]
		[Address(RVA = "0x1B122C4", Offset = "0x1B0E2C4", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008FE")]
		[Address(RVA = "0x1B122CC", Offset = "0x1B0E2CC", Length = "0x8")]
		protected set
		{
		}
	}

	[Token(Token = "0x1700012A")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60008FF")]
		[Address(RVA = "0x1B122D4", Offset = "0x1B0E2D4", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000900")]
		[Address(RVA = "0x1B122DC", Offset = "0x1B0E2DC", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700012B")]
	public float _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000901")]
		[Address(RVA = "0x1B122E4", Offset = "0x1B0E2E4", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000902")]
		[Address(RVA = "0x1B122EC", Offset = "0x1B0E2EC", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700012C")]
	public bool _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000903")]
		[Address(RVA = "0x1B122F4", Offset = "0x1B0E2F4", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x1B122FC", Offset = "0x1B0E2FC", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000905")]
	[Address(RVA = "0x1B12304", Offset = "0x1B0E304", Length = "0x1F8")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000906")]
	[Address(RVA = "0x1B124FC", Offset = "0x1B0E4FC", Length = "0x160")]
	public Transform _0024eTsRbP(Vector3 _1, float _2)
	{
		return null;
	}

	[Token(Token = "0x6000907")]
	[Address(RVA = "0x1B1265C", Offset = "0x1B0E65C", Length = "0x4")]
	public virtual Transform _0024lGBLTs(int _1, Vector3 _2, float _3)
	{
		return null;
	}

	[Token(Token = "0x6000908")]
	[Address(RVA = "0x1B12660", Offset = "0x1B0E660", Length = "0x4")]
	public virtual void _0024pQqBOp(int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000909")]
	[Address(RVA = "0x1B12664", Offset = "0x1B0E664", Length = "0x4")]
	public virtual void _0024tKhKjt(int _1)
	{
	}

	[Token(Token = "0x600090A")]
	[Address(RVA = "0x1B12668", Offset = "0x1B0E668", Length = "0x8")]
	public virtual bool _0024YgXHUV(int _1)
	{
		return false;
	}

	[Token(Token = "0x600090B")]
	[Address(RVA = "0x1B12670", Offset = "0x1B0E670", Length = "0x18")]
	public virtual Transform _0024ZtotNj(int _1)
	{
		return null;
	}

	[Token(Token = "0x600090C")]
	[Address(RVA = "0x1B12688", Offset = "0x1B0E688", Length = "0x180")]
	public void _0024bFEnkE(Vector3 _1)
	{
	}

	[Token(Token = "0x600090D")]
	[Address(RVA = "0x1B12808", Offset = "0x1B0E808", Length = "0x10")]
	public virtual void _0024bAqgeZ(float _1, float _2, bool _3)
	{
	}

	[Token(Token = "0x600090E")]
	[Address(RVA = "0x1B12818", Offset = "0x1B0E818", Length = "0x8")]
	public virtual void _0024KGZJAL()
	{
	}

	[Token(Token = "0x600090F")]
	[Address(RVA = "0x1B12820", Offset = "0x1B0E820", Length = "0x3C")]
	public virtual void _0024FGQeVw(Vector3 _1, int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0x1B1285C", Offset = "0x1B0E85C", Length = "0x588")]
	public virtual void _0024sKuidP(float _1, bool _2, bool _3, Vector3 _4)
	{
	}

	[Token(Token = "0x6000911")]
	[Address(RVA = "0x1B12DE4", Offset = "0x1B0EDE4", Length = "0x5E0")]
	private void _0024dywovg(bool _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000912")]
	[Address(RVA = "0x1B1351C", Offset = "0x1B0F51C", Length = "0xAC")]
	public MountedGun()
	{
	}
}
