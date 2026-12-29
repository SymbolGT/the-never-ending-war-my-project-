using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F7")]
internal struct CreateLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateLobbyCallbackInfo>
{
	[Token(Token = "0x4000B3E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000B3F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000B40")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170003EB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001199")]
		[Address(RVA = "0x1B84BB4", Offset = "0x1B80BB4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600119A")]
	[Address(RVA = "0x1B84BBC", Offset = "0x1B80BBC", Length = "0xC0")]
	public unsafe void Get(out CreateLobbyCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.LobbyId__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		Helper.Get(m_ClientData, out object to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_LobbyId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
