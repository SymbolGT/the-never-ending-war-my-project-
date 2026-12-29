using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B9")]
public struct QueryJoinRoomTokenOptions
{
	[Token(Token = "0x170002A1")]
	[field: Token(Token = "0x4000806")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000CF2")]
		[Address(RVA = "0x1B70958", Offset = "0x1B6C958", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CF3")]
		[Address(RVA = "0x1B70960", Offset = "0x1B6C960", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002A2")]
	[field: Token(Token = "0x4000807")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000CF4")]
		[Address(RVA = "0x1B70968", Offset = "0x1B6C968", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CF5")]
		[Address(RVA = "0x1B70970", Offset = "0x1B6C970", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002A3")]
	[field: Token(Token = "0x4000808")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId[] TargetUserIds
	{
		[Token(Token = "0x6000CF6")]
		[Address(RVA = "0x1B70978", Offset = "0x1B6C978", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CF7")]
		[Address(RVA = "0x1B70980", Offset = "0x1B6C980", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002A4")]
	[field: Token(Token = "0x4000809")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String[] TargetUserIpAddresses
	{
		[Token(Token = "0x6000CF8")]
		[Address(RVA = "0x1B70988", Offset = "0x1B6C988", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CF9")]
		[Address(RVA = "0x1B70990", Offset = "0x1B6C990", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
