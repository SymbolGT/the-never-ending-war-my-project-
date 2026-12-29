using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B7")]
public struct QueryJoinRoomTokenCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40007FA")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40007FB")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700029A")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CE2")]
		[Address(RVA = "0x1B707D4", Offset = "0x1B6C7D4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CE3")]
		[Address(RVA = "0x1B707DC", Offset = "0x1B6C7DC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700029B")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CE4")]
		[Address(RVA = "0x1B707E4", Offset = "0x1B6C7E4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CE5")]
		[Address(RVA = "0x1B707EC", Offset = "0x1B6C7EC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700029C")]
	[field: Token(Token = "0x40007FC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000CE6")]
		[Address(RVA = "0x1B707F4", Offset = "0x1B6C7F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CE7")]
		[Address(RVA = "0x1B707FC", Offset = "0x1B6C7FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700029D")]
	[field: Token(Token = "0x40007FD")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ClientBaseUrl
	{
		[Token(Token = "0x6000CE8")]
		[Address(RVA = "0x1B70804", Offset = "0x1B6C804", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CE9")]
		[Address(RVA = "0x1B7080C", Offset = "0x1B6C80C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700029E")]
	[field: Token(Token = "0x40007FE")]
	[field: FieldOffset(Offset = "0x20")]
	public uint QueryId
	{
		[Token(Token = "0x6000CEA")]
		[Address(RVA = "0x1B70814", Offset = "0x1B6C814", Length = "0x8")]
		get;
		[Token(Token = "0x6000CEB")]
		[Address(RVA = "0x1B7081C", Offset = "0x1B6C81C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700029F")]
	[field: Token(Token = "0x40007FF")]
	[field: FieldOffset(Offset = "0x24")]
	public uint TokenCount
	{
		[Token(Token = "0x6000CEC")]
		[Address(RVA = "0x1B70824", Offset = "0x1B6C824", Length = "0x8")]
		get;
		[Token(Token = "0x6000CED")]
		[Address(RVA = "0x1B7082C", Offset = "0x1B6C82C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000CEE")]
	[Address(RVA = "0x1B70834", Offset = "0x1B6C834", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000CEF")]
	[Address(RVA = "0x1B7083C", Offset = "0x1B6C83C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
