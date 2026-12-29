using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200029E")]
public struct UpdateSendingCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40007C2")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40007C3")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700027C")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C7E")]
		[Address(RVA = "0x1B6F1C8", Offset = "0x1B6B1C8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C7F")]
		[Address(RVA = "0x1B6F1D0", Offset = "0x1B6B1D0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700027D")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C80")]
		[Address(RVA = "0x1B6F1D8", Offset = "0x1B6B1D8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0x1B6F1E0", Offset = "0x1B6B1E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700027E")]
	[field: Token(Token = "0x40007C4")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C82")]
		[Address(RVA = "0x1B6F1E8", Offset = "0x1B6B1E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C83")]
		[Address(RVA = "0x1B6F1F0", Offset = "0x1B6B1F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700027F")]
	[field: Token(Token = "0x40007C5")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C84")]
		[Address(RVA = "0x1B6F1F8", Offset = "0x1B6B1F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C85")]
		[Address(RVA = "0x1B6F200", Offset = "0x1B6B200", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000280")]
	[field: Token(Token = "0x40007C6")]
	[field: FieldOffset(Offset = "0x20")]
	public RTCAudioStatus AudioStatus
	{
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0x1B6F208", Offset = "0x1B6B208", Length = "0x8")]
		get;
		[Token(Token = "0x6000C87")]
		[Address(RVA = "0x1B6F210", Offset = "0x1B6B210", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000C88")]
	[Address(RVA = "0x1B6F218", Offset = "0x1B6B218", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000C89")]
	[Address(RVA = "0x1B6F220", Offset = "0x1B6B220", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
