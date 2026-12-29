using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DA")]
internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>
{
	[Token(Token = "0x4000393")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000394")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000395")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000396")]
	[FieldOffset(Offset = "0x18")]
	private uint m_TotalFileSizeBytes;

	[Token(Token = "0x4000397")]
	[FieldOffset(Offset = "0x1C")]
	private int m_IsLastChunk;

	[Token(Token = "0x4000398")]
	[FieldOffset(Offset = "0x20")]
	private uint m_DataChunkLengthBytes;

	[Token(Token = "0x4000399")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_DataChunk;

	[Token(Token = "0x170000C9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000601")]
		[Address(RVA = "0x1B51F40", Offset = "0x1B4DF40", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000602")]
	[Address(RVA = "0x1B51F48", Offset = "0x1B4DF48", Length = "0x134")]
	public void Get(out ReadFileDataCallbackInfo other)
	{
		other = default;
	}
}
