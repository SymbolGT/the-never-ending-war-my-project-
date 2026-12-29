using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200039A")]
public struct WriteFileDataCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A46")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000395")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001069")]
		[Address(RVA = "0x1B80204", Offset = "0x1B7C204", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600106A")]
		[Address(RVA = "0x1B8020C", Offset = "0x1B7C20C", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000396")]
	[field: Token(Token = "0x4000A47")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600106B")]
		[Address(RVA = "0x1B80214", Offset = "0x1B7C214", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600106C")]
		[Address(RVA = "0x1B8021C", Offset = "0x1B7C21C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000397")]
	[field: Token(Token = "0x4000A48")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x600106D")]
		[Address(RVA = "0x1B80224", Offset = "0x1B7C224", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600106E")]
		[Address(RVA = "0x1B8022C", Offset = "0x1B7C22C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000398")]
	[field: Token(Token = "0x4000A49")]
	[field: FieldOffset(Offset = "0x18")]
	public uint DataBufferLengthBytes
	{
		[Token(Token = "0x600106F")]
		[Address(RVA = "0x1B80234", Offset = "0x1B7C234", Length = "0x8")]
		get;
		[Token(Token = "0x6001070")]
		[Address(RVA = "0x1B8023C", Offset = "0x1B7C23C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001071")]
	[Address(RVA = "0x1B80244", Offset = "0x1B7C244", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001072")]
	[Address(RVA = "0x1B8024C", Offset = "0x1B7C24C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
