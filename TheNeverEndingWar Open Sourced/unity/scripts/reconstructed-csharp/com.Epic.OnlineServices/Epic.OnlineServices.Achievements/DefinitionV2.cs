using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000823")]
public struct DefinitionV2
{
	[Token(Token = "0x1700086F")]
	[field: Token(Token = "0x40016BF")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x60021E0")]
		[Address(RVA = "0x1BCA688", Offset = "0x1BC6688", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021E1")]
		[Address(RVA = "0x1BCA690", Offset = "0x1BC6690", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000870")]
	[field: Token(Token = "0x40016C0")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String UnlockedDisplayName
	{
		[Token(Token = "0x60021E2")]
		[Address(RVA = "0x1BCA698", Offset = "0x1BC6698", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021E3")]
		[Address(RVA = "0x1BCA6A0", Offset = "0x1BC66A0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000871")]
	[field: Token(Token = "0x40016C1")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String UnlockedDescription
	{
		[Token(Token = "0x60021E4")]
		[Address(RVA = "0x1BCA6A8", Offset = "0x1BC66A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021E5")]
		[Address(RVA = "0x1BCA6B0", Offset = "0x1BC66B0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000872")]
	[field: Token(Token = "0x40016C2")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String LockedDisplayName
	{
		[Token(Token = "0x60021E6")]
		[Address(RVA = "0x1BCA6B8", Offset = "0x1BC66B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021E7")]
		[Address(RVA = "0x1BCA6C0", Offset = "0x1BC66C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000873")]
	[field: Token(Token = "0x40016C3")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String LockedDescription
	{
		[Token(Token = "0x60021E8")]
		[Address(RVA = "0x1BCA6C8", Offset = "0x1BC66C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021E9")]
		[Address(RVA = "0x1BCA6D0", Offset = "0x1BC66D0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000874")]
	[field: Token(Token = "0x40016C4")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String FlavorText
	{
		[Token(Token = "0x60021EA")]
		[Address(RVA = "0x1BCA6D8", Offset = "0x1BC66D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021EB")]
		[Address(RVA = "0x1BCA6E0", Offset = "0x1BC66E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000875")]
	[field: Token(Token = "0x40016C5")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String UnlockedIconURL
	{
		[Token(Token = "0x60021EC")]
		[Address(RVA = "0x1BCA6E8", Offset = "0x1BC66E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021ED")]
		[Address(RVA = "0x1BCA6F0", Offset = "0x1BC66F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000876")]
	[field: Token(Token = "0x40016C6")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String LockedIconURL
	{
		[Token(Token = "0x60021EE")]
		[Address(RVA = "0x1BCA6F8", Offset = "0x1BC66F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021EF")]
		[Address(RVA = "0x1BCA700", Offset = "0x1BC6700", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000877")]
	[field: Token(Token = "0x40016C7")]
	[field: FieldOffset(Offset = "0x40")]
	public bool IsHidden
	{
		[Token(Token = "0x60021F0")]
		[Address(RVA = "0x1BCA708", Offset = "0x1BC6708", Length = "0x8")]
		get;
		[Token(Token = "0x60021F1")]
		[Address(RVA = "0x1BCA710", Offset = "0x1BC6710", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000878")]
	[field: Token(Token = "0x40016C8")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe StatThresholds[] StatThresholds
	{
		[Token(Token = "0x60021F2")]
		[Address(RVA = "0x1BCA718", Offset = "0x1BC6718", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021F3")]
		[Address(RVA = "0x1BCA720", Offset = "0x1BC6720", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
