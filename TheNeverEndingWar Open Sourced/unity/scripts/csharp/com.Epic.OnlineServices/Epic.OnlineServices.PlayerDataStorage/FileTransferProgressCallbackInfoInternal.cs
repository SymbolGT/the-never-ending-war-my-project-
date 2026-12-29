using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000366")]
internal struct FileTransferProgressCallbackInfoInternal : ICallbackInfoInternal, IGettable<FileTransferProgressCallbackInfo>
{
	[Token(Token = "0x40009DB")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40009DC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009DD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x40009DE")]
	[FieldOffset(Offset = "0x18")]
	private uint m_BytesTransferred;

	[Token(Token = "0x40009DF")]
	[FieldOffset(Offset = "0x1C")]
	private uint m_TotalFileSizeBytes;

	[Token(Token = "0x17000367")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000F99")]
		[Address(RVA = "0x1B7B560", Offset = "0x1B77560", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000F9A")]
	[Address(RVA = "0x1B7B568", Offset = "0x1B77568", Length = "0xFC")]
	public void Get(out FileTransferProgressCallbackInfo other)
	{
		other = default;
	}
}
