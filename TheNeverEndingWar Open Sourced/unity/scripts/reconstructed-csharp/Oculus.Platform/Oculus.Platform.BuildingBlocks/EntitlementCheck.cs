using System;
using System.Runtime.CompilerServices;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform.BuildingBlocks;

[Token(Token = "0x2000162")]
public class EntitlementCheck : MonoBehaviour
{
	[Token(Token = "0x4000414")]
	[FieldOffset(Offset = "0x20")]
	public bool quitAppOnNotEntitled;

	[CompilerGenerated]
	[Token(Token = "0x4000415")]
	[FieldOffset(Offset = "0x28")]
	private Action m_UserFailedEntitlementCheck;

	[CompilerGenerated]
	[Token(Token = "0x4000416")]
	[FieldOffset(Offset = "0x30")]
	private Action m_UserPassedEntitlementCheck;

	[Token(Token = "0x14000001")]
	public event Action UserFailedEntitlementCheck
	{
		[CompilerGenerated]
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x2F97B18", Offset = "0x2F93B18", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			object obj2 = this + 40;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x2F97BC8", Offset = "0x2F93BC8", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			object obj2 = this + 40;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x14000002")]
	public event Action UserPassedEntitlementCheck
	{
		[CompilerGenerated]
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x2F97C78", Offset = "0x2F93C78", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			object obj2 = this + 48;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x2F97D28", Offset = "0x2F93D28", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			object obj2 = this + 48;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x2F97DD8", Offset = "0x2F93DD8", Length = "0x88")]
	private void Start()
	{
		if (~(quitAppOnNotEntitled ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3D06F68]
			object obj2 = 0;
			Action value = new Action(this, (IntPtr)obj2);
			UserFailedEntitlementCheck += value;
		}
		PerformUserEntitlementCheck();
	}

	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x2F97E60", Offset = "0x2F93E60", Length = "0x208")]
	public void PerformUserEntitlementCheck()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X0_v6+98]
		object obj3 = 0;
		bool flag = obj3 == null;
		object obj4 = !flag;
		if (obj4 != null)
		{
			return;
		}
		Request<PlatformInitialize> request = Core.AsyncInitialize();
		// not recovered: Unmanaged memory load: [3CD9388]
		object obj5 = 0;
		object obj6 = default;
		Message<System.__Canon>.Callback callback = new Message<System.__Canon>.Callback(this, (IntPtr)obj6);
		// not recovered: Unmanaged memory load: [3D06F60]
		obj6 = 0;
		nint num = (nint)obj6;
		if (request != null)
		{
			Request<System.__Canon> request2 = ((Request<System.__Canon>)(object)request).OnComplete(callback);
			return;
		}
		NullReferenceException ex = new NullReferenceException();
		bool flag2 = (nint)this != 1;
		object obj7 = this;
		NullReferenceException ex2 = ex;
		if (!flag2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @18338E0
			object obj9 = default;
			object obj8 = obj9;
			obj7 = obj8;
			// not recovered: Method not found @1834088
			object obj11 = default;
			object obj10 = obj11 & 1;
			if (obj10 != null)
			{
				object obj12 = obj9;
				// not recovered: Method not found @3AE3D80
				if (obj9 == null)
				{
					goto IL_0238;
				}
				object obj13 = obj12;
				// not recovered: Indirect call: [v210 @ X8_v18+180] (should have been resolved before IL gen)
				// not recovered: Method not found @18338E0
				string text = default;
				string text2 = default;
				string message = text + text2;
				// not recovered: Method not found @18338E0
				Debug.LogError(message);
				Action action = this.m_UserFailedEntitlementCheck;
				if (this.m_UserFailedEntitlementCheck == null)
				{
					return;
				}
				IntPtr method_code = ((Delegate)action).method_code;
				IntPtr method = ((Delegate)action).method;
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				// not recovered: Indirect jump: v152 @ X2_v8 (System.IntPtr) (should have been resolved before IL gen)
			}
			// not recovered: Method not found @3AE3E10
			object obj14 = obj9;
			obj7 = 61775872 + 568;
			// not recovered: Method not found @3AE3E20
			num = 0;
			goto IL_0238;
		}
		goto IL_0258;
		IL_0238:
		NullReferenceException ex3 = new NullReferenceException();
		// not recovered: Method not found @3AE3D80
		ex2 = ex3;
		goto IL_0258;
		IL_0258:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x2F98068", Offset = "0x2F94068", Length = "0x264")]
	public void PlatformInitializeCallback(Message<PlatformInitialize> msg)
	{
		bool flag = msg == null;
		Message<PlatformInitialize> message = msg;
		Message<PlatformInitialize> message2 = msg;
		if (!flag)
		{
			PlatformInitialize data = msg.Data;
			bool flag2 = msg.Data == null;
			message = msg;
			message2 = msg;
			if (!flag2)
			{
				if (data.Result__BackingField == PlatformInitializeResult.Success)
				{
					Request request = Entitlements.IsUserEntitledToApplication();
					// not recovered: Unmanaged memory load: [3CD8F60]
					object obj = 0;
					object obj2 = default;
					Message.Callback callback = new Message.Callback(this, (IntPtr)obj2);
					// not recovered: Unmanaged memory load: [3D06F58]
					obj2 = 0;
					nint num = (nint)obj2;
					if (request != null)
					{
						Request request2 = request.OnComplete(callback);
						return;
					}
					NullReferenceException ex = new NullReferenceException();
					bool flag3 = (nint)this != 1;
					object obj3 = 0;
					object obj4 = this;
					NullReferenceException ex2 = ex;
					if (!flag3)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj5 = 0;
						Message<PlatformInitialize> message3 = default;
						nint num2 = (nint)message3;
						message = (Message<PlatformInitialize>)num2;
						// not recovered: Method not found @1834088
						object obj7 = default;
						object obj6 = obj7 & 1;
						bool flag4 = obj6 == null;
						obj3 = 0;
						nint num3 = (nint)obj2;
						message2 = message3;
						if (!flag4)
						{
							message2 = message3;
							// not recovered: Method not found @3AE3D80
							bool flag5 = message3 == null;
							obj3 = 0;
							num3 = (nint)obj2;
							if (!flag5)
							{
								nint num4 = (nint)message2;
								// not recovered: Indirect call: [v274 @ X8_v16 (Il2CppClass<Oculus.Platform.Message`1<Oculus.Platform.Models.PlatformInitialize>>)+180] (should have been resolved before IL gen)
								// not recovered: Method not found @18338E0
								string text = default;
								string text2 = default;
								string message4 = text + text2;
								// not recovered: Method not found @18338E0
								Debug.LogError(message4);
								Action action = this.m_UserFailedEntitlementCheck;
								if (this.m_UserFailedEntitlementCheck == null)
								{
									return;
								}
								IntPtr method_code = ((Delegate)action).method_code;
								IntPtr method = ((Delegate)action).method;
								IntPtr invoke_impl = ((Delegate)action).invoke_impl;
								// not recovered: Indirect jump: v252 @ X2_v8 (System.IntPtr) (should have been resolved before IL gen)
							}
							goto IL_0355;
						}
						// not recovered: Method not found @3AE3E10
						object obj8 = message2;
						obj4 = 61775872 + 568;
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						num = 0;
						NullReferenceException ex3 = default;
						ex2 = ex3;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Unmanaged memory load: [3CF4300]
				object obj9 = 0;
				// not recovered: Method not found @1833988
				nint num5 = (nint)msg;
				// not recovered: Unmanaged memory load: [v92 @ X8_v19 (Il2CppClass<Oculus.Platform.Message`1<Oculus.Platform.Models.PlatformInitialize>>)+528]
				message = (Message<PlatformInitialize>)0;
				// not recovered: Indirect call: [v92 @ X8_v19 (Il2CppClass<Oculus.Platform.Message`1<Oculus.Platform.Models.PlatformInitialize>>)+520] (should have been resolved before IL gen)
				object obj10 = default;
				bool flag6 = obj10 == null;
				message2 = msg;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [3D24130]
					object format = 0;
					// not recovered: Unmanaged memory load: [v86 @ X0_v42+18]
					object arg = default;
					string message5 = string.Format((string)format, arg, 0);
					Debug.LogError(message5);
					Action action2 = this.m_UserFailedEntitlementCheck;
					if (this.m_UserFailedEntitlementCheck != null)
					{
						// not recovered: Indirect call: v204.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					}
					return;
				}
			}
		}
		goto IL_0355;
		IL_0355:
		throw new NullReferenceException();
	}

	[Token(Token = "0x60006AE")]
	[Address(RVA = "0x2F982CC", Offset = "0x2F942CC", Length = "0xE0")]
	private void EntitlementCheckCallback(Message msg)
	{
		Action action;
		if (msg.IsError)
		{
			// not recovered: Unmanaged memory load: [3D2A0A0]
			object message = 0;
			Debug.LogError(message);
			action = this.m_UserFailedEntitlementCheck;
			if (this.m_UserFailedEntitlementCheck != null)
			{
				goto IL_0076;
			}
			return;
		}
		goto IL_00ac;
		IL_00ac:
		// not recovered: Unmanaged memory load: [3D2A0A8]
		object message2 = 0;
		Debug.Log(message2);
		action = this.m_UserPassedEntitlementCheck;
		bool flag = this.m_UserPassedEntitlementCheck == null;
		object obj = !flag;
		if (obj == null)
		{
			return;
		}
		goto IL_0076;
		IL_0076:
		IntPtr method_code = ((Delegate)action).method_code;
		IntPtr method = ((Delegate)action).method;
		IntPtr invoke_impl = ((Delegate)action).invoke_impl;
		// not recovered: Indirect jump: v63 @ X2_v1 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_00ac;
	}

	[Token(Token = "0x60006AF")]
	[Address(RVA = "0x2F983AC", Offset = "0x2F943AC", Length = "0x94")]
	private void QuitAppOnFailure()
	{
		// not recovered: Unmanaged memory load: [3D23BF0]
		object message = 0;
		Debug.LogError(message);
		UnityEngine.Application.Quit();
	}

	[Token(Token = "0x60006B0")]
	[Address(RVA = "0x2F98440", Offset = "0x2F94440", Length = "0x8")]
	public EntitlementCheck()
	{
	}
}
