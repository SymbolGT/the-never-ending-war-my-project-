using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000365")]
public struct FileTransferProgressCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40009D6")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000362")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F8D")]
		[Address(RVA = "0x1B7B500", Offset = "0x1B77500", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F8E")]
		[Address(RVA = "0x1B7B508", Offset = "0x1B77508", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000363")]
	[field: Token(Token = "0x40009D7")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F8F")]
		[Address(RVA = "0x1B7B510", Offset = "0x1B77510", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F90")]
		[Address(RVA = "0x1B7B518", Offset = "0x1B77518", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000364")]
	[field: Token(Token = "0x40009D8")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6000F91")]
		[Address(RVA = "0x1B7B520", Offset = "0x1B77520", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F92")]
		[Address(RVA = "0x1B7B528", Offset = "0x1B77528", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000365")]
	[field: Token(Token = "0x40009D9")]
	[field: FieldOffset(Offset = "0x18")]
	public uint BytesTransferred
	{
		[Token(Token = "0x6000F93")]
		[Address(RVA = "0x1B7B530", Offset = "0x1B77530", Length = "0x8")]
		get;
		[Token(Token = "0x6000F94")]
		[Address(RVA = "0x1B7B538", Offset = "0x1B77538", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000366")]
	[field: Token(Token = "0x40009DA")]
	[field: FieldOffset(Offset = "0x1C")]
	public uint TotalFileSizeBytes
	{
		[Token(Token = "0x6000F95")]
		[Address(RVA = "0x1B7B540", Offset = "0x1B77540", Length = "0x8")]
		get;
		[Token(Token = "0x6000F96")]
		[Address(RVA = "0x1B7B548", Offset = "0x1B77548", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F97")]
	[Address(RVA = "0x1B7B550", Offset = "0x1B77550", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000F98")]
	[Address(RVA = "0x1B7B558", Offset = "0x1B77558", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
