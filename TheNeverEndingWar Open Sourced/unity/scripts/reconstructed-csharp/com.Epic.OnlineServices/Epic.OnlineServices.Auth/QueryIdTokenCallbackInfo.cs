using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FE")]
public struct QueryIdTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001621")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001622")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000832")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600212F")]
		[Address(RVA = "0x1BC7928", Offset = "0x1BC3928", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002130")]
		[Address(RVA = "0x1BC7930", Offset = "0x1BC3930", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000833")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002131")]
		[Address(RVA = "0x1BC7938", Offset = "0x1BC3938", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002132")]
		[Address(RVA = "0x1BC7940", Offset = "0x1BC3940", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000834")]
	[field: Token(Token = "0x4001623")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6002133")]
		[Address(RVA = "0x1BC7948", Offset = "0x1BC3948", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002134")]
		[Address(RVA = "0x1BC7950", Offset = "0x1BC3950", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000835")]
	[field: Token(Token = "0x4001624")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetAccountId
	{
		[Token(Token = "0x6002135")]
		[Address(RVA = "0x1BC7958", Offset = "0x1BC3958", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002136")]
		[Address(RVA = "0x1BC7960", Offset = "0x1BC3960", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6002137")]
	[Address(RVA = "0x1BC7968", Offset = "0x1BC3968", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002138")]
	[Address(RVA = "0x1BC7970", Offset = "0x1BC3970", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
