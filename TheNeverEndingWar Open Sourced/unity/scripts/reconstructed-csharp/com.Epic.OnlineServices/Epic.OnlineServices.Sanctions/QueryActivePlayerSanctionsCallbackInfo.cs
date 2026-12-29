using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D8")]
public struct QueryActivePlayerSanctionsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40005E3")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40005E4")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170001AC")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600097F")]
		[Address(RVA = "0x1B61B5C", Offset = "0x1B5DB5C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000980")]
		[Address(RVA = "0x1B61B64", Offset = "0x1B5DB64", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170001AD")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000981")]
		[Address(RVA = "0x1B61B6C", Offset = "0x1B5DB6C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000982")]
		[Address(RVA = "0x1B61B74", Offset = "0x1B5DB74", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001AE")]
	[field: Token(Token = "0x40005E5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6000983")]
		[Address(RVA = "0x1B61B7C", Offset = "0x1B5DB7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000984")]
		[Address(RVA = "0x1B61B84", Offset = "0x1B5DB84", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001AF")]
	[field: Token(Token = "0x40005E6")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000985")]
		[Address(RVA = "0x1B61B8C", Offset = "0x1B5DB8C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000986")]
		[Address(RVA = "0x1B61B94", Offset = "0x1B5DB94", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000987")]
	[Address(RVA = "0x1B61B9C", Offset = "0x1B5DB9C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000988")]
	[Address(RVA = "0x1B61BA4", Offset = "0x1B5DBA4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
