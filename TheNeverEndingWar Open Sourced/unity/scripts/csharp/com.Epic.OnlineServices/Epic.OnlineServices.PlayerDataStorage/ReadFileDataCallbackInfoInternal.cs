using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000394")]
internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>
{
	[Token(Token = "0x4000A28")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A29")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A2A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000A2B")]
	[FieldOffset(Offset = "0x18")]
	private uint m_TotalFileSizeBytes;

	[Token(Token = "0x4000A2C")]
	[FieldOffset(Offset = "0x1C")]
	private int m_IsLastChunk;

	[Token(Token = "0x4000A2D")]
	[FieldOffset(Offset = "0x20")]
	private uint m_DataChunkLengthBytes;

	[Token(Token = "0x4000A2E")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_DataChunk;

	[Token(Token = "0x1700038A")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600104F")]
		[Address(RVA = "0x1B7FEA0", Offset = "0x1B7BEA0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001050")]
	[Address(RVA = "0x1B7FEA8", Offset = "0x1B7BEA8", Length = "0x144")]
	public void Get(out ReadFileDataCallbackInfo other)
	{
		other = default;
	}
}
