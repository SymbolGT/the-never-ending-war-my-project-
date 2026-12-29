using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200021A")]
internal struct AudioDevicesChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioDevicesChangedCallbackInfo>
{
	[Token(Token = "0x40006A9")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x17000201")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000A92")]
		[Address(RVA = "0x1B65C8C", Offset = "0x1B61C8C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000A93")]
	[Address(RVA = "0x1B65C94", Offset = "0x1B61C94", Length = "0x88")]
	public void Get(out AudioDevicesChangedCallbackInfo other)
	{
		other = default;
	}
}
