using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000324")]
internal struct InfoInternal : IGettable<Info>
{
	[Token(Token = "0x400091F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000920")]
	[FieldOffset(Offset = "0x4")]
	private Status m_Status;

	[Token(Token = "0x4000921")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000922")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4000923")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ProductVersion;

	[Token(Token = "0x4000924")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Platform;

	[Token(Token = "0x4000925")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_RichText;

	[Token(Token = "0x4000926")]
	[FieldOffset(Offset = "0x30")]
	private int m_RecordsCount;

	[Token(Token = "0x4000927")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_Records;

	[Token(Token = "0x4000928")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_ProductName;

	[Token(Token = "0x4000929")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_IntegratedPlatform;

	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0x1B77580", Offset = "0x1B73580", Length = "0x1C4")]
	public void Get(out Info other)
	{
		other = default;
	}
}
