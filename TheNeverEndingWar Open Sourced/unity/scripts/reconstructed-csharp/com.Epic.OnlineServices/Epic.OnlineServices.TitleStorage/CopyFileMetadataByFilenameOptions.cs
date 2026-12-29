using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B1")]
public struct CopyFileMetadataByFilenameOptions
{
	[Token(Token = "0x17000099")]
	[field: Token(Token = "0x4000342")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x1B4F764", Offset = "0x1B4B764", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600055B")]
		[Address(RVA = "0x1B4F76C", Offset = "0x1B4B76C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700009A")]
	[field: Token(Token = "0x4000343")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x600055C")]
		[Address(RVA = "0x1B4F774", Offset = "0x1B4B774", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600055D")]
		[Address(RVA = "0x1B4F77C", Offset = "0x1B4B77C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
