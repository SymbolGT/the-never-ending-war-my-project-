using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000013")]
public class AndroidClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000015")]
	private struct _003CInitAsync_003Ed__5 : IAsyncStateMachine
	{
		[Token(Token = "0x4000012")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000013")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HorizonStatus> _003C_003Et__builder;

		[Token(Token = "0x4000014")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string AppID;

		[Token(Token = "0x4000015")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<HorizonStatus> _003C_003Eu__1;

		[Token(Token = "0x4000016")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x6000057")]
		[Address(RVA = "0x2F625FC", Offset = "0x2F5E5FC", Length = "0x5E0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x2F62BDC", Offset = "0x2F5EBDC", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x400000D")]
	private static TaskCompletionSource<HorizonStatus> initTaskCompletionSource;

	[Token(Token = "0x400000E")]
	private static HorizonStatus initStatus;

	[Token(Token = "0x400000F")]
	private static ulong globalSessionID;

	[Token(Token = "0x4000010")]
	private static AndroidJavaObject javaBridge;

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x2F60004", Offset = "0x2F5C004", Length = "0x5A4")]
	public static HorizonStatus Initialize(string AppID)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__5))]
	[Token(Token = "0x600004B")]
	[Address(RVA = "0x2F6091C", Offset = "0x2F5C91C", Length = "0xDC")]
	public static Task<HorizonStatus> InitAsync(string AppID)
	{
		return null;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x2F609F8", Offset = "0x2F5C9F8", Length = "0x48")]
	public static ulong GlobalSession()
	{
		return 0uL;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x2F60A40", Offset = "0x2F5CA40", Length = "0x48")]
	public static int GetResponseCount()
	{
		return 0;
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x2F60A88", Offset = "0x2F5CA88", Length = "0x288")]
	public static int GetMessageCount(ulong sessionID)
	{
		return 0;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x2F60D10", Offset = "0x2F5CD10", Length = "0x3D4")]
	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		return 0uL;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x2F610E4", Offset = "0x2F5D0E4", Length = "0x3D4")]
	public static ulong MakeSession(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		return 0uL;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x2F614B8", Offset = "0x2F5D4B8", Length = "0x26C")]
	public static void StopSession(ulong sessionID)
	{
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x2F61724", Offset = "0x2F5D724", Length = "0x50")]
	public static Message PopResponse(bool yield)
	{
		return null;
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x2F61774", Offset = "0x2F5D774", Length = "0x6F8")]
	public static Message PopMessage(ulong sessionID, bool yield)
	{
		return null;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x2F61FB4", Offset = "0x2F5DFB4", Length = "0x8")]
	public AndroidClient()
	{
	}
}
