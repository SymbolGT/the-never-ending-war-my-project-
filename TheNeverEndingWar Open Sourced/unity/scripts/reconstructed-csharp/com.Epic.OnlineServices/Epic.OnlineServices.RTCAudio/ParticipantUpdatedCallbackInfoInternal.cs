using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000277")]
internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>
{
	[Token(Token = "0x400071D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400071E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400071F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000720")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x4000721")]
	[FieldOffset(Offset = "0x20")]
	private int m_Speaking;

	[Token(Token = "0x4000722")]
	[FieldOffset(Offset = "0x24")]
	private RTCAudioStatus m_AudioStatus;

	[Token(Token = "0x17000249")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0x1B6B818", Offset = "0x1B67818", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000BD1")]
	[Address(RVA = "0x1B6B820", Offset = "0x1B67820", Length = "0x138")]
	public unsafe void Get(out ParticipantUpdatedCallbackInfo other)
	{
		other.Speaking__BackingField = false;
		other.ClientData__BackingField = null;
		other.RoomName__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_RoomName, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		Helper.Get(m_Speaking, out bool _);
		_ = m_AudioStatus;
	}
}
