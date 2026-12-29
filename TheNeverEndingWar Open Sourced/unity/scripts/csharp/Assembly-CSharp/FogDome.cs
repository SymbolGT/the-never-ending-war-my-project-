using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200018F")]
public class FogDome : MonoBehaviour
{
	[Token(Token = "0x4000F98")]
	[FieldOffset(Offset = "0x20")]
	public DayNightAtmosphere atmosphere;

	[Token(Token = "0x4000F99")]
	[FieldOffset(Offset = "0x28")]
	public WarZone zone;

	[Token(Token = "0x4000F9A")]
	[FieldOffset(Offset = "0x30")]
	private Renderer _0024TfsarM;

	[Token(Token = "0x4000F9B")]
	[FieldOffset(Offset = "0x38")]
	private Transform _0024cqjEoc;

	[Token(Token = "0x4000F9C")]
	[FieldOffset(Offset = "0x40")]
	private MaterialPropertyBlock _0024GvxjQV;

	[Token(Token = "0x4000F9D")]
	private static readonly int _0024JnWSGJ;

	[Token(Token = "0x4000F9E")]
	private static readonly int _0024NsTuFb;

	[Token(Token = "0x4000F9F")]
	private static readonly int _0024nqmRyl;

	[Token(Token = "0x6000C5B")]
	[Address(RVA = "0x19A3DF4", Offset = "0x199FDF4", Length = "0xB0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000C5C")]
	[Address(RVA = "0x19A3EA4", Offset = "0x199FEA4", Length = "0x2CC")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000C5D")]
	[Address(RVA = "0x19A4170", Offset = "0x19A0170", Length = "0x8")]
	public FogDome()
	{
	}
}
