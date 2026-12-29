using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000124")]
public struct EndSessionCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000453")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000454")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700010C")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60006F5")]
		[Address(RVA = "0x1B55A18", Offset = "0x1B51A18", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60006F6")]
		[Address(RVA = "0x1B55A20", Offset = "0x1B51A20", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700010D")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60006F7")]
		[Address(RVA = "0x1B55A28", Offset = "0x1B51A28", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60006F8")]
		[Address(RVA = "0x1B55A30", Offset = "0x1B51A30", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60006F9")]
	[Address(RVA = "0x1B55A38", Offset = "0x1B51A38", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x1B55A40", Offset = "0x1B51A40", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
