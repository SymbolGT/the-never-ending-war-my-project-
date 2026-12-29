using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200039B")]
internal struct WriteFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileDataCallbackInfo>
{
	[Token(Token = "0x4000A4A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A4B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A4C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000A4D")]
	[FieldOffset(Offset = "0x18")]
	private uint m_DataBufferLengthBytes;

	[Token(Token = "0x17000399")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001073")]
		[Address(RVA = "0x1B80254", Offset = "0x1B7C254", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001074")]
	[Address(RVA = "0x1B8025C", Offset = "0x1B7C25C", Length = "0xF4")]
	public void Get(out WriteFileDataCallbackInfo other)
	{
		other = default;
	}
}
