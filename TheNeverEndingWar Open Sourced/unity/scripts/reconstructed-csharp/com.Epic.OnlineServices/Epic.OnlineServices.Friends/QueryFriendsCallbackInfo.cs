using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000592")]
public struct QueryFriendsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000F06")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000F07")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000581")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60017A4")]
		[Address(RVA = "0x1BA0360", Offset = "0x1B9C360", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60017A5")]
		[Address(RVA = "0x1BA0368", Offset = "0x1B9C368", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000582")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60017A6")]
		[Address(RVA = "0x1BA0370", Offset = "0x1B9C370", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60017A7")]
		[Address(RVA = "0x1BA0378", Offset = "0x1B9C378", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000583")]
	[field: Token(Token = "0x4000F08")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017A8")]
		[Address(RVA = "0x1BA0380", Offset = "0x1B9C380", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017A9")]
		[Address(RVA = "0x1BA0388", Offset = "0x1B9C388", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60017AA")]
	[Address(RVA = "0x1BA0390", Offset = "0x1B9C390", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60017AB")]
	[Address(RVA = "0x1BA0398", Offset = "0x1B9C398", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
