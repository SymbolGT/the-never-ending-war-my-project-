using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000217")]
public struct AudioBuffer
{
	[Token(Token = "0x170001FD")]
	[field: Token(Token = "0x40006A0")]
	[field: FieldOffset(Offset = "0x0")]
	public short[] Frames
	{
		[Token(Token = "0x6000A85")]
		[Address(RVA = "0x1B65A78", Offset = "0x1B61A78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A86")]
		[Address(RVA = "0x1B65A80", Offset = "0x1B61A80", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001FE")]
	[field: Token(Token = "0x40006A1")]
	[field: FieldOffset(Offset = "0x8")]
	public uint SampleRate
	{
		[Token(Token = "0x6000A87")]
		[Address(RVA = "0x1B65A88", Offset = "0x1B61A88", Length = "0x8")]
		get;
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0x1B65A90", Offset = "0x1B61A90", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001FF")]
	[field: Token(Token = "0x40006A2")]
	[field: FieldOffset(Offset = "0xC")]
	public uint Channels
	{
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0x1B65A98", Offset = "0x1B61A98", Length = "0x8")]
		get;
		[Token(Token = "0x6000A8A")]
		[Address(RVA = "0x1B65AA0", Offset = "0x1B61AA0", Length = "0x8")]
		set;
	}
}
