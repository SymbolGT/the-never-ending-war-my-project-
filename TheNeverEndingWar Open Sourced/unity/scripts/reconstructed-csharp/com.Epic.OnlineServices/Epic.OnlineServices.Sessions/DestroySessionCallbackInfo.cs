using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011E")]
public struct DestroySessionCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000449")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400044A")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000107")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60006E5")]
		[Address(RVA = "0x1B55784", Offset = "0x1B51784", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60006E6")]
		[Address(RVA = "0x1B5578C", Offset = "0x1B5178C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000108")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0x1B55794", Offset = "0x1B51794", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0x1B5579C", Offset = "0x1B5179C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60006E9")]
	[Address(RVA = "0x1B557A4", Offset = "0x1B517A4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60006EA")]
	[Address(RVA = "0x1B557AC", Offset = "0x1B517AC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
