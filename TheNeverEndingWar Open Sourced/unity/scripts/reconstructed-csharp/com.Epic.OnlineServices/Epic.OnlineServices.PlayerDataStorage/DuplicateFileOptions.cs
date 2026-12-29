using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000361")]
public struct DuplicateFileOptions
{
	[Token(Token = "0x1700035A")]
	[field: Token(Token = "0x40009C4")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F7A")]
		[Address(RVA = "0x1B7B268", Offset = "0x1B77268", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F7B")]
		[Address(RVA = "0x1B7B270", Offset = "0x1B77270", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700035B")]
	[field: Token(Token = "0x40009C5")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String SourceFilename
	{
		[Token(Token = "0x6000F7C")]
		[Address(RVA = "0x1B7B278", Offset = "0x1B77278", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F7D")]
		[Address(RVA = "0x1B7B280", Offset = "0x1B77280", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700035C")]
	[field: Token(Token = "0x40009C6")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DestinationFilename
	{
		[Token(Token = "0x6000F7E")]
		[Address(RVA = "0x1B7B288", Offset = "0x1B77288", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F7F")]
		[Address(RVA = "0x1B7B290", Offset = "0x1B77290", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
