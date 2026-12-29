using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000602")]
public struct QueryEntitlementsOptions
{
	[Token(Token = "0x17000614")]
	[field: Token(Token = "0x4001085")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600197A")]
		[Address(RVA = "0x1BA7A60", Offset = "0x1BA3A60", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600197B")]
		[Address(RVA = "0x1BA7A68", Offset = "0x1BA3A68", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000615")]
	[field: Token(Token = "0x4001086")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] EntitlementNames
	{
		[Token(Token = "0x600197C")]
		[Address(RVA = "0x1BA7A70", Offset = "0x1BA3A70", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600197D")]
		[Address(RVA = "0x1BA7A78", Offset = "0x1BA3A78", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000616")]
	[field: Token(Token = "0x4001087")]
	[field: FieldOffset(Offset = "0x10")]
	public bool IncludeRedeemed
	{
		[Token(Token = "0x600197E")]
		[Address(RVA = "0x1BA7A80", Offset = "0x1BA3A80", Length = "0x8")]
		get;
		[Token(Token = "0x600197F")]
		[Address(RVA = "0x1BA7A88", Offset = "0x1BA3A88", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000617")]
	[field: Token(Token = "0x4001088")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String OverrideCatalogNamespace
	{
		[Token(Token = "0x6001980")]
		[Address(RVA = "0x1BA7A90", Offset = "0x1BA3A90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001981")]
		[Address(RVA = "0x1BA7A98", Offset = "0x1BA3A98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
