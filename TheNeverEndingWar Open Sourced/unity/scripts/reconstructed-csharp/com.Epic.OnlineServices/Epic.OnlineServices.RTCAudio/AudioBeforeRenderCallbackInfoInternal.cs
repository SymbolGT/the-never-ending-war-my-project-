using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000214")]
internal struct AudioBeforeRenderCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeRenderCallbackInfo>
{
	[Token(Token = "0x4000693")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000694")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000695")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000696")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Buffer;

	[Token(Token = "0x4000697")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x170001F7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0x1B65758", Offset = "0x1B61758", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x1B65760", Offset = "0x1B61760", Length = "0x160")]
	public unsafe void Get(out AudioBeforeRenderCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.RoomName__BackingField = null;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		other.ParticipantId__BackingField = null;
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
		Helper.Get<AudioBufferInternal, AudioBuffer>(m_Buffer, out AudioBuffer? to3);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		other.Buffer__BackingField = to3;
		_ = 0;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
	}
}
