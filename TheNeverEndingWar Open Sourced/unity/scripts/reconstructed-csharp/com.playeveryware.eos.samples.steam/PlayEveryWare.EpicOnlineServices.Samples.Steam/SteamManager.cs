using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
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
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter2 = default;
			if (_003C_003E1__state != 0)
			{
				EOSManager.OnAuthLoginCallback onAuthLoginCallback = onLoginCallback;
				if (onLoginCallback != null)
				{
					nint method = ((Delegate)onAuthLoginCallback).method;
					// not recovered: Indirect call: v46.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				// not recovered: Unmanaged memory load: [3CE30C8]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v129 @ X0_v8+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v131 @ X8_v10+8]
				Action action = (Action)0;
				// not recovered: Unmanaged memory load: [v131 @ X8_v10+8]
				bool flag = (nint)0 == 0;
				object obj4 = !flag;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj5 = 0;
					object obj6 = default;
					Action action2 = new Action(obj3, (IntPtr)obj6);
					// not recovered: Unmanaged memory load: [3CE30D8]
					obj6 = 0;
					nint method = (nint)obj6;
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v275 @ X8_v27+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v275 @ X8_v27+98]
					object obj9 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					action = action2;
				}
				Task task = Task.Run(action);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					object obj10 = 0;
					NullReferenceException ex2 = ex;
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				TaskAwaiter awaiter = task.GetAwaiter();
				bool isCompleted = awaiter2.IsCompleted;
				bool flag2 = !isCompleted;
				object obj11 = !flag2;
				if (obj11 == null)
				{
					_003C_003E1__state = 0;
					object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj12 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
			}
			awaiter2.GetResult();
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1C0BD20", Offset = "0x1C07D20", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(stateMachine);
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
			SteamManager instance = Instance;
			if ((object)instance != null)
			{
				return instance.m_bInitialized;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x17000002")]
	public static SteamManager Instance
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1C0B61C", Offset = "0x1C0761C", Length = "0x140")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE30B8]
			object message = 0;
			// not recovered: Unmanaged memory load: [3CE30B0]
			object obj = 0;
			Debug.LogError(message);
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v58 @ X8_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+8]
			if ((UnityEngine.Object)0 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4940]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CE30C0]
				object obj5 = 0;
				GameObject gameObject = new GameObject((string)obj5);
				if ((object)gameObject != null)
				{
					// not recovered: Unmanaged memory load: [3CE30A8]
					object obj6 = 0;
					// not recovered: Method not found @1E8AC94
					SteamManager result = default;
					return result;
				}
				return (SteamManager)(object)new NullReferenceException();
			}
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v88 @ X8_v6+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v91 @ X8_v7+8]
			return (SteamManager)0;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1C0B75C", Offset = "0x1C0775C", Length = "0x60")]
	private static void InitOnPlayMode()
	{
		// not recovered: Unmanaged memory load: [3CE30B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v5+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v38 @ X8_v5+98]
		object obj6 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1C0B7BC", Offset = "0x1C077BC", Length = "0x70")]
	protected virtual void Awake()
	{
		// not recovered: Unmanaged memory load: [3CE30B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj4 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		m_bInitialized = true;
		// not recovered: Unmanaged memory load: [v45 @ X9_v2+98]
		object obj6 = 0;
		obj6 = 1;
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
		if (callback != null)
		{
			IntPtr method_code = ((Delegate)callback).method_code;
			IntPtr method = ((Delegate)callback).method;
			IntPtr invoke_impl = ((Delegate)callback).invoke_impl;
			// not recovered: Indirect jump: v4 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[AsyncStateMachine(typeof(_003CStartLoginWithSteam_003Ed__13))]
	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1C0B860", Offset = "0x1C07860", Length = "0x80")]
	public unsafe void StartLoginWithSteam(EOSManager.OnAuthLoginCallback onLoginCallback)
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CStartLoginWithSteam_003Ed__13 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1C0B8E0", Offset = "0x1C078E0", Length = "0x44")]
	public void StartConnectLoginWithSteamSessionTicket(EOSManager.OnConnectLoginCallback onLoginCallback)
	{
		if (onLoginCallback != null)
		{
			// not recovered: Indirect call: onLoginCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1C0B924", Offset = "0x1C07924", Length = "0x44")]
	private void StartConnectLoginWithSteamSessionTicket(EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
		if (onLoginCallback != null)
		{
			// not recovered: Indirect call: onLoginCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1C0B968", Offset = "0x1C07968", Length = "0x44")]
	public void StartConnectLoginWithSteamAppTicket(EOSManager.OnConnectLoginCallback onLoginCallback)
	{
		if (onLoginCallback != null)
		{
			// not recovered: Indirect call: onLoginCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1C0B9AC", Offset = "0x1C079AC", Length = "0x44")]
	private void StartConnectLoginWithSteamAppTicket(EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
		if (onLoginCallback != null)
		{
			// not recovered: Indirect call: onLoginCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1C0B9F0", Offset = "0x1C079F0", Length = "0x8")]
	public SteamManager()
	{
	}
}
