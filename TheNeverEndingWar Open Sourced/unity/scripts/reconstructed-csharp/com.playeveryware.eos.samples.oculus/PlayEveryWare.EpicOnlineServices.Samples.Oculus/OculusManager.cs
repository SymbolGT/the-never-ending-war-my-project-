using System;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples.Oculus;

[DisallowMultipleComponent]
[Token(Token = "0x2000002")]
public class OculusManager : MonoBehaviour
{
	[Token(Token = "0x17000001")]
	public static OculusManager Instance
	{
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1C0B5D0", Offset = "0x1C075D0", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1C0B5D8", Offset = "0x1C075D8", Length = "0x20")]
	public void GetUserProof(Action<string, string> callback)
	{
		if (callback != null)
		{
			IntPtr method_code = ((Delegate)callback).method_code;
			IntPtr method = ((Delegate)callback).method;
			IntPtr invoke_impl = ((Delegate)callback).invoke_impl;
			// not recovered: Indirect jump: v5 @ X4_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x1C0B5F8", Offset = "0x1C075F8", Length = "0x8")]
	public OculusManager()
	{
	}
}
