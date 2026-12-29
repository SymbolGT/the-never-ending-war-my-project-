using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050C")]
public struct OnQueryLeaderboardUserScoresCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000DD7")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000DD8")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000501")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60015B9")]
		[Address(RVA = "0x1B97AA0", Offset = "0x1B93AA0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60015BA")]
		[Address(RVA = "0x1B97AA8", Offset = "0x1B93AA8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000502")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60015BB")]
		[Address(RVA = "0x1B97AB0", Offset = "0x1B93AB0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60015BC")]
		[Address(RVA = "0x1B97AB8", Offset = "0x1B93AB8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60015BD")]
	[Address(RVA = "0x1B97AC0", Offset = "0x1B93AC0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60015BE")]
	[Address(RVA = "0x1B97AC8", Offset = "0x1B93AC8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
