using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B3")]
public struct AndroidCredentials
{
	[Token(Token = "0x170007EE")]
	[field: Token(Token = "0x4001573")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Id
	{
		[Token(Token = "0x6002021")]
		[Address(RVA = "0x1BC2538", Offset = "0x1BBE538", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002022")]
		[Address(RVA = "0x1BC2540", Offset = "0x1BBE540", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007EF")]
	[field: Token(Token = "0x4001574")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Token
	{
		[Token(Token = "0x6002023")]
		[Address(RVA = "0x1BC2548", Offset = "0x1BBE548", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002024")]
		[Address(RVA = "0x1BC2550", Offset = "0x1BBE550", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007F0")]
	[field: Token(Token = "0x4001575")]
	[field: FieldOffset(Offset = "0x10")]
	public LoginCredentialType Type
	{
		[Token(Token = "0x6002025")]
		[Address(RVA = "0x1BC2558", Offset = "0x1BBE558", Length = "0x8")]
		get;
		[Token(Token = "0x6002026")]
		[Address(RVA = "0x1BC2560", Offset = "0x1BBE560", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007F1")]
	[field: Token(Token = "0x4001576")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe AndroidCredentialsSystemAuthCredentialsOptions? SystemAuthCredentialsOptions
	{
		[Token(Token = "0x6002027")]
		[Address(RVA = "0x1BC2568", Offset = "0x1BBE568", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002028")]
		[Address(RVA = "0x1BC2574", Offset = "0x1BBE574", Length = "0x14")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			IntPtr intPtr = default;
			obj = (nint)intPtr;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007F2")]
	[field: Token(Token = "0x4001577")]
	[field: FieldOffset(Offset = "0x28")]
	public ExternalCredentialType ExternalType
	{
		[Token(Token = "0x6002029")]
		[Address(RVA = "0x1BC2588", Offset = "0x1BBE588", Length = "0x8")]
		get;
		[Token(Token = "0x600202A")]
		[Address(RVA = "0x1BC2590", Offset = "0x1BBE590", Length = "0x8")]
		set;
	}
}
