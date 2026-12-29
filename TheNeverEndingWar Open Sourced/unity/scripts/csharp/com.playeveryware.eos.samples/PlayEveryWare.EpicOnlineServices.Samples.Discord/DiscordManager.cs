using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples.Discord;

[DisallowMultipleComponent]
[Token(Token = "0x20000DD")]
public class DiscordManager : MonoBehaviour
{
	[Token(Token = "0x20000DE")]
	private class TokenReader
	{
		[Token(Token = "0x4000430")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string access_token;

		[Token(Token = "0x4000431")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public float expires_in;

		[Token(Token = "0x4000432")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string refresh_token;

		[Token(Token = "0x600059B")]
		[Address(RVA = "0x1C5674C", Offset = "0x1C5274C", Length = "0x8")]
		public TokenReader()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000E0")]
	private struct _003CGetDiscordAuthCode_003Ed__24 : IAsyncStateMachine
	{
		[Token(Token = "0x4000437")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000438")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x4000439")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private HttpListener _003Clistener_003E5__2;

		[Token(Token = "0x400043A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<HttpListenerContext> _003C_003Eu__1;

		[Token(Token = "0x600059F")]
		[Address(RVA = "0x1C56940", Offset = "0x1C52940", Length = "0x6D8")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60005A0")]
		[Address(RVA = "0x1C57018", Offset = "0x1C53018", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000E1")]
	private struct _003CGetTokenAsync_003Ed__25 : IAsyncStateMachine
	{
		[Token(Token = "0x400043B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400043C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<TokenReader> _003C_003Et__builder;

		[Token(Token = "0x400043D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public DiscordManager _003C_003E4__this;

		[Token(Token = "0x400043E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private string _003CredirectUri_003E5__2;

		[Token(Token = "0x400043F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x4000440")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__2;

		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x1C57080", Offset = "0x1C53080", Length = "0xA94")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x1C57B14", Offset = "0x1C53B14", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000427")]
	protected static DiscordManager s_instance;

	[Token(Token = "0x4000428")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	protected bool m_bInitialized;

	[Token(Token = "0x4000429")]
	private const long clientId = 0L;

	[Token(Token = "0x400042A")]
	private const string clientSecret = "";

	[Token(Token = "0x400042B")]
	private const int listenPort = 54545;

	[Token(Token = "0x400042C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	private string cachedToken;

	[Token(Token = "0x400042D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	private string refreshToken;

	[Token(Token = "0x400042E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	private DateTime tokenExpiration;

	[CompilerGenerated]
	[Token(Token = "0x400042F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	private Action<string> m_onTokenReceived;

	[Token(Token = "0x17000036")]
	public static DiscordManager Instance
	{
		[Token(Token = "0x600058E")]
		[Address(RVA = "0x1C45A5C", Offset = "0x1C41A5C", Length = "0xFC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000037")]
	public static bool Initialized
	{
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x1C56068", Offset = "0x1C52068", Length = "0x1C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x14000006")]
	private event Action<string> onTokenReceived
	{
		[CompilerGenerated]
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x1C562D0", Offset = "0x1C522D0", Length = "0xC4")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x6000595")]
		[Address(RVA = "0x1C56394", Offset = "0x1C52394", Length = "0xC4")]
		remove
		{
		}
	}

	[Token(Token = "0x600058C")]
	[Address(RVA = "0x1C45B58", Offset = "0x1C41B58", Length = "0x8")]
	public void StartConnectLogin(EOSManager.OnConnectLoginCallback onLoginCallback)
	{
	}

	[Token(Token = "0x600058D")]
	[Address(RVA = "0x1C55E24", Offset = "0x1C51E24", Length = "0xF4")]
	private void StartConnectLogin(EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000590")]
	[Address(RVA = "0x1C56084", Offset = "0x1C52084", Length = "0x54")]
	private static void InitOnPlayMode()
	{
	}

	[Token(Token = "0x6000591")]
	[Address(RVA = "0x1C560D8", Offset = "0x1C520D8", Length = "0xF0")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000592")]
	[Address(RVA = "0x1C561C8", Offset = "0x1C521C8", Length = "0xB4")]
	protected virtual void OnEnable()
	{
	}

	[Token(Token = "0x6000593")]
	[Address(RVA = "0x1C5627C", Offset = "0x1C5227C", Length = "0x54")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6000596")]
	[Address(RVA = "0x1C55F18", Offset = "0x1C51F18", Length = "0x150")]
	public void RequestOAuth2Token(Action<string> callback)
	{
	}

	[Token(Token = "0x6000597")]
	[Address(RVA = "0x1C56530", Offset = "0x1C52530", Length = "0x150")]
	private void GetTokenAsyncComplete(Task<TokenReader> tokenTask)
	{
	}

	[AsyncStateMachine(typeof(_003CGetDiscordAuthCode_003Ed__24))]
	[Token(Token = "0x6000598")]
	[Address(RVA = "0x1C56680", Offset = "0x1C52680", Length = "0xC4")]
	private Task<string> GetDiscordAuthCode()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetTokenAsync_003Ed__25))]
	[Token(Token = "0x6000599")]
	[Address(RVA = "0x1C56458", Offset = "0x1C52458", Length = "0xD8")]
	private Task<TokenReader> GetTokenAsync()
	{
		return null;
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x1C56744", Offset = "0x1C52744", Length = "0x8")]
	public DiscordManager()
	{
	}
}
