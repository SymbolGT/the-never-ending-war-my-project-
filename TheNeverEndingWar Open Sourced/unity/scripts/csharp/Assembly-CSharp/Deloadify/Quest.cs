using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Oculus.Platform;
using Oculus.Platform.Models;

namespace Deloadify;

[Token(Token = "0x2000281")]
internal static class Quest
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000284")]
	private struct _003CGetProof_003Ed__2 : IAsyncStateMachine
	{
		[Token(Token = "0x40018ED")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018EE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40018EF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<UserProof> _003C_003Eu__1;

		[Token(Token = "0x600139F")]
		[Address(RVA = "0x1A7F8E4", Offset = "0x1A7B8E4", Length = "0x25C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013A0")]
		[Address(RVA = "0x1A7FB40", Offset = "0x1A7BB40", Length = "0x68")]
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
	[Token(Token = "0x2000285")]
	private struct _003CGetUser_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40018F0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018F1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40018F2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<PlatformInitialize> _003C_003Eu__1;

		[Token(Token = "0x40018F3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x40018F4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<User> _003C_003Eu__3;

		[Token(Token = "0x60013A1")]
		[Address(RVA = "0x1A7FBA8", Offset = "0x1A7BBA8", Length = "0x51C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013A2")]
		[Address(RVA = "0x1A800C4", Offset = "0x1A7C0C4", Length = "0x68")]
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
	[Token(Token = "0x2000286")]
	private struct _003CLimit_003Ed__5<T> : IAsyncStateMachine
	{
		[Token(Token = "0x40018F5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018F6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		[Token(Token = "0x40018F7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public Task<T> task;

		[Token(Token = "0x40018F8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<Task> _003C_003Eu__1;

		[Token(Token = "0x40018F9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<T> _003C_003Eu__2;

		[Token(Token = "0x60013A3")]
		[Address(RVA = "0x21200B0", Offset = "0x211C0B0", Length = "0x464")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013A4")]
		[Address(RVA = "0x2120514", Offset = "0x211C514", Length = "0x4C")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[Token(Token = "0x40018E9")]
	private static bool ready;

	[Token(Token = "0x40018EA")]
	private const int Seconds = 30;

	[AsyncStateMachine(typeof(_003CGetUser_003Ed__1))]
	[Token(Token = "0x6001394")]
	[Address(RVA = "0x1A7C618", Offset = "0x1A78618", Length = "0xC8")]
	public static Task<string> GetUser()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetProof_003Ed__2))]
	[Token(Token = "0x6001395")]
	[Address(RVA = "0x1A7C6E0", Offset = "0x1A786E0", Length = "0xC4")]
	public static Task<string> GetProof()
	{
		return null;
	}

	[Token(Token = "0x6001396")]
	[Address(RVA = "0x1A7B20C", Offset = "0x1A7720C", Length = "0x50")]
	public static Task<string> Attest(string _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLimit_003Ed__5<>))]
	[Token(Token = "0x6001397")]
	[Address(RVA = "0x1FBF31C", Offset = "0x1FBB31C", Length = "0xC0")]
	internal static Task<T> Limit<T>(Task<T> _1)
	{
		return null;
	}

	[Token(Token = "0x6001398")]
	[Address(RVA = "0x1FBF7B0", Offset = "0x1FBB7B0", Length = "0xD4")]
	private static Task<T> Run<T>(Request<T> _1)
	{
		return null;
	}

	[Token(Token = "0x6001399")]
	[Address(RVA = "0x1A7F64C", Offset = "0x1A7B64C", Length = "0x138")]
	private static Task Run(Request _1)
	{
		return null;
	}

	[Token(Token = "0x600139A")]
	[Address(RVA = "0x1A7F78C", Offset = "0x1A7B78C", Length = "0xEC")]
	private static ApiException Fail(Message _1)
	{
		return null;
	}
}
