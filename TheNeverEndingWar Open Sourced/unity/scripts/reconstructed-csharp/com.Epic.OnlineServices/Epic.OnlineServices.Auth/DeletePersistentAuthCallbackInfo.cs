using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CA")]
public struct DeletePersistentAuthCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40015BC")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40015BD")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000801")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600206F")]
		[Address(RVA = "0x1BC44E4", Offset = "0x1BC04E4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002070")]
		[Address(RVA = "0x1BC44EC", Offset = "0x1BC04EC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000802")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002071")]
		[Address(RVA = "0x1BC44F4", Offset = "0x1BC04F4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002072")]
		[Address(RVA = "0x1BC44FC", Offset = "0x1BC04FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6002073")]
	[Address(RVA = "0x1BC4504", Offset = "0x1BC0504", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002074")]
	[Address(RVA = "0x1BC450C", Offset = "0x1BC050C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
