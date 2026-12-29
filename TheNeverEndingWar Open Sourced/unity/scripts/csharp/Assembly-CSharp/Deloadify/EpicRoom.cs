using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.Events;

namespace Deloadify;

[Token(Token = "0x2000249")]
public class EpicRoom : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200024A")]
	public class PlayerEvent : UnityEvent<string>
	{
		[Token(Token = "0x60012EB")]
		[Address(RVA = "0x1A719F0", Offset = "0x1A6D9F0", Length = "0x8")]
		public PlayerEvent()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200024C")]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[Token(Token = "0x40017F9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public Task<bool> task;

		[Token(Token = "0x60012F2")]
		[Address(RVA = "0x1A71B08", Offset = "0x1A6DB08", Length = "0x8")]
		public _003C_003Ec__DisplayClass16_0()
		{
		}

		[Token(Token = "0x60012F3")]
		[Address(RVA = "0x1A71B10", Offset = "0x1A6DB10", Length = "0x18")]
		internal bool _003CWatch_003Eb__2()
		{
			return false;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200024D")]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		[Token(Token = "0x40017FA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string[] dead;

		[Token(Token = "0x40017FB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public Func<ProductUserId, bool> _003C_003E9__0;

		[Token(Token = "0x60012F4")]
		[Address(RVA = "0x1A71B28", Offset = "0x1A6DB28", Length = "0x8")]
		public _003C_003Ec__DisplayClass21_0()
		{
		}

		[Token(Token = "0x60012F5")]
		[Address(RVA = "0x1A71B30", Offset = "0x1A6DB30", Length = "0x6C")]
		internal bool _003CCheckAll_003Eb__0(ProductUserId _1)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200024E")]
	private struct _003CCheck_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x40017FC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017FD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x40017FE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ProductUserId player;

		[Token(Token = "0x40017FF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private string _003Cid_003E5__2;

		[Token(Token = "0x4001800")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<string[]> _003C_003Eu__1;

		[Token(Token = "0x60012F6")]
		[Address(RVA = "0x1A71B9C", Offset = "0x1A6DB9C", Length = "0x3A0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012F7")]
		[Address(RVA = "0x1A7215C", Offset = "0x1A6E15C", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200024F")]
	private struct _003CCheckAll_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x4001801")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001802")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x4001803")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string[] ids;

		[Token(Token = "0x4001804")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		[Token(Token = "0x4001805")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public EpicRoom _003C_003E4__this;

		[Token(Token = "0x4001806")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public List<ProductUserId> members;

		[Token(Token = "0x4001807")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		public ProductUserId owner;

		[Token(Token = "0x4001808")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private string _003Croom_003E5__2;

		[Token(Token = "0x4001809")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<string[]> _003C_003Eu__1;

		[Token(Token = "0x60012F8")]
		[Address(RVA = "0x1A721C4", Offset = "0x1A6E1C4", Length = "0x944")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012F9")]
		[Address(RVA = "0x1A72C68", Offset = "0x1A6EC68", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000250")]
	private struct _003CCheckPeer_003Ed__18 : IAsyncStateMachine
	{
		[Token(Token = "0x400180A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400180B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400180C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public ProductUserId player;

		[Token(Token = "0x400180D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60012FA")]
		[Address(RVA = "0x1A72CD0", Offset = "0x1A6ECD0", Length = "0x34C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012FB")]
		[Address(RVA = "0x1A7301C", Offset = "0x1A6F01C", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000251")]
	private sealed class _003CWatch_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400180E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400180F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4001810")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public EpicRoom _003C_003E4__this;

		[Token(Token = "0x4001811")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

		[Token(Token = "0x4001812")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private float _003Cnext_003E5__2;

		[Token(Token = "0x4001813")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private string _003Croom_003E5__3;

		[Token(Token = "0x4001814")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private string _003Cknown_003E5__4;

		[Token(Token = "0x17000274")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60012FF")]
			[Address(RVA = "0x1A735B0", Offset = "0x1A6F5B0", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000275")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6001301")]
			[Address(RVA = "0x1A735F0", Offset = "0x1A6F5F0", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60012FC")]
		[Address(RVA = "0x1A70E9C", Offset = "0x1A6CE9C", Length = "0x28")]
		public _003CWatch_003Ed__16(int _1)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x60012FD")]
		[Address(RVA = "0x1A73028", Offset = "0x1A6F028", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x60012FE")]
		[Address(RVA = "0x1A7302C", Offset = "0x1A6F02C", Length = "0x524")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001300")]
		[Address(RVA = "0x1A735B8", Offset = "0x1A6F5B8", Length = "0x38")]
		void IEnumerator.Reset()
		{
		}
	}

	[Token(Token = "0x40017EC")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	public float checkSeconds;

	[Token(Token = "0x40017ED")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x24")]
	public bool leaveUnsafe;

	[Token(Token = "0x40017EE")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	public PlayerEvent onUntrusted;

	[Token(Token = "0x40017EF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	public UnityEvent onUnsafeRoom;

	[Token(Token = "0x40017F0")]
	private const float RetrySeconds = 5f;

	[Token(Token = "0x40017F1")]
	private static string lobby;

	[Token(Token = "0x40017F2")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	private readonly HashSet<string> warned;

	[Token(Token = "0x40017F3")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	private ulong watcher;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x60012DA")]
	[Address(RVA = "0x1A7070C", Offset = "0x1A6C70C", Length = "0x78")]
	private static void Clear()
	{
	}

	[Token(Token = "0x60012DB")]
	[Address(RVA = "0x1A70784", Offset = "0x1A6C784", Length = "0x100")]
	public static void Enter(string _1)
	{
	}

	[Token(Token = "0x60012DC")]
	[Address(RVA = "0x1A708E4", Offset = "0x1A6C8E4", Length = "0x114")]
	public static void Leave()
	{
	}

	[AsyncStateMachine(typeof(_003CCheck_003Ed__12))]
	[Token(Token = "0x60012DD")]
	[Address(RVA = "0x1A70A84", Offset = "0x1A6CA84", Length = "0xDC")]
	public static Task<bool> Check(ProductUserId _1)
	{
		return null;
	}

	[Token(Token = "0x60012DE")]
	[Address(RVA = "0x1A70B60", Offset = "0x1A6CB60", Length = "0x28")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60012DF")]
	[Address(RVA = "0x1A70BF4", Offset = "0x1A6CBF4", Length = "0x84")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60012E0")]
	[Address(RVA = "0x1A70C78", Offset = "0x1A6CC78", Length = "0x224")]
	private static void LeaveLobby()
	{
	}

	[IteratorStateMachine(typeof(_003CWatch_003Ed__16))]
	[Token(Token = "0x60012E1")]
	[Address(RVA = "0x1A70B88", Offset = "0x1A6CB88", Length = "0x6C")]
	private IEnumerator Watch()
	{
		return null;
	}

	[Token(Token = "0x60012E2")]
	[Address(RVA = "0x1A70EC4", Offset = "0x1A6CEC4", Length = "0x13C")]
	private void WatchPeers()
	{
	}

	[AsyncStateMachine(typeof(_003CCheckPeer_003Ed__18))]
	[Token(Token = "0x60012E3")]
	[Address(RVA = "0x1A71000", Offset = "0x1A6D000", Length = "0x80")]
	private void CheckPeer(ProductUserId _1)
	{
	}

	[Token(Token = "0x60012E4")]
	[Address(RVA = "0x1A71080", Offset = "0x1A6D080", Length = "0xFC")]
	private static void Close(ProductUserId _1)
	{
	}

	[Token(Token = "0x60012E5")]
	[Address(RVA = "0x1A7117C", Offset = "0x1A6D17C", Length = "0x32C")]
	private static List<ProductUserId> ReadMembers(out ProductUserId _1)
	{
		_1 = null;
		return null;
	}

	[AsyncStateMachine(typeof(_003CCheckAll_003Ed__21))]
	[Token(Token = "0x60012E6")]
	[Address(RVA = "0x1A714A8", Offset = "0x1A6D4A8", Length = "0x12C")]
	private Task<bool> CheckAll(List<ProductUserId> _1, string[] _2, ProductUserId _3)
	{
		return null;
	}

	[Token(Token = "0x60012E7")]
	[Address(RVA = "0x1A715D4", Offset = "0x1A6D5D4", Length = "0x30C")]
	private void Remove(ProductUserId _1, ProductUserId _2)
	{
	}

	[Token(Token = "0x60012E8")]
	[Address(RVA = "0x1A718E0", Offset = "0x1A6D8E0", Length = "0x110")]
	public EpicRoom()
	{
	}
}
