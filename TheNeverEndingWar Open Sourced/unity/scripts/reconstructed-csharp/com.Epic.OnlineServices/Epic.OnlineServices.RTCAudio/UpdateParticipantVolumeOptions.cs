using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000294")]
public struct UpdateParticipantVolumeOptions
{
	[Token(Token = "0x17000264")]
	[field: Token(Token = "0x4000793")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C44")]
		[Address(RVA = "0x1B6EAA0", Offset = "0x1B6AAA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C45")]
		[Address(RVA = "0x1B6EAA8", Offset = "0x1B6AAA8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000265")]
	[field: Token(Token = "0x4000794")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C46")]
		[Address(RVA = "0x1B6EAB0", Offset = "0x1B6AAB0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C47")]
		[Address(RVA = "0x1B6EAB8", Offset = "0x1B6AAB8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000266")]
	[field: Token(Token = "0x4000795")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000C48")]
		[Address(RVA = "0x1B6EAC0", Offset = "0x1B6AAC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C49")]
		[Address(RVA = "0x1B6EAC8", Offset = "0x1B6AAC8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000267")]
	[field: Token(Token = "0x4000796")]
	[field: FieldOffset(Offset = "0x18")]
	public float Volume
	{
		[Token(Token = "0x6000C4A")]
		[Address(RVA = "0x1B6EAD0", Offset = "0x1B6AAD0", Length = "0x8")]
		get;
		[Token(Token = "0x6000C4B")]
		[Address(RVA = "0x1B6EAD8", Offset = "0x1B6AAD8", Length = "0x8")]
		set;
	}
}
