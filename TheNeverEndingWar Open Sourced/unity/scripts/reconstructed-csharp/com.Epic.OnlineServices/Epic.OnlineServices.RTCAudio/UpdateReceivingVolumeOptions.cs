using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200029C")]
public struct UpdateReceivingVolumeOptions
{
	[Token(Token = "0x17000279")]
	[field: Token(Token = "0x40007BB")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C76")]
		[Address(RVA = "0x1B6F09C", Offset = "0x1B6B09C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C77")]
		[Address(RVA = "0x1B6F0A4", Offset = "0x1B6B0A4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700027A")]
	[field: Token(Token = "0x40007BC")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C78")]
		[Address(RVA = "0x1B6F0AC", Offset = "0x1B6B0AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C79")]
		[Address(RVA = "0x1B6F0B4", Offset = "0x1B6B0B4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700027B")]
	[field: Token(Token = "0x40007BD")]
	[field: FieldOffset(Offset = "0x10")]
	public float Volume
	{
		[Token(Token = "0x6000C7A")]
		[Address(RVA = "0x1B6F0BC", Offset = "0x1B6B0BC", Length = "0x8")]
		get;
		[Token(Token = "0x6000C7B")]
		[Address(RVA = "0x1B6F0C4", Offset = "0x1B6B0C4", Length = "0x8")]
		set;
	}
}
