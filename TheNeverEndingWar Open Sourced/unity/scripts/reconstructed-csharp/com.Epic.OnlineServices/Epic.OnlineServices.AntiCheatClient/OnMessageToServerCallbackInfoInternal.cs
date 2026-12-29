using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000779")]
internal struct OnMessageToServerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToServerCallbackInfo>
{
	[Token(Token = "0x4001480")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001481")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_MessageData;

	[Token(Token = "0x4001482")]
	[FieldOffset(Offset = "0x10")]
	private uint m_MessageDataSizeBytes;

	[Token(Token = "0x17000798")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001EFA")]
		[Address(RVA = "0x1BBE598", Offset = "0x1BBA598", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001EFB")]
	[Address(RVA = "0x1BBE5A0", Offset = "0x1BBA5A0", Length = "0xC0")]
	public unsafe void Get(out OnMessageToServerCallbackInfo other)
	{
		other.MessageData__BackingField = (ArraySegment<byte>)0;
		_ = 0;
		other.ClientData__BackingField = null;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_MessageData, out ArraySegment<byte> to2, m_MessageDataSizeBytes);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
