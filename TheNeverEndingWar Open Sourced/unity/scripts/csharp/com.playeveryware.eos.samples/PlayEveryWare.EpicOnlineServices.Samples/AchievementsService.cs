using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000051")]
public class AchievementsService : EOSService
{
	[Token(Token = "0x2000052")]
	protected struct DownloadDataCallback
	{
		[Token(Token = "0x4000179")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public byte[] data;

		[Token(Token = "0x400017A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public UnityWebRequest.Result result;
	}

	[CompilerGenerated]
	[Token(Token = "0x2000054")]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[Token(Token = "0x400017F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x4000180")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public List<PlayerAchievement> playerAchievements;

		[Token(Token = "0x6000273")]
		[Address(RVA = "0x1C23E04", Offset = "0x1C1FE04", Length = "0x8")]
		public _003C_003Ec__DisplayClass12_0()
		{
		}

		[Token(Token = "0x6000274")]
		[Address(RVA = "0x1C23E0C", Offset = "0x1C1FE0C", Length = "0x18")]
		internal Task<(Result, List<PlayerAchievement>)> _003CRefreshPlayerAchievementsAsync_003Eb__1(ProductUserId userId)
		{
			return null;
		}

		[Token(Token = "0x6000275")]
		[Address(RVA = "0x1C23E24", Offset = "0x1C1FE24", Length = "0x8")]
		internal List<PlayerAchievement> _003CRefreshPlayerAchievementsAsync_003Eb__0(ProductUserId id, List<PlayerAchievement> _)
		{
			return null;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200005C")]
	private sealed class _003CCachedAchievements_003Ed__20 : IEnumerable<DefinitionV2>, IEnumerable, IEnumerator<DefinitionV2>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000192")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000193")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private DefinitionV2 _003C_003E2__current;

		[Token(Token = "0x4000194")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x4000195")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x4000196")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
		private IEnumerator<DefinitionV2> _003C_003E7__wrap1;

		[Token(Token = "0x17000012")]
		DefinitionV2 IEnumerator<DefinitionV2>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000289")]
			[Address(RVA = "0x1C24BF0", Offset = "0x1C20BF0", Length = "0x10")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000013")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600028B")]
			[Address(RVA = "0x1C24C38", Offset = "0x1C20C38", Length = "0x64")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000285")]
		[Address(RVA = "0x1C24818", Offset = "0x1C20818", Length = "0x34")]
		public _003CCachedAchievements_003Ed__20(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x1C2484C", Offset = "0x1C2084C", Length = "0x1C")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000287")]
		[Address(RVA = "0x1C24868", Offset = "0x1C20868", Length = "0x2D8")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000288")]
		[Address(RVA = "0x1C24B40", Offset = "0x1C20B40", Length = "0xB0")]
		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x1C24C00", Offset = "0x1C20C00", Length = "0x38")]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x1C24C9C", Offset = "0x1C20C9C", Length = "0xA4")]
		IEnumerator<DefinitionV2> IEnumerable<DefinitionV2>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x1C24D40", Offset = "0x1C20D40", Length = "0x4")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200005D")]
	private sealed class _003CCachedPlayerAchievements_003Ed__22 : IEnumerable<PlayerAchievement>, IEnumerable, IEnumerator<PlayerAchievement>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000197")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000198")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private PlayerAchievement _003C_003E2__current;

		[Token(Token = "0x4000199")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x400019A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x400019B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
		private ProductUserId productUserId;

		[Token(Token = "0x400019C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
		public ProductUserId _003C_003E3__productUserId;

		[Token(Token = "0x400019D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
		private List<PlayerAchievement>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x17000014")]
		PlayerAchievement IEnumerator<PlayerAchievement>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000292")]
			[Address(RVA = "0x1C24FB0", Offset = "0x1C20FB0", Length = "0x10")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000015")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000294")]
			[Address(RVA = "0x1C24FF8", Offset = "0x1C20FF8", Length = "0x64")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x1C24D44", Offset = "0x1C20D44", Length = "0x34")]
		public _003CCachedPlayerAchievements_003Ed__22(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x1C24D78", Offset = "0x1C20D78", Length = "0x30")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000290")]
		[Address(RVA = "0x1C24DA8", Offset = "0x1C20DA8", Length = "0x1F0")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000291")]
		[Address(RVA = "0x1C24F98", Offset = "0x1C20F98", Length = "0x18")]
		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x1C24FC0", Offset = "0x1C20FC0", Length = "0x38")]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x1C2505C", Offset = "0x1C2105C", Length = "0xB4")]
		IEnumerator<PlayerAchievement> IEnumerable<PlayerAchievement>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x1C25110", Offset = "0x1C21110", Length = "0x4")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200005E")]
	private struct _003CGetAchievementIconTexture_003Ed__19 : IAsyncStateMachine
	{
		[Token(Token = "0x400019E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400019F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

		[Token(Token = "0x40001A0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001A1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001A2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public Func<DefinitionV2, string> uriSelector;

		[Token(Token = "0x40001A3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private Texture2D _003CtextureFromBytes_003E5__2;

		[Token(Token = "0x40001A4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private IEnumerator<DefinitionV2> _003C_003E7__wrap2;

		[Token(Token = "0x40001A5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private string _003Curi_003E5__4;

		[Token(Token = "0x40001A6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<byte[]> _003C_003Eu__1;

		[Token(Token = "0x6000297")]
		[Address(RVA = "0x1C25114", Offset = "0x1C21114", Length = "0x93C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x1C25A50", Offset = "0x1C21A50", Length = "0x68")]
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
	[Token(Token = "0x200005F")]
	private struct _003CGetAchievementLockedIconTexture_003Ed__18 : IAsyncStateMachine
	{
		[Token(Token = "0x40001A7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001A8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

		[Token(Token = "0x40001A9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001AA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001AB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Texture2D> _003C_003Eu__1;

		[Token(Token = "0x6000299")]
		[Address(RVA = "0x1C25AB8", Offset = "0x1C21AB8", Length = "0x2FC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x1C25DB4", Offset = "0x1C21DB4", Length = "0x68")]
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
	[Token(Token = "0x2000060")]
	private struct _003CGetAchievementUnlockedIconTexture_003Ed__17 : IAsyncStateMachine
	{
		[Token(Token = "0x40001AC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001AD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

		[Token(Token = "0x40001AE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001AF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001B0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Texture2D> _003C_003Eu__1;

		[Token(Token = "0x600029B")]
		[Address(RVA = "0x1C25E1C", Offset = "0x1C21E1C", Length = "0x2FC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x1C26118", Offset = "0x1C22118", Length = "0x68")]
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
	[Token(Token = "0x2000061")]
	private struct _003CInternalRefreshAsync_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x40001B1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001B2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001B3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001B4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private ProductUserId _003CproductUserId_003E5__2;

		[Token(Token = "0x40001B5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<List<DefinitionV2>> _003C_003Eu__1;

		[Token(Token = "0x40001B6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x600029D")]
		[Address(RVA = "0x1C26180", Offset = "0x1C22180", Length = "0x8C0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x1C26A40", Offset = "0x1C22A40", Length = "0x68")]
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
	[Token(Token = "0x2000062")]
	private struct _003COnLoggedIn_003Ed__9 : IAsyncStateMachine
	{
		[Token(Token = "0x40001B7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001B8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001B9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001BA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600029F")]
		[Address(RVA = "0x1C26AA8", Offset = "0x1C22AA8", Length = "0x1B0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x1C26C58", Offset = "0x1C22C58", Length = "0xC")]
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
	[Token(Token = "0x2000063")]
	private struct _003CRefreshPlayerAchievementsAsync_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x40001BB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001BE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		[Token(Token = "0x40001BF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public ProductUserId productUserId;

		[Token(Token = "0x40001C0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<(Result ResultCode, List<PlayerAchievement> Value)> _003C_003Eu__1;

		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x1C26C64", Offset = "0x1C22C64", Length = "0x3D0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x1C27034", Offset = "0x1C23034", Length = "0x68")]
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
	[Token(Token = "0x2000064")]
	private struct _003CUnlockAchievementAsync_003Ed__24 : IAsyncStateMachine
	{
		[Token(Token = "0x40001C1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001C2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<PlayerAchievement> _003C_003Et__builder;

		[Token(Token = "0x40001C3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001C4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001C5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<(Result ResultCode, PlayerAchievement Value)> _003C_003Eu__1;

		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x1C2709C", Offset = "0x1C2309C", Length = "0x7AC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x1C27848", Offset = "0x1C23848", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000175")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private ConcurrentDictionary<string, byte[]> _downloadCache;

	[Token(Token = "0x4000176")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	private IList<DefinitionV2> _achievements;

	[Token(Token = "0x4000177")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	private ConcurrentDictionary<ProductUserId, List<PlayerAchievement>> _playerAchievements;

	[Token(Token = "0x4000178")]
	private static readonly Lazy<AchievementsService> s_LazyInstance;

	[Token(Token = "0x17000011")]
	public static AchievementsService Instance
	{
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x1C221AC", Offset = "0x1C1E1AC", Length = "0x78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1C22224", Offset = "0x1C1E224", Length = "0x134")]
	private AchievementsService()
		: base(requiresAuthentication: false)
	{
	}

	[Conditional("ENABLE_DEBUG_ACHIEVEMENTS_SERVICE")]
	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1C22358", Offset = "0x1C1E358", Length = "0x58")]
	private static void Log(string toPrint)
	{
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1C223B0", Offset = "0x1C1E3B0", Length = "0x7C")]
	private static string ProductUserIdToString(ProductUserId productUserId)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003COnLoggedIn_003Ed__9))]
	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1C2242C", Offset = "0x1C1E42C", Length = "0x80")]
	protected override void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1C224AC", Offset = "0x1C1E4AC", Length = "0xF8")]
	protected override void Reset()
	{
	}

	[AsyncStateMachine(typeof(_003CInternalRefreshAsync_003Ed__11))]
	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1C225A4", Offset = "0x1C1E5A4", Length = "0xC4")]
	protected override Task InternalRefreshAsync()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerAchievementsAsync_003Ed__12))]
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1C22668", Offset = "0x1C1E668", Length = "0xE0")]
	private Task RefreshPlayerAchievementsAsync(ProductUserId productUserId)
	{
		return null;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1C22748", Offset = "0x1C1E748", Length = "0xA8")]
	private static AchievementsInterface GetEOSAchievementInterface()
	{
		return null;
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1C227F0", Offset = "0x1C1E7F0", Length = "0x1A0")]
	private Task<List<DefinitionV2>> QueryAchievementsAsync(ProductUserId productUserId)
	{
		return null;
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1C22990", Offset = "0x1C1E990", Length = "0x2E8")]
	private List<DefinitionV2> GetCachedAchievements()
	{
		return null;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1C22CE0", Offset = "0x1C1ECE0", Length = "0x1A8")]
	private Task<(Result, List<PlayerAchievement>)> QueryPlayerAchievementsAsync(ProductUserId productUserId)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetAchievementUnlockedIconTexture_003Ed__17))]
	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1C22E88", Offset = "0x1C1EE88", Length = "0xF8")]
	public Task<Texture2D> GetAchievementUnlockedIconTexture(string achievementId)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetAchievementLockedIconTexture_003Ed__18))]
	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1C22F80", Offset = "0x1C1EF80", Length = "0xF8")]
	public Task<Texture2D> GetAchievementLockedIconTexture(string achievementId)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetAchievementIconTexture_003Ed__19))]
	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1C23078", Offset = "0x1C1F078", Length = "0x110")]
	private Task<Texture2D> GetAchievementIconTexture(string achievementId, Func<DefinitionV2, string> uriSelector)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CCachedAchievements_003Ed__20))]
	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1C23188", Offset = "0x1C1F188", Length = "0x74")]
	public IEnumerable<DefinitionV2> CachedAchievements()
	{
		return null;
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1C231FC", Offset = "0x1C1F1FC", Length = "0xD4")]
	public DefinitionV2 GetAchievementDefinitionAtIndex(int idx)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CCachedPlayerAchievements_003Ed__22))]
	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1C232D0", Offset = "0x1C1F2D0", Length = "0x90")]
	public IEnumerable<PlayerAchievement> CachedPlayerAchievements(ProductUserId productUserId)
	{
		return null;
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x1C22C78", Offset = "0x1C1EC78", Length = "0x68")]
	public static uint GetAchievementsCount()
	{
		return 0u;
	}

	[AsyncStateMachine(typeof(_003CUnlockAchievementAsync_003Ed__24))]
	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1C23360", Offset = "0x1C1F360", Length = "0xF8")]
	public Task<PlayerAchievement> UnlockAchievementAsync(string achievementId)
	{
		return null;
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1C23458", Offset = "0x1C1F458", Length = "0x2D0")]
	private Task<(Result, PlayerAchievement)> DoUnlockAchievementAsync(ProductUserId userId, DefinitionV2 definition)
	{
		return null;
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1C23728", Offset = "0x1C1F728", Length = "0x228")]
	private static List<PlayerAchievement> GetCachedPlayerAchievements(ProductUserId productUserId)
	{
		return null;
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1C23950", Offset = "0x1C1F950", Length = "0x168")]
	private void GetAndCacheData(string uri, Action<DownloadDataCallback> callback)
	{
	}
}
