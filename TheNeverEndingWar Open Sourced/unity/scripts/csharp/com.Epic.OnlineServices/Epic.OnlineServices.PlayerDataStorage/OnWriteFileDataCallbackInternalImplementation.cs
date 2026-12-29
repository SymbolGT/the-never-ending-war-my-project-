using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000386")]
internal static class OnWriteFileDataCallbackInternalImplementation
{
	[Token(Token = "0x40009EC")]
	private static OnWriteFileDataCallbackInternal s_Delegate;

	[Token(Token = "0x17000372")]
	public static OnWriteFileDataCallbackInternal Delegate
	{
		[Token(Token = "0x6001001")]
		[Address(RVA = "0x1B7E4EC", Offset = "0x1B7A4EC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnWriteFileDataCallbackInternal))]
	[Token(Token = "0x6001002")]
	[Address(RVA = "0x1B7E3EC", Offset = "0x1B7A3EC", Length = "0x100")]
	public static WriteResult EntryPoint(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten)
	{
		outDataWritten = default;
		return (WriteResult)0;
	}
}
