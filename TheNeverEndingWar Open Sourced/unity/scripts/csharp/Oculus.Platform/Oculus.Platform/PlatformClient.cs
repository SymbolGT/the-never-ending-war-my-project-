using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000EE")]
public class PlatformClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000EF")]
	private struct _003CInitAsync_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40002BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HorizonStatus> _003C_003Et__builder;

		[Token(Token = "0x40002BE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string AppID;

		[Token(Token = "0x40002BF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<HorizonStatus> _003C_003Eu__1;

		[Token(Token = "0x6000373")]
		[Address(RVA = "0x2F91D50", Offset = "0x2F8DD50", Length = "0x238")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x2F91F88", Offset = "0x2F8DF88", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x2F91C00", Offset = "0x2F8DC00", Length = "0x8")]
	public static HorizonStatus Initialize(string AppID, string runtimeMode = null, string accessToken = null)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__1))]
	[Token(Token = "0x6000369")]
	[Address(RVA = "0x2F91C08", Offset = "0x2F8DC08", Length = "0xD8")]
	public static Task<HorizonStatus> InitAsync(string AppID, string runtimeMode = null, string accessToken = null)
	{
		return null;
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x2F91CE0", Offset = "0x2F8DCE0", Length = "0x40")]
	public static ulong GlobalSession()
	{
		return 0uL;
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x2F91D20", Offset = "0x2F8DD20", Length = "0x8")]
	public static int GetResponseCount()
	{
		return 0;
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x2F91D28", Offset = "0x2F8DD28", Length = "0x8")]
	public static int GetMessageCount(ulong sessionID)
	{
		return 0;
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x2F877BC", Offset = "0x2F837BC", Length = "0x12C")]
	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		return 0uL;
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x2F89D1C", Offset = "0x2F85D1C", Length = "0x1EC")]
	public static ulong MakeSession(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		return 0uL;
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x2F91D30", Offset = "0x2F8DD30", Length = "0x8")]
	public static void StopSession(ulong sessionID)
	{
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x2F91D38", Offset = "0x2F8DD38", Length = "0x8")]
	public static Message PopResponse(bool yield)
	{
		return null;
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x2F91D40", Offset = "0x2F8DD40", Length = "0x8")]
	public static Message PopMessage(ulong sessionID, bool yield)
	{
		return null;
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x2F91D48", Offset = "0x2F8DD48", Length = "0x8")]
	public PlatformClient()
	{
	}
}
