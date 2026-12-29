using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011A")]
public struct CreateSessionModificationOptions
{
	[Token(Token = "0x170000FE")]
	[field: Token(Token = "0x4000434")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x60006CF")]
		[Address(RVA = "0x1B55580", Offset = "0x1B51580", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0x1B55588", Offset = "0x1B51588", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000FF")]
	[field: Token(Token = "0x4000435")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String BucketId
	{
		[Token(Token = "0x60006D1")]
		[Address(RVA = "0x1B55590", Offset = "0x1B51590", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006D2")]
		[Address(RVA = "0x1B55598", Offset = "0x1B51598", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000100")]
	[field: Token(Token = "0x4000436")]
	[field: FieldOffset(Offset = "0x10")]
	public uint MaxPlayers
	{
		[Token(Token = "0x60006D3")]
		[Address(RVA = "0x1B555A0", Offset = "0x1B515A0", Length = "0x8")]
		get;
		[Token(Token = "0x60006D4")]
		[Address(RVA = "0x1B555A8", Offset = "0x1B515A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000101")]
	[field: Token(Token = "0x4000437")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60006D5")]
		[Address(RVA = "0x1B555B0", Offset = "0x1B515B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006D6")]
		[Address(RVA = "0x1B555B8", Offset = "0x1B515B8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000102")]
	[field: Token(Token = "0x4000438")]
	[field: FieldOffset(Offset = "0x20")]
	public bool PresenceEnabled
	{
		[Token(Token = "0x60006D7")]
		[Address(RVA = "0x1B555C0", Offset = "0x1B515C0", Length = "0x8")]
		get;
		[Token(Token = "0x60006D8")]
		[Address(RVA = "0x1B555C8", Offset = "0x1B515C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000103")]
	[field: Token(Token = "0x4000439")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String SessionId
	{
		[Token(Token = "0x60006D9")]
		[Address(RVA = "0x1B555D0", Offset = "0x1B515D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006DA")]
		[Address(RVA = "0x1B555D8", Offset = "0x1B515D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000104")]
	[field: Token(Token = "0x400043A")]
	[field: FieldOffset(Offset = "0x30")]
	public bool SanctionsEnabled
	{
		[Token(Token = "0x60006DB")]
		[Address(RVA = "0x1B555E0", Offset = "0x1B515E0", Length = "0x8")]
		get;
		[Token(Token = "0x60006DC")]
		[Address(RVA = "0x1B555E8", Offset = "0x1B515E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000105")]
	[field: Token(Token = "0x400043B")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe uint[] AllowedPlatformIds
	{
		[Token(Token = "0x60006DD")]
		[Address(RVA = "0x1B555F0", Offset = "0x1B515F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006DE")]
		[Address(RVA = "0x1B555F8", Offset = "0x1B515F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
