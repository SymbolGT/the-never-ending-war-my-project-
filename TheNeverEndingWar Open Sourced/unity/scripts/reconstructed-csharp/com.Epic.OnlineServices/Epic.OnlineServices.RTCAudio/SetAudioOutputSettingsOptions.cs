using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000288")]
public struct SetAudioOutputSettingsOptions
{
	[Token(Token = "0x17000253")]
	[field: Token(Token = "0x400076E")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C16")]
		[Address(RVA = "0x1B6E3B8", Offset = "0x1B6A3B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C17")]
		[Address(RVA = "0x1B6E3C0", Offset = "0x1B6A3C0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000254")]
	[field: Token(Token = "0x400076F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DeviceId
	{
		[Token(Token = "0x6000C18")]
		[Address(RVA = "0x1B6E3C8", Offset = "0x1B6A3C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C19")]
		[Address(RVA = "0x1B6E3D0", Offset = "0x1B6A3D0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000255")]
	[field: Token(Token = "0x4000770")]
	[field: FieldOffset(Offset = "0x10")]
	public float Volume
	{
		[Token(Token = "0x6000C1A")]
		[Address(RVA = "0x1B6E3D8", Offset = "0x1B6A3D8", Length = "0x8")]
		get;
		[Token(Token = "0x6000C1B")]
		[Address(RVA = "0x1B6E3E0", Offset = "0x1B6A3E0", Length = "0x8")]
		set;
	}
}
