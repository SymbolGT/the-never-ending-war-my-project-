using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000697")]
public struct DeleteDeviceIdCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40011E8")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40011E9")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006AF")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BB6")]
		[Address(RVA = "0x1BB1654", Offset = "0x1BAD654", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BB7")]
		[Address(RVA = "0x1BB165C", Offset = "0x1BAD65C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006B0")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BB8")]
		[Address(RVA = "0x1BB1664", Offset = "0x1BAD664", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BB9")]
		[Address(RVA = "0x1BB166C", Offset = "0x1BAD66C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001BBA")]
	[Address(RVA = "0x1BB1674", Offset = "0x1BAD674", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001BBB")]
	[Address(RVA = "0x1BB167C", Offset = "0x1BAD67C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
