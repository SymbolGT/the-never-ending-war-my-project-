using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F7")]
public struct BeginSessionOptions
{
	[Token(Token = "0x1700070E")]
	[field: Token(Token = "0x40012A8")]
	[field: FieldOffset(Offset = "0x0")]
	public uint RegisterTimeoutSeconds
	{
		[Token(Token = "0x6001D32")]
		[Address(RVA = "0x1BB9194", Offset = "0x1BB5194", Length = "0x8")]
		get;
		[Token(Token = "0x6001D33")]
		[Address(RVA = "0x1BB919C", Offset = "0x1BB519C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700070F")]
	[field: Token(Token = "0x40012A9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ServerName
	{
		[Token(Token = "0x6001D34")]
		[Address(RVA = "0x1BB91A4", Offset = "0x1BB51A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D35")]
		[Address(RVA = "0x1BB91AC", Offset = "0x1BB51AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000710")]
	[field: Token(Token = "0x40012AA")]
	[field: FieldOffset(Offset = "0x10")]
	public bool EnableGameplayData
	{
		[Token(Token = "0x6001D36")]
		[Address(RVA = "0x1BB91B4", Offset = "0x1BB51B4", Length = "0x8")]
		get;
		[Token(Token = "0x6001D37")]
		[Address(RVA = "0x1BB91BC", Offset = "0x1BB51BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000711")]
	[field: Token(Token = "0x40012AB")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001D38")]
		[Address(RVA = "0x1BB91C4", Offset = "0x1BB51C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D39")]
		[Address(RVA = "0x1BB91CC", Offset = "0x1BB51CC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
