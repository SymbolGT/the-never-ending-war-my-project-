using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035F")]
public struct DuplicateFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40009BE")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40009BF")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000356")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F70")]
		[Address(RVA = "0x1B7B134", Offset = "0x1B77134", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F71")]
		[Address(RVA = "0x1B7B13C", Offset = "0x1B7713C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000357")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F72")]
		[Address(RVA = "0x1B7B144", Offset = "0x1B77144", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F73")]
		[Address(RVA = "0x1B7B14C", Offset = "0x1B7714C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000358")]
	[field: Token(Token = "0x40009C0")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F74")]
		[Address(RVA = "0x1B7B154", Offset = "0x1B77154", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F75")]
		[Address(RVA = "0x1B7B15C", Offset = "0x1B7715C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000F76")]
	[Address(RVA = "0x1B7B164", Offset = "0x1B77164", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000F77")]
	[Address(RVA = "0x1B7B16C", Offset = "0x1B7716C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
