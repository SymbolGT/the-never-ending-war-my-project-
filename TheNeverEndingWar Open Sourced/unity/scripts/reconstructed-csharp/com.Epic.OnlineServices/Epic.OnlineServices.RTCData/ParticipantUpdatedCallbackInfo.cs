using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F9")]
public struct ParticipantUpdatedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000630")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170001CA")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x1B640C4", Offset = "0x1B600C4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x1B640CC", Offset = "0x1B600CC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001CB")]
	[field: Token(Token = "0x4000631")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x1B640D4", Offset = "0x1B600D4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009FD")]
		[Address(RVA = "0x1B640DC", Offset = "0x1B600DC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001CC")]
	[field: Token(Token = "0x4000632")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x60009FE")]
		[Address(RVA = "0x1B640E4", Offset = "0x1B600E4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009FF")]
		[Address(RVA = "0x1B640EC", Offset = "0x1B600EC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001CD")]
	[field: Token(Token = "0x4000633")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000A00")]
		[Address(RVA = "0x1B640F4", Offset = "0x1B600F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A01")]
		[Address(RVA = "0x1B640FC", Offset = "0x1B600FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001CE")]
	[field: Token(Token = "0x4000634")]
	[field: FieldOffset(Offset = "0x20")]
	public RTCDataStatus DataStatus
	{
		[Token(Token = "0x6000A02")]
		[Address(RVA = "0x1B64104", Offset = "0x1B60104", Length = "0x8")]
		get;
		[Token(Token = "0x6000A03")]
		[Address(RVA = "0x1B6410C", Offset = "0x1B6010C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000A04")]
	[Address(RVA = "0x1B64114", Offset = "0x1B60114", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000A05")]
	[Address(RVA = "0x1B6411C", Offset = "0x1B6011C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
