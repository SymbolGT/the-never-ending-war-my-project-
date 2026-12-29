using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000284")]
public struct SendAudioOptions
{
	[Token(Token = "0x1700024C")]
	[field: Token(Token = "0x400075E")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0x1B6E0DC", Offset = "0x1B6A0DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0x1B6E0E4", Offset = "0x1B6A0E4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700024D")]
	[field: Token(Token = "0x400075F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0x1B6E0EC", Offset = "0x1B6A0EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0x1B6E0F4", Offset = "0x1B6A0F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700024E")]
	[field: Token(Token = "0x4000760")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe AudioBuffer? Buffer
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0x1B6E0FC", Offset = "0x1B6A0FC", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.RTCAudio.SendAudioOptions)+20]
			_ = 0;
			return (AudioBuffer?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0x1B6E110", Offset = "0x1B6A110", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.RTCAudio.AudioBuffer>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
