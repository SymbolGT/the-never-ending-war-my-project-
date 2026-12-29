using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F3")]
internal struct ParticipantStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantStatusChangedCallbackInfo>
{
	[Token(Token = "0x400089D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400089E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400089F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40008A0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x40008A1")]
	[FieldOffset(Offset = "0x20")]
	private RTCParticipantStatus m_ParticipantStatus;

	[Token(Token = "0x40008A2")]
	[FieldOffset(Offset = "0x24")]
	private uint m_ParticipantMetadataCount;

	[Token(Token = "0x40008A3")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParticipantMetadata;

	[Token(Token = "0x40008A4")]
	[FieldOffset(Offset = "0x30")]
	private int m_ParticipantInBlocklist;

	[Token(Token = "0x170002EB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0x1B744C4", Offset = "0x1B704C4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000DE7")]
	[Address(RVA = "0x1B744CC", Offset = "0x1B704CC", Length = "0x17C")]
	public unsafe void Get(out ParticipantStatusChangedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.RoomName__BackingField = null;
		other.ParticipantStatus__BackingField = RTCParticipantStatus.Joined;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		other.ParticipantInBlocklist__BackingField = false;
		// not recovered: Unmanaged memory load: [3CDD770]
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
		// not recovered: Method not found @1EA0CC8
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		other.ParticipantStatus__BackingField = m_ParticipantStatus;
		Helper.Get<ParticipantMetadataInternal, ParticipantMetadata>(m_ParticipantMetadata, out var to3, m_ParticipantMetadataCount, isArrayItemAllocated: false);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj8 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_ParticipantInBlocklist, out bool _);
	}
}
