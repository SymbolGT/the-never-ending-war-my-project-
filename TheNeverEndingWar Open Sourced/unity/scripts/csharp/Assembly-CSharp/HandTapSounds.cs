using System.Collections.Generic;
using Cpp2ILInjected;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000016")]
public class HandTapSounds : MonoBehaviour
{
	[Token(Token = "0x2000017")]
	private class _0024AtAoBZ
	{
		[Token(Token = "0x4000177")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024iyNxQo;

		[Token(Token = "0x4000178")]
		[FieldOffset(Offset = "0x18")]
		public XRNode _0024gdjjzY;

		[Token(Token = "0x4000179")]
		[FieldOffset(Offset = "0x20")]
		public AudioSource _0024NEPPsh;

		[Token(Token = "0x400017A")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024pauImA;

		[Token(Token = "0x400017B")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024lYtFlL;

		[Token(Token = "0x400017C")]
		[FieldOffset(Offset = "0x30")]
		public float _0024odvgcx;

		[Token(Token = "0x400017D")]
		[FieldOffset(Offset = "0x34")]
		public Vector3 _0024jjHKCa;

		[Token(Token = "0x400017E")]
		[FieldOffset(Offset = "0x40")]
		public float _0024sWkvlz;

		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x193B244", Offset = "0x1937244", Length = "0x18")]
		public _0024AtAoBZ()
		{
		}
	}

	[Token(Token = "0x2000018")]
	private class _0024YypZth
	{
		[Token(Token = "0x400017F")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024tQSdSv;

		[Token(Token = "0x4000180")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024uXIFMp;

		[Token(Token = "0x4000181")]
		[FieldOffset(Offset = "0x20")]
		public float _0024VhTJQx;

		[Token(Token = "0x4000182")]
		[FieldOffset(Offset = "0x24")]
		public float _0024jpRXfD;

		[Token(Token = "0x4000183")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024dOzMMq;

		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x193BD94", Offset = "0x1937D94", Length = "0x8")]
		public _0024YypZth()
		{
		}
	}

	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0x20")]
	public Player player;

	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x28")]
	public AudioClip[] tapClips;

	[Token(Token = "0x4000156")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip[] woodClips;

	[Token(Token = "0x4000157")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip[] clothClips;

	[Token(Token = "0x4000158")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip[] concreteClips;

	[Token(Token = "0x4000159")]
	[FieldOffset(Offset = "0x48")]
	public float woodVolume;

	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0x4C")]
	public float clothVolume;

	[Token(Token = "0x400015B")]
	[FieldOffset(Offset = "0x50")]
	public float concreteVolume;

	[Range(0f, 2f)]
	[Token(Token = "0x400015C")]
	[FieldOffset(Offset = "0x54")]
	public float volume;

	[Token(Token = "0x400015D")]
	[FieldOffset(Offset = "0x58")]
	public float pitchVariation;

	[Token(Token = "0x400015E")]
	[FieldOffset(Offset = "0x5C")]
	public float liftTimeToRearm;

	[Token(Token = "0x400015F")]
	[FieldOffset(Offset = "0x60")]
	public float minTimeBetweenTaps;

	[Token(Token = "0x4000160")]
	[FieldOffset(Offset = "0x64")]
	public float maxHearingDistance;

	[Token(Token = "0x4000161")]
	[FieldOffset(Offset = "0x68")]
	public float surfaceCheckRadius;

	[Range(0f, 1f)]
	[Token(Token = "0x4000162")]
	[FieldOffset(Offset = "0x6C")]
	public float hapticStrength;

	[Token(Token = "0x4000163")]
	[FieldOffset(Offset = "0x70")]
	public float hapticDuration;

	[Token(Token = "0x4000164")]
	[FieldOffset(Offset = "0x74")]
	public float hardSurfaceHaptics;

	[Token(Token = "0x4000165")]
	[FieldOffset(Offset = "0x78")]
	public float softTapSpeed;

	[Token(Token = "0x4000166")]
	[FieldOffset(Offset = "0x7C")]
	public float hardTapSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0x80")]
	public float softTap;

	[Token(Token = "0x4000168")]
	[FieldOffset(Offset = "0x84")]
	public float hardTap;

	[Token(Token = "0x4000169")]
	[FieldOffset(Offset = "0x88")]
	public float peerRange;

	[Token(Token = "0x400016A")]
	[FieldOffset(Offset = "0x8C")]
	public float peerVolume;

	[Token(Token = "0x400016B")]
	[FieldOffset(Offset = "0x90")]
	public float peerReach;

	[Token(Token = "0x400016C")]
	[FieldOffset(Offset = "0x94")]
	public float peerTapSpeed;

	[Token(Token = "0x400016D")]
	[FieldOffset(Offset = "0x98")]
	private readonly Dictionary<RemotePlayer, _0024YypZth[]> _0024YpJxXB;

	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0xA0")]
	private readonly List<RemotePlayer> _0024uUODvO;

	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0xA8")]
	private readonly AudioSource[] _0024oFommr;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024FMPHtS;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024tojShP;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0xB8")]
	private _0024AtAoBZ _0024lFyytD;

	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0xC0")]
	private _0024AtAoBZ _0024yHERCl;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0xC8")]
	private readonly Collider[] _0024SUcMTm;

	[Token(Token = "0x4000175")]
	private static readonly Vector3[] _0024CiqyPf;

	[Token(Token = "0x4000176")]
	[FieldOffset(Offset = "0xD0")]
	private TapSurface _0024nEdceE;

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x193B09C", Offset = "0x193709C", Length = "0x1A8")]
	private void Start()
	{
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x193B25C", Offset = "0x193725C", Length = "0xE8")]
	private AudioSource _0024xpKlfq(Transform _1)
	{
		return null;
	}

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x193B444", Offset = "0x1937444", Length = "0x44")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x193B62C", Offset = "0x193762C", Length = "0x768")]
	private void _0024ZSgHMv()
	{
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x193BD9C", Offset = "0x1937D9C", Length = "0x424")]
	private void _0024CLWpzp(Vector3 _1, _0024YypZth _2)
	{
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x193C784", Offset = "0x1938784", Length = "0x1E0")]
	private AudioSource _0024IhoVJJ()
	{
		return null;
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x193C964", Offset = "0x1938964", Length = "0x48")]
	private float _0024bLpSOb(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x193B488", Offset = "0x1937488", Length = "0x1A4")]
	private void _0024sZxrVT(bool _1, _0024AtAoBZ _2)
	{
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x193C1C0", Offset = "0x19381C0", Length = "0x490")]
	private Feel _0024bqWrbD(Vector3 _1, int _2, bool _3)
	{
		return Feel.Grass;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x193CB3C", Offset = "0x1938B3C", Length = "0x88")]
	private void _0024qIKhyp(_0024AtAoBZ _1, float _2)
	{
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x193C9AC", Offset = "0x19389AC", Length = "0x190")]
	private void _0024pCheiJ(_0024AtAoBZ _1)
	{
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x193C650", Offset = "0x1938650", Length = "0x134")]
	private AudioClip _0024GinKPI(Feel _1, out float _2)
	{
		_2 = default;
		return null;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x193CBC4", Offset = "0x1938BC4", Length = "0x180")]
	public HandTapSounds()
	{
	}
}
