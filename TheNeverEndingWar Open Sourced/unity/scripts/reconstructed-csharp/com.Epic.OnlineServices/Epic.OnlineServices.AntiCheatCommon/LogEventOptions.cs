using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000723")]
public struct LogEventOptions
{
	[Token(Token = "0x17000729")]
	[field: Token(Token = "0x400135E")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001D93")]
		[Address(RVA = "0x1BBA094", Offset = "0x1BB6094", Length = "0x8")]
		get;
		[Token(Token = "0x6001D94")]
		[Address(RVA = "0x1BBA09C", Offset = "0x1BB609C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700072A")]
	[field: Token(Token = "0x400135F")]
	[field: FieldOffset(Offset = "0x8")]
	public uint EventId
	{
		[Token(Token = "0x6001D95")]
		[Address(RVA = "0x1BBA0A4", Offset = "0x1BB60A4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D96")]
		[Address(RVA = "0x1BBA0AC", Offset = "0x1BB60AC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700072B")]
	[field: Token(Token = "0x4001360")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe LogEventParamPair[] Params
	{
		[Token(Token = "0x6001D97")]
		[Address(RVA = "0x1BBA0B4", Offset = "0x1BB60B4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D98")]
		[Address(RVA = "0x1BBA0BC", Offset = "0x1BB60BC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
