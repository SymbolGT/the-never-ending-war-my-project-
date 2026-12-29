using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000188")]
public struct SessionDetailsSettings
{
	[Token(Token = "0x1700015C")]
	[field: Token(Token = "0x40004F3")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String BucketId
	{
		[Token(Token = "0x600084A")]
		[Address(RVA = "0x1B5BD38", Offset = "0x1B57D38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600084B")]
		[Address(RVA = "0x1B5BD40", Offset = "0x1B57D40", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700015D")]
	[field: Token(Token = "0x40004F4")]
	[field: FieldOffset(Offset = "0x8")]
	public uint NumPublicConnections
	{
		[Token(Token = "0x600084C")]
		[Address(RVA = "0x1B5BD48", Offset = "0x1B57D48", Length = "0x8")]
		get;
		[Token(Token = "0x600084D")]
		[Address(RVA = "0x1B5BD50", Offset = "0x1B57D50", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700015E")]
	[field: Token(Token = "0x40004F5")]
	[field: FieldOffset(Offset = "0xC")]
	public bool AllowJoinInProgress
	{
		[Token(Token = "0x600084E")]
		[Address(RVA = "0x1B5BD58", Offset = "0x1B57D58", Length = "0x8")]
		get;
		[Token(Token = "0x600084F")]
		[Address(RVA = "0x1B5BD60", Offset = "0x1B57D60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700015F")]
	[field: Token(Token = "0x40004F6")]
	[field: FieldOffset(Offset = "0x10")]
	public OnlineSessionPermissionLevel PermissionLevel
	{
		[Token(Token = "0x6000850")]
		[Address(RVA = "0x1B5BD68", Offset = "0x1B57D68", Length = "0x8")]
		get;
		[Token(Token = "0x6000851")]
		[Address(RVA = "0x1B5BD70", Offset = "0x1B57D70", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000160")]
	[field: Token(Token = "0x40004F7")]
	[field: FieldOffset(Offset = "0x14")]
	public bool InvitesAllowed
	{
		[Token(Token = "0x6000852")]
		[Address(RVA = "0x1B5BD78", Offset = "0x1B57D78", Length = "0x8")]
		get;
		[Token(Token = "0x6000853")]
		[Address(RVA = "0x1B5BD80", Offset = "0x1B57D80", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000161")]
	[field: Token(Token = "0x40004F8")]
	[field: FieldOffset(Offset = "0x15")]
	public bool SanctionsEnabled
	{
		[Token(Token = "0x6000854")]
		[Address(RVA = "0x1B5BD88", Offset = "0x1B57D88", Length = "0x8")]
		get;
		[Token(Token = "0x6000855")]
		[Address(RVA = "0x1B5BD90", Offset = "0x1B57D90", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000162")]
	[field: Token(Token = "0x40004F9")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe uint[] AllowedPlatformIds
	{
		[Token(Token = "0x6000856")]
		[Address(RVA = "0x1B5BD98", Offset = "0x1B57D98", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000857")]
		[Address(RVA = "0x1B5BDA0", Offset = "0x1B57DA0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
