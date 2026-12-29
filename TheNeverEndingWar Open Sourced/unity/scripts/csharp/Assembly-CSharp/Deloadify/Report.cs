using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x200028D")]
public class Report
{
	[Token(Token = "0x4001909")]
	[FieldOffset(Offset = "0x10")]
	public int v;

	[Token(Token = "0x400190A")]
	[FieldOffset(Offset = "0x18")]
	public string code;

	[Token(Token = "0x400190B")]
	[FieldOffset(Offset = "0x20")]
	public bool scanned;

	[Token(Token = "0x400190C")]
	[FieldOffset(Offset = "0x21")]
	public bool traced;

	[Token(Token = "0x400190D")]
	[FieldOffset(Offset = "0x28")]
	public List<string> root;

	[Token(Token = "0x400190E")]
	[FieldOffset(Offset = "0x30")]
	public List<string> hooks;

	[Token(Token = "0x400190F")]
	[FieldOffset(Offset = "0x38")]
	public List<string> libs;

	[Token(Token = "0x4001910")]
	[FieldOffset(Offset = "0x40")]
	public List<string> exec;

	[Token(Token = "0x4001911")]
	[FieldOffset(Offset = "0x48")]
	public List<string> patched;

	[Token(Token = "0x4001912")]
	[FieldOffset(Offset = "0x50")]
	public List<string> memory;

	[Token(Token = "0x4001913")]
	[FieldOffset(Offset = "0x58")]
	public List<string> drill;

	[Token(Token = "0x4001914")]
	[FieldOffset(Offset = "0x60")]
	public List<string> rules;

	[Token(Token = "0x4001915")]
	[FieldOffset(Offset = "0x68")]
	public List<FileCheck> files;

	[Token(Token = "0x4001916")]
	[FieldOffset(Offset = "0x70")]
	public HeadsetInfo headset;

	[Token(Token = "0x4001917")]
	[FieldOffset(Offset = "0x78")]
	public string raw;

	[Token(Token = "0x60013CA")]
	[Address(RVA = "0x1A773C0", Offset = "0x1A733C0", Length = "0x278")]
	internal void Pack()
	{
	}

	[Token(Token = "0x60013CB")]
	[Address(RVA = "0x1A76EC8", Offset = "0x1A72EC8", Length = "0x4F8")]
	internal List<string> Lines()
	{
		return null;
	}

	[Token(Token = "0x60013CC")]
	[Address(RVA = "0x1A81208", Offset = "0x1A7D208", Length = "0x250")]
	public Report()
	{
	}
}
