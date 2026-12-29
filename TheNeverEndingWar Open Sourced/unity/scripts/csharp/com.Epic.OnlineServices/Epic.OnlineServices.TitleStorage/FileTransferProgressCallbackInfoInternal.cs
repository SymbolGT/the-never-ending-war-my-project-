using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000BA")]
internal struct FileTransferProgressCallbackInfoInternal : ICallbackInfoInternal, IGettable<FileTransferProgressCallbackInfo>
{
	[Token(Token = "0x400035E")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400035F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000360")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000361")]
	[FieldOffset(Offset = "0x18")]
	private uint m_BytesTransferred;

	[Token(Token = "0x4000362")]
	[FieldOffset(Offset = "0x1C")]
	private uint m_TotalFileSizeBytes;

	[Token(Token = "0x170000A9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000583")]
		[Address(RVA = "0x1B4FBD0", Offset = "0x1B4BBD0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000584")]
	[Address(RVA = "0x1B4FBD8", Offset = "0x1B4BBD8", Length = "0xF4")]
	public void Get(out FileTransferProgressCallbackInfo other)
	{
		other = default;
	}
}
