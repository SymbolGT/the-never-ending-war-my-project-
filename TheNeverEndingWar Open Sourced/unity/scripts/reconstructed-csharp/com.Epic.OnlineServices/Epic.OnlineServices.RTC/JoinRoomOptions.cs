using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D3")]
public struct JoinRoomOptions
{
	[Token(Token = "0x170002CA")]
	[field: Token(Token = "0x4000867")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D62")]
		[Address(RVA = "0x1B71E94", Offset = "0x1B6DE94", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D63")]
		[Address(RVA = "0x1B71E9C", Offset = "0x1B6DE9C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002CB")]
	[field: Token(Token = "0x4000868")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000D64")]
		[Address(RVA = "0x1B71EA4", Offset = "0x1B6DEA4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D65")]
		[Address(RVA = "0x1B71EAC", Offset = "0x1B6DEAC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002CC")]
	[field: Token(Token = "0x4000869")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ClientBaseUrl
	{
		[Token(Token = "0x6000D66")]
		[Address(RVA = "0x1B71EB4", Offset = "0x1B6DEB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D67")]
		[Address(RVA = "0x1B71EBC", Offset = "0x1B6DEBC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002CD")]
	[field: Token(Token = "0x400086A")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ParticipantToken
	{
		[Token(Token = "0x6000D68")]
		[Address(RVA = "0x1B71EC4", Offset = "0x1B6DEC4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D69")]
		[Address(RVA = "0x1B71ECC", Offset = "0x1B6DECC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002CE")]
	[field: Token(Token = "0x400086B")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000D6A")]
		[Address(RVA = "0x1B71ED4", Offset = "0x1B6DED4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D6B")]
		[Address(RVA = "0x1B71EDC", Offset = "0x1B6DEDC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002CF")]
	[field: Token(Token = "0x400086C")]
	[field: FieldOffset(Offset = "0x28")]
	public JoinRoomFlags Flags
	{
		[Token(Token = "0x6000D6C")]
		[Address(RVA = "0x1B71EE4", Offset = "0x1B6DEE4", Length = "0x8")]
		get;
		[Token(Token = "0x6000D6D")]
		[Address(RVA = "0x1B71EEC", Offset = "0x1B6DEEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002D0")]
	[field: Token(Token = "0x400086D")]
	[field: FieldOffset(Offset = "0x2C")]
	public bool ManualAudioInputEnabled
	{
		[Token(Token = "0x6000D6E")]
		[Address(RVA = "0x1B71EF4", Offset = "0x1B6DEF4", Length = "0x8")]
		get;
		[Token(Token = "0x6000D6F")]
		[Address(RVA = "0x1B71EFC", Offset = "0x1B6DEFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002D1")]
	[field: Token(Token = "0x400086E")]
	[field: FieldOffset(Offset = "0x2D")]
	public bool ManualAudioOutputEnabled
	{
		[Token(Token = "0x6000D70")]
		[Address(RVA = "0x1B71F04", Offset = "0x1B6DF04", Length = "0x8")]
		get;
		[Token(Token = "0x6000D71")]
		[Address(RVA = "0x1B71F0C", Offset = "0x1B6DF0C", Length = "0x8")]
		set;
	}
}
