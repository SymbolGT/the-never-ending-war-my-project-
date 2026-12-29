using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DE")]
public struct QueryProductUserIdMappingsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001252")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001253")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006EB")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CB6")]
		[Address(RVA = "0x1BB63D8", Offset = "0x1BB23D8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CB7")]
		[Address(RVA = "0x1BB63E0", Offset = "0x1BB23E0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006EC")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CB8")]
		[Address(RVA = "0x1BB63E8", Offset = "0x1BB23E8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CB9")]
		[Address(RVA = "0x1BB63F0", Offset = "0x1BB23F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006ED")]
	[field: Token(Token = "0x4001254")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CBA")]
		[Address(RVA = "0x1BB63F8", Offset = "0x1BB23F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CBB")]
		[Address(RVA = "0x1BB6400", Offset = "0x1BB2400", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001CBC")]
	[Address(RVA = "0x1BB6408", Offset = "0x1BB2408", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001CBD")]
	[Address(RVA = "0x1BB6410", Offset = "0x1BB2410", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
