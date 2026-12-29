using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C8")]
public struct Credentials
{
	[Token(Token = "0x170007FC")]
	[field: Token(Token = "0x40015B1")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Id
	{
		[Token(Token = "0x6002063")]
		[Address(RVA = "0x1BC437C", Offset = "0x1BC037C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002064")]
		[Address(RVA = "0x1BC4384", Offset = "0x1BC0384", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007FD")]
	[field: Token(Token = "0x40015B2")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Token
	{
		[Token(Token = "0x6002065")]
		[Address(RVA = "0x1BC438C", Offset = "0x1BC038C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002066")]
		[Address(RVA = "0x1BC4394", Offset = "0x1BC0394", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007FE")]
	[field: Token(Token = "0x40015B3")]
	[field: FieldOffset(Offset = "0x10")]
	public LoginCredentialType Type
	{
		[Token(Token = "0x6002067")]
		[Address(RVA = "0x1BC439C", Offset = "0x1BC039C", Length = "0x8")]
		get;
		[Token(Token = "0x6002068")]
		[Address(RVA = "0x1BC43A4", Offset = "0x1BC03A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007FF")]
	[field: Token(Token = "0x40015B4")]
	[field: FieldOffset(Offset = "0x18")]
	public IntPtr SystemAuthCredentialsOptions
	{
		[Token(Token = "0x6002069")]
		[Address(RVA = "0x1BC43AC", Offset = "0x1BC03AC", Length = "0x8")]
		get;
		[Token(Token = "0x600206A")]
		[Address(RVA = "0x1BC43B4", Offset = "0x1BC03B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000800")]
	[field: Token(Token = "0x40015B5")]
	[field: FieldOffset(Offset = "0x20")]
	public ExternalCredentialType ExternalType
	{
		[Token(Token = "0x600206B")]
		[Address(RVA = "0x1BC43BC", Offset = "0x1BC03BC", Length = "0x8")]
		get;
		[Token(Token = "0x600206C")]
		[Address(RVA = "0x1BC43C4", Offset = "0x1BC03C4", Length = "0x8")]
		set;
	}
}
