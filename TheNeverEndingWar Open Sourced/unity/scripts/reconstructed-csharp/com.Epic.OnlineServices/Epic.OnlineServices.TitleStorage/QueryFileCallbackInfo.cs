using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000CF")]
public struct QueryFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400036D")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170000B1")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x1B518EC", Offset = "0x1B4D8EC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x1B518F4", Offset = "0x1B4D8F4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170000B2")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x1B518FC", Offset = "0x1B4D8FC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x1B51904", Offset = "0x1B4D904", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000B3")]
	[field: Token(Token = "0x400036E")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x1B5190C", Offset = "0x1B4D90C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x1B51914", Offset = "0x1B4D914", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005CB")]
	[Address(RVA = "0x1B5191C", Offset = "0x1B4D91C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60005CC")]
	[Address(RVA = "0x1B51924", Offset = "0x1B4D924", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
