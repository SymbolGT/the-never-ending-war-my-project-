using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AA")]
public struct ModIdentifier
{
	[Token(Token = "0x170003B0")]
	[field: Token(Token = "0x4000A82")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String NamespaceId
	{
		[Token(Token = "0x60010AD")]
		[Address(RVA = "0x1B80AAC", Offset = "0x1B7CAAC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010AE")]
		[Address(RVA = "0x1B80AB4", Offset = "0x1B7CAB4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003B1")]
	[field: Token(Token = "0x4000A83")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ItemId
	{
		[Token(Token = "0x60010AF")]
		[Address(RVA = "0x1B80ABC", Offset = "0x1B7CABC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010B0")]
		[Address(RVA = "0x1B80AC4", Offset = "0x1B7CAC4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003B2")]
	[field: Token(Token = "0x4000A84")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ArtifactId
	{
		[Token(Token = "0x60010B1")]
		[Address(RVA = "0x1B80ACC", Offset = "0x1B7CACC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010B2")]
		[Address(RVA = "0x1B80AD4", Offset = "0x1B7CAD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003B3")]
	[field: Token(Token = "0x4000A85")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Title
	{
		[Token(Token = "0x60010B3")]
		[Address(RVA = "0x1B80ADC", Offset = "0x1B7CADC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010B4")]
		[Address(RVA = "0x1B80AE4", Offset = "0x1B7CAE4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003B4")]
	[field: Token(Token = "0x4000A86")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String Version
	{
		[Token(Token = "0x60010B5")]
		[Address(RVA = "0x1B80AEC", Offset = "0x1B7CAEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010B6")]
		[Address(RVA = "0x1B80AF4", Offset = "0x1B7CAF4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
