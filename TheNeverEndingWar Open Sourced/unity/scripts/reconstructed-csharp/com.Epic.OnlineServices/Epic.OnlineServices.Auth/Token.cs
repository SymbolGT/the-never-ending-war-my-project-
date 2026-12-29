using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000802")]
public struct Token
{
	[Token(Token = "0x17000839")]
	[field: Token(Token = "0x400162E")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String App
	{
		[Token(Token = "0x6002141")]
		[Address(RVA = "0x1BC7B9C", Offset = "0x1BC3B9C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002142")]
		[Address(RVA = "0x1BC7BA4", Offset = "0x1BC3BA4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700083A")]
	[field: Token(Token = "0x400162F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ClientId
	{
		[Token(Token = "0x6002143")]
		[Address(RVA = "0x1BC7BAC", Offset = "0x1BC3BAC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002144")]
		[Address(RVA = "0x1BC7BB4", Offset = "0x1BC3BB4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700083B")]
	[field: Token(Token = "0x4001630")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId AccountId
	{
		[Token(Token = "0x6002145")]
		[Address(RVA = "0x1BC7BBC", Offset = "0x1BC3BBC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002146")]
		[Address(RVA = "0x1BC7BC4", Offset = "0x1BC3BC4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700083C")]
	[field: Token(Token = "0x4001631")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String AccessToken
	{
		[Token(Token = "0x6002147")]
		[Address(RVA = "0x1BC7BCC", Offset = "0x1BC3BCC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002148")]
		[Address(RVA = "0x1BC7BD4", Offset = "0x1BC3BD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700083D")]
	[field: Token(Token = "0x4001632")]
	[field: FieldOffset(Offset = "0x20")]
	public double ExpiresIn
	{
		[Token(Token = "0x6002149")]
		[Address(RVA = "0x1BC7BDC", Offset = "0x1BC3BDC", Length = "0x8")]
		get;
		[Token(Token = "0x600214A")]
		[Address(RVA = "0x1BC7BE4", Offset = "0x1BC3BE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700083E")]
	[field: Token(Token = "0x4001633")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String ExpiresAt
	{
		[Token(Token = "0x600214B")]
		[Address(RVA = "0x1BC7BEC", Offset = "0x1BC3BEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600214C")]
		[Address(RVA = "0x1BC7BF4", Offset = "0x1BC3BF4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700083F")]
	[field: Token(Token = "0x4001634")]
	[field: FieldOffset(Offset = "0x30")]
	public AuthTokenType AuthType
	{
		[Token(Token = "0x600214D")]
		[Address(RVA = "0x1BC7BFC", Offset = "0x1BC3BFC", Length = "0x8")]
		get;
		[Token(Token = "0x600214E")]
		[Address(RVA = "0x1BC7C04", Offset = "0x1BC3C04", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000840")]
	[field: Token(Token = "0x4001635")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String RefreshToken
	{
		[Token(Token = "0x600214F")]
		[Address(RVA = "0x1BC7C0C", Offset = "0x1BC3C0C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002150")]
		[Address(RVA = "0x1BC7C14", Offset = "0x1BC3C14", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000841")]
	[field: Token(Token = "0x4001636")]
	[field: FieldOffset(Offset = "0x40")]
	public double RefreshExpiresIn
	{
		[Token(Token = "0x6002151")]
		[Address(RVA = "0x1BC7C1C", Offset = "0x1BC3C1C", Length = "0x8")]
		get;
		[Token(Token = "0x6002152")]
		[Address(RVA = "0x1BC7C24", Offset = "0x1BC3C24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000842")]
	[field: Token(Token = "0x4001637")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe Utf8String RefreshExpiresAt
	{
		[Token(Token = "0x6002153")]
		[Address(RVA = "0x1BC7C2C", Offset = "0x1BC3C2C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002154")]
		[Address(RVA = "0x1BC7C34", Offset = "0x1BC3C34", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
