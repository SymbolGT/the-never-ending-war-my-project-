using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000426")]
public struct LeaveRTCRoomCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000BEE")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000BEF")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000444")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001279")]
		[Address(RVA = "0x1B86940", Offset = "0x1B82940", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600127A")]
		[Address(RVA = "0x1B86948", Offset = "0x1B82948", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000445")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600127B")]
		[Address(RVA = "0x1B86950", Offset = "0x1B82950", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600127C")]
		[Address(RVA = "0x1B86958", Offset = "0x1B82958", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000446")]
	[field: Token(Token = "0x4000BF0")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x600127D")]
		[Address(RVA = "0x1B86960", Offset = "0x1B82960", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600127E")]
		[Address(RVA = "0x1B86968", Offset = "0x1B82968", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600127F")]
	[Address(RVA = "0x1B86970", Offset = "0x1B82970", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001280")]
	[Address(RVA = "0x1B86978", Offset = "0x1B82978", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
