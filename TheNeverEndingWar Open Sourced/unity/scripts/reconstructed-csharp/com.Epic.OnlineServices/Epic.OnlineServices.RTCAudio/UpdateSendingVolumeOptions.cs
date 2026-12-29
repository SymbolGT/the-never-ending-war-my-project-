using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x20002A4")]
public struct UpdateSendingVolumeOptions
{
	[Token(Token = "0x1700028B")]
	[field: Token(Token = "0x40007DD")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000CA2")]
		[Address(RVA = "0x1B6F5F4", Offset = "0x1B6B5F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CA3")]
		[Address(RVA = "0x1B6F5FC", Offset = "0x1B6B5FC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700028C")]
	[field: Token(Token = "0x40007DE")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x1B6F604", Offset = "0x1B6B604", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CA5")]
		[Address(RVA = "0x1B6F60C", Offset = "0x1B6B60C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700028D")]
	[field: Token(Token = "0x40007DF")]
	[field: FieldOffset(Offset = "0x10")]
	public float Volume
	{
		[Token(Token = "0x6000CA6")]
		[Address(RVA = "0x1B6F614", Offset = "0x1B6B614", Length = "0x8")]
		get;
		[Token(Token = "0x6000CA7")]
		[Address(RVA = "0x1B6F61C", Offset = "0x1B6B61C", Length = "0x8")]
		set;
	}
}
