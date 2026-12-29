using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E3")]
public struct SendPlayerBehaviorReportCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000608")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000609")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170001B4")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x1B62930", Offset = "0x1B5E930", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x1B62938", Offset = "0x1B5E938", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170001B5")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60009A6")]
		[Address(RVA = "0x1B62940", Offset = "0x1B5E940", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009A7")]
		[Address(RVA = "0x1B62948", Offset = "0x1B5E948", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60009A8")]
	[Address(RVA = "0x1B62950", Offset = "0x1B5E950", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60009A9")]
	[Address(RVA = "0x1B62958", Offset = "0x1B5E958", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
