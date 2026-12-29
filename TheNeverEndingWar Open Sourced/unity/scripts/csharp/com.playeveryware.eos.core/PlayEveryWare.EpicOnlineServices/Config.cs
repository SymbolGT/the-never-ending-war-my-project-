using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000027")]
public abstract class Config
{
	[Token(Token = "0x2000028")]
	private class MemberInfo
	{
		[Token(Token = "0x4000050")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public Type MemberType;

		[Token(Token = "0x4000051")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public object MemberValue;

		[Token(Token = "0x600008B")]
		[Address(RVA = "0x1BD762C", Offset = "0x1BD362C", Length = "0x228")]
		public bool Equals(MemberInfo a, MemberInfo b)
		{
			return false;
		}

		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1BD7854", Offset = "0x1BD3854", Length = "0x7C")]
		public int GetHashCode(MemberInfo memberInfo)
		{
			return 0;
		}

		[Token(Token = "0x600008D")]
		[Address(RVA = "0x1BD78D0", Offset = "0x1BD38D0", Length = "0x8")]
		public MemberInfo()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200002A")]
	private struct _003CEnsureConfigFileExistsAsync_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x4000054")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000055")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000056")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public Config _003C_003E4__this;

		[Token(Token = "0x4000057")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x6000091")]
		[Address(RVA = "0x1BD78D8", Offset = "0x1BD38D8", Length = "0x2C0")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x1BD7C70", Offset = "0x1BD3C70", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class _003CIteratePropertiesAndFields_003Ed__31<T> : IEnumerable<MemberInfo>, IEnumerable, IEnumerator<MemberInfo>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000058")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000059")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private MemberInfo _003C_003E2__current;

		[Token(Token = "0x400005A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x400005B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private BindingFlags bindingAttr;

		[Token(Token = "0x400005C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public BindingFlags _003C_003E3__bindingAttr;

		[Token(Token = "0x400005D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private T instance;

		[Token(Token = "0x400005E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public T _003C_003E3__instance;

		[Token(Token = "0x400005F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private PropertyInfo[] _003C_003E7__wrap1;

		[Token(Token = "0x4000060")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private int _003C_003E7__wrap2;

		[Token(Token = "0x4000061")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private FieldInfo[] _003C_003E7__wrap3;

		[Token(Token = "0x17000014")]
		MemberInfo IEnumerator<MemberInfo>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000096")]
			[Address(RVA = "0x211F954", Offset = "0x211B954", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000015")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000098")]
			[Address(RVA = "0x211F990", Offset = "0x211B990", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x211F640", Offset = "0x211B640", Length = "0x34")]
		public _003CIteratePropertiesAndFields_003Ed__31(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x211FA78", Offset = "0x211BA78", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x6000095")]
		[Address(RVA = "0x211F674", Offset = "0x211B674", Length = "0x2E0")]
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
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x211F95C", Offset = "0x211B95C", Length = "0x34")]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x211F998", Offset = "0x211B998", Length = "0x8C")]
		IEnumerator<MemberInfo> IEnumerable<MemberInfo>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x211FA24", Offset = "0x211BA24", Length = "0xC")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4000048")]
	protected static IDictionary<Type, Config> s_cachedConfigs;

	[Token(Token = "0x4000049")]
	private static Dictionary<Type, Func<Config>> s_factories;

	[Token(Token = "0x400004A")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	protected readonly string Filename;

	[Token(Token = "0x400004B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	protected readonly string Directory;

	[Token(Token = "0x400004C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private string _lastReadJsonString;

	[Token(Token = "0x400004D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	private readonly bool _allowDefaultIfFileNotFound;

	[Token(Token = "0x400004E")]
	private static readonly Version CURRENT_SCHEMA_VERSION;

	[JsonProperty]
	[Token(Token = "0x400004F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	private Version schemaVersion;

	[JsonIgnore]
	[Token(Token = "0x17000013")]
	public string FilePath
	{
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x1BD6E4C", Offset = "0x1BD2E4C", Length = "0x98")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1BD6AE4", Offset = "0x1BD2AE4", Length = "0x108")]
	protected Config(string filename, bool allowDefault = false)
	{
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1BD6C44", Offset = "0x1BD2C44", Length = "0x58")]
	protected Config(string filename, string directory, bool allowDefault = false)
	{
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1BD6C9C", Offset = "0x1BD2C9C", Length = "0x34")]
	private void MigrateConfigIfNeeded()
	{
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1BD6CD0", Offset = "0x1BD2CD0", Length = "0x34")]
	private void MigrateConfigIfNeededInternal()
	{
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1BD6D04", Offset = "0x1BD2D04", Length = "0x144")]
	protected virtual bool NeedsMigration()
	{
		return false;
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1BD6E48", Offset = "0x1BD2E48", Length = "0x4")]
	protected virtual void MigrateConfig()
	{
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1E4C6BC", Offset = "0x1E486BC", Length = "0xC0")]
	protected static void RegisterFactory<T>(Func<T> factory)
	{
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1E4C77C", Offset = "0x1E4877C", Length = "0x218")]
	private static bool TryGetFactory<T>(out Func<Config> factory)
	{
		factory = null;
		return false;
	}

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1E47F74", Offset = "0x1E43F74", Length = "0x268")]
	public static T Get<T>()
	{
		return default;
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1BD6EE4", Offset = "0x1BD2EE4", Length = "0xCC")]
	protected virtual void Read()
	{
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1BD6FB8", Offset = "0x1BD2FB8", Length = "0x4")]
	protected virtual void OnReadCompleted()
	{
	}

	[AsyncStateMachine(typeof(_003CEnsureConfigFileExistsAsync_003Ed__21))]
	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1BD6FBC", Offset = "0x1BD2FBC", Length = "0xC4")]
	protected virtual Task EnsureConfigFileExistsAsync()
	{
		return null;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1BD7080", Offset = "0x1BD3080", Length = "0x6C")]
	public bool IsDefault()
	{
		return false;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x1BD70EC", Offset = "0x1BD30EC", Length = "0x14")]
	public object Clone()
	{
		return null;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x1E481DC", Offset = "0x1E441DC", Length = "0x43A8")]
	private static bool IsDefault<T>(T configInstance)
	{
		return false;
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x1BD7100", Offset = "0x1BD3100", Length = "0x124")]
	private static object GetDefaultValue(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x1BD7224", Offset = "0x1BD3224", Length = "0x14C")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x1BD7370", Offset = "0x1BD3370", Length = "0xC4")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x1BD7434", Offset = "0x1BD3434", Length = "0x2C")]
	public static bool operator ==(Config left, Config right)
	{
		return false;
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x1BD7460", Offset = "0x1BD3460", Length = "0x94")]
	public static bool operator !=(Config left, Config right)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CIteratePropertiesAndFields_003Ed__31<>))]
	[Token(Token = "0x6000089")]
	[Address(RVA = "0x1E4C584", Offset = "0x1E48584", Length = "0x6C")]
	private static IEnumerable<MemberInfo> IteratePropertiesAndFields<T>(T instance, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public)
	{
		return null;
	}
}
