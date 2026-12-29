using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000502")]
public struct OnQueryLeaderboardDefinitionsCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000DCB")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000DCC")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004F8")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001593")]
		[Address(RVA = "0x1B97100", Offset = "0x1B93100", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001594")]
		[Address(RVA = "0x1B97108", Offset = "0x1B93108", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004F9")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001595")]
		[Address(RVA = "0x1B97110", Offset = "0x1B93110", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001596")]
		[Address(RVA = "0x1B97118", Offset = "0x1B93118", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001597")]
	[Address(RVA = "0x1B97120", Offset = "0x1B93120", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001598")]
	[Address(RVA = "0x1B97128", Offset = "0x1B93128", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
