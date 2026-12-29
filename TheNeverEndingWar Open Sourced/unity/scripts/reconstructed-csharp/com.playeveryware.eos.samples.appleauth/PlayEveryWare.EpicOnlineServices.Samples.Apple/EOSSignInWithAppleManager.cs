using System;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples.Apple;

[Token(Token = "0x2000002")]
public class EOSSignInWithAppleManager
{
	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1BED2C8", Offset = "0x1BE92C8", Length = "0x4")]
	public void Initialize()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1BED2CC", Offset = "0x1BE92CC", Length = "0x4")]
	public void Update()
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1BED2D0", Offset = "0x1BE92D0", Length = "0xA8")]
	public void RequestTokenAndUsername(Action<string, string> callback)
	{
		// not recovered: Unmanaged memory load: [3CE1EF8]
		object message = 0;
		Debug.LogWarning(message);
		if (callback != null)
		{
			// not recovered: Unmanaged memory load: [3CE1EF0]
			object obj = 0;
			IntPtr method_code = ((Delegate)callback).method_code;
			IntPtr method = ((Delegate)callback).method;
			IntPtr invoke_impl = ((Delegate)callback).invoke_impl;
			object obj2 = obj;
			// not recovered: Indirect jump: v60 @ X4_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1BED378", Offset = "0x1BE9378", Length = "0x8")]
	public EOSSignInWithAppleManager()
	{
	}
}
