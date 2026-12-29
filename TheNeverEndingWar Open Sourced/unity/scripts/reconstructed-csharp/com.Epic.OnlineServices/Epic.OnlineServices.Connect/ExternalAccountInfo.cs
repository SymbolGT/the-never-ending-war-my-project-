using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069B")]
public struct ExternalAccountInfo
{
	[Token(Token = "0x170006B2")]
	[field: Token(Token = "0x40011ED")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId ProductUserId
	{
		[Token(Token = "0x6001BC0")]
		[Address(RVA = "0x1BB1744", Offset = "0x1BAD744", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BC1")]
		[Address(RVA = "0x1BB174C", Offset = "0x1BAD74C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006B3")]
	[field: Token(Token = "0x40011EE")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x6001BC2")]
		[Address(RVA = "0x1BB1754", Offset = "0x1BAD754", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BC3")]
		[Address(RVA = "0x1BB175C", Offset = "0x1BAD75C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006B4")]
	[field: Token(Token = "0x40011EF")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String AccountId
	{
		[Token(Token = "0x6001BC4")]
		[Address(RVA = "0x1BB1764", Offset = "0x1BAD764", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BC5")]
		[Address(RVA = "0x1BB176C", Offset = "0x1BAD76C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006B5")]
	[field: Token(Token = "0x40011F0")]
	[field: FieldOffset(Offset = "0x18")]
	public ExternalAccountType AccountIdType
	{
		[Token(Token = "0x6001BC6")]
		[Address(RVA = "0x1BB1774", Offset = "0x1BAD774", Length = "0x8")]
		get;
		[Token(Token = "0x6001BC7")]
		[Address(RVA = "0x1BB177C", Offset = "0x1BAD77C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006B6")]
	[field: Token(Token = "0x40011F1")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe DateTimeOffset? LastLoginTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BC8")]
		[Address(RVA = "0x1BB1784", Offset = "0x1BAD784", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Connect.ExternalAccountInfo)+30]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BC9")]
		[Address(RVA = "0x1BB1798", Offset = "0x1BAD798", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}
}
