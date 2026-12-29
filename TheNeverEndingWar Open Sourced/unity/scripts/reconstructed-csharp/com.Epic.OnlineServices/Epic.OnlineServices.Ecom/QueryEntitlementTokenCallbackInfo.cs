using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FC")]
public struct QueryEntitlementTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001071")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001072")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000609")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600195E")]
		[Address(RVA = "0x1BA7744", Offset = "0x1BA3744", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600195F")]
		[Address(RVA = "0x1BA774C", Offset = "0x1BA374C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700060A")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001960")]
		[Address(RVA = "0x1BA7754", Offset = "0x1BA3754", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001961")]
		[Address(RVA = "0x1BA775C", Offset = "0x1BA375C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700060B")]
	[field: Token(Token = "0x4001073")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001962")]
		[Address(RVA = "0x1BA7764", Offset = "0x1BA3764", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001963")]
		[Address(RVA = "0x1BA776C", Offset = "0x1BA376C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700060C")]
	[field: Token(Token = "0x4001074")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String EntitlementToken
	{
		[Token(Token = "0x6001964")]
		[Address(RVA = "0x1BA7774", Offset = "0x1BA3774", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001965")]
		[Address(RVA = "0x1BA777C", Offset = "0x1BA377C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001966")]
	[Address(RVA = "0x1BA7784", Offset = "0x1BA3784", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001967")]
	[Address(RVA = "0x1BA778C", Offset = "0x1BA378C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
