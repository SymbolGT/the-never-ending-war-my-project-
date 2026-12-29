using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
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
		private unsafe void MoveNext()
		{
			_003CPost_003Ed__1<T> obj2 = default;
			int num = default;
			byte[] array;
			IntPtr intPtr = default;
			Guid guid;
			TaskAwaiter<System.__Canon> taskAwaiter;
			string text2;
			string text;
			nint num2;
			_003CPost_003Ed__1<T> obj8;
			bool flag;
			TaskAwaiter<bool> taskAwaiter3;
			object obj = default;
			TaskAwaiter<bool> taskAwaiter2 = default;
			object obj3 = default;
			OutOfMemoryException ex = default;
			UnityWebRequest unityWebRequest = default;
			string text3 = default;
			UnityEngine.Object obj9;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					guid = (Guid)0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					obj = 0;
					taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
					obj3 = (object)(&num);
					ex = null;
					goto IL_0bd7;
				}
				DeloadifySettings deloadifySettings = DeloadifySettings.Load();
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
				obj4 = deloadifySettings;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD47C0]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v263 @ X0_v269+DC]
				num2 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+40]
				if ((UnityEngine.Object)0 == null)
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj7 = 0;
					text = (string)obj7;
					text2 = null;
				}
				else
				{
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+40]
					obj8 = (_003CPost_003Ed__1<T>)0;
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+40]
					flag = (nint)0 == 0;
					taskAwaiter3 = (TaskAwaiter<bool>)0;
					guid = (Guid)0;
					text3 = null;
					obj9 = null;
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					num = _003C_003E1__state;
					obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					if (flag)
					{
						goto IL_2186;
					}
					// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+18]
					flag = (nint)0 == 0;
					taskAwaiter3 = (TaskAwaiter<bool>)0;
					guid = (Guid)0;
					text3 = null;
					obj9 = null;
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					num = _003C_003E1__state;
					obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					if (flag)
					{
						goto IL_2194;
					}
					// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+18]
					string text4 = ((string)0).Trim();
					flag = text4 == null;
					taskAwaiter3 = (TaskAwaiter<bool>)0;
					guid = (Guid)0;
					text3 = null;
					obj9 = null;
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					num = _003C_003E1__state;
					obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					if (flag)
					{
						goto IL_21a2;
					}
					string text5 = text4.TrimEnd('/');
					text2 = null;
					text = text5;
				}
				object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
				obj10 = text;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+48]
				flag = (nint)0 == 0;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				guid = (Guid)0;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj8 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					goto IL_1f3e;
				}
				// not recovered: Unmanaged memory load: [3CE6BA8]
				object obj11 = 0;
				text = (string)obj11;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+48]
				bool flag2 = ((string)0).StartsWith((string)obj11);
				bool flag3 = !flag2;
				object obj12 = !flag3;
				string text6 = null;
				if (obj12 != null)
				{
					goto IL_046a;
				}
				// not recovered: Unmanaged memory load: [3CD47F0]
				object obj13 = 0;
				object obj14 = obj13;
				// not recovered: Unmanaged memory load: [v1107 @ X0_v331+DC]
				obj8 = (_003CPost_003Ed__1<T>)0;
				bool isEditor = Application.isEditor;
				flag = !isEditor;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				guid = (Guid)0;
				text2 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+48]
					flag = (nint)0 == 0;
					taskAwaiter3 = (TaskAwaiter<bool>)0;
					guid = (Guid)0;
					text3 = null;
					obj9 = (UnityEngine.Object)obj11;
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					num = _003C_003E1__state;
					obj8 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					if (flag)
					{
						goto IL_21b0;
					}
					// not recovered: Unmanaged memory load: [3CE6B88]
					obj8 = (_003CPost_003Ed__1<T>)0;
					text = (string)obj8._003C_003E1__state;
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+48]
					bool flag4 = ((string)0).StartsWith((string)obj8._003C_003E1__state);
					flag = !flag4;
					text6 = null;
					taskAwaiter3 = (TaskAwaiter<bool>)0;
					guid = (Guid)0;
					text2 = null;
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					num = _003C_003E1__state;
					obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					if (!flag)
					{
						goto IL_046a;
					}
				}
				// not recovered: Method not found @18338E0
				string text7 = default;
				ApiException ex2 = new ApiException(0L, text7);
				// not recovered: Method not found @18338E0
				ArgumentNullException ex3 = new ArgumentNullException();
				unityWebRequest = null;
				text3 = text7;
				array = (byte[])(nint)intPtr;
				goto IL_1f9d;
			}
			int num14 = 0;
			_003C_003E1__state = -1;
			guid = (Guid)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+60]
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			num = -1;
			goto IL_0b36;
			IL_212e:
			IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
			nint num3;
			string text8 = (string)num3;
			goto IL_2144;
			IL_2120:
			IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
			goto IL_212e;
			IL_2162:
			NullReferenceException ex6 = new NullReferenceException();
			obj9 = (UnityEngine.Object)(object)text8;
			goto IL_2178;
			IL_2194:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_21a2;
			IL_2178:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_2186;
			IL_1fff:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_200d;
			IL_21a2:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_21b0;
			IL_2186:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_2194;
			IL_2112:
			IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
			goto IL_2120;
			IL_200d:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_201b;
			IL_21b0:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_21be;
			IL_21be:
			NullReferenceException ex15 = new NullReferenceException();
			object obj23 = default;
			object obj24;
			if ((nint)obj9 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj = 1;
			}
			else
			{
				if ((nint)obj9 != 1)
				{
					// not recovered: Method not found @1609E28
					UnityEngine.Object obj15 = obj9;
					NullReferenceException ex16 = ex15;
					object obj17 = default;
					object obj19 = default;
					NullReferenceException ex17 = default;
					NullReferenceException ex18 = default;
					while (true)
					{
						if ((nint)obj15 == 1)
						{
							// not recovered: Method not found @3AE3D70
							// not recovered: Unmanaged memory load: [3CD4FE8]
							object obj16 = 0;
							num2 = (nint)obj17;
							// not recovered: Method not found @1834088
							object obj18 = obj19 & 1;
							if (obj18 != null)
							{
								break;
							}
							// not recovered: Method not found @3AE3E10
							object obj20 = obj17;
							obj9 = (UnityEngine.Object)(61775872 + 568);
							// not recovered: Method not found @3AE3E20
							// not recovered: Method not found @3AE3D80
							text3 = null;
							ex16 = ex17;
						}
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						obj15 = obj9;
						ex16 = ex18;
					}
					object obj21 = 0;
					object obj22 = (object)(&obj23);
					// not recovered: Method not found @3AE3D80
					obj24 = 0;
					object obj25 = 0;
					goto IL_26c8;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj26 = default;
				ex = (OutOfMemoryException)obj26;
			}
			object obj27 = 0;
			obj24 = 0;
			_003CPost_003Ed__1<T> obj28 = (_003CPost_003Ed__1<T>)num2;
			System.__Canon result = null;
			goto IL_2632;
			IL_2029:
			NullReferenceException ex19 = new NullReferenceException();
			goto IL_2037;
			IL_201b:
			NullReferenceException ex20 = new NullReferenceException();
			goto IL_2029;
			IL_046a:
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+20]
			string text10;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+20]
				string text9 = JsonUtility.ToJson(0);
				text10 = text9;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD99F0]
				object obj29 = 0;
				text10 = (string)obj29;
			}
			object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			obj30 = text10;
			// not recovered: Method not found @1833880
			Guid guid2 = Guid.NewGuid();
			// not recovered: Unmanaged memory load: [3CD75F8]
			object obj31 = 0;
			string text11 = guid.ToString((string)obj31);
			object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
			obj32 = text11;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+28]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+28]
			object obj34 = default;
			object obj33;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CD4B68]
				obj8 = (_003CPost_003Ed__1<T>)0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array2 = default;
				flag = array2 == null;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				num3 = 7;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					goto IL_20cc;
				}
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				flag = array2.Length == 0;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				num3 = 7;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					goto IL_20da;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+30]
				num3 = 0;
				object obj35 = array2 + 32;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+30]
				obj35 = 0;
				// not recovered: Method not found @1833880
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				flag = (byte)(array2.Length & 0xFFFFFFFEL) != 0;
				bool flag5 = !flag;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag5)
				{
					goto IL_20e8;
				}
				// not recovered: Unmanaged memory load: [3CD4B90]
				object obj36 = 0;
				num3 = (nint)obj36;
				object obj37 = array2 + 40;
				obj37 = obj36;
				// not recovered: Method not found @1833880
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				bool flag6 = array2.Length < 2;
				object obj38 = !flag6;
				object obj39 = array2.Length - 2;
				bool flag7 = obj39 == null;
				object obj40 = ~obj38;
				object obj41 = obj40 | flag7;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (obj41 != null)
				{
					goto IL_20f6;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+58]
				num3 = 0;
				object obj42 = array2 + 48;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+58]
				obj42 = 0;
				// not recovered: Method not found @1833880
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				flag = (byte)(array2.Length & 0xFFFFFFFCL) != 0;
				bool flag8 = !flag;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag8)
				{
					goto IL_2104;
				}
				num3 = (nint)obj36;
				object obj43 = array2 + 56;
				obj43 = obj36;
				// not recovered: Method not found @1833880
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				bool flag9 = array2.Length < 4;
				object obj44 = !flag9;
				object obj45 = array2.Length - 4;
				bool flag10 = obj45 == null;
				object obj46 = ~obj44;
				object obj47 = obj46 | flag10;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (obj47 != null)
				{
					goto IL_2112;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+28]
				num3 = 0;
				object obj48 = array2 + 64;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+28]
				obj48 = 0;
				// not recovered: Method not found @1833880
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				bool flag11 = array2.Length < 5;
				object obj49 = !flag11;
				object obj50 = array2.Length - 5;
				bool flag12 = obj50 == null;
				object obj51 = ~obj49;
				object obj52 = obj51 | flag12;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (obj52 != null)
				{
					goto IL_2120;
				}
				num3 = (nint)obj36;
				object obj53 = array2 + 72;
				obj53 = obj36;
				// not recovered: Method not found @1833880
				obj8 = (_003CPost_003Ed__1<T>)array2.Length;
				bool flag13 = array2.Length < 6;
				object obj54 = !flag13;
				object obj55 = array2.Length - 6;
				bool flag14 = obj55 == null;
				object obj56 = ~obj54;
				object obj57 = obj56 | flag14;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (obj57 != null)
				{
					goto IL_212e;
				}
				object obj58 = array2 + 80;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Api+<Post>d__1`1<T>)+50]
				obj58 = 0;
				// not recovered: Method not found @1833880
				string _ = string.Concat(array2);
				Task<string> task = HeadsetKey.Sign(_);
				flag = task == null;
				obj33 = obj34;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				text3 = null;
				text8 = null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = _003C_003E1__state;
				obj8 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				obj2 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (!flag)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj60 = default;
					object obj59 = obj60 & 1;
					bool flag15 = obj59 == null;
					TaskAwaiter<System.__Canon> awaiter = default;
					taskAwaiter = awaiter;
					num = _003C_003E1__state;
					if (!flag15)
					{
						goto IL_0b36;
					}
					_003C_003E1__state = 0;
					object obj61 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96));
					obj61 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref System.Runtime.CompilerServices.Unsafe.As<_003CPost_003Ed__1<T>, _003CPost_003Ed__1<System.__Canon>>(ref this));
					return;
				}
				goto IL_2144;
			}
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			num = _003C_003E1__state;
			_003CPost_003Ed__1<T> obj62 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			System.__Canon value = null;
			goto IL_2447;
			IL_101a:
			// not recovered: Method not found @186D9C8
			text3 = null;
			goto IL_2519;
			IL_2037:
			NullReferenceException ex21 = new NullReferenceException();
			string text12 = (string)(object)array;
			goto IL_204d;
			IL_1e55:
			NullReferenceException ex22 = new NullReferenceException();
			goto IL_1e63;
			IL_24cd:
			bool flag16 = ex == null;
			object obj63 = !flag16;
			UploadHandlerRaw uploadHandlerRaw = default;
			if (obj63 == null)
			{
				bool flag17 = obj == null;
				object obj64 = !flag17;
				OutOfMemoryException ex23 = ex;
				if (obj64 == null)
				{
					if ((nint)obj27 != 24)
					{
						bool flag18 = obj27 == null;
						object obj65 = !flag18;
						if (obj65 == null)
						{
							object obj25 = -1;
							goto IL_26c8;
						}
						return;
					}
					((_003CPost_003Ed__1<T>*)(nint)obj2)->_003C_003E1__state = -2;
					object obj66 = obj2 + 64;
					obj66 = 0;
					// not recovered: Method not found @1833880
					object obj67 = obj2 + 72;
					obj67 = 0;
					// not recovered: Method not found @1833880
					object obj68 = obj2 + 80;
					obj68 = 0;
					// not recovered: Method not found @1833880
					object obj69 = obj2 + 88;
					obj69 = 0;
					// not recovered: Method not found @1833880
					bool flag19 = uploadHandlerRaw == null;
					object obj70 = !flag19;
					if (obj70 == null)
					{
					}
					bool flag20 = obj24 == null;
					object obj71 = !flag20;
					if (obj71 == null)
					{
					}
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)(obj2 + 8);
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult(result);
					return;
				}
			}
			else
			{
				OutOfMemoryException ex23 = new OutOfMemoryException();
			}
			// not recovered: Method not found @186C100
			goto IL_1e47;
			IL_1eaf:
			NullReferenceException ex24 = new NullReferenceException();
			goto IL_1ebd;
			IL_1f3e:
			throw new NullReferenceException();
			IL_26c8:
			((_003CPost_003Ed__1<T>*)(nint)obj2)->_003C_003E1__state = -2;
			object obj72 = (object)(&obj23);
			object obj73 = obj2 + 64;
			obj73 = 0;
			// not recovered: Method not found @1833880
			object obj74 = obj2 + 72;
			obj74 = 0;
			// not recovered: Method not found @1833880
			object obj75 = obj2 + 80;
			obj75 = 0;
			// not recovered: Method not found @1833880
			object obj76 = obj2 + 88;
			obj76 = 0;
			// not recovered: Method not found @1833880
			bool flag21 = uploadHandlerRaw == null;
			object obj77 = !flag21;
			if (obj77 == null)
			{
			}
			bool flag22 = obj24 == null;
			object obj78 = !flag22;
			if (obj78 == null)
			{
			}
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)(obj2 + 8);
			// not recovered: Unmanaged memory load: [v2525 @ X8_v6+v2521 @ X20_v2*8]
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
			return;
			IL_2519:
			// not recovered: Unmanaged memory load: [v2329 @ X0_v49+8]
			obj9 = (UnityEngine.Object)0;
			// not recovered: Indirect call: [v2329 @ X0_v49] (should have been resolved before IL gen)
			goto IL_24cd;
			IL_2144:
			NullReferenceException ex25 = new NullReferenceException();
			obj34 = obj33;
			num2 = num4;
			goto IL_2162;
			IL_0bd7:
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+70]
			TaskAwaiter<bool> taskAwaiter4 = (TaskAwaiter<bool>)0;
			int num15 = 0;
			((_003CPost_003Ed__1<T>*)(nint)obj2)->_003C_003E1__state = -1;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+70]
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = null;
			num = -1;
			num2 = unchecked((nint)4294967295L);
			object obj79 = 1;
			goto IL_256d;
			IL_256d:
			bool result2 = taskAwaiter3.GetResult();
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			if ((nint)0 == 0)
			{
				goto IL_1e47;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			long responseCode = ((UnityWebRequest)0).responseCode;
			UnityWebRequest unityWebRequest2;
			string text13;
			if (responseCode > 0)
			{
				// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
				if ((nint)0 == 0)
				{
					goto IL_1ebd;
				}
				// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
				long responseCode2 = ((UnityWebRequest)0).responseCode;
				if (responseCode2 < 500)
				{
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+40]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+40]
					flag = (nint)0 == 0;
					text12 = null;
					if (flag)
					{
						goto IL_204d;
					}
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+30]
					text12 = (string)0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+58]
					text3 = (string)0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
					unityWebRequest = (UnityWebRequest)0;
					// not recovered: Unmanaged memory load: [v1072 @ X9_v51 (Il2CppClass<System.Text.Encoding>)+28]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+30]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+58]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
					bool flag23 = IsReal((string)num5, (string)num6, (string)num7, (UnityWebRequest)0);
					flag = !flag23;
					obj34 = 0;
					obj33 = 0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
					unityWebRequest2 = (UnityWebRequest)0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+58]
					text13 = (string)0;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+40]
					num4 = 0;
					if (flag)
					{
						// not recovered: Method not found @18338E0
						string text14 = default;
						ApiException ex26 = new ApiException(0L, text14);
						// not recovered: Method not found @18338E0
						ArgumentNullException ex27 = new ArgumentNullException();
						unityWebRequest = null;
						text3 = text14;
						num3 = intPtr;
						goto IL_20cc;
					}
				}
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			if ((nint)0 == 0)
			{
				goto IL_1e55;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			UnityWebRequest.Result result3 = ((UnityWebRequest)0).result;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			ex22 = (NullReferenceException)0;
			bool flag24 = result3 != UnityWebRequest.Result.Success;
			num2 = (nint)obj2;
			if (flag24)
			{
				goto IL_1e63;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			num2 = (nint)obj2;
			if (flag)
			{
				goto IL_1ea1;
			}
			flag = ((Exception)ex22)._message == null;
			num2 = (nint)obj2;
			if (flag)
			{
				goto IL_1eaf;
			}
			string text15 = ((DownloadHandler)(object)((Exception)ex22)._message).text;
			object obj80 = 0;
			bool flag25 = (nint)obj80 != 1;
			ArgumentNullException ex28 = (ArgumentNullException)0;
			if (!flag25)
			{
				ex28 = new ArgumentNullException();
			}
			obj9 = (UnityEngine.Object)(object)((Exception)ex28)._helpURL;
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(text15);
			obj27 = 24;
			uploadHandlerRaw = (UploadHandlerRaw)1;
			obj24 = 0;
			obj28 = obj2;
			result = _Canon;
			goto IL_2632;
			IL_1ed3:
			UnityWebRequest unityWebRequest3;
			long responseCode3 = unityWebRequest3.responseCode;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			string text16 = ReadCode((UnityWebRequest)0);
			// not recovered: Method not found @18338E0
			ApiException ex29 = new ApiException(responseCode3, text16);
			ArgumentNullException ex30 = new ArgumentNullException();
			unityWebRequest = null;
			text2 = text16;
			text = (string)(nint)intPtr;
			goto IL_1f3e;
			IL_1e63:
			bool flag26 = ex22 == null;
			flag = !flag26;
			unityWebRequest3 = (UnityWebRequest)(object)ex22;
			if (!flag)
			{
				NullReferenceException ex31 = new NullReferenceException();
				goto IL_1ea1;
			}
			goto IL_1ed3;
			IL_1e47:
			NullReferenceException ex32 = new NullReferenceException();
			goto IL_1e55;
			IL_2632:
			object obj81 = obj3 & 0x80000000L;
			bool flag27 = obj81 == null;
			num2 = (nint)obj28;
			if (!flag27)
			{
				object obj82 = taskAwaiter2;
				// not recovered: Unmanaged memory load: [v1823 @ X8_v22+68]
				object obj83 = 0;
				// not recovered: Unmanaged memory load: [v1823 @ X8_v22+68]
				bool flag28 = (nint)0 == 0;
				num2 = (nint)obj28;
				if (!flag28)
				{
					object obj84 = obj83;
					// not recovered: Unmanaged memory load: [3CD4D08]
					taskAwaiter4 = (TaskAwaiter<bool>)0;
					// not recovered: Unmanaged memory load: [v1959 @ X8_v23+126]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v1959 @ X8_v23+126]
					if ((nint)0 == 0)
					{
						goto IL_101a;
					}
					// not recovered: Unmanaged memory load: [v1959 @ X8_v23+90]
					TaskAwaiter<bool> taskAwaiter5 = (TaskAwaiter<bool>)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v2197 @ X10_v10 (System.Runtime.CompilerServices.TaskAwaiter`1<System.Boolean>)-8]
						if ((object)0 == (object)taskAwaiter4)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v1959 @ X8_v23+126]
						num2 = -1;
						taskAwaiter4 = (TaskAwaiter<bool>)(taskAwaiter5 + 16);
						bool flag29 = num2 != 1;
						taskAwaiter5 = taskAwaiter4;
						if (flag29)
						{
							continue;
						}
						goto IL_101a;
					}
					num2 = (nint)taskAwaiter5;
					object obj85 = obj84 + taskAwaiter5;
					object obj86 = obj85 + 304;
					taskAwaiter4 = taskAwaiter5;
					goto IL_2519;
				}
			}
			goto IL_24cd;
			IL_0b36:
			System.__Canon result4 = taskAwaiter.GetResult();
			obj62 = (_003CPost_003Ed__1<T>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			value = result4;
			goto IL_2447;
			IL_2447:
			// not recovered: Unmanaged memory load: [v285 @ X8_v37 (Deloadify.Api+<Post>d__1`1<T>)+48]
			nint num8 = 0;
			// not recovered: Unmanaged memory load: [v285 @ X8_v37 (Deloadify.Api+<Post>d__1`1<T>)+30]
			string url = (string)num8 + (string)0;
			// not recovered: Unmanaged memory load: [3CD93E8]
			object obj87 = 0;
			object method = default;
			UnityWebRequest unityWebRequest4 = new UnityWebRequest(url, (string)method);
			// not recovered: Unmanaged memory load: [3CE54A8]
			method = 0;
			text3 = (string)method;
			object obj88 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 104));
			obj88 = unityWebRequest4;
			// not recovered: Method not found @1833880
			bool flag30 = num != 1;
			unityWebRequest = null;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			if (!flag30)
			{
				goto IL_0bd7;
			}
			ArgumentNullException ex33 = (ArgumentNullException)0;
			object obj89 = null;
			// not recovered: Method not found @21097F4
			Encoding uTF = Encoding.UTF8;
			flag = uTF == null;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			array = null;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			num2 = num;
			obj8 = obj2;
			if (flag)
			{
				goto IL_1f9d;
			}
			num2 = (nint)uTF;
			// not recovered: Indirect call: [v1072 @ X9_v51 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [3CD93F0]
			obj8 = (_003CPost_003Ed__1<T>)0;
			byte[] array3 = default;
			UploadHandlerRaw uploadHandlerRaw2 = new UploadHandlerRaw(array3);
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = uploadHandlerRaw2;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = array3;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			if (flag)
			{
				goto IL_1fab;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			((UnityWebRequest)0).uploadHandler = uploadHandlerRaw2;
			// not recovered: Unmanaged memory load: [3CD93E0]
			num2 = 0;
			DownloadHandlerBuffer downloadHandlerBuffer = new DownloadHandlerBuffer();
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = null;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = obj2;
			if (flag)
			{
				goto IL_1fb9;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			((UnityWebRequest)0).downloadHandler = downloadHandlerBuffer;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = (byte[])(object)downloadHandlerBuffer;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = obj2;
			if (flag)
			{
				goto IL_1fc7;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			((UnityWebRequest)0).timeout = 30;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = (byte[])30;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = obj2;
			if (flag)
			{
				goto IL_1fd5;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			((UnityWebRequest)0).redirectLimit = 0;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = null;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = obj2;
			if (flag)
			{
				goto IL_1fe3;
			}
			// not recovered: Unmanaged memory load: [3CE54B8]
			object obj90 = 0;
			// not recovered: Unmanaged memory load: [3CE54C0]
			num2 = 0;
			text3 = (string)num2;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			((UnityWebRequest)0).SetRequestHeader((string)obj90, (string)num2);
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			array = (byte[])obj90;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = obj2;
			if (flag)
			{
				goto IL_1ff1;
			}
			// not recovered: Unmanaged memory load: [3CE6B90]
			num2 = 0;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			nint num9 = 0;
			nint intPtr2 = num2;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+58]
			((UnityWebRequest)num9).SetRequestHeader((string)intPtr2, (string)0);
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+28]
			text8 = (string)0;
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+28]
			bool flag31 = (nint)0 == 0;
			unityWebRequest = null;
			obj8 = obj2;
			if (!flag31)
			{
				// not recovered: Unmanaged memory load: [3CE6BB0]
				num2 = 0;
				nint intPtr3 = num2;
				// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+28]
				string text17 = (string)intPtr3 + (string)0;
				// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
				flag = (nint)0 == 0;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
				taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
				unityWebRequest = null;
				text3 = null;
				obj = 0;
				taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
				obj3 = (object)(&num);
				ex = null;
				obj8 = obj2;
				if (flag)
				{
					goto IL_2162;
				}
				// not recovered: Unmanaged memory load: [3CE6BA0]
				object name = 0;
				// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
				((UnityWebRequest)0).SetRequestHeader((string)name, text17);
				bool flag32 = string.IsNullOrEmpty((string)(object)value);
				bool flag33 = !flag32;
				object obj91 = !flag33;
				unityWebRequest = null;
				text8 = null;
				obj8 = obj2;
				if (obj91 == null)
				{
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
					flag = (nint)0 == 0;
					taskAwaiter3 = (TaskAwaiter<bool>)0;
					uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
					taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
					unityWebRequest = null;
					text3 = text17;
					obj9 = null;
					obj = 0;
					taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
					obj3 = (object)(&num);
					ex = null;
					obj8 = obj2;
					if (flag)
					{
						goto IL_21be;
					}
					// not recovered: Unmanaged memory load: [3CE6B80]
					object obj92 = 0;
					text8 = (string)obj92;
					// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
					((UnityWebRequest)0).SetRequestHeader((string)obj92, (string)(object)value);
					unityWebRequest = null;
					obj8 = obj2;
				}
			}
			// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+38]
			text3 = (string)0;
			// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+68]
				flag = (nint)0 == 0;
				taskAwaiter3 = (TaskAwaiter<bool>)0;
				uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
				taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
				obj9 = (UnityEngine.Object)(object)text8;
				obj = 0;
				taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
				obj3 = (object)(&num);
				ex = null;
				if (flag)
				{
					goto IL_2178;
				}
				// not recovered: Unmanaged memory load: [3CE6B98]
				object name2 = 0;
				// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+68]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+38]
				((UnityWebRequest)num10).SetRequestHeader((string)name2, (string)0);
				unityWebRequest = null;
			}
			// not recovered: Unmanaged memory load: [3CD8F50]
			object obj93 = 0;
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			// not recovered: Unmanaged memory load: [3CD8F58]
			array = (byte[])((_003CPost_003Ed__1<T>)0)._003C_003E1__state;
			flag = obj89 == null;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			if (flag)
			{
				goto IL_1fff;
			}
			object obj94 = obj89 + 16;
			obj94 = taskCompletionSource;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)downloadHandlerBuffer;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			array = (byte[])(object)taskCompletionSource;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = obj2;
			if (flag)
			{
				goto IL_200d;
			}
			// not recovered: Unmanaged memory load: [v75 @ stack_-38_v47 (Deloadify.Api+<Post>d__1`1<T>)+68]
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = ((UnityWebRequest)0).SendWebRequest();
			// not recovered: Unmanaged memory load: [3CD9100]
			object obj95 = 0;
			// not recovered: Unmanaged memory load: [v2272 @ X8_v65 (Il2CppMethodRgctx<Deloadify.Api+<Post>d__1`1::MoveNext>)+20]
			Action<System.__Canon> action = new Action<System.__Canon>(obj89, (IntPtr)0);
			nint num11 = 0;
			flag = unityWebRequestAsyncOperation == null;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)action;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			// not recovered: Unmanaged memory load: [v2272 @ X8_v65 (Il2CppMethodRgctx<Deloadify.Api+<Post>d__1`1::MoveNext>)+20]
			text3 = (string)0;
			array = (byte[])obj89;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			obj8 = (_003CPost_003Ed__1<T>)0;
			if (flag)
			{
				goto IL_201b;
			}
			unityWebRequestAsyncOperation.completed += (Action<AsyncOperation>)action;
			obj8 = (_003CPost_003Ed__1<T>)obj94;
			flag = obj94 == null;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)action;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = (byte[])(object)action;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			if (flag)
			{
				goto IL_2029;
			}
			// not recovered: Unmanaged memory load: [v1728 @ X8_v83 (Deloadify.Api+<Post>d__1`1<T>)+10]
			flag = (nint)0 == 0;
			taskAwaiter3 = (TaskAwaiter<bool>)0;
			uploadHandlerRaw = (UploadHandlerRaw)(object)action;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			unityWebRequest = null;
			text3 = null;
			array = (byte[])(object)action;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			if (flag)
			{
				goto IL_2037;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj97 = default;
			object obj96 = obj97 & 1;
			TaskAwaiter<bool> awaiter2 = default;
			if (obj96 != null)
			{
				taskAwaiter3 = awaiter2;
				uploadHandlerRaw = (UploadHandlerRaw)1;
				taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
				unityWebRequest = null;
				text3 = null;
				obj = 0;
				taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
				obj3 = (object)(&num);
				ex = null;
				obj79 = 0;
				goto IL_256d;
			}
			((_003CPost_003Ed__1<T>*)(nint)obj2)->_003C_003E1__state = 1;
			object obj98 = obj2 + 112;
			obj98 = awaiter2;
			// not recovered: Method not found @1833880
			nint num12 = 0;
			// not recovered: Unmanaged memory load: [v2787 @ X8_v69 (Il2CppMethodRgctx<Deloadify.Api+<Post>d__1`1::MoveNext>)+8]
			object obj99 = 0;
			// not recovered: Unmanaged memory load: [v2789 @ X0_v119+DC]
			obj28 = (_003CPost_003Ed__1<T>)0;
			// not recovered: Unmanaged memory load: [v2789 @ X0_v119+DC]
			ref _003CPost_003Ed__1<System.__Canon> reference;
			if ((nint)0 != 0)
			{
				reference = ref *(_003CPost_003Ed__1<System.__Canon>*)obj2;
				nint num13 = 0;
			}
			else
			{
				reference = ref *(_003CPost_003Ed__1<System.__Canon>*)obj2;
				nint num13 = 0;
			}
			// not recovered: Unmanaged memory load: [v1687 @ X8_v70 (Il2CppMethodRgctx<Deloadify.Api+<Post>d__1`1::MoveNext>)+28]
			unityWebRequest = (UnityWebRequest)0;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)(obj2 + 8);
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter2, ref reference);
			obj27 = 15;
			uploadHandlerRaw = (UploadHandlerRaw)1;
			taskAwaiter4 = (TaskAwaiter<bool>)(&obj2);
			obj24 = 1;
			text3 = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
			obj9 = (UnityEngine.Object)(&awaiter2);
			num = 1;
			obj = 0;
			taskAwaiter2 = (TaskAwaiter<bool>)(&obj2);
			obj3 = (object)(&num);
			ex = null;
			result = null;
			goto IL_2632;
			IL_204d:
			obj33 = obj34;
			unityWebRequest2 = unityWebRequest;
			text13 = text3;
			num4 = num2;
			throw new NullReferenceException();
			IL_1f9d:
			NullReferenceException ex34 = new NullReferenceException();
			goto IL_1fab;
			IL_1ebd:
			NullReferenceException ex35 = new NullReferenceException();
			unityWebRequest3 = (UnityWebRequest)(object)ex35;
			goto IL_1ed3;
			IL_1fab:
			NullReferenceException ex36 = new NullReferenceException();
			goto IL_1fb9;
			IL_1ea1:
			NullReferenceException ex37 = new NullReferenceException();
			goto IL_1eaf;
			IL_1fb9:
			NullReferenceException ex38 = new NullReferenceException();
			goto IL_1fc7;
			IL_20cc:
			NullReferenceException ex39 = new NullReferenceException();
			goto IL_20da;
			IL_1fc7:
			NullReferenceException ex40 = new NullReferenceException();
			goto IL_1fd5;
			IL_20da:
			IndexOutOfRangeException ex41 = new IndexOutOfRangeException();
			goto IL_20e8;
			IL_1fd5:
			NullReferenceException ex42 = new NullReferenceException();
			goto IL_1fe3;
			IL_20e8:
			IndexOutOfRangeException ex43 = new IndexOutOfRangeException();
			goto IL_20f6;
			IL_1fe3:
			NullReferenceException ex44 = new NullReferenceException();
			goto IL_1ff1;
			IL_20f6:
			IndexOutOfRangeException ex45 = new IndexOutOfRangeException();
			goto IL_2104;
			IL_1ff1:
			NullReferenceException ex46 = new NullReferenceException();
			goto IL_1fff;
			IL_2104:
			IndexOutOfRangeException ex47 = new IndexOutOfRangeException();
			goto IL_2112;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012B6")]
		[Address(RVA = "0x2124718", Offset = "0x2120718", Length = "0x4C")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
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
	public unsafe static Task<T> Post<T>(string _1, object _2, string _3 = null, string _4 = null)
	{
		// not recovered: Method not found @22DEB64
		_003CPost_003Ed__1<System.__Canon> stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 56));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<T>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60012B0")]
	[Address(RVA = "0x1A6D6DC", Offset = "0x1A696DC", Length = "0x11C")]
	private static bool IsReal(string _1, string _2, string _3, UnityWebRequest _4)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return true;
		}
		if (_4 != null)
		{
			// not recovered: Unmanaged memory load: [3CD86A8]
			object name = 0;
			string responseHeader = _4.GetResponseHeader((string)name);
			if (_1 != null)
			{
				string _5 = _1.Trim();
				long responseCode = _4.responseCode;
				if (_4.m_DownloadHandler != null)
				{
					byte[] data = _4.m_DownloadHandler.data;
					return AnswerSeal.Check(_5, _2, _3, responseCode, data, responseHeader);
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60012B1")]
	[Address(RVA = "0x1A6D7F8", Offset = "0x1A697F8", Length = "0x154")]
	private static string ReadCode(UnityWebRequest _1)
	{
		nint num = default;
		if (_1 != null)
		{
			long responseCode = _1.responseCode;
			if (responseCode == 0)
			{
				// not recovered: Unmanaged memory load: [3CD86C0]
				return (string)0;
			}
			bool flag = _1.m_DownloadHandler == null;
			num = unchecked((nint)null);
			if (!flag)
			{
				string text = _1.m_DownloadHandler.text;
				System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(text);
				string value;
				if (_Canon != null)
				{
					// not recovered: Unmanaged memory load: [v111 @ X0_v29 (System.__Canon)+10]
					value = (string)0;
				}
				else
				{
					value = null;
				}
				if (!string.IsNullOrEmpty(value))
				{
					bool flag2 = _Canon == null;
					num = unchecked((nint)null);
					if (!flag2)
					{
						return (string)(_Canon + 16);
					}
					goto IL_0132;
				}
				goto IL_00cc;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0132;
		IL_0132:
		NullReferenceException ex3 = new NullReferenceException();
		bool flag3 = num != 1;
		NullReferenceException ex4 = ex3;
		if (!flag3)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @18338E0
			object obj2 = default;
			object obj = obj2;
			// not recovered: Method not found @1834088
			object obj4 = default;
			object obj3 = obj4 & 1;
			if (obj3 != null)
			{
				// not recovered: Method not found @3AE3D80
				goto IL_00cc;
			}
			// not recovered: Method not found @3AE3E10
			object obj5 = obj2;
			num = 61776440;
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex5 = default;
			ex4 = ex5;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_00cc:
		// not recovered: Unmanaged memory load: [3CD86B8]
		return (string)0;
	}
}
