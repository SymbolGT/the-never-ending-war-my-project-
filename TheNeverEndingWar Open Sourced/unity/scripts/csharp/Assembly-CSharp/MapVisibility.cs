using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001C4")]
public class MapVisibility : MonoBehaviour
{
	[Token(Token = "0x4001347")]
	[FieldOffset(Offset = "0x20")]
	public float hideBeyond;

	[Token(Token = "0x4001348")]
	[FieldOffset(Offset = "0x24")]
	public float checkEvery;

	[Token(Token = "0x4001349")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<Renderer> _0024zQbMqt;

	[Token(Token = "0x400134A")]
	[FieldOffset(Offset = "0x30")]
	private Bounds _0024QvmyUG;

	[Token(Token = "0x400134B")]
	[FieldOffset(Offset = "0x48")]
	private bool _0024PIVREI;

	[Token(Token = "0x400134C")]
	[FieldOffset(Offset = "0x49")]
	private bool _0024dYuzVA;

	[Token(Token = "0x400134D")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024MYUIWc;

	[Token(Token = "0x170001FB")]
	public bool _0024ZMneaX
	{
		[Token(Token = "0x6000F11")]
		[Address(RVA = "0x19EE9A4", Offset = "0x19EA9A4", Length = "0x8")]
		get
		{
			return false;
		}
		[Token(Token = "0x6000F12")]
		[Address(RVA = "0x19EE9AC", Offset = "0x19EA9AC", Length = "0x30")]
		set
		{
		}
	}

	[Token(Token = "0x6000F13")]
	[Address(RVA = "0x19EEB6C", Offset = "0x19EAB6C", Length = "0x314")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000F14")]
	[Address(RVA = "0x19EEE80", Offset = "0x19EAE80", Length = "0x14")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000F15")]
	[Address(RVA = "0x19EEE94", Offset = "0x19EAE94", Length = "0x114")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F16")]
	[Address(RVA = "0x19EE9DC", Offset = "0x19EA9DC", Length = "0x190")]
	private void _0024slufuB(bool _1)
	{
	}

	[Token(Token = "0x6000F17")]
	[Address(RVA = "0x19EEFA8", Offset = "0x19EAFA8", Length = "0x94")]
	public MapVisibility()
	{
	}
}
