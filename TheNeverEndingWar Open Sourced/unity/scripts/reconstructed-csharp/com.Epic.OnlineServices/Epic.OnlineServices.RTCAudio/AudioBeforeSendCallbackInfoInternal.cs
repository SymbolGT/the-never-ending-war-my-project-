using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000216")]
internal struct AudioBeforeSendCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeSendCallbackInfo>
{
	[Token(Token = "0x400069C")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400069D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400069E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400069F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x170001FC")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A83")]
		[Address(RVA = "0x1B65938", Offset = "0x1B61938", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000A84")]
	[Address(RVA = "0x1B65940", Offset = "0x1B61940", Length = "0x138")]
	public unsafe void Get(out AudioBeforeSendCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.RoomName__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDCE38]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_RoomName, out Utf8String to2);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj5 = to2;
		// not recovered: Method not found @1833880
		Helper.Get<AudioBufferInternal, AudioBuffer>(m_Buffer, out AudioBuffer? _);
		object obj6 = obj5 + 16;
		_ = 0;
		// not recovered: Method not found @1833880
	}
}
