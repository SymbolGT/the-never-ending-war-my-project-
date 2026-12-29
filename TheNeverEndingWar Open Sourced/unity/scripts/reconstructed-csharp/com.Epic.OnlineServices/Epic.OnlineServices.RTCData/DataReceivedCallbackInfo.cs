using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EB")]
public struct DataReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000621")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170001C0")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60009C4")]
		[Address(RVA = "0x1B62CFC", Offset = "0x1B5ECFC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x1B62D04", Offset = "0x1B5ED04", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001C1")]
	[field: Token(Token = "0x4000622")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60009C6")]
		[Address(RVA = "0x1B62D0C", Offset = "0x1B5ED0C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009C7")]
		[Address(RVA = "0x1B62D14", Offset = "0x1B5ED14", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001C2")]
	[field: Token(Token = "0x4000623")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x60009C8")]
		[Address(RVA = "0x1B62D1C", Offset = "0x1B5ED1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009C9")]
		[Address(RVA = "0x1B62D24", Offset = "0x1B5ED24", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001C3")]
	[field: Token(Token = "0x4000624")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ArraySegment<byte> Data
	{
		[Token(Token = "0x60009CA")]
		[Address(RVA = "0x1B62D2C", Offset = "0x1B5ED2C", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009CB")]
		[Address(RVA = "0x1B62D38", Offset = "0x1B5ED38", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001C4")]
	[field: Token(Token = "0x4000625")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0x1B62D44", Offset = "0x1B5ED44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009CD")]
		[Address(RVA = "0x1B62D4C", Offset = "0x1B5ED4C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60009CE")]
	[Address(RVA = "0x1B62D54", Offset = "0x1B5ED54", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60009CF")]
	[Address(RVA = "0x1B62D5C", Offset = "0x1B5ED5C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
