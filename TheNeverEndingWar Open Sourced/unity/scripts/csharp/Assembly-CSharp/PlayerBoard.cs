using System;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x20000AC")]
public class PlayerBoard : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000AD")]
	public class Row
	{
		[Token(Token = "0x40005EC")]
		[FieldOffset(Offset = "0x10")]
		public GameObject root;

		[Token(Token = "0x40005ED")]
		[FieldOffset(Offset = "0x18")]
		public TextMeshPro nameText;

		[Token(Token = "0x40005EE")]
		[FieldOffset(Offset = "0x20")]
		public TextMeshPro valueText;

		[Token(Token = "0x40005EF")]
		[FieldOffset(Offset = "0x28")]
		public Transform track;

		[Token(Token = "0x40005F0")]
		[FieldOffset(Offset = "0x30")]
		public Transform knob;

		[Token(Token = "0x6000481")]
		[Address(RVA = "0x1AAC470", Offset = "0x1AA8470", Length = "0x8")]
		public Row()
		{
		}
	}

	[Token(Token = "0x40005DD")]
	[FieldOffset(Offset = "0x20")]
	public PlayerNetwork network;

	[Token(Token = "0x40005DE")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshPro header;

	[Token(Token = "0x40005DF")]
	[FieldOffset(Offset = "0x30")]
	public Row[] rows;

	[Token(Token = "0x40005E0")]
	[FieldOffset(Offset = "0x38")]
	public Transform[] pressers;

	[Token(Token = "0x40005E1")]
	[FieldOffset(Offset = "0x40")]
	public float trackLength;

	[Token(Token = "0x40005E2")]
	[FieldOffset(Offset = "0x44")]
	public float pressHeight;

	[Token(Token = "0x40005E3")]
	[FieldOffset(Offset = "0x48")]
	public float pressDepth;

	[Token(Token = "0x40005E4")]
	[FieldOffset(Offset = "0x4C")]
	public float maxVolume;

	[Token(Token = "0x40005E5")]
	[FieldOffset(Offset = "0x50")]
	public float hapticStrength;

	[Token(Token = "0x40005E6")]
	[FieldOffset(Offset = "0x58")]
	private int[] _0024qSVYzK;

	[Token(Token = "0x40005E7")]
	[FieldOffset(Offset = "0x60")]
	private bool[] _0024jhxczs;

	[Token(Token = "0x40005E8")]
	[FieldOffset(Offset = "0x68")]
	private int _0024FDmAeL;

	[Token(Token = "0x40005E9")]
	[FieldOffset(Offset = "0x6C")]
	private int _0024JbJehw;

	[Token(Token = "0x40005EA")]
	[FieldOffset(Offset = "0x70")]
	private int _0024HIItED;

	[Token(Token = "0x40005EB")]
	[FieldOffset(Offset = "0x74")]
	private bool _0024caVwFT;

	[Token(Token = "0x600047B")]
	[Address(RVA = "0x1AAB380", Offset = "0x1AA7380", Length = "0x260")]
	private void Start()
	{
	}

	[Token(Token = "0x600047C")]
	[Address(RVA = "0x1AAB5E0", Offset = "0x1AA75E0", Length = "0xA08")]
	private void Update()
	{
	}

	[Token(Token = "0x600047D")]
	[Address(RVA = "0x1AABFE8", Offset = "0x1AA7FE8", Length = "0x1F4")]
	private int _0024MMSHLM()
	{
		return 0;
	}

	[Token(Token = "0x600047E")]
	[Address(RVA = "0x1AAC238", Offset = "0x1AA8238", Length = "0x164")]
	private int _0024fnshYb(Transform _1)
	{
		return 0;
	}

	[Token(Token = "0x600047F")]
	[Address(RVA = "0x1AAC1DC", Offset = "0x1AA81DC", Length = "0x5C")]
	private void _0024kzXMNz(int _1)
	{
	}

	[Token(Token = "0x6000480")]
	[Address(RVA = "0x1AAC448", Offset = "0x1AA8448", Length = "0x28")]
	public PlayerBoard()
	{
	}
}
