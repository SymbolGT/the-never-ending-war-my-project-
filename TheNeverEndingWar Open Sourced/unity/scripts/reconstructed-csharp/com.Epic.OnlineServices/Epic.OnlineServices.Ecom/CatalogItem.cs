using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200059E")]
public struct CatalogItem
{
	[Token(Token = "0x17000594")]
	[field: Token(Token = "0x4000F29")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String CatalogNamespace
	{
		[Token(Token = "0x60017D6")]
		[Address(RVA = "0x1BA08CC", Offset = "0x1B9C8CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017D7")]
		[Address(RVA = "0x1BA08D4", Offset = "0x1B9C8D4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000595")]
	[field: Token(Token = "0x4000F2A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Id
	{
		[Token(Token = "0x60017D8")]
		[Address(RVA = "0x1BA08DC", Offset = "0x1B9C8DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017D9")]
		[Address(RVA = "0x1BA08E4", Offset = "0x1B9C8E4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000596")]
	[field: Token(Token = "0x4000F2B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String EntitlementName
	{
		[Token(Token = "0x60017DA")]
		[Address(RVA = "0x1BA08EC", Offset = "0x1B9C8EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017DB")]
		[Address(RVA = "0x1BA08F4", Offset = "0x1B9C8F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000597")]
	[field: Token(Token = "0x4000F2C")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String TitleText
	{
		[Token(Token = "0x60017DC")]
		[Address(RVA = "0x1BA08FC", Offset = "0x1B9C8FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017DD")]
		[Address(RVA = "0x1BA0904", Offset = "0x1B9C904", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000598")]
	[field: Token(Token = "0x4000F2D")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String DescriptionText
	{
		[Token(Token = "0x60017DE")]
		[Address(RVA = "0x1BA090C", Offset = "0x1B9C90C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017DF")]
		[Address(RVA = "0x1BA0914", Offset = "0x1B9C914", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000599")]
	[field: Token(Token = "0x4000F2E")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String LongDescriptionText
	{
		[Token(Token = "0x60017E0")]
		[Address(RVA = "0x1BA091C", Offset = "0x1B9C91C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017E1")]
		[Address(RVA = "0x1BA0924", Offset = "0x1B9C924", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700059A")]
	[field: Token(Token = "0x4000F2F")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String TechnicalDetailsText
	{
		[Token(Token = "0x60017E2")]
		[Address(RVA = "0x1BA092C", Offset = "0x1B9C92C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017E3")]
		[Address(RVA = "0x1BA0934", Offset = "0x1B9C934", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700059B")]
	[field: Token(Token = "0x4000F30")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String DeveloperText
	{
		[Token(Token = "0x60017E4")]
		[Address(RVA = "0x1BA093C", Offset = "0x1B9C93C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017E5")]
		[Address(RVA = "0x1BA0944", Offset = "0x1B9C944", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700059C")]
	[field: Token(Token = "0x4000F31")]
	[field: FieldOffset(Offset = "0x40")]
	public EcomItemType ItemType
	{
		[Token(Token = "0x60017E6")]
		[Address(RVA = "0x1BA094C", Offset = "0x1B9C94C", Length = "0x8")]
		get;
		[Token(Token = "0x60017E7")]
		[Address(RVA = "0x1BA0954", Offset = "0x1B9C954", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700059D")]
	[field: Token(Token = "0x4000F32")]
	[field: FieldOffset(Offset = "0x48")]
	public long EntitlementEndTimestamp
	{
		[Token(Token = "0x60017E8")]
		[Address(RVA = "0x1BA095C", Offset = "0x1B9C95C", Length = "0x8")]
		get;
		[Token(Token = "0x60017E9")]
		[Address(RVA = "0x1BA0964", Offset = "0x1B9C964", Length = "0x8")]
		set;
	}
}
