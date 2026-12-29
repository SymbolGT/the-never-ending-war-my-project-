using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000507")]
public struct OnQueryLeaderboardRanksCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000DD0")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000DD1")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004FC")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60015A5")]
		[Address(RVA = "0x1B975B4", Offset = "0x1B935B4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60015A6")]
		[Address(RVA = "0x1B975BC", Offset = "0x1B935BC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004FD")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60015A7")]
		[Address(RVA = "0x1B975C4", Offset = "0x1B935C4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60015A8")]
		[Address(RVA = "0x1B975CC", Offset = "0x1B935CC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004FE")]
	[field: Token(Token = "0x4000DD2")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LeaderboardId
	{
		[Token(Token = "0x60015A9")]
		[Address(RVA = "0x1B975D4", Offset = "0x1B935D4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015AA")]
		[Address(RVA = "0x1B975DC", Offset = "0x1B935DC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60015AB")]
	[Address(RVA = "0x1B975E4", Offset = "0x1B935E4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60015AC")]
	[Address(RVA = "0x1B975EC", Offset = "0x1B935EC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
