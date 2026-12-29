using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000286")]
public struct SetAudioInputSettingsOptions
{
	[Token(Token = "0x1700024F")]
	[field: Token(Token = "0x4000765")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0x1B6E270", Offset = "0x1B6A270", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0x1B6E278", Offset = "0x1B6A278", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000250")]
	[field: Token(Token = "0x4000766")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DeviceId
	{
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x1B6E280", Offset = "0x1B6A280", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0x1B6E288", Offset = "0x1B6A288", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000251")]
	[field: Token(Token = "0x4000767")]
	[field: FieldOffset(Offset = "0x10")]
	public float Volume
	{
		[Token(Token = "0x6000C10")]
		[Address(RVA = "0x1B6E290", Offset = "0x1B6A290", Length = "0x8")]
		get;
		[Token(Token = "0x6000C11")]
		[Address(RVA = "0x1B6E298", Offset = "0x1B6A298", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000252")]
	[field: Token(Token = "0x4000768")]
	[field: FieldOffset(Offset = "0x14")]
	public bool PlatformAEC
	{
		[Token(Token = "0x6000C12")]
		[Address(RVA = "0x1B6E2A0", Offset = "0x1B6A2A0", Length = "0x8")]
		get;
		[Token(Token = "0x6000C13")]
		[Address(RVA = "0x1B6E2A8", Offset = "0x1B6A2A8", Length = "0x8")]
		set;
	}
}
