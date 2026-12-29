using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B3")]
public struct DeleteCacheCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000347")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000348")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700009B")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000560")]
		[Address(RVA = "0x1B4F864", Offset = "0x1B4B864", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000561")]
		[Address(RVA = "0x1B4F86C", Offset = "0x1B4B86C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700009C")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x1B4F874", Offset = "0x1B4B874", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x1B4F87C", Offset = "0x1B4B87C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700009D")]
	[field: Token(Token = "0x4000349")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x1B4F884", Offset = "0x1B4B884", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x1B4F88C", Offset = "0x1B4B88C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1B4F894", Offset = "0x1B4B894", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1B4F89C", Offset = "0x1B4B89C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
