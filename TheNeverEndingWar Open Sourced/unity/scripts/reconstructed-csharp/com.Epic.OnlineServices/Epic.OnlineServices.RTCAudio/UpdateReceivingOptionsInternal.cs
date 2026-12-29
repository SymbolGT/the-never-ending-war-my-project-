using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000299")]
internal struct UpdateReceivingOptionsInternal : ISettable<UpdateReceivingOptions>, IDisposable
{
	[Token(Token = "0x40007AC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40007AD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40007AE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x40007AF")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParticipantId;

	[Token(Token = "0x40007B0")]
	[FieldOffset(Offset = "0x20")]
	private int m_AudioEnabled;

	[Token(Token = "0x6000C66")]
	[Address(RVA = "0x1B6EE00", Offset = "0x1B6AE00", Length = "0xAC")]
	public void Set(ref UpdateReceivingOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.RoomName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set((Handle)other.ParticipantId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.AudioEnabled__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}

	[Token(Token = "0x6000C67")]
	[Address(RVA = "0x1B6EEAC", Offset = "0x1B6AEAC", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateReceivingOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
