using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000389")]
public struct QueryFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A04")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000A05")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000373")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001015")]
		[Address(RVA = "0x1B7F958", Offset = "0x1B7B958", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001016")]
		[Address(RVA = "0x1B7F960", Offset = "0x1B7B960", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000374")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001017")]
		[Address(RVA = "0x1B7F968", Offset = "0x1B7B968", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001018")]
		[Address(RVA = "0x1B7F970", Offset = "0x1B7B970", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000375")]
	[field: Token(Token = "0x4000A06")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001019")]
		[Address(RVA = "0x1B7F978", Offset = "0x1B7B978", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600101A")]
		[Address(RVA = "0x1B7F980", Offset = "0x1B7B980", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600101B")]
	[Address(RVA = "0x1B7F988", Offset = "0x1B7B988", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600101C")]
	[Address(RVA = "0x1B7F990", Offset = "0x1B7B990", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
