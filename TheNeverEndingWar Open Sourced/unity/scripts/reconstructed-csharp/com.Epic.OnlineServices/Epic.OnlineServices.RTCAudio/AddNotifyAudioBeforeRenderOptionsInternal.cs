using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000208")]
internal struct AddNotifyAudioBeforeRenderOptionsInternal : ISettable<AddNotifyAudioBeforeRenderOptions>, IDisposable
{
	[Token(Token = "0x4000675")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000676")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000677")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x4000678")]
	[FieldOffset(Offset = "0x18")]
	private int m_UnmixedAudio;

	[Token(Token = "0x6000A4F")]
	[Address(RVA = "0x1B65180", Offset = "0x1B61180", Length = "0x9C")]
	public void Set(ref AddNotifyAudioBeforeRenderOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyAudioBeforeRenderOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.RoomName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyAudioBeforeRenderOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.UnmixedAudio__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyAudioBeforeRenderOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0x1B6521C", Offset = "0x1B6121C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyAudioBeforeRenderOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AddNotifyAudioBeforeRenderOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
