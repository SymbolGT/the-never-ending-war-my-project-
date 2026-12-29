using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000620")]
public struct AcceptRequestToJoinCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40010E9")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40010EA")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000641")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60019F5")]
		[Address(RVA = "0x1BA885C", Offset = "0x1BA485C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60019F6")]
		[Address(RVA = "0x1BA8864", Offset = "0x1BA4864", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000642")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60019F7")]
		[Address(RVA = "0x1BA886C", Offset = "0x1BA486C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60019F8")]
		[Address(RVA = "0x1BA8874", Offset = "0x1BA4874", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000643")]
	[field: Token(Token = "0x40010EB")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60019F9")]
		[Address(RVA = "0x1BA887C", Offset = "0x1BA487C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019FA")]
		[Address(RVA = "0x1BA8884", Offset = "0x1BA4884", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000644")]
	[field: Token(Token = "0x40010EC")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x60019FB")]
		[Address(RVA = "0x1BA888C", Offset = "0x1BA488C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019FC")]
		[Address(RVA = "0x1BA8894", Offset = "0x1BA4894", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60019FD")]
	[Address(RVA = "0x1BA889C", Offset = "0x1BA489C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60019FE")]
	[Address(RVA = "0x1BA88A4", Offset = "0x1BA48A4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
