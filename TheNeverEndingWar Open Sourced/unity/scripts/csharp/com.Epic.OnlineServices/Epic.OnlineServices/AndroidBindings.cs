using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Platform;

namespace Epic.OnlineServices;

[Token(Token = "0x200001B")]
public static class AndroidBindings
{
	[PreserveSig]
	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x1B30880", Offset = "0x1B2C880", Length = "0xA4")]
	internal static extern void EOS_Auth_Login_Android(IntPtr handle, ref AndroidLoginOptionsInternal options, IntPtr clientData, OnLoginCallbackInternal completionDelegate);

	[PreserveSig]
	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x1B30924", Offset = "0x1B2C924", Length = "0x7C")]
	internal static extern Result EOS_Initialize_Android(ref AndroidInitializeOptionsInternal options);
}
