using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A4")]
public struct ShowFriendsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000309")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400030A")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000089")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x1B4DABC", Offset = "0x1B49ABC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x1B4DAC4", Offset = "0x1B49AC4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700008A")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x1B4DACC", Offset = "0x1B49ACC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x1B4DAD4", Offset = "0x1B49AD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700008B")]
	[field: Token(Token = "0x400030B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x1B4DADC", Offset = "0x1B49ADC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x1B4DAE4", Offset = "0x1B49AE4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000517")]
	[Address(RVA = "0x1B4DAEC", Offset = "0x1B49AEC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000518")]
	[Address(RVA = "0x1B4DAF4", Offset = "0x1B49AF4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
