using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D5")]
public struct LeaveRoomCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000878")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000879")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170002D2")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D74")]
		[Address(RVA = "0x1B72080", Offset = "0x1B6E080", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D75")]
		[Address(RVA = "0x1B72088", Offset = "0x1B6E088", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170002D3")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D76")]
		[Address(RVA = "0x1B72090", Offset = "0x1B6E090", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D77")]
		[Address(RVA = "0x1B72098", Offset = "0x1B6E098", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002D4")]
	[field: Token(Token = "0x400087A")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D78")]
		[Address(RVA = "0x1B720A0", Offset = "0x1B6E0A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D79")]
		[Address(RVA = "0x1B720A8", Offset = "0x1B6E0A8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002D5")]
	[field: Token(Token = "0x400087B")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000D7A")]
		[Address(RVA = "0x1B720B0", Offset = "0x1B6E0B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D7B")]
		[Address(RVA = "0x1B720B8", Offset = "0x1B6E0B8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000D7C")]
	[Address(RVA = "0x1B720C0", Offset = "0x1B6E0C0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000D7D")]
	[Address(RVA = "0x1B720C8", Offset = "0x1B6E0C8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
