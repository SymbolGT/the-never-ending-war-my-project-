using System;
using Cpp2ILInjected;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[Token(Token = "0x200022B")]
public class WindAmbience : MonoBehaviour
{
	[Token(Token = "0x4001752")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip ambienceClip;

	[Range(0f, 1f)]
	[Token(Token = "0x4001753")]
	[FieldOffset(Offset = "0x28")]
	public float volume;

	[Range(0f, 1f)]
	[Token(Token = "0x4001754")]
	[FieldOffset(Offset = "0x2C")]
	public float gustVolumeSwell;

	[Token(Token = "0x4001755")]
	[FieldOffset(Offset = "0x30")]
	public float gustSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x4001756")]
	[FieldOffset(Offset = "0x34")]
	public float gustAmount;

	[Token(Token = "0x4001757")]
	[FieldOffset(Offset = "0x38")]
	public float grassGustBoost;

	[HideInInspector]
	[Token(Token = "0x4001758")]
	[FieldOffset(Offset = "0x3C")]
	public float zoneVolume;

	[Token(Token = "0x4001759")]
	[FieldOffset(Offset = "0x40")]
	public float quietFadeTime;

	[Token(Token = "0x400175A")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024MpPALT;

	[Token(Token = "0x400175B")]
	[FieldOffset(Offset = "0x50")]
	private float _0024LyDLoO;

	[Token(Token = "0x400175C")]
	[FieldOffset(Offset = "0x58")]
	private System.Random _0024ipxkUj;

	[Token(Token = "0x400175D")]
	[FieldOffset(Offset = "0x60")]
	private float _0024yMzcML;

	[Token(Token = "0x400175E")]
	[FieldOffset(Offset = "0x64")]
	private float _0024VdServ;

	[Token(Token = "0x400175F")]
	[FieldOffset(Offset = "0x68")]
	private float _0024RUFgve;

	[Token(Token = "0x600127E")]
	[Address(RVA = "0x1A62A08", Offset = "0x1A5EA08", Length = "0x130")]
	public void _0024yfyhXf()
	{
	}

	[Token(Token = "0x600127F")]
	[Address(RVA = "0x1A62B38", Offset = "0x1A5EB38", Length = "0xF4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001280")]
	[Address(RVA = "0x1A62C2C", Offset = "0x1A5EC2C", Length = "0xF8")]
	private void Start()
	{
	}

	[Token(Token = "0x6001281")]
	[Address(RVA = "0x1A62D24", Offset = "0x1A5ED24", Length = "0x2EC")]
	private void Update()
	{
	}

	[Token(Token = "0x6001282")]
	[Address(RVA = "0x1A63010", Offset = "0x1A5F010", Length = "0x48")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001283")]
	[Address(RVA = "0x1A63058", Offset = "0x1A5F058", Length = "0x1B0")]
	private void OnAudioFilterRead(float[] _1, int _2)
	{
	}

	[Token(Token = "0x6001284")]
	[Address(RVA = "0x1A63208", Offset = "0x1A5F208", Length = "0x98")]
	public WindAmbience()
	{
	}
}
