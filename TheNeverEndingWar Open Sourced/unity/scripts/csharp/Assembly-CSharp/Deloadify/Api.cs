using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine.Networking;

namespace Deloadify;

[Token(Token = "0x2000237")]
internal static class Api
{
	[Serializable]
	[Token(Token = "0x2000238")]
	private class Failure
	{
		[Token(Token = "0x40017AD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string error;

		[Token(Token = "0x60012B2")]
		[Address(RVA = "0x1A6D94C", Offset = "0x1A6994C", Length = "0x8")]
		public Failure()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200023A")]
	private struct _003CPost_003Ed__1<T> : IAsyncStateMachine
	{
		[Token(Token = "0x40017AF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017B0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		[Token(Token = "0x40017B1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public object body;

		[Token(Token = "0x40017B2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public string token;

		[Token(Token = "0x40017B3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public string path;

		[Token(Token = "0x40017B4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public string devKey;

		[Token(Token = "0x40017B5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private DeloadifySettings _003Csettings_003E5__2;

		[Token(Token = "0x40017B6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private string _003Curl_003E5__3;

		[Token(Token = "0x40017B7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private string _003Cjson_003E5__4;

		[Token(Token = "0x40017B8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private string _003Ccall_003E5__5;

		[Token(Token = "0x40017B9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x40017BA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private UnityWebRequest _003Crequest_003E5__6;

		[Token(Token = "0x40017BB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<bool> _003C_003Eu__2;

		[Token(Token = "0x60012B5")]
		[Address(RVA = "0x2123810", Offset = "0x211F810", Length = "0xF08")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012B6")]
		[Address(RVA = "0x2124718", Offset = "0x2120718", Length = "0x4C")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[AsyncStateMachine(typeof(_003CPost_003Ed__1<>))]
	[Token(Token = "0x60012AF")]
	[Address(RVA = "0x1EDE980", Offset = "0x1EDA980", Length = "0x114")]
	public static Task<T> Post<T>(string _1, object _2, string _3 = null, string _4 = null)
	{
		return null;
	}

	[Token(Token = "0x60012B0")]
	[Address(RVA = "0x1A6D6DC", Offset = "0x1A696DC", Length = "0x11C")]
	private static bool IsReal(string _1, string _2, string _3, UnityWebRequest _4)
	{
		return false;
	}

	[Token(Token = "0x60012B1")]
	[Address(RVA = "0x1A6D7F8", Offset = "0x1A697F8", Length = "0x154")]
	private static string ReadCode(UnityWebRequest _1)
	{
		return null;
	}
}
