using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BC")]
public struct SetParticipantHardMuteCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000817")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000818")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170002A5")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x1B711E8", Offset = "0x1B6D1E8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D04")]
		[Address(RVA = "0x1B711F0", Offset = "0x1B6D1F0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170002A6")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x1B711F8", Offset = "0x1B6D1F8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x1B71200", Offset = "0x1B6D200", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000D07")]
	[Address(RVA = "0x1B71208", Offset = "0x1B6D208", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000D08")]
	[Address(RVA = "0x1B71210", Offset = "0x1B6D210", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
