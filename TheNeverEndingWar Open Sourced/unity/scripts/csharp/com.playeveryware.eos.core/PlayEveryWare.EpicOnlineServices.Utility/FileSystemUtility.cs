using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x2000095")]
public static class FileSystemUtility
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000097")]
	private struct _003CDirectoryExistsAsync_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x4000166")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000167")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x4000168")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x4000169")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x1BEB608", Offset = "0x1BE7608", Length = "0x238")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x1BEB840", Offset = "0x1BE7840", Length = "0x68")]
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
	[Token(Token = "0x2000098")]
	private struct _003CExistsInternalAsync_003Ed__13 : IAsyncStateMachine
	{
		[Token(Token = "0x400016A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400016B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x400016C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x400016D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private UnityWebRequest _003Crequest_003E5__2;

		[Token(Token = "0x400016E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		[Token(Token = "0x400016F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<bool> _003C_003Eu__2;

		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x1BEB8A8", Offset = "0x1BE78A8", Length = "0x60C")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x1BEBEB4", Offset = "0x1BE7EB4", Length = "0x68")]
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
	[Token(Token = "0x2000099")]
	private struct _003CFileExistsAsync_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x4000170")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000171")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x4000172")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x4000173")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x1BEBF1C", Offset = "0x1BE7F1C", Length = "0x238")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x1BEC154", Offset = "0x1BE8154", Length = "0x68")]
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
	[Token(Token = "0x200009A")]
	private struct _003CWriteFileAsync_003Ed__6 : IAsyncStateMachine
	{
		[Token(Token = "0x4000174")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000175")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000176")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string filePath;

		[Token(Token = "0x4000177")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public bool createDirectory;

		[Token(Token = "0x4000178")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string content;

		[Token(Token = "0x4000179")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private StreamWriter _003Cwriter_003E5__2;

		[Token(Token = "0x400017A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private object _003C_003E7__wrap2;

		[Token(Token = "0x400017B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private int _003C_003E7__wrap3;

		[Token(Token = "0x400017C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x400017D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
		private ValueTaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60002CF")]
		[Address(RVA = "0x1BEC1BC", Offset = "0x1BE81BC", Length = "0x5F0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0x1BEC7AC", Offset = "0x1BE87AC", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x1BD6FB4", Offset = "0x1BD2FB4", Length = "0x4")]
	public static string ReadAllText(string path)
	{
		return null;
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x1BDCB08", Offset = "0x1BD8B08", Length = "0xC")]
	public static IEnumerable<string> GetFileSystemEntries(string path, string pattern, bool recursive = true)
	{
		return null;
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x1BD6BEC", Offset = "0x1BD2BEC", Length = "0x58")]
	public static string CombinePaths(params string[] paths)
	{
		return null;
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x1BDC49C", Offset = "0x1BD849C", Length = "0x58")]
	public static string GetFullPath(string path)
	{
		return null;
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x1BEAE84", Offset = "0x1BE6E84", Length = "0x58")]
	public static string GetFileName(string path)
	{
		return null;
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x1BEAEDC", Offset = "0x1BE6EDC", Length = "0x134")]
	public static void WriteFile(string filePath, string content, bool createDirectory = true)
	{
	}

	[AsyncStateMachine(typeof(_003CWriteFileAsync_003Ed__6))]
	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x1BEB018", Offset = "0x1BE7018", Length = "0xF4")]
	public static Task WriteFileAsync(string filePath, string content, bool createDirectory = true)
	{
		return null;
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x1BEB10C", Offset = "0x1BE710C", Length = "0xB4")]
	private static void CreateDirectory(DirectoryInfo dInfo)
	{
	}

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x1BDC4F4", Offset = "0x1BD84F4", Length = "0x8")]
	public static bool DirectoryExists(string path)
	{
		return false;
	}

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x1BD6FB0", Offset = "0x1BD2FB0", Length = "0x4")]
	public static bool FileExists(string path)
	{
		return false;
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x1BEB1C0", Offset = "0x1BE71C0", Length = "0x54")]
	private static bool ExistsInternal(string path, bool isDirectory = false)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CDirectoryExistsAsync_003Ed__11))]
	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x1BEB214", Offset = "0x1BE7214", Length = "0xD8")]
	public static Task<bool> DirectoryExistsAsync(string path)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CFileExistsAsync_003Ed__12))]
	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x1BD7B98", Offset = "0x1BD3B98", Length = "0xD8")]
	public static Task<bool> FileExistsAsync(string path)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CExistsInternalAsync_003Ed__13))]
	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x1BEB2EC", Offset = "0x1BE72EC", Length = "0xD8")]
	private static Task<bool> ExistsInternalAsync(string path, bool isDirectory)
	{
		return null;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x1BEB3C4", Offset = "0x1BE73C4", Length = "0x1A8")]
	public static string GetProjectPath()
	{
		return null;
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x1BEB56C", Offset = "0x1BE756C", Length = "0x8C")]
	public static void NormalizePath(ref string path)
	{
	}
}
