using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples.Steam;

[DisallowMultipleComponent]
[Token(Token = "0x2000002")]
public class SteamManager : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000004")]
	private struct _003CStartLoginWithSteam_003Ed__13 : IAsyncStateMachine
	{
		[Token(Token = "0x4000006")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000007")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000008")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public EOSManager.OnAuthLoginCallback onLoginCallback;

		[Token(Token = "0x4000009")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1C0BA6C", Offset = "0x1C07A6C", Length = "0x2B4")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1C0BD20", Offset = "0x1C07D20", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000001")]
	protected static bool s_EverInitialized;

	[Token(Token = "0x4000002")]
	protected static SteamManager s_instance;

	[Token(Token = "0x4000003")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	protected bool m_bInitialized;

	[Token(Token = "0x17000001")]
	public static bool Initialized
	{
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1C0B600", Offset = "0x1C07600", Length = "0x1C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000002")]
	public static SteamManager Instance
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1C0B61C", Offset = "0x1C0761C", Length = "0x140")]
		get
		{
			return null;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1C0B75C", Offset = "0x1C0775C", Length = "0x60")]
	private static void InitOnPlayMode()
	{
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1C0B7BC", Offset = "0x1C077BC", Length = "0x70")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1C0B82C", Offset = "0x1C0782C", Length = "0x8")]
	public string GetSteamID()
	{
		return null;
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1C0B834", Offset = "0x1C07834", Length = "0x8")]
	public Task<string> GetSessionTicketTask()
	{
		return null;
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1C0B83C", Offset = "0x1C0783C", Length = "0x8")]
	public string GetSessionTicket()
	{
		return null;
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1C0B844", Offset = "0x1C07844", Length = "0x1C")]
	public void RequestAppTicket(Action<string> callback)
	{
	}

	[AsyncStateMachine(typeof(_003CStartLoginWithSteam_003Ed__13))]
	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1C0B860", Offset = "0x1C07860", Length = "0x80")]
	public void StartLoginWithSteam(EOSManager.OnAuthLoginCallback onLoginCallback)
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1C0B8E0", Offset = "0x1C078E0", Length = "0x44")]
	public void StartConnectLoginWithSteamSessionTicket(EOSManager.OnConnectLoginCallback onLoginCallback)
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1C0B924", Offset = "0x1C07924", Length = "0x44")]
	private void StartConnectLoginWithSteamSessionTicket(EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1C0B968", Offset = "0x1C07968", Length = "0x44")]
	public void StartConnectLoginWithSteamAppTicket(EOSManager.OnConnectLoginCallback onLoginCallback)
	{
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1C0B9AC", Offset = "0x1C079AC", Length = "0x44")]
	private void StartConnectLoginWithSteamAppTicket(EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1C0B9F0", Offset = "0x1C079F0", Length = "0x8")]
	public SteamManager()
	{
	}
}
