using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x2000258")]
public class Guard : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000259")]
	private class Challenge
	{
		[Token(Token = "0x4001838")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string nonce;

		[Token(Token = "0x4001839")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string drill;

		[Token(Token = "0x400183A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string rules;

		[Token(Token = "0x400183B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public int[] seeds;

		[Token(Token = "0x600133F")]
		[Address(RVA = "0x1A76760", Offset = "0x1A72760", Length = "0x8")]
		public Challenge()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025A")]
	private class Accusation
	{
		[Token(Token = "0x400183C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string playerId;

		[Token(Token = "0x400183D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string kind;

		[Token(Token = "0x400183E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public float[] points;

		[Token(Token = "0x6001340")]
		[Address(RVA = "0x1A76768", Offset = "0x1A72768", Length = "0x8")]
		public Accusation()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025B")]
	private class Proof
	{
		[Token(Token = "0x400183F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string nonce;

		[Token(Token = "0x4001840")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string report;

		[Token(Token = "0x4001841")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string attestation;

		[Token(Token = "0x4001842")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string key;

		[Token(Token = "0x4001843")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string userId;

		[Token(Token = "0x4001844")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public string proof;

		[Token(Token = "0x6001341")]
		[Address(RVA = "0x1A76770", Offset = "0x1A72770", Length = "0x8")]
		public Proof()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025C")]
	private class DevName
	{
		[Token(Token = "0x4001845")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x4001846")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string version;

		[Token(Token = "0x6001342")]
		[Address(RVA = "0x1A76778", Offset = "0x1A72778", Length = "0x8")]
		public DevName()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025D")]
	private class Ticket
	{
		[Token(Token = "0x4001847")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string ticket;

		[Token(Token = "0x6001343")]
		[Address(RVA = "0x1A76780", Offset = "0x1A72780", Length = "0x8")]
		public Ticket()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025E")]
	private class Pulse
	{
		[Token(Token = "0x4001848")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public double time;

		[Token(Token = "0x4001849")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string room;

		[Token(Token = "0x400184A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string name;

		[Token(Token = "0x6001344")]
		[Address(RVA = "0x1A76788", Offset = "0x1A72788", Length = "0x8")]
		public Pulse()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025F")]
	private class Deed
	{
		[Token(Token = "0x400184B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string action;

		[Token(Token = "0x400184C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string actorId;

		[Token(Token = "0x400184D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string targetId;

		[Token(Token = "0x6001345")]
		[Address(RVA = "0x1A7546C", Offset = "0x1A7146C", Length = "0x8")]
		public Deed()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000260")]
	private class Verdict
	{
		[Token(Token = "0x400184E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public bool counted;

		[Token(Token = "0x6001346")]
		[Address(RVA = "0x1A76790", Offset = "0x1A72790", Length = "0x8")]
		public Verdict()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000261")]
	private class State
	{
		[Token(Token = "0x400184F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string mode;

		[Token(Token = "0x6001347")]
		[Address(RVA = "0x1A76798", Offset = "0x1A72798", Length = "0x8")]
		public State()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000262")]
	private class Pong
	{
		[Token(Token = "0x4001850")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public bool recheck;

		[Token(Token = "0x6001348")]
		[Address(RVA = "0x1A767A0", Offset = "0x1A727A0", Length = "0x8")]
		public Pong()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000263")]
	private class RewardId
	{
		[Token(Token = "0x4001851")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x6001349")]
		[Address(RVA = "0x1A75088", Offset = "0x1A71088", Length = "0x8")]
		public RewardId()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000264")]
	private class Board
	{
		[Token(Token = "0x4001852")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string stat;

		[Token(Token = "0x4001853")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public int count;

		[Token(Token = "0x4001854")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public Score[] players;

		[Token(Token = "0x600134A")]
		[Address(RVA = "0x1A767A8", Offset = "0x1A727A8", Length = "0x8")]
		public Board()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000265")]
	private class Players
	{
		[Token(Token = "0x4001855")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string[] ids;

		[Token(Token = "0x4001856")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string room;

		[Token(Token = "0x4001857")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public bool part;

		[Token(Token = "0x600134B")]
		[Address(RVA = "0x1A767B0", Offset = "0x1A727B0", Length = "0x8")]
		public Players()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000266")]
	private class Move
	{
		[Token(Token = "0x4001858")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string room;

		[Token(Token = "0x4001859")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string[] ids;

		[Token(Token = "0x600134C")]
		[Address(RVA = "0x1A767B8", Offset = "0x1A727B8", Length = "0x8")]
		public Move()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000267")]
	private class DeadPlayers
	{
		[Token(Token = "0x400185A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string[] dead;

		[Token(Token = "0x400185B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public bool recheck;

		[Token(Token = "0x600134D")]
		[Address(RVA = "0x1A767C0", Offset = "0x1A727C0", Length = "0x8")]
		public DeadPlayers()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000269")]
	private sealed class _003C_003Ec__DisplayClass91_0
	{
		[Token(Token = "0x400185F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public Challenge challenge;

		[Token(Token = "0x4001860")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public List<string> found;

		[Token(Token = "0x4001861")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public List<string> edited;

		[Token(Token = "0x4001862")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public List<string> earlier;

		[Token(Token = "0x4001863")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public HeadsetInfo headset;

		[Token(Token = "0x4001864")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public string folder;

		[Token(Token = "0x6001352")]
		[Address(RVA = "0x1A76B9C", Offset = "0x1A72B9C", Length = "0x8")]
		public _003C_003Ec__DisplayClass91_0()
		{
		}

		[Token(Token = "0x6001353")]
		[Address(RVA = "0x1A76BA4", Offset = "0x1A72BA4", Length = "0x324")]
		internal Report _003CProve_003Eb__0()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026A")]
	private struct _003CBeat_003Ed__94 : IAsyncStateMachine
	{
		[Token(Token = "0x4001865")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001866")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4001867")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private object _003C_003E7__wrap1;

		[Token(Token = "0x4001868")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private int _003C_003E7__wrap2;

		[Token(Token = "0x4001869")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Proof> _003C_003Eu__1;

		[Token(Token = "0x400186A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<Session> _003C_003Eu__2;

		[Token(Token = "0x400186B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__3;

		[Token(Token = "0x6001354")]
		[Address(RVA = "0x1A77928", Offset = "0x1A73928", Length = "0x864")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001355")]
		[Address(RVA = "0x1A7818C", Offset = "0x1A7418C", Length = "0x68")]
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
	[Token(Token = "0x200026B")]
	private struct _003CCall_003Ed__93<T> : IAsyncStateMachine
	{
		[Token(Token = "0x400186C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400186D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		[Token(Token = "0x400186E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public string path;

		[Token(Token = "0x400186F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public object body;

		[Token(Token = "0x4001870")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x4001871")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<T> _003C_003Eu__2;

		[Token(Token = "0x6001356")]
		[Address(RVA = "0x210F36C", Offset = "0x210B36C", Length = "0x7A4")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001357")]
		[Address(RVA = "0x210FB10", Offset = "0x210BB10", Length = "0x4C")]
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
	[Token(Token = "0x200026C")]
	private struct _003CGetDead_003Ed__75 : IAsyncStateMachine
	{
		[Token(Token = "0x4001872")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001873")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string[]> _003C_003Et__builder;

		[Token(Token = "0x4001874")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string[] ids;

		[Token(Token = "0x4001875")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public bool wholeRoom;

		[Token(Token = "0x4001876")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<DeadPlayers> _003C_003Eu__1;

		[Token(Token = "0x6001358")]
		[Address(RVA = "0x1A781F4", Offset = "0x1A741F4", Length = "0x3D4")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001359")]
		[Address(RVA = "0x1A785C8", Offset = "0x1A745C8", Length = "0x68")]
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
	[Token(Token = "0x200026D")]
	private struct _003CGetMode_003Ed__69 : IAsyncStateMachine
	{
		[Token(Token = "0x4001877")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001878")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x4001879")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<State> _003C_003Eu__1;

		[Token(Token = "0x600135A")]
		[Address(RVA = "0x1A78630", Offset = "0x1A74630", Length = "0x274")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600135B")]
		[Address(RVA = "0x1A788A4", Offset = "0x1A748A4", Length = "0x68")]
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
	[Token(Token = "0x200026E")]
	private struct _003CGetMove_003Ed__76 : IAsyncStateMachine
	{
		[Token(Token = "0x400187A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400187B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x400187C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string room;

		[Token(Token = "0x400187D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string[] ids;

		[Token(Token = "0x400187E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Move> _003C_003Eu__1;

		[Token(Token = "0x600135C")]
		[Address(RVA = "0x1A7890C", Offset = "0x1A7490C", Length = "0x2EC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600135D")]
		[Address(RVA = "0x1A78BF8", Offset = "0x1A74BF8", Length = "0x68")]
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
	[Token(Token = "0x200026F")]
	private struct _003CGetTicket_003Ed__70 : IAsyncStateMachine
	{
		[Token(Token = "0x400187F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001880")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x4001881")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<Ticket> _003C_003Eu__1;

		[Token(Token = "0x600135E")]
		[Address(RVA = "0x1A78C60", Offset = "0x1A74C60", Length = "0x294")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600135F")]
		[Address(RVA = "0x1A78EF4", Offset = "0x1A74EF4", Length = "0x68")]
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
	[Token(Token = "0x2000270")]
	private struct _003CGetTop_003Ed__73 : IAsyncStateMachine
	{
		[Token(Token = "0x4001882")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001883")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Score[]> _003C_003Et__builder;

		[Token(Token = "0x4001884")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string stat;

		[Token(Token = "0x4001885")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public int count;

		[Token(Token = "0x4001886")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Board> _003C_003Eu__1;

		[Token(Token = "0x6001360")]
		[Address(RVA = "0x1A78F5C", Offset = "0x1A74F5C", Length = "0x2E4")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001361")]
		[Address(RVA = "0x1A79240", Offset = "0x1A75240", Length = "0x68")]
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
	[Token(Token = "0x2000271")]
	private struct _003CLightScan_003Ed__89 : IAsyncStateMachine
	{
		[Token(Token = "0x4001887")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001888")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4001889")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<Report> _003C_003Eu__1;

		[Token(Token = "0x400188A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x6001362")]
		[Address(RVA = "0x1A792A8", Offset = "0x1A752A8", Length = "0x4CC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001363")]
		[Address(RVA = "0x1A79774", Offset = "0x1A75774", Length = "0x68")]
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
	[Token(Token = "0x2000272")]
	private struct _003CPeek_003Ed__87 : IAsyncStateMachine
	{
		[Token(Token = "0x400188B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400188C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400188D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<List<string>> _003C_003Eu__1;

		[Token(Token = "0x6001364")]
		[Address(RVA = "0x1A797DC", Offset = "0x1A757DC", Length = "0x3DC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001365")]
		[Address(RVA = "0x1A79BB8", Offset = "0x1A75BB8", Length = "0x68")]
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
	[Token(Token = "0x2000273")]
	private struct _003CPing_003Ed__90 : IAsyncStateMachine
	{
		[Token(Token = "0x400188E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400188F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4001890")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private int _003C_003E7__wrap1;

		[Token(Token = "0x4001891")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private ApiException _003Cerror_003E5__3;

		[Token(Token = "0x4001892")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Pong> _003C_003Eu__1;

		[Token(Token = "0x4001893")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x6001366")]
		[Address(RVA = "0x1A79C20", Offset = "0x1A75C20", Length = "0x768")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001367")]
		[Address(RVA = "0x1A7A388", Offset = "0x1A76388", Length = "0x68")]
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
	[Token(Token = "0x2000274")]
	private struct _003CProve_003Ed__91 : IAsyncStateMachine
	{
		[Token(Token = "0x4001894")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001895")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Proof> _003C_003Et__builder;

		[Token(Token = "0x4001896")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private _003C_003Ec__DisplayClass91_0 _003C_003E8__1;

		[Token(Token = "0x4001897")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private string _003Creport_003E5__2;

		[Token(Token = "0x4001898")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private string _003Ckey_003E5__3;

		[Token(Token = "0x4001899")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<Challenge> _003C_003Eu__1;

		[Token(Token = "0x400189A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<List<string>> _003C_003Eu__2;

		[Token(Token = "0x400189B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private TaskAwaiter<HeadsetInfo> _003C_003Eu__3;

		[Token(Token = "0x400189C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<Report> _003C_003Eu__4;

		[Token(Token = "0x400189D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
		private TaskAwaiter<string> _003C_003Eu__5;

		[Token(Token = "0x6001368")]
		[Address(RVA = "0x1A7A3F0", Offset = "0x1A763F0", Length = "0xC88")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001369")]
		[Address(RVA = "0x1A7B25C", Offset = "0x1A7725C", Length = "0x68")]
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
	[Token(Token = "0x2000275")]
	private struct _003CRecover_003Ed__95 : IAsyncStateMachine
	{
		[Token(Token = "0x400189E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400189F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018A0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ApiException error;

		[Token(Token = "0x40018A1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600136A")]
		[Address(RVA = "0x1A7B2C4", Offset = "0x1A772C4", Length = "0x4DC")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600136B")]
		[Address(RVA = "0x1A7B7A0", Offset = "0x1A777A0", Length = "0x68")]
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
	[Token(Token = "0x2000276")]
	private struct _003CReport_003Ed__77 : IAsyncStateMachine
	{
		[Token(Token = "0x40018A2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018A3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018A4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string playerId;

		[Token(Token = "0x40018A5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string kind;

		[Token(Token = "0x40018A6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public float[] points;

		[Token(Token = "0x40018A7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<Accusation> _003C_003Eu__1;

		[Token(Token = "0x600136C")]
		[Address(RVA = "0x1A7B808", Offset = "0x1A77808", Length = "0x368")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600136D")]
		[Address(RVA = "0x1A7BB70", Offset = "0x1A77B70", Length = "0xC")]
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
	[Token(Token = "0x2000277")]
	private struct _003CStartLogin_003Ed__82 : IAsyncStateMachine
	{
		[Token(Token = "0x40018A8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018A9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018AA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private Session _003Csession_003E5__2;

		[Token(Token = "0x40018AB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<Session> _003C_003Eu__1;

		[Token(Token = "0x40018AC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private Proof _003Cbody_003E5__3;

		[Token(Token = "0x40018AD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<string> _003C_003Eu__2;

		[Token(Token = "0x40018AE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<Proof> _003C_003Eu__3;

		[Token(Token = "0x40018AF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private Proof _003C_003E7__wrap3;

		[Token(Token = "0x600136E")]
		[Address(RVA = "0x1A7BB7C", Offset = "0x1A77B7C", Length = "0xA9C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600136F")]
		[Address(RVA = "0x1A7C7A4", Offset = "0x1A787A4", Length = "0x68")]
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
	[Token(Token = "0x2000278")]
	private struct _003CTell_003Ed__80 : IAsyncStateMachine
	{
		[Token(Token = "0x40018B0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018B1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018B2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string path;

		[Token(Token = "0x40018B3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public Deed deed;

		[Token(Token = "0x40018B4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<Verdict> _003C_003Eu__1;

		[Token(Token = "0x6001370")]
		[Address(RVA = "0x1A7C80C", Offset = "0x1A7880C", Length = "0x318")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001371")]
		[Address(RVA = "0x1A7CB24", Offset = "0x1A78B24", Length = "0xC")]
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
	[Token(Token = "0x2000279")]
	private struct _003CUpdate_003Ed__96 : IAsyncStateMachine
	{
		[Token(Token = "0x40018B5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018B6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018B7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6001372")]
		[Address(RVA = "0x1A7CB30", Offset = "0x1A78B30", Length = "0x54C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001373")]
		[Address(RVA = "0x1A7D07C", Offset = "0x1A7907C", Length = "0xC")]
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
	[Token(Token = "0x4001822")]
	private static Action<string> m_Kicked;

	[Token(Token = "0x4001828")]
	private static Guard instance;

	[Token(Token = "0x4001829")]
	private static Task login;

	[Token(Token = "0x400182A")]
	private static string token;

	[Token(Token = "0x400182B")]
	private static string userId;

	[Token(Token = "0x400182C")]
	private static DateTime newUntil;

	[Token(Token = "0x400182D")]
	private static DateTime nextBeat;

	[Token(Token = "0x400182E")]
	private static DateTime nextScan;

	[Token(Token = "0x400182F")]
	private static bool beating;

	[Token(Token = "0x4001830")]
	private static DateTime nextPeek;

	[Token(Token = "0x4001831")]
	private static readonly HashSet<string> caught;

	[Token(Token = "0x4001832")]
	private static readonly HashSet<string> reported;

	[Token(Token = "0x4001833")]
	private static List<string> sending;

	[Token(Token = "0x4001834")]
	private static readonly HashSet<string> tampered;

	[Token(Token = "0x4001835")]
	private static string rules;

	[Token(Token = "0x17000277")]
	[field: Token(Token = "0x4001823")]
	public static string PlayerId
	{
		[Token(Token = "0x600130D")]
		[Address(RVA = "0x1A741D0", Offset = "0x1A701D0", Length = "0x58")]
		get;
		[Token(Token = "0x600130E")]
		[Address(RVA = "0x1A74228", Offset = "0x1A70228", Length = "0x68")]
		private set;
	}

	[Token(Token = "0x17000278")]
	[field: Token(Token = "0x4001824")]
	public static string Stage
	{
		[Token(Token = "0x600130F")]
		[Address(RVA = "0x1A74290", Offset = "0x1A70290", Length = "0x58")]
		get;
		[Token(Token = "0x6001310")]
		[Address(RVA = "0x1A742E8", Offset = "0x1A702E8", Length = "0x68")]
		private set;
	}

	[Token(Token = "0x17000279")]
	[field: Token(Token = "0x4001825")]
	public static float Progress
	{
		[Token(Token = "0x6001311")]
		[Address(RVA = "0x1A74350", Offset = "0x1A70350", Length = "0x58")]
		get;
		[Token(Token = "0x6001312")]
		[Address(RVA = "0x1A743A8", Offset = "0x1A703A8", Length = "0x64")]
		private set;
	}

	[Token(Token = "0x1700027A")]
	[field: Token(Token = "0x4001826")]
	public static string PlayerName
	{
		[Token(Token = "0x6001313")]
		[Address(RVA = "0x1A7440C", Offset = "0x1A7040C", Length = "0x58")]
		get;
		[Token(Token = "0x6001314")]
		[Address(RVA = "0x1A74464", Offset = "0x1A70464", Length = "0x68")]
		set;
	}

	[Token(Token = "0x1700027B")]
	public static bool LoggedIn
	{
		[Token(Token = "0x6001315")]
		[Address(RVA = "0x1A73550", Offset = "0x1A6F550", Length = "0x60")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700027C")]
	[field: Token(Token = "0x4001827")]
	public static bool UpdateSoon
	{
		[Token(Token = "0x6001316")]
		[Address(RVA = "0x1A744CC", Offset = "0x1A704CC", Length = "0x58")]
		get;
		[Token(Token = "0x6001317")]
		[Address(RVA = "0x1A74524", Offset = "0x1A70524", Length = "0x60")]
		private set;
	}

	[Token(Token = "0x1700027D")]
	public static bool IsNew
	{
		[Token(Token = "0x6001318")]
		[Address(RVA = "0x1A74584", Offset = "0x1A70584", Length = "0x90")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700027E")]
	public static TimeSpan WaitLeft
	{
		[Token(Token = "0x6001319")]
		[Address(RVA = "0x1A74614", Offset = "0x1A70614", Length = "0xF8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700027F")]
	[field: Token(Token = "0x4001836")]
	internal static string VaultKey
	{
		[Token(Token = "0x600131A")]
		[Address(RVA = "0x1A7470C", Offset = "0x1A7070C", Length = "0x58")]
		get;
		[Token(Token = "0x600131B")]
		[Address(RVA = "0x1A74764", Offset = "0x1A70764", Length = "0x68")]
		private set;
	}

	[Token(Token = "0x17000280")]
	[field: Token(Token = "0x4001837")]
	internal static string Room
	{
		[Token(Token = "0x600131C")]
		[Address(RVA = "0x1A747CC", Offset = "0x1A707CC", Length = "0x58")]
		get;
		[Token(Token = "0x600131D")]
		[Address(RVA = "0x1A74824", Offset = "0x1A70824", Length = "0x68")]
		set;
	}

	[Token(Token = "0x14000005")]
	public static event Action<string> Kicked
	{
		[CompilerGenerated]
		[Token(Token = "0x600130B")]
		[Address(RVA = "0x1A73FE8", Offset = "0x1A6FFE8", Length = "0xF4")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x600130C")]
		[Address(RVA = "0x1A740DC", Offset = "0x1A700DC", Length = "0xF4")]
		remove
		{
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600131E")]
	[Address(RVA = "0x1A7488C", Offset = "0x1A7088C", Length = "0x37C")]
	private static void Clear()
	{
	}

	[Token(Token = "0x600131F")]
	[Address(RVA = "0x1A74C08", Offset = "0x1A70C08", Length = "0xE4")]
	private static void Step(string _1, float _2)
	{
	}

	[Token(Token = "0x6001320")]
	[Address(RVA = "0x1A74CEC", Offset = "0x1A70CEC", Length = "0x94")]
	public static Task Login()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetMode_003Ed__69))]
	[Token(Token = "0x6001321")]
	[Address(RVA = "0x1A74E34", Offset = "0x1A70E34", Length = "0xC4")]
	public static Task<string> GetMode()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetTicket_003Ed__70))]
	[Token(Token = "0x6001322")]
	[Address(RVA = "0x1A74EF8", Offset = "0x1A70EF8", Length = "0xC4")]
	public static Task<string> GetTicket()
	{
		return null;
	}

	[Token(Token = "0x6001323")]
	[Address(RVA = "0x1A74FBC", Offset = "0x1A70FBC", Length = "0xCC")]
	public static Task<Reward> Claim(string _1)
	{
		return null;
	}

	[Token(Token = "0x6001324")]
	[Address(RVA = "0x1A75090", Offset = "0x1A71090", Length = "0x80")]
	public static Task<Profile> GetProfile()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetTop_003Ed__73))]
	[Token(Token = "0x6001325")]
	[Address(RVA = "0x1A75110", Offset = "0x1A71110", Length = "0xEC")]
	public static Task<Score[]> GetTop(string _1, int _2 = 10)
	{
		return null;
	}

	[Token(Token = "0x6001326")]
	[Address(RVA = "0x1A72B08", Offset = "0x1A6EB08", Length = "0x58")]
	public static Task<string[]> GetDead(string[] _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetDead_003Ed__75))]
	[Token(Token = "0x6001327")]
	[Address(RVA = "0x1A71FBC", Offset = "0x1A6DFBC", Length = "0xF0")]
	internal static Task<string[]> GetDead(string[] _1, bool _2)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetMove_003Ed__76))]
	[Token(Token = "0x6001328")]
	[Address(RVA = "0x1A751FC", Offset = "0x1A711FC", Length = "0xF8")]
	public static Task<string> GetMove(string _1, string[] _2)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CReport_003Ed__77))]
	[Token(Token = "0x6001329")]
	[Address(RVA = "0x1A752F4", Offset = "0x1A712F4", Length = "0xB0")]
	public static void Report(string _1, string _2, float[] _3 = null)
	{
	}

	[Token(Token = "0x600132A")]
	[Address(RVA = "0x1A753A4", Offset = "0x1A713A4", Length = "0xC8")]
	public static void Act(string _1, string _2)
	{
	}

	[Token(Token = "0x600132B")]
	[Address(RVA = "0x1A75504", Offset = "0x1A71504", Length = "0xE4")]
	public static void Saw(string _1, string _2, string _3)
	{
	}

	[AsyncStateMachine(typeof(_003CTell_003Ed__80))]
	[Token(Token = "0x600132C")]
	[Address(RVA = "0x1A75474", Offset = "0x1A71474", Length = "0x90")]
	private static void Tell(string _1, Deed _2)
	{
	}

	[Token(Token = "0x600132D")]
	[Address(RVA = "0x1A755E8", Offset = "0x1A715E8", Length = "0x1D8")]
	internal static void Tampered(string _1)
	{
	}

	[AsyncStateMachine(typeof(_003CStartLogin_003Ed__82))]
	[Token(Token = "0x600132E")]
	[Address(RVA = "0x1A74D80", Offset = "0x1A70D80", Length = "0xB4")]
	private static Task StartLogin()
	{
		return null;
	}

	[Token(Token = "0x600132F")]
	[Address(RVA = "0x1A757C0", Offset = "0x1A717C0", Length = "0x38")]
	private static Task<Session> DevLogin()
	{
		return null;
	}

	[Token(Token = "0x6001330")]
	[Address(RVA = "0x1A757F8", Offset = "0x1A717F8", Length = "0x1D4")]
	private static void Use(Session _1)
	{
	}

	[Token(Token = "0x6001331")]
	[Address(RVA = "0x1A759CC", Offset = "0x1A719CC", Length = "0xB8")]
	private static void PlanScan()
	{
	}

	[Token(Token = "0x6001332")]
	[Address(RVA = "0x1A75A84", Offset = "0x1A71A84", Length = "0xB0")]
	private static void PlanPeek()
	{
	}

	[AsyncStateMachine(typeof(_003CPeek_003Ed__87))]
	[Token(Token = "0x6001333")]
	[Address(RVA = "0x1A75B34", Offset = "0x1A71B34", Length = "0xB0")]
	private static Task Peek()
	{
		return null;
	}

	[Token(Token = "0x6001334")]
	[Address(RVA = "0x1A75BE4", Offset = "0x1A71BE4", Length = "0x264")]
	private static void Keep(List<string> _1)
	{
	}

	[AsyncStateMachine(typeof(_003CLightScan_003Ed__89))]
	[Token(Token = "0x6001335")]
	[Address(RVA = "0x1A75E48", Offset = "0x1A71E48", Length = "0xB0")]
	private static Task LightScan()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CPing_003Ed__90))]
	[Token(Token = "0x6001336")]
	[Address(RVA = "0x1A75EF8", Offset = "0x1A71EF8", Length = "0xB0")]
	private static Task Ping()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CProve_003Ed__91))]
	[Token(Token = "0x6001337")]
	[Address(RVA = "0x1A75FA8", Offset = "0x1A71FA8", Length = "0xC8")]
	private static Task<Proof> Prove()
	{
		return null;
	}

	[Token(Token = "0x6001338")]
	[Address(RVA = "0x1A76070", Offset = "0x1A72070", Length = "0x334")]
	private static string Bind(string _1, string _2, string _3)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCall_003Ed__93<>))]
	[Token(Token = "0x6001339")]
	[Address(RVA = "0x1E8C768", Offset = "0x1E88768", Length = "0xD8")]
	private static Task<T> Call<T>(string _1, object _2)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CBeat_003Ed__94))]
	[Token(Token = "0x600133A")]
	[Address(RVA = "0x1A763A4", Offset = "0x1A723A4", Length = "0xB4")]
	private static Task Beat()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRecover_003Ed__95))]
	[Token(Token = "0x600133B")]
	[Address(RVA = "0x1A76458", Offset = "0x1A72458", Length = "0xC4")]
	private static Task Recover(ApiException _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUpdate_003Ed__96))]
	[Token(Token = "0x600133C")]
	[Address(RVA = "0x1A7651C", Offset = "0x1A7251C", Length = "0x60")]
	private void Update()
	{
	}

	[Token(Token = "0x600133D")]
	[Address(RVA = "0x1A7657C", Offset = "0x1A7257C", Length = "0x8")]
	public Guard()
	{
	}
}
