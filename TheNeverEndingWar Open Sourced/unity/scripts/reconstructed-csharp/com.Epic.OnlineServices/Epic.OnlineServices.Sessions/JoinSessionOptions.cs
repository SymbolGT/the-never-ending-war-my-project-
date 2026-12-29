using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000132")]
public struct JoinSessionOptions
{
	[Token(Token = "0x1700011C")]
	[field: Token(Token = "0x4000471")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x6000723")]
		[Address(RVA = "0x1B56098", Offset = "0x1B52098", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000724")]
		[Address(RVA = "0x1B560A0", Offset = "0x1B520A0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700011D")]
	[field: Token(Token = "0x4000472")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SessionDetails SessionHandle
	{
		[Token(Token = "0x6000725")]
		[Address(RVA = "0x1B560A8", Offset = "0x1B520A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000726")]
		[Address(RVA = "0x1B560B0", Offset = "0x1B520B0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700011E")]
	[field: Token(Token = "0x4000473")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000727")]
		[Address(RVA = "0x1B560B8", Offset = "0x1B520B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000728")]
		[Address(RVA = "0x1B560C0", Offset = "0x1B520C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700011F")]
	[field: Token(Token = "0x4000474")]
	[field: FieldOffset(Offset = "0x18")]
	public bool PresenceEnabled
	{
		[Token(Token = "0x6000729")]
		[Address(RVA = "0x1B560C8", Offset = "0x1B520C8", Length = "0x8")]
		get;
		[Token(Token = "0x600072A")]
		[Address(RVA = "0x1B560D0", Offset = "0x1B520D0", Length = "0x8")]
		set;
	}
}
