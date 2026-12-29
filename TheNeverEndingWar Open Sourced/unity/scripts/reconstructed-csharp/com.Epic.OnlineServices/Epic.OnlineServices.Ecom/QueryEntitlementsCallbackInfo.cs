using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000600")]
public struct QueryEntitlementsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400107F")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001080")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000610")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001970")]
		[Address(RVA = "0x1BA792C", Offset = "0x1BA392C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001971")]
		[Address(RVA = "0x1BA7934", Offset = "0x1BA3934", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000611")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001972")]
		[Address(RVA = "0x1BA793C", Offset = "0x1BA393C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001973")]
		[Address(RVA = "0x1BA7944", Offset = "0x1BA3944", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000612")]
	[field: Token(Token = "0x4001081")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001974")]
		[Address(RVA = "0x1BA794C", Offset = "0x1BA394C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001975")]
		[Address(RVA = "0x1BA7954", Offset = "0x1BA3954", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001976")]
	[Address(RVA = "0x1BA795C", Offset = "0x1BA395C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001977")]
	[Address(RVA = "0x1BA7964", Offset = "0x1BA3964", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
