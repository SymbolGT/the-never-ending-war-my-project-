using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F8")]
public struct RoomStatisticsUpdatedInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40008BD")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170002F0")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E03")]
		[Address(RVA = "0x1B7580C", Offset = "0x1B7180C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E04")]
		[Address(RVA = "0x1B75814", Offset = "0x1B71814", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002F1")]
	[field: Token(Token = "0x40008BE")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0x1B7581C", Offset = "0x1B7181C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0x1B75824", Offset = "0x1B71824", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002F2")]
	[field: Token(Token = "0x40008BF")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000E07")]
		[Address(RVA = "0x1B7582C", Offset = "0x1B7182C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E08")]
		[Address(RVA = "0x1B75834", Offset = "0x1B71834", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002F3")]
	[field: Token(Token = "0x40008C0")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Statistic
	{
		[Token(Token = "0x6000E09")]
		[Address(RVA = "0x1B7583C", Offset = "0x1B7183C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E0A")]
		[Address(RVA = "0x1B75844", Offset = "0x1B71844", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000E0B")]
	[Address(RVA = "0x1B7584C", Offset = "0x1B7184C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000E0C")]
	[Address(RVA = "0x1B75854", Offset = "0x1B71854", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
