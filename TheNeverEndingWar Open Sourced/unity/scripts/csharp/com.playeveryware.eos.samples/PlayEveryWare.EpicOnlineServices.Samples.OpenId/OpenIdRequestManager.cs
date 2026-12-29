using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices.Samples.OpenId;

[DisallowMultipleComponent]
[Token(Token = "0x20000D3")]
public class OpenIdRequestManager : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000D4")]
	private struct UserResponse
	{
		[Token(Token = "0x4000410")]
		[FieldOffset(Offset = "0x0")]
		public string user;

		[Token(Token = "0x4000411")]
		[FieldOffset(Offset = "0x8")]
		public string id_token;
	}

	[Serializable]
	[Token(Token = "0x20000D5")]
	private struct TokenResponse
	{
		[Token(Token = "0x4000412")]
		[FieldOffset(Offset = "0x0")]
		public UserResponse[] tokens;
	}

	[Serializable]
	[Token(Token = "0x20000D6")]
	private struct UserRequest
	{
		[Token(Token = "0x4000413")]
		[FieldOffset(Offset = "0x0")]
		public string username;

		[Token(Token = "0x4000414")]
		[FieldOffset(Offset = "0x8")]
		public string password;
	}

	[Serializable]
	[Token(Token = "0x20000D7")]
	private struct TokenRequest
	{
		[Token(Token = "0x4000415")]
		[FieldOffset(Offset = "0x0")]
		public UserRequest[] requests;
	}

	[CompilerGenerated]
	[Token(Token = "0x20000DC")]
	private sealed class _003CGetTokens_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000422")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000423")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000424")]
		[FieldOffset(Offset = "0x20")]
		public TokenRequest request;

		[Token(Token = "0x4000425")]
		[FieldOffset(Offset = "0x28")]
		public Action<TokenResponse?> callback;

		[Token(Token = "0x4000426")]
		[FieldOffset(Offset = "0x30")]
		private UnityWebRequest _003CwebRequest_003E5__2;

		[Token(Token = "0x17000034")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000589")]
			[Address(RVA = "0x1C55DDC", Offset = "0x1C51DDC", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000035")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600058B")]
			[Address(RVA = "0x1C55E1C", Offset = "0x1C51E1C", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x1C553D8", Offset = "0x1C513D8", Length = "0x28")]
		public _003CGetTokens_003Ed__20(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x1C559A8", Offset = "0x1C519A8", Length = "0x1C")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000587")]
		[Address(RVA = "0x1C559C4", Offset = "0x1C519C4", Length = "0x368")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000588")]
		[Address(RVA = "0x1C55D2C", Offset = "0x1C51D2C", Length = "0xB0")]
		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x600058A")]
		[Address(RVA = "0x1C55DE4", Offset = "0x1C51DE4", Length = "0x38")]
		void IEnumerator.Reset()
		{
		}
	}

	[Token(Token = "0x400040C")]
	private const string tokensUrl = "";

	[Token(Token = "0x400040D")]
	protected static OpenIdRequestManager s_instance;

	[Token(Token = "0x400040E")]
	[FieldOffset(Offset = "0x20")]
	protected bool m_bInitialized;

	[Token(Token = "0x400040F")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<string, string> cachedTokens;

	[Token(Token = "0x17000032")]
	public static OpenIdRequestManager Instance
	{
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x1C45B60", Offset = "0x1C41B60", Length = "0xFC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000033")]
	public static bool Initialized
	{
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x1C547E8", Offset = "0x1C507E8", Length = "0x1C")]
		get
		{
			return false;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000573")]
	[Address(RVA = "0x1C54804", Offset = "0x1C50804", Length = "0x54")]
	private static void InitOnPlayMode()
	{
	}

	[Token(Token = "0x6000574")]
	[Address(RVA = "0x1C54858", Offset = "0x1C50858", Length = "0xF0")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000575")]
	[Address(RVA = "0x1C54948", Offset = "0x1C50948", Length = "0xB4")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x6000576")]
	[Address(RVA = "0x1C549FC", Offset = "0x1C509FC", Length = "0x54")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6000577")]
	[Address(RVA = "0x1C45C5C", Offset = "0x1C41C5C", Length = "0x8")]
	public void StartConnectLoginWithOpenID(string username, string password, EOSManager.OnConnectLoginCallback onLoginCallback)
	{
	}

	[Token(Token = "0x6000578")]
	[Address(RVA = "0x1C54A50", Offset = "0x1C50A50", Length = "0x124")]
	private void StartConnectLoginWithOpenID(string username, string password, EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
	}

	[Token(Token = "0x6000579")]
	[Address(RVA = "0x1C54B7C", Offset = "0x1C50B7C", Length = "0x224")]
	public void RequestToken(string username, string password, Action<string, string> callback)
	{
	}

	[Token(Token = "0x600057A")]
	[Address(RVA = "0x1C54E30", Offset = "0x1C50E30", Length = "0x5A0")]
	public void RequestTokens(Dictionary<string, string> credentials, Action<Dictionary<string, string>> callback)
	{
	}

	[IteratorStateMachine(typeof(_003CGetTokens_003Ed__20))]
	[Token(Token = "0x600057B")]
	[Address(RVA = "0x1C54DA8", Offset = "0x1C50DA8", Length = "0x88")]
	private IEnumerator GetTokens(TokenRequest request, Action<TokenResponse?> callback)
	{
		return null;
	}

	[Token(Token = "0x600057C")]
	[Address(RVA = "0x1C55400", Offset = "0x1C51400", Length = "0x88")]
	public OpenIdRequestManager()
	{
	}
}
