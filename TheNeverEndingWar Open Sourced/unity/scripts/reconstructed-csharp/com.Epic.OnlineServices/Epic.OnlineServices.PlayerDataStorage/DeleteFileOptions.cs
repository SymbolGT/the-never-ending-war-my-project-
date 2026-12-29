using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035D")]
public struct DeleteFileOptions
{
	[Token(Token = "0x17000354")]
	[field: Token(Token = "0x40009B9")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F6A")]
		[Address(RVA = "0x1B7B024", Offset = "0x1B77024", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F6B")]
		[Address(RVA = "0x1B7B02C", Offset = "0x1B7702C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000355")]
	[field: Token(Token = "0x40009BA")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6000F6C")]
		[Address(RVA = "0x1B7B034", Offset = "0x1B77034", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F6D")]
		[Address(RVA = "0x1B7B03C", Offset = "0x1B7703C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
