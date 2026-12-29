using System;
using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200006B")]
public class SignInWithGoogleManager : MonoBehaviour
{
	[Token(Token = "0x200006C")]
	private class EOSCredentialManagerCallback : AndroidJavaProxy
	{
		[Token(Token = "0x40001D7")]
		[FieldOffset(Offset = "0x20")]
		public AndroidJavaObject loginObject;

		[Token(Token = "0x40001D8")]
		[FieldOffset(Offset = "0x28")]
		public Action<string, string> callback;

		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x1C2BFD8", Offset = "0x1C27FD8", Length = "0x70")]
		public EOSCredentialManagerCallback()
			: base((string)null)
		{
		}

		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x1C2C050", Offset = "0x1C28050", Length = "0x1E8")]
		public void onResult(AndroidJavaObject credentialResponseResult)
		{
		}

		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x1C2C238", Offset = "0x1C28238", Length = "0xF0")]
		public void onError(AndroidJavaObject credentialException)
		{
		}
	}

	[Token(Token = "0x40001D6")]
	[FieldOffset(Offset = "0x20")]
	private AndroidJavaObject loginObject;

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x1C2B854", Offset = "0x1C27854", Length = "0x784")]
	public void GetGoogleIdToken(Action<string, string> callback)
	{
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x1C2C048", Offset = "0x1C28048", Length = "0x8")]
	public SignInWithGoogleManager()
	{
	}
}
