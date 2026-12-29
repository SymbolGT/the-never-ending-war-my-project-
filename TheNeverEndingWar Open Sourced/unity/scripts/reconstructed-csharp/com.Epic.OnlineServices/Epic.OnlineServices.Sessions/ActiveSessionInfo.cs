using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000100")]
public struct ActiveSessionInfo
{
	[Token(Token = "0x170000EF")]
	[field: Token(Token = "0x400040A")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x6000692")]
		[Address(RVA = "0x1B548E4", Offset = "0x1B508E4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000693")]
		[Address(RVA = "0x1B548EC", Offset = "0x1B508EC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000F0")]
	[field: Token(Token = "0x400040B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000694")]
		[Address(RVA = "0x1B548F4", Offset = "0x1B508F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x1B548FC", Offset = "0x1B508FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000F1")]
	[field: Token(Token = "0x400040C")]
	[field: FieldOffset(Offset = "0x10")]
	public OnlineSessionState State
	{
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x1B54904", Offset = "0x1B50904", Length = "0x8")]
		get;
		[Token(Token = "0x6000697")]
		[Address(RVA = "0x1B5490C", Offset = "0x1B5090C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000F2")]
	public unsafe SessionDetailsInfo? SessionDetails
	{
		[CompilerGenerated]
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x1B54914", Offset = "0x1B50914", Length = "0x10")]
		readonly get
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			// not recovered: Method not found @3AE3D60
			SessionDetailsInfo? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000699")]
		[Address(RVA = "0x1B54924", Offset = "0x1B50924", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			// not recovered: Method not found @3AE3E70
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Method not found @1833880
		}
	}
}
