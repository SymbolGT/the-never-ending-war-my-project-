using System.Collections.Generic;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200004D")]
public class GaseousArray
{
	[Token(Token = "0x200004E")]
	public class Databomb
	{
		[Token(Token = "0x4000168")]
		[FieldOffset(Offset = "0x10")]
		private long[] data;

		[Token(Token = "0x6000247")]
		[Address(RVA = "0x1C215B8", Offset = "0x1C1D5B8", Length = "0xA0")]
		public Databomb()
		{
		}
	}

	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0x10")]
	private List<List<Databomb>> primaryContainer;

	[Token(Token = "0x6000244")]
	[Address(RVA = "0x1C21024", Offset = "0x1C1D024", Length = "0x88")]
	public GaseousArray()
	{
	}

	[Token(Token = "0x6000245")]
	[Address(RVA = "0x1C210AC", Offset = "0x1C1D0AC", Length = "0x50C")]
	public void grow(int goalGB)
	{
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1C21658", Offset = "0x1C1D658", Length = "0x1B0")]
	~GaseousArray()
	{
	}
}
