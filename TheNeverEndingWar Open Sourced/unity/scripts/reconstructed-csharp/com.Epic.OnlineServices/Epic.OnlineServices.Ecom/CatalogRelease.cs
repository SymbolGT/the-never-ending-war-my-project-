using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A2")]
public struct CatalogRelease
{
	[Token(Token = "0x170005B3")]
	[field: Token(Token = "0x4000F69")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String[] CompatibleAppIds
	{
		[Token(Token = "0x6001816")]
		[Address(RVA = "0x1BA0E44", Offset = "0x1B9CE44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001817")]
		[Address(RVA = "0x1BA0E4C", Offset = "0x1B9CE4C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005B4")]
	[field: Token(Token = "0x4000F6A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] CompatiblePlatforms
	{
		[Token(Token = "0x6001818")]
		[Address(RVA = "0x1BA0E54", Offset = "0x1B9CE54", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001819")]
		[Address(RVA = "0x1BA0E5C", Offset = "0x1B9CE5C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005B5")]
	[field: Token(Token = "0x4000F6B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ReleaseNote
	{
		[Token(Token = "0x600181A")]
		[Address(RVA = "0x1BA0E64", Offset = "0x1B9CE64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600181B")]
		[Address(RVA = "0x1BA0E6C", Offset = "0x1B9CE6C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
