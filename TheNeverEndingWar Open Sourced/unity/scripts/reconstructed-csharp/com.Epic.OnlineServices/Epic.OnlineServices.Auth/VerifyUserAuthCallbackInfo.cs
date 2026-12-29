using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000808")]
public struct VerifyUserAuthCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001660")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001661")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000852")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600217A")]
		[Address(RVA = "0x1BC83A8", Offset = "0x1BC43A8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600217B")]
		[Address(RVA = "0x1BC83B0", Offset = "0x1BC43B0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000853")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600217C")]
		[Address(RVA = "0x1BC83B8", Offset = "0x1BC43B8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600217D")]
		[Address(RVA = "0x1BC83C0", Offset = "0x1BC43C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600217E")]
	[Address(RVA = "0x1BC83C8", Offset = "0x1BC43C8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600217F")]
	[Address(RVA = "0x1BC83D0", Offset = "0x1BC43D0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
