using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000F7")]
public class WindowsClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000F9")]
	private struct _003CAsyncInitialize_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x40002DD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002DE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HorizonStatus> _003C_003Et__builder;

		[Token(Token = "0x40002DF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string accessToken;

		[Token(Token = "0x40002E0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string appId;

		[Token(Token = "0x40002E1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string runtimeMode;

		[Token(Token = "0x40002E2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<HorizonStatus> _003C_003Eu__1;

		[Token(Token = "0x40002E3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x2F93930", Offset = "0x2F8F930", Length = "0x64C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x2F93F7C", Offset = "0x2F8FF7C", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x40002D5")]
	private const string DllName = "LibOVRPlatformImpl64_1";

	[Token(Token = "0x40002D6")]
	private static TaskCompletionSource<HorizonStatus> initTaskCompletionSource;

	[Token(Token = "0x40002D7")]
	private static HorizonStatus initStatus;

	[Token(Token = "0x40002D8")]
	private static bool runtimeIncompatible;

	[Token(Token = "0x40002D9")]
	private const string IncompatibleRuntimeMessage = "Meta XR Platform SDK v203+ is not compatible with the current PCLink/Skyline runtime. Initialization succeeded but the runtime cannot process platform requests. To unblock Play-In-Editor immediately, switch PCLink to the v201 PTC release channel.Otherwise: downgrade to Platform SDK v201, or wait for PCLink v205. ";

	[PreserveSig]
	[Token(Token = "0x600039F")]
	[Address(RVA = "0x2F92A2C", Offset = "0x2F8EA2C", Length = "0xD8")]
	public static extern int hzpsdk_Initialize(string appId, string platform, string extraSettingsJson);

	[PreserveSig]
	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x2F92B04", Offset = "0x2F8EB04", Length = "0xF0")]
	public static extern ulong hzpsdk_MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie);

	[PreserveSig]
	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x2F92BF4", Offset = "0x2F8EBF4", Length = "0x84")]
	public static extern IntPtr hzpsdk_PopMessage(ulong sessionID, bool yield);

	[PreserveSig]
	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x2F92C78", Offset = "0x2F8EC78", Length = "0x78")]
	public static extern int hzpsdk_GetMessageCount(ulong sessionID);

	[Token(Token = "0x60003A3")]
	[Address(RVA = "0x2F92CF0", Offset = "0x2F8ECF0", Length = "0x28C")]
	private static bool ProbeRuntime(int timeoutMs)
	{
		return false;
	}

	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x2F92F7C", Offset = "0x2F8EF7C", Length = "0x224")]
	public static HorizonStatus Initialize(string appId, string runtimeMode, string accessToken)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CAsyncInitialize_003Ed__11))]
	[Token(Token = "0x60003A5")]
	[Address(RVA = "0x2F931A0", Offset = "0x2F8F1A0", Length = "0x10C")]
	public static Task<HorizonStatus> AsyncInitialize(string appId, string runtimeMode, string accessToken)
	{
		return null;
	}

	[Token(Token = "0x60003A6")]
	[Address(RVA = "0x2F932AC", Offset = "0x2F8F2AC", Length = "0x98")]
	private static void ThrowIfRuntimeIncompatible()
	{
	}

	[Token(Token = "0x60003A7")]
	[Address(RVA = "0x2F93344", Offset = "0x2F8F344", Length = "0x48")]
	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		return 0uL;
	}

	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x2F9338C", Offset = "0x2F8F38C", Length = "0xC")]
	public static Message PopResponse(bool yield)
	{
		return null;
	}

	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x2F93398", Offset = "0x2F8F398", Length = "0x24C")]
	public static Message PopMessage(ulong sessionID, bool yield)
	{
		return null;
	}

	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x2F9361C", Offset = "0x2F8F61C", Length = "0x8")]
	public static int GetResponseCount()
	{
		return 0;
	}

	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x2F93624", Offset = "0x2F8F624", Length = "0x68")]
	public static int GetMessageCount(ulong sessionID)
	{
		return 0;
	}

	[Token(Token = "0x60003AC")]
	[Address(RVA = "0x2F935E4", Offset = "0x2F8F5E4", Length = "0x38")]
	public static string GetStringFromIntPtr(IntPtr ptr)
	{
		return null;
	}

	[Token(Token = "0x60003AD")]
	[Address(RVA = "0x2F9368C", Offset = "0x2F8F68C", Length = "0x8")]
	public WindowsClient()
	{
	}
}
