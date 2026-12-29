using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000215")]
public struct AudioBeforeSendCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000698")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170001F8")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A79")]
		[Address(RVA = "0x1B658C0", Offset = "0x1B618C0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x1B658C8", Offset = "0x1B618C8", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001F9")]
	[field: Token(Token = "0x4000699")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x1B658D0", Offset = "0x1B618D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x1B658D8", Offset = "0x1B618D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001FA")]
	[field: Token(Token = "0x400069A")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A7D")]
		[Address(RVA = "0x1B658E0", Offset = "0x1B618E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A7E")]
		[Address(RVA = "0x1B658E8", Offset = "0x1B618E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001FB")]
	[field: Token(Token = "0x400069B")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe AudioBuffer? Buffer
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A7F")]
		[Address(RVA = "0x1B658F0", Offset = "0x1B618F0", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.RTCAudio.AudioBeforeSendCallbackInfo)+28]
			_ = 0;
			return (AudioBuffer?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A80")]
		[Address(RVA = "0x1B65904", Offset = "0x1B61904", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.RTCAudio.AudioBuffer>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0x1B65928", Offset = "0x1B61928", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000A82")]
	[Address(RVA = "0x1B65930", Offset = "0x1B61930", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
