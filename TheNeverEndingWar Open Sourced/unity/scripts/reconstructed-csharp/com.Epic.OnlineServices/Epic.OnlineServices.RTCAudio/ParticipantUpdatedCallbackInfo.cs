using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000276")]
public struct ParticipantUpdatedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000717")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000243")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000BC2")]
		[Address(RVA = "0x1B6B7A8", Offset = "0x1B677A8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000BC3")]
		[Address(RVA = "0x1B6B7B0", Offset = "0x1B677B0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000244")]
	[field: Token(Token = "0x4000718")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000BC4")]
		[Address(RVA = "0x1B6B7B8", Offset = "0x1B677B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0x1B6B7C0", Offset = "0x1B677C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000245")]
	[field: Token(Token = "0x4000719")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0x1B6B7C8", Offset = "0x1B677C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0x1B6B7D0", Offset = "0x1B677D0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000246")]
	[field: Token(Token = "0x400071A")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0x1B6B7D8", Offset = "0x1B677D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000BC9")]
		[Address(RVA = "0x1B6B7E0", Offset = "0x1B677E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000247")]
	[field: Token(Token = "0x400071B")]
	[field: FieldOffset(Offset = "0x20")]
	public bool Speaking
	{
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0x1B6B7E8", Offset = "0x1B677E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000BCB")]
		[Address(RVA = "0x1B6B7F0", Offset = "0x1B677F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000248")]
	[field: Token(Token = "0x400071C")]
	[field: FieldOffset(Offset = "0x24")]
	public RTCAudioStatus AudioStatus
	{
		[Token(Token = "0x6000BCC")]
		[Address(RVA = "0x1B6B7F8", Offset = "0x1B677F8", Length = "0x8")]
		get;
		[Token(Token = "0x6000BCD")]
		[Address(RVA = "0x1B6B800", Offset = "0x1B67800", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000BCE")]
	[Address(RVA = "0x1B6B808", Offset = "0x1B67808", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000BCF")]
	[Address(RVA = "0x1B6B810", Offset = "0x1B67810", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
