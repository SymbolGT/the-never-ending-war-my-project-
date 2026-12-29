using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000608")]
public struct QueryOwnershipBySandboxIdsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400109A")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400109B")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700061E")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001994")]
		[Address(RVA = "0x1BA7CC8", Offset = "0x1BA3CC8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001995")]
		[Address(RVA = "0x1BA7CD0", Offset = "0x1BA3CD0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700061F")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001996")]
		[Address(RVA = "0x1BA7CD8", Offset = "0x1BA3CD8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001997")]
		[Address(RVA = "0x1BA7CE0", Offset = "0x1BA3CE0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000620")]
	[field: Token(Token = "0x400109C")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001998")]
		[Address(RVA = "0x1BA7CE8", Offset = "0x1BA3CE8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001999")]
		[Address(RVA = "0x1BA7CF0", Offset = "0x1BA3CF0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000621")]
	[field: Token(Token = "0x400109D")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe SandboxIdItemOwnership[] SandboxIdItemOwnerships
	{
		[Token(Token = "0x600199A")]
		[Address(RVA = "0x1BA7CF8", Offset = "0x1BA3CF8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600199B")]
		[Address(RVA = "0x1BA7D00", Offset = "0x1BA3D00", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600199C")]
	[Address(RVA = "0x1BA7D08", Offset = "0x1BA3D08", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600199D")]
	[Address(RVA = "0x1BA7D10", Offset = "0x1BA3D10", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
