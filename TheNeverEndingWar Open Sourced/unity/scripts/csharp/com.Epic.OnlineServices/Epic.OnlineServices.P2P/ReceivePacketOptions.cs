using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[StructLayout((LayoutKind)0, Pack = 8)]
[Token(Token = "0x2000855")]
public struct ReceivePacketOptions
{
	[Token(Token = "0x4001758")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	internal byte[] m_RequestedChannel;

	[Token(Token = "0x170008AE")]
	[field: Token(Token = "0x4001759")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022BF")]
		[Address(RVA = "0x1BCF0C0", Offset = "0x1BCB0C0", Length = "0x8")]
		get;
		[Token(Token = "0x60022C0")]
		[Address(RVA = "0x1BCF0C8", Offset = "0x1BCB0C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008AF")]
	[field: Token(Token = "0x400175A")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	public uint MaxDataSizeBytes
	{
		[Token(Token = "0x60022C1")]
		[Address(RVA = "0x1BCF0D0", Offset = "0x1BCB0D0", Length = "0x8")]
		get;
		[Token(Token = "0x60022C2")]
		[Address(RVA = "0x1BCF0D8", Offset = "0x1BCB0D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170008B0")]
	public byte? RequestedChannel
	{
		[Token(Token = "0x60022C3")]
		[Address(RVA = "0x1BCF0E0", Offset = "0x1BCB0E0", Length = "0x40")]
		get
		{
			return null;
		}
		[Token(Token = "0x60022C4")]
		[Address(RVA = "0x1BCF120", Offset = "0x1BCB120", Length = "0xD0")]
		set
		{
		}
	}
}
