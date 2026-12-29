using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001AE")]
public class GunPart : MonoBehaviour
{
	[Token(Token = "0x4001270")]
	public static readonly List<GunPart> _0024HCUGyN;

	[Token(Token = "0x4001271")]
	[FieldOffset(Offset = "0x20")]
	public bool sight;

	[Token(Token = "0x4001272")]
	[FieldOffset(Offset = "0x28")]
	public string called;

	[Token(Token = "0x4001273")]
	[FieldOffset(Offset = "0x30")]
	public Vector3 middle;

	[Token(Token = "0x4001274")]
	[FieldOffset(Offset = "0x3C")]
	public Vector3 beside;

	[Token(Token = "0x4001275")]
	[FieldOffset(Offset = "0x48")]
	public Vector3 lampAt;

	[Token(Token = "0x4001276")]
	[FieldOffset(Offset = "0x54")]
	public float life;

	[Token(Token = "0x4001277")]
	[FieldOffset(Offset = "0x58")]
	public Gun on;

	[Token(Token = "0x4001278")]
	[FieldOffset(Offset = "0x60")]
	public float turn;

	[Token(Token = "0x4001279")]
	[FieldOffset(Offset = "0x64")]
	public float most;

	[Token(Token = "0x400127A")]
	[FieldOffset(Offset = "0x68")]
	public bool wasTight;

	[Token(Token = "0x400127B")]
	[FieldOffset(Offset = "0x69")]
	public bool away;

	[Token(Token = "0x400127C")]
	[FieldOffset(Offset = "0x6C")]
	public Quaternion last;

	[Token(Token = "0x400127D")]
	[FieldOffset(Offset = "0x7C")]
	public float snapAt;

	[Token(Token = "0x400127E")]
	[FieldOffset(Offset = "0x80")]
	private Rigidbody _0024dECRsB;

	[Token(Token = "0x400127F")]
	[FieldOffset(Offset = "0x88")]
	private Collider _0024fLuOSx;

	[Token(Token = "0x4001280")]
	[FieldOffset(Offset = "0x90")]
	private Renderer[] _0024XQabfF;

	[Token(Token = "0x4001281")]
	[FieldOffset(Offset = "0x98")]
	private float _0024QufWsN;

	[Token(Token = "0x170001E9")]
	public Vector3 _0024ZMneaX
	{
		[Token(Token = "0x6000E6F")]
		[Address(RVA = "0x19DFC98", Offset = "0x19DBC98", Length = "0x30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000E70")]
	[Address(RVA = "0x19DFCC8", Offset = "0x19DBCC8", Length = "0xC0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E71")]
	[Address(RVA = "0x19DFD88", Offset = "0x19DBD88", Length = "0x80")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000E72")]
	[Address(RVA = "0x19DFE08", Offset = "0x19DBE08", Length = "0x98")]
	public Transform _0024vWSjHf(Gun _1)
	{
		return null;
	}

	[Token(Token = "0x6000E73")]
	[Address(RVA = "0x19DFEA0", Offset = "0x19DBEA0", Length = "0x78")]
	public bool _0024YIxMYG(Gun _1)
	{
		return false;
	}

	[Token(Token = "0x6000E74")]
	[Address(RVA = "0x19DFF18", Offset = "0x19DBF18", Length = "0x9C")]
	public bool _0024vuPtSO(Gun _1)
	{
		return false;
	}

	[Token(Token = "0x6000E75")]
	[Address(RVA = "0x19DFFB4", Offset = "0x19DBFB4", Length = "0x84")]
	public Vector3 _0024bIXFxl(Gun _1)
	{
		return default;
	}

	[Token(Token = "0x6000E76")]
	[Address(RVA = "0x19E0038", Offset = "0x19DC038", Length = "0x70")]
	public void _0024XfiWCW(bool _1)
	{
	}

	[Token(Token = "0x6000E77")]
	[Address(RVA = "0x19E00A8", Offset = "0x19DC0A8", Length = "0xA8")]
	public void _0024EXsvYd()
	{
	}

	[Token(Token = "0x6000E78")]
	[Address(RVA = "0x19E0150", Offset = "0x19DC150", Length = "0x170")]
	public void _0024YlPWiv(Vector3 _1)
	{
	}

	[Token(Token = "0x6000E79")]
	[Address(RVA = "0x19E02C0", Offset = "0x19DC2C0", Length = "0xAC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0x19E036C", Offset = "0x19DC36C", Length = "0x98")]
	public GunPart()
	{
	}
}
