using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000568")]
public struct AcceptInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000EBA")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000EBB")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000561")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600170F")]
		[Address(RVA = "0x1B9CF10", Offset = "0x1B98F10", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001710")]
		[Address(RVA = "0x1B9CF18", Offset = "0x1B98F18", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000562")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001711")]
		[Address(RVA = "0x1B9CF20", Offset = "0x1B98F20", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001712")]
		[Address(RVA = "0x1B9CF28", Offset = "0x1B98F28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000563")]
	[field: Token(Token = "0x4000EBC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001713")]
		[Address(RVA = "0x1B9CF30", Offset = "0x1B98F30", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001714")]
		[Address(RVA = "0x1B9CF38", Offset = "0x1B98F38", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000564")]
	[field: Token(Token = "0x4000EBD")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6001715")]
		[Address(RVA = "0x1B9CF40", Offset = "0x1B98F40", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001716")]
		[Address(RVA = "0x1B9CF48", Offset = "0x1B98F48", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001717")]
	[Address(RVA = "0x1B9CF50", Offset = "0x1B98F50", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001718")]
	[Address(RVA = "0x1B9CF58", Offset = "0x1B98F58", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
