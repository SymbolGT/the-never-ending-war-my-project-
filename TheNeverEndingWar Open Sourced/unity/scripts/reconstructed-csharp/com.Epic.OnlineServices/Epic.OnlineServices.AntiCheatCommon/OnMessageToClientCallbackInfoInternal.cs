using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000742")]
internal struct OnMessageToClientCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToClientCallbackInfo>
{
	[Token(Token = "0x40013FA")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40013FB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40013FC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_MessageData;

	[Token(Token = "0x40013FD")]
	[FieldOffset(Offset = "0x18")]
	private uint m_MessageDataSizeBytes;

	[Token(Token = "0x17000775")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001E54")]
		[Address(RVA = "0x1BBB410", Offset = "0x1BB7410", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001E55")]
	[Address(RVA = "0x1BBB418", Offset = "0x1BB7418", Length = "0xC8")]
	public unsafe void Get(out OnMessageToClientCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.MessageData__BackingField = (ArraySegment<byte>)0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.ClientHandle__BackingField = m_ClientHandle;
		Helper.Get(m_MessageData, out ArraySegment<byte> to2, m_MessageDataSizeBytes);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
