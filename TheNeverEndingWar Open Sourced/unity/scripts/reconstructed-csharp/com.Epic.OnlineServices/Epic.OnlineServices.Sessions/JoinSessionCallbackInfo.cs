using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000130")]
public struct JoinSessionCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400046D")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400046E")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000119")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600071B")]
		[Address(RVA = "0x1B55FBC", Offset = "0x1B51FBC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600071C")]
		[Address(RVA = "0x1B55FC4", Offset = "0x1B51FC4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700011A")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600071D")]
		[Address(RVA = "0x1B55FCC", Offset = "0x1B51FCC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600071E")]
		[Address(RVA = "0x1B55FD4", Offset = "0x1B51FD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600071F")]
	[Address(RVA = "0x1B55FDC", Offset = "0x1B51FDC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000720")]
	[Address(RVA = "0x1B55FE4", Offset = "0x1B51FE4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
