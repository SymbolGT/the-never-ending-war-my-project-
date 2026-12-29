using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Stats;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000008")]
public class StatsService : EOSService
{
	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[Token(Token = "0x4000019")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public List<Stat> playerStats;

		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1BEF584", Offset = "0x1BEB584", Length = "0x8")]
		public _003C_003Ec__DisplayClass11_0()
		{
		}

		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1BEF58C", Offset = "0x1BEB58C", Length = "0x8")]
		internal List<Stat> _003CRefreshPlayerStatsAsync_003Eb__0(ProductUserId id, List<Stat> previousStats)
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private struct _003CInternalRefreshAsync_003Ed__10 : IAsyncStateMachine
	{
		[Token(Token = "0x400001D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400001E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400001F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public StatsService _003C_003E4__this;

		[Token(Token = "0x4000020")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1BEF738", Offset = "0x1BEB738", Length = "0x640")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x1BEFD78", Offset = "0x1BEBD78", Length = "0x68")]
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
	[Token(Token = "0x200000E")]
	private struct _003COnLoggedIn_003Ed__8 : IAsyncStateMachine
	{
		[Token(Token = "0x4000021")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000022")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000023")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public StatsService _003C_003E4__this;

		[Token(Token = "0x4000024")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1BEFDE0", Offset = "0x1BEBDE0", Length = "0x1C4")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1BEFFA4", Offset = "0x1BEBFA4", Length = "0xC")]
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
	[Token(Token = "0x200000F")]
	private struct _003CRefreshPlayerStatsAsync_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x4000025")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000026")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000027")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ProductUserId productUserId;

		[Token(Token = "0x4000028")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

		[Token(Token = "0x4000029")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public StatsService _003C_003E4__this;

		[Token(Token = "0x400002A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<List<Stat>> _003C_003Eu__1;

		[Token(Token = "0x400002B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x600003A")]
		[Address(RVA = "0x1BEFFB0", Offset = "0x1BEBFB0", Length = "0x470")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1BF0420", Offset = "0x1BEC420", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000016")]
	private static readonly Lazy<StatsService> s_LazyInstance;

	[Token(Token = "0x4000017")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private readonly ConcurrentDictionary<ProductUserId, List<Stat>> _playerStats;

	[Token(Token = "0x17000002")]
	public static StatsService Instance
	{
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1BEE730", Offset = "0x1BEA730", Length = "0x78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x1BEE7A8", Offset = "0x1BEA7A8", Length = "0x88")]
	private StatsService()
		: base(requiresAuthentication: false)
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x1BEE830", Offset = "0x1BEA830", Length = "0xC8")]
	~StatsService()
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x1BEE8F8", Offset = "0x1BEA8F8", Length = "0x60")]
	protected override void Reset()
	{
	}

	[Conditional("ENABLE_DEBUG_STATS_SERVICE")]
	[Token(Token = "0x6000024")]
	[Address(RVA = "0x1BEE958", Offset = "0x1BEA958", Length = "0x58")]
	private static void Log(string toPrint)
	{
	}

	[AsyncStateMachine(typeof(_003COnLoggedIn_003Ed__8))]
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1BEE9B0", Offset = "0x1BEA9B0", Length = "0x80")]
	protected override void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1BEEA30", Offset = "0x1BEAA30", Length = "0xA8")]
	private static StatsInterface GetEOSStatsInterface()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CInternalRefreshAsync_003Ed__10))]
	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1BEEAD8", Offset = "0x1BEAAD8", Length = "0xC4")]
	protected override Task InternalRefreshAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerStatsAsync_003Ed__11))]
	[Token(Token = "0x6000028")]
	[Address(RVA = "0x1BEEB9C", Offset = "0x1BEAB9C", Length = "0xE4")]
	private Task RefreshPlayerStatsAsync(ProductUserId productUserId)
	{
		return null;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x1BEEC80", Offset = "0x1BEAC80", Length = "0x2BC")]
	public Task IngestStatAsync(string statName, int ingestAmount)
	{
		return null;
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x1BEEF44", Offset = "0x1BEAF44", Length = "0x254")]
	private static Task<List<Stat>> QueryPlayerStatsAsync(ProductUserId productUserId)
	{
		return null;
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1BEF1A0", Offset = "0x1BEB1A0", Length = "0x20C")]
	private static List<Stat> GetCachedPlayerStats(ProductUserId productUserId)
	{
		return null;
	}
}
