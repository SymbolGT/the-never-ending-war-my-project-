using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PlayEveryWare.Common;
using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;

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
			bool result;
			if (a != null && b != null)
			{
				if (a.MemberType != b.MemberType)
				{
					goto IL_005f;
				}
				bool flag = a.MemberValue == null;
				object obj = !flag;
				if (obj == null && b.MemberValue == null)
				{
					goto IL_047b;
				}
				if ((object)a.MemberType != null)
				{
					if (!a.MemberType.IsValueType)
					{
						// not recovered: Unmanaged memory load: [3CE1110]
						object obj2 = 0;
						Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj2);
						if (a.MemberType == typeFromHandle)
						{
							object memberValue = a.MemberValue;
							if (a.MemberValue != null)
							{
								// not recovered: Unmanaged memory load: [3CD4DC0]
								object obj3 = 0;
								object obj4 = obj3;
								nint num = (nint)memberValue;
								// not recovered: Unmanaged memory load: [v153 @ X8_v28 (Il2CppClass<System.Object>)+128]
								nint num2 = 0;
								// not recovered: Unmanaged memory load: [v146 @ X1_v15+128]
								bool flag2 = num2 < 0;
								object obj5 = !flag2;
								object obj6 = ~obj5;
								if (obj6 == null)
								{
									// not recovered: Unmanaged memory load: [v153 @ X8_v28 (Il2CppClass<System.Object>)+A8]
									nint num3 = 0;
									// not recovered: Unmanaged memory load: [v146 @ X1_v15+128]
									object obj7 = num3 + 0;
									// not recovered: Unmanaged memory load: [v362 @ X8_v30-8]
									if (0 == (nint)obj4)
									{
										// not recovered: Unmanaged memory load: [v149 @ X0_v37 (System.Object)+18]
										bool flag3 = (nint)0 == 0;
										object obj8 = !flag3;
										if (obj8 != null)
										{
											goto IL_005f;
										}
										result = b.MemberValue == null;
										goto IL_0555;
									}
								}
							}
							else
							{
								object memberValue2 = b.MemberValue;
								if (b.MemberValue == null)
								{
									goto IL_0517;
								}
								// not recovered: Unmanaged memory load: [3CD4DC0]
								object obj9 = 0;
								object obj10 = obj9;
								nint num4 = (nint)memberValue2;
								// not recovered: Unmanaged memory load: [v155 @ X8_v21 (Il2CppClass<System.Object>)+128]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v80 @ X1_v14+128]
								bool flag4 = num5 < 0;
								object obj11 = !flag4;
								object obj12 = ~obj11;
								if (obj12 == null)
								{
									// not recovered: Unmanaged memory load: [v155 @ X8_v21 (Il2CppClass<System.Object>)+A8]
									nint num6 = 0;
									// not recovered: Unmanaged memory load: [v80 @ X1_v14+128]
									object obj13 = num6 + 0;
									// not recovered: Unmanaged memory load: [v370 @ X8_v23-8]
									if (0 == (nint)obj10)
									{
										// not recovered: Unmanaged memory load: [v85 @ X0_v38 (System.Object)+18]
										bool flag5 = (nint)0 == 0;
										object obj14 = !flag5;
										if (obj14 == null)
										{
											goto IL_047b;
										}
										goto IL_0517;
									}
								}
							}
							goto IL_0525;
						}
						// not recovered: Unmanaged memory load: [3CE1118]
						object obj15 = 0;
						Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj15);
						if (a.MemberType == typeFromHandle2)
						{
							object memberValue3 = b.MemberValue;
							string value;
							if (b.MemberValue != null)
							{
								// not recovered: Unmanaged memory load: [3CE0FF0]
								object obj16 = 0;
								value = (string)((memberValue3 != obj16) ? null : b.MemberValue);
							}
							else
							{
								value = null;
							}
							if (string.IsNullOrEmpty(value))
							{
								object memberValue4 = a.MemberValue;
								string value2;
								if (a.MemberValue != null)
								{
									// not recovered: Unmanaged memory load: [3CE0FF0]
									object obj17 = 0;
									value2 = (string)((memberValue4 != obj17) ? null : a.MemberValue);
								}
								else
								{
									value2 = null;
								}
								return string.IsNullOrEmpty(value2);
							}
							goto IL_005f;
						}
					}
					object obj18 = a.MemberValue - b.MemberValue;
					result = obj18 == null;
					goto IL_0555;
				}
			}
			goto IL_0517;
			IL_0517:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0525;
			IL_005f:
			return false;
			IL_0525:
			InvalidCastException ex2 = new InvalidCastException();
			return (byte)(int)ex2 != 0;
			IL_047b:
			return true;
			IL_0555:
			return result;
		}

		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1BD7854", Offset = "0x1BD3854", Length = "0x7C")]
		public int GetHashCode(MemberInfo memberInfo)
		{
			if (memberInfo != null)
			{
				return HashCode.Combine((System.__Canon)(object)memberInfo.MemberType, (System.__Canon)memberInfo.MemberValue);
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}

		[Token(Token = "0x600008D")]
		[Address(RVA = "0x1BD78D0", Offset = "0x1BD38D0", Length = "0x8")]
		public MemberInfo()
		{
		}
	}

	[Serializable]
	[CompilerGenerated]
	[Token(Token = "0x2000029")]
	private sealed class _003C_003Ec__24<T>
	{
		[Token(Token = "0x4000052")]
		public static readonly _003C_003Ec__24<T> _003C_003E9;

		[Token(Token = "0x4000053")]
		public static Func<MemberInfo, bool> _003C_003E9__24_0;

		[Token(Token = "0x600008E")]
		[Address(RVA = "0x2101E18", Offset = "0x20FDE18", Length = "0x5C")]
		static _003C_003Ec__24()
		{
			ArgumentNullException ex = (ArgumentNullException)0;
			object obj = new object();
			nint num = 0;
			IntPtr intPtr = num;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Config+<>c__24`1::.cctor>>)+98]
			object obj2 = 0;
			obj2 = obj;
			nint num2 = 0;
			IntPtr intPtr2 = num2;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x600008F")]
		[Address(RVA = "0x2101E74", Offset = "0x20FDE74", Length = "0x8")]
		public _003C_003Ec__24()
		{
		}

		[Token(Token = "0x6000090")]
		[Address(RVA = "0x2101E7C", Offset = "0x20FDE7C", Length = "0x74")]
		internal bool _003CIsDefault_003Eb__24_0(MemberInfo mInfo)
		{
			if (mInfo != null)
			{
				object defaultValue = GetDefaultValue(mInfo.MemberType);
				object obj = defaultValue - mInfo.MemberValue;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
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
		private unsafe void MoveNext()
		{
			Config config = _003C_003E4__this;
			TaskAwaiter<bool> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				if ((object)_003C_003E4__this != null)
				{
					string filePath = _003C_003E4__this.FilePath;
					Task<bool> task = FileSystemUtility.FileExistsAsync(filePath);
					if (task != null)
					{
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj2 = default;
						object obj = obj2 & 1;
						bool flag = obj == null;
						object obj3 = !flag;
						TaskAwaiter<bool> awaiter = default;
						taskAwaiter = awaiter;
						if (obj3 == null)
						{
							_003C_003E1__state = 0;
							object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj4 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_03a9;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_01bd;
			}
			_003C_003Eu__1 = (TaskAwaiter<bool>)0;
			_003C_003E1__state = -1;
			taskAwaiter = _003C_003Eu__1;
			goto IL_03a9;
			IL_01bd:
			throw new NullReferenceException();
			IL_03a9:
			bool result = taskAwaiter.GetResult();
			bool flag2 = !result;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				bool flag3 = (object)_003C_003E4__this == null;
				nint num = unchecked((nint)null);
				if (flag3)
				{
					goto IL_01bd;
				}
				bool flag4 = (byte)(~(config._allowDefaultIfFileNotFound ? 1u : 0u)) != 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					string filePath2 = _003C_003E4__this.FilePath;
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					string text = default;
					string text2 = default;
					string message = text + filePath2 + text2;
					// not recovered: Method not found @18338E0
					FileNotFoundException ex3 = new FileNotFoundException(message);
					// not recovered: Method not found @18338E0
					ArgumentNullException ex4 = new ArgumentNullException();
					object obj6 = default;
					bool flag5 = (nint)obj6 != 1;
					object obj7 = 0;
					object obj8 = obj6;
					ArgumentNullException ex5 = ex4;
					if (!flag5)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj9 = 0;
						object obj11 = default;
						object obj10 = obj11;
						// not recovered: Method not found @1834088
						object obj13 = default;
						object obj12 = obj13 & 1;
						if (obj12 != null)
						{
							object obj14 = 0;
							object obj16 = default;
							object obj15 = (object)(&obj16);
							object obj17 = 0;
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [v268 @ X20_v9+v145 @ X22_v1*8]
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj18 = obj11;
						obj8 = 61775872 + 568;
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						obj7 = 0;
						ArgumentNullException ex6 = default;
						ex5 = ex6;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
			}
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x1BD7C70", Offset = "0x1BD3C70", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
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
				return _003C_003E2__current;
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
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x211F640", Offset = "0x211B640", Length = "0x34")]
		public _003CIteratePropertiesAndFields_003Ed__31(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			int currentManagedThreadId = Environment.CurrentManagedThreadId;
			_003C_003El__initialThreadId = currentManagedThreadId;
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
			int num9;
			if (_003C_003E1__state != 2)
			{
				object obj5;
				int num3;
				if (_003C_003E1__state != 1)
				{
					bool flag = _003C_003E1__state == 0;
					object obj = !flag;
					if (obj != null)
					{
						goto IL_051d;
					}
					_003C_003E1__state = -1;
					nint num = 0;
					// not recovered: Unmanaged memory load: [v115 @ X8_v29 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Config+<IteratePropertiesAndFields>d__31`1::MoveNext>)+18]
					Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
					if ((object)typeFromHandle == null)
					{
						goto IL_052b;
					}
					nint num2 = (nint)typeFromHandle;
					// not recovered: Unmanaged memory load: [v306 @ X8_v30 (Il2CppClass<System.Type>)+838]
					object obj2 = 0;
					// not recovered: Indirect call: [v306 @ X8_v30 (Il2CppClass<System.Type>)+830] (should have been resolved before IL gen)
					object obj3 = this + 64;
					object obj4 = default;
					obj3 = obj4;
					// not recovered: Method not found @1833880
					_ = 0;
					obj5 = 0;
					num3 = 0;
				}
				else
				{
					_003C_003E1__state = -1;
					num3 = ++_003C_003E7__wrap2;
					obj5 = 1;
				}
				object obj6 = this + 64;
				object obj7 = obj6;
				if (obj6 != null)
				{
					int num4 = num3;
					// not recovered: Unmanaged memory load: [v169 @ X9_v13+18]
					bool flag2 = (nint)num4 < (nint)0;
					object obj8 = !flag2;
					int num5 = num3;
					// not recovered: Unmanaged memory load: [v169 @ X9_v13+18]
					if ((nint)num5 < (nint)0)
					{
						if (obj8 != null)
						{
							goto IL_0539;
						}
						object obj9 = obj6 + num3;
						// not recovered: Unmanaged memory load: [3CE6B68]
						object obj10 = 0;
						// not recovered: Unmanaged memory load: [v209 @ X8_v23+20]
						PropertyInfo propertyInfo = (PropertyInfo)0;
						MemberInfo memberInfo = new MemberInfo();
						// not recovered: Unmanaged memory load: [v209 @ X8_v23+20]
						if ((nint)0 != 0)
						{
							nint num6 = (nint)propertyInfo;
							// not recovered: Indirect call: [v210 @ X8_v24 (Il2CppClass<System.Reflection.PropertyInfo>)+240] (should have been resolved before IL gen)
							if (memberInfo != null)
							{
								object obj11 = memberInfo + 16;
								object obj12 = default;
								obj11 = obj12;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v209 @ X8_v23+20]
								object value = ((PropertyInfo)0).GetValue(instance);
								object obj13 = memberInfo + 24;
								obj13 = value;
								// not recovered: Method not found @1833880
								object obj14 = this + 24;
								obj14 = memberInfo;
								// not recovered: Method not found @1833880
								_ = 1;
								return true;
							}
						}
					}
					else
					{
						obj6 = 0;
						// not recovered: Method not found @1833880
						nint num7 = 0;
						if (obj5 != null)
						{
						}
						// not recovered: Unmanaged memory load: [v313 @ X8_v16 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.Config+<IteratePropertiesAndFields>d__31`1::MoveNext>)+18]
						Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
						if ((object)typeFromHandle2 != null)
						{
							nint num8 = (nint)typeFromHandle2;
							// not recovered: Unmanaged memory load: [v327 @ X8_v18 (Il2CppClass<System.Type>)+6D8]
							object obj2 = 0;
							// not recovered: Indirect call: [v327 @ X8_v18 (Il2CppClass<System.Type>)+6D0] (should have been resolved before IL gen)
							object obj15 = this + 80;
							object obj16 = default;
							obj15 = obj16;
							// not recovered: Method not found @1833880
							_ = 0;
							num9 = 0;
							goto IL_059b;
						}
					}
				}
				goto IL_052b;
			}
			_003C_003E1__state = -1;
			num9 = ++_003C_003E7__wrap2;
			goto IL_059b;
			IL_052b:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0539;
			IL_0539:
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (byte)(int)ex2 != 0;
			IL_051d:
			return false;
			IL_059b:
			object obj17 = this + 80;
			object obj18 = obj17;
			if (obj17 != null)
			{
				int num10 = num9;
				// not recovered: Unmanaged memory load: [v109 @ X9_v2+18]
				bool flag3 = (nint)num10 < (nint)0;
				object obj19 = !flag3;
				int num11 = num9;
				// not recovered: Unmanaged memory load: [v109 @ X9_v2+18]
				if ((nint)num11 >= (nint)0)
				{
					obj17 = 0;
					// not recovered: Method not found @1833880
					goto IL_051d;
				}
				if (obj19 != null)
				{
					goto IL_0539;
				}
				object obj20 = obj17 + num9;
				// not recovered: Unmanaged memory load: [3CE6B68]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v212 @ X8_v5+20]
				object obj22 = 0;
				MemberInfo memberInfo2 = new MemberInfo();
				// not recovered: Unmanaged memory load: [v212 @ X8_v5+20]
				if ((nint)0 != 0)
				{
					object obj23 = obj22;
					// not recovered: Indirect call: [v213 @ X8_v6+250] (should have been resolved before IL gen)
					if (memberInfo2 != null)
					{
						object obj24 = memberInfo2 + 16;
						object obj25 = default;
						obj24 = obj25;
						// not recovered: Method not found @1833880
						object obj26 = obj22;
						// not recovered: Indirect call: [v340 @ X8_v7+2D0] (should have been resolved before IL gen)
						object obj27 = memberInfo2 + 24;
						object obj28 = default;
						obj27 = obj28;
						// not recovered: Method not found @1833880
						object obj29 = this + 24;
						obj29 = memberInfo2;
						// not recovered: Method not found @1833880
						_ = 2;
						return true;
					}
				}
			}
			goto IL_052b;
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
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			throw new ArgumentNullException();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x211F998", Offset = "0x211B998", Length = "0x8C")]
		IEnumerator<MemberInfo> IEnumerable<MemberInfo>.GetEnumerator()
		{
			object obj = _003C_003E1__state + 2;
			bool flag = obj == null;
			object obj2 = !flag;
			object obj3;
			if (obj2 == null)
			{
				int currentManagedThreadId = Environment.CurrentManagedThreadId;
				if (_003C_003El__initialThreadId == currentManagedThreadId)
				{
					_003C_003E1__state = 0;
					obj3 = this;
					goto IL_00ad;
				}
			}
			nint num = 0;
			object obj4 = new object();
			_ = 0;
			int currentManagedThreadId2 = Environment.CurrentManagedThreadId;
			obj3 = obj4;
			goto IL_00ad;
			IL_00ad:
			object obj5 = obj3 + 48;
			obj5 = _003C_003E3__instance;
			// not recovered: Method not found @1833880
			_ = _003C_003E3__bindingAttr;
			return (IEnumerator<MemberInfo>)obj3;
		}

		[DebuggerHidden]
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x211FA24", Offset = "0x211BA24", Length = "0xC")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			nint num = 0;
			// not recovered: Method not found @211F998
			IEnumerator result = default;
			return result;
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
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string[] array = default;
			if (array != null)
			{
				if (array.Length != 0)
				{
					object obj2 = array + 32;
					obj2 = Directory;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v71 @ X21_v6-8]
					object obj3 = 0 & 0xFFFFFFFEL;
					if (obj3 != null)
					{
						object obj4 = array + 40;
						obj4 = Filename;
						// not recovered: Method not found @1833880
						return FileSystemUtility.CombinePaths(array);
					}
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
			}
			return (string)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1BD6AE4", Offset = "0x1BD2AE4", Length = "0x108")]
	protected Config(string filename, bool allowDefault = false)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string streamingAssetsPath = Application.streamingAssetsPath;
		string[] array = default;
		if (array.Length != 0)
		{
			object obj2 = array + 32;
			obj2 = streamingAssetsPath;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v95 @ X23_v5-8]
			if ((object)(0 & 0xFFFFFFFEL) != null)
			{
				// not recovered: Unmanaged memory load: [3CE10D8]
				object obj3 = 0;
				object obj4 = array + 40;
				obj4 = obj3;
				// not recovered: Method not found @1833880
				this._002Ector(filename, FileSystemUtility.CombinePaths(array), allowDefault);
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1BD6C44", Offset = "0x1BD2C44", Length = "0x58")]
	protected Config(string filename, string directory, bool allowDefault = false)
	{
		object obj = this + 16;
		obj = filename;
		// not recovered: Method not found @1833880
		object obj2 = this + 24;
		obj2 = directory;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1BD6C9C", Offset = "0x1BD2C9C", Length = "0x34")]
	private void MigrateConfigIfNeeded()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v4 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+170] (should have been resolved before IL gen)
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj != null)
		{
			nint num2 = (nint)this;
			// not recovered: Unmanaged memory load: [v26 @ X8_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+180]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v26 @ X8_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+188]
			object obj4 = 0;
			// not recovered: Indirect jump: v28 @ X2_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1BD6CD0", Offset = "0x1BD2CD0", Length = "0x34")]
	private void MigrateConfigIfNeededInternal()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v4 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+170] (should have been resolved before IL gen)
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj != null)
		{
			nint num2 = (nint)this;
			// not recovered: Unmanaged memory load: [v26 @ X8_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+180]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v26 @ X8_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+188]
			object obj4 = 0;
			// not recovered: Indirect jump: v28 @ X2_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1BD6D04", Offset = "0x1BD2D04", Length = "0x144")]
	protected virtual bool NeedsMigration()
	{
		bool flag = schemaVersion == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE0E68]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v81 @ X0_v8+98]
			object obj4 = 0;
			Version v = schemaVersion;
			// not recovered: Unmanaged memory load: [v83 @ X8_v6+10]
			if (VersionUtility.AreVersionsEqual(v, (Version)0))
			{
				return false;
			}
			// not recovered: Unmanaged memory load: [3CE10E0]
			object format = 0;
			string text = string.Format((string)format, schemaVersion);
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [v112 @ X8_v9+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CE10E8]
			object format2 = 0;
			// not recovered: Unmanaged memory load: [v116 @ X8_v10+10]
			string text2 = string.Format((string)format2, 0);
			// not recovered: Unmanaged memory load: [3CE10F0]
			object obj7 = 0;
			string message = text + (string)obj7 + text2;
			Debug.LogWarning(message);
		}
		return true;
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
		// not recovered: Unmanaged memory load: [3CE0E68]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		// not recovered: Unmanaged memory load: [v52 @ X9_v1+8]
		((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)typeFromHandle] = (System.__Canon)(object)factory;
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1E4C77C", Offset = "0x1E4877C", Length = "0x218")]
	private static bool TryGetFactory<T>(out Func<Config> factory)
	{
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		bool flag = (object)typeFromHandle == null;
		System.__Canon _Canon = null;
		if (!flag)
		{
			nint num = (nint)typeFromHandle;
			// not recovered: Indirect call: [v57 @ X8_v9 (Il2CppClass<System.Type>)+840] (should have been resolved before IL gen)
			RuntimeTypeHandle type = default;
			RuntimeHelpers.RunClassConstructor(type);
			// not recovered: Unmanaged memory load: [3CE0E68]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v99 @ X0_v53+98]
			object obj3 = 0;
			Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			// not recovered: Unmanaged memory load: [v73 @ X8_v11+8]
			bool flag2 = (nint)0 == 0;
			_Canon = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE5B70]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v73 @ X8_v11+8]
				bool flag3 = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)typeFromHandle2, out System.Runtime.CompilerServices.Unsafe.As<Func<Config>, System.__Canon>(ref factory));
				bool flag4 = !flag3;
				_Canon = (System.__Canon)(object)typeFromHandle2;
				if (!flag4)
				{
					return true;
				}
				// not recovered: Method not found @18338E0
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Method not found @16023F8
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @15D4AC4
				Type typeFromHandle3 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				// not recovered: Method not found @16023F8
				nint num2 = (nint)typeFromHandle3;
				// not recovered: Indirect call: [v145 @ X8_v5 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @15D4AC4
				Type typeFromHandle4 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
				// not recovered: Method not found @16023F8
				nint num3 = (nint)typeFromHandle4;
				// not recovered: Indirect call: [v142 @ X8_v7 (Il2CppClass<System.Type>)+2E0] (should have been resolved before IL gen)
				// not recovered: Method not found @15D4AC4
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @15D4AC4
				string[] array = default;
				string message = string.Concat(array);
				// not recovered: Method not found @18338E0
				InvalidOperationException ex = new InvalidOperationException(message);
				ArgumentNullException ex2 = new ArgumentNullException();
				return (byte)(int)ex2 != 0;
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1E47F74", Offset = "0x1E43F74", Length = "0x268")]
	public static T Get<T>()
	{
		// not recovered: Unmanaged memory load: [3CE0E68]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v55 @ X0_v3+98]
		object obj3 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		if (obj3 != null)
		{
			// not recovered: Method not found @3AE3A90
			T result = default;
			return result;
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1BD6EE4", Offset = "0x1BD2EE4", Length = "0xCC")]
	protected virtual void Read()
	{
		string filePath = FilePath;
		if (AndroidFileIOHelper.FileExists(filePath))
		{
			// not recovered: Unmanaged memory load: [3CE10F8]
			object obj = 0;
			string filePath2 = FilePath;
			string text = AndroidFileIOHelper.ReadAllText(filePath2);
			object obj2 = this + 32;
			obj2 = text;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1F173F8
			nint num = (nint)this;
			// not recovered: Unmanaged memory load: [v73 @ X8_v4 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+1A0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v73 @ X8_v4 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+1A8]
			object obj4 = 0;
			// not recovered: Indirect jump: v61 @ X2_v2 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1BD6FB8", Offset = "0x1BD2FB8", Length = "0x4")]
	protected virtual void OnReadCompleted()
	{
	}

	[AsyncStateMachine(typeof(_003CEnsureConfigFileExistsAsync_003Ed__21))]
	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1BD6FBC", Offset = "0x1BD2FBC", Length = "0xC4")]
	protected unsafe virtual Task EnsureConfigFileExistsAsync()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CEnsureConfigFileExistsAsync_003Ed__21 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1BD7080", Offset = "0x1BD3080", Length = "0x6C")]
	public bool IsDefault()
	{
		// not recovered: Unmanaged memory load: [3CE1108]
		object obj = 0;
		// not recovered: Method not found @1E481DC
		bool result = default;
		return result;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x1BD70EC", Offset = "0x1BD30EC", Length = "0x14")]
	public object Clone()
	{
		if ((object)this != null)
		{
			return MemberwiseClone();
		}
		return new NullReferenceException();
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x1E481DC", Offset = "0x1E441DC", Length = "0x43A8")]
	private static bool IsDefault<T>(T configInstance)
	{
		IEnumerable<System.__Canon> source = (IEnumerable<System.__Canon>)IteratePropertiesAndFields(configInstance);
		nint num = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v9 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config+<>c__24`1<T>>)+98]
		object CS_0024_003C_003E8__locals0 = 0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v10+8]
		Func<System.__Canon, bool> predicate = (Func<System.__Canon, bool>)0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v10+8]
		bool flag = (nint)0 == 0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE5B58]
			object obj2 = 0;
			Func<System.__Canon, bool> func = [Token(Token = "0x6000090")] [Address(RVA = "0x2101E7C", Offset = "0x20FDE7C", Length = "0x74")] (MemberInfo mInfo) =>
			{
				if (mInfo == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				object defaultValue = GetDefaultValue(mInfo.MemberType);
				object obj5 = defaultValue - mInfo.MemberValue;
				return obj5 == null;
			};
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v110 @ X8_v16 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config+<>c__24`1<T>>)+98]
			object obj3 = 0;
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v113 @ X8_v19 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config+<>c__24`1<T>>)+98]
			_003C_003Ec__24<T> obj4 = (_003C_003Ec__24<T>)((nint)0 + (nint)8);
			bool flag2 = obj4._003CIsDefault_003Eb__24_0((MemberInfo)(object)func);
			predicate = func;
		}
		return source.All(predicate);
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x1BD7100", Offset = "0x1BD3100", Length = "0x124")]
	private static object GetDefaultValue(Type type)
	{
		if ((object)type != null)
		{
			if (type.IsValueType)
			{
				return Activator.CreateInstance(type);
			}
			// not recovered: Unmanaged memory load: [3CE1110]
			object obj = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
			if (type == typeFromHandle)
			{
				// not recovered: Unmanaged memory load: [3CD4DC0]
				object obj2 = 0;
				return new List<System.__Canon>();
			}
			// not recovered: Unmanaged memory load: [3CE1118]
			object obj3 = 0;
			Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)obj3);
			bool flag = type == typeFromHandle2;
			bool flag2 = !flag;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object result = 0;
			object obj4 = !flag2;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				return result;
			}
			return null;
		}
		return new NullReferenceException();
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x1BD7224", Offset = "0x1BD3224", Length = "0x14C")]
	public override bool Equals(object obj)
	{
		if (obj != null)
		{
			if ((object)this == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			// not recovered: Method not found @1833738
			// not recovered: Method not found @1833738
			Type type = default;
			Type type2 = default;
			if (!(type != type2))
			{
				// not recovered: Unmanaged memory load: [3CE0E68]
				object obj2 = 0;
				object obj3 = obj2;
				nint num = (nint)obj;
				// not recovered: Unmanaged memory load: [v139 @ X8_v9 (Il2CppClass<System.Object>)+128]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v138 @ X0_v12+128]
				bool flag = num2 < 0;
				object obj4 = !flag;
				if (obj4 == null)
				{
					object obj5 = null;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v139 @ X8_v9 (Il2CppClass<System.Object>)+A8]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v138 @ X0_v12+128]
					object obj6 = num3 + 0;
					// not recovered: Unmanaged memory load: [v151 @ X8_v15-8]
					if (0 == (nint)obj3)
					{
						object obj5 = obj;
					}
					else
					{
						object obj5 = null;
					}
				}
				// not recovered: Unmanaged memory load: [3CE1120]
				object obj7 = 0;
				// not recovered: Method not found @1E4C584
				// not recovered: Method not found @1E4C584
				IEnumerable<System.__Canon> first = default;
				IEnumerable<System.__Canon> second = default;
				return first.SequenceEqual(second);
			}
		}
		return false;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x1BD7370", Offset = "0x1BD3370", Length = "0xC4")]
	public override int GetHashCode()
	{
		// not recovered: Unmanaged memory load: [3CE1120]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1130]
		object obj2 = 0;
		// not recovered: Method not found @1E4C584
		// not recovered: Method not found @1E8D1BC
		int result = default;
		return result;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x1BD7434", Offset = "0x1BD3434", Length = "0x2C")]
	public static bool operator ==(Config left, Config right)
	{
		if ((object)left == right)
		{
			goto IL_009a;
		}
		bool flag = (object)left == null;
		bool result = false;
		if (!flag)
		{
			bool flag2 = (object)right == null;
			result = false;
			if (!flag2)
			{
				nint num = (nint)left;
				// not recovered: Unmanaged memory load: [v19 @ X8_v4 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+130]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v19 @ X8_v4 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+138]
				object obj2 = 0;
				// not recovered: Indirect jump: v20 @ X3_v1 (should have been resolved before IL gen)
				goto IL_009a;
			}
		}
		goto IL_00a8;
		IL_00a8:
		return result;
		IL_009a:
		result = true;
		goto IL_00a8;
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x1BD7460", Offset = "0x1BD3460", Length = "0x94")]
	public static bool operator !=(Config left, Config right)
	{
		object obj;
		if ((object)left != right)
		{
			bool flag = (object)left == null;
			obj = 1;
			if (!flag)
			{
				bool flag2 = (object)right == null;
				obj = 1;
				if (!flag2)
				{
					nint num = (nint)left;
					// not recovered: Indirect call: [v78 @ X8_v7 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Config>)+130] (should have been resolved before IL gen)
					object obj2 = default;
					obj = obj2 ^ 1;
				}
			}
		}
		else
		{
			obj = 0;
		}
		return (byte)(obj & 1) != 0;
	}

	[IteratorStateMachine(typeof(_003CIteratePropertiesAndFields_003Ed__31<>))]
	[Token(Token = "0x6000089")]
	[Address(RVA = "0x1E4C584", Offset = "0x1E48584", Length = "0x6C")]
	private static IEnumerable<MemberInfo> IteratePropertiesAndFields<T>(T instance, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public)
	{
		IEnumerable<MemberInfo> enumerable = null;
		// not recovered: Method not found @211F640
		if (enumerable != null)
		{
			object obj = enumerable + 56;
			obj = instance;
			// not recovered: Method not found @1833880
			return enumerable;
		}
		return (IEnumerable<MemberInfo>)new NullReferenceException();
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x1BD74F4", Offset = "0x1BD34F4", Length = "0x138")]
	static Config()
	{
		// not recovered: Unmanaged memory load: [3CE1140]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0E68]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1150]
		object obj3 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE1160]
		object obj10 = 0;
		Version version = new Version(1, 0);
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v91 @ X8_v10+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v10+98]
		object obj13 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
	}
}
