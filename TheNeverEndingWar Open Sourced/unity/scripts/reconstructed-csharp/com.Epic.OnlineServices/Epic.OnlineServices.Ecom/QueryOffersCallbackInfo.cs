using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000604")]
public struct QueryOffersCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400108F")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001090")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000618")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001984")]
		[Address(RVA = "0x1BA7B10", Offset = "0x1BA3B10", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001985")]
		[Address(RVA = "0x1BA7B18", Offset = "0x1BA3B18", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000619")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001986")]
		[Address(RVA = "0x1BA7B20", Offset = "0x1BA3B20", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001987")]
		[Address(RVA = "0x1BA7B28", Offset = "0x1BA3B28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700061A")]
	[field: Token(Token = "0x4001091")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001988")]
		[Address(RVA = "0x1BA7B30", Offset = "0x1BA3B30", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001989")]
		[Address(RVA = "0x1BA7B38", Offset = "0x1BA3B38", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600198A")]
	[Address(RVA = "0x1BA7B40", Offset = "0x1BA3B40", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600198B")]
	[Address(RVA = "0x1BA7B48", Offset = "0x1BA3B48", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
