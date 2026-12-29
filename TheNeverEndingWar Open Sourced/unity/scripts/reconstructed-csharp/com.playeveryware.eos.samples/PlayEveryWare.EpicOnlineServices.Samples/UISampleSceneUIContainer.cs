using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200008D")]
public class UISampleSceneUIContainer : MonoBehaviour
{
	[Token(Token = "0x4000272")]
	[FieldOffset(Offset = "0x20")]
	public LayoutElement ContainerLayout;

	[Token(Token = "0x4000273")]
	[FieldOffset(Offset = "0x28")]
	private float InitialFlexHeight;

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x1C3433C", Offset = "0x1C3033C", Length = "0x30")]
	private void Start()
	{
		LayoutElement containerLayout = ContainerLayout;
		nint num = (nint)containerLayout;
		// not recovered: Indirect call: [v8 @ X8_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+420] (should have been resolved before IL gen)
		float initialFlexHeight = default;
		InitialFlexHeight = initialFlexHeight;
	}

	[Token(Token = "0x6000380")]
	[Address(RVA = "0x1C3436C", Offset = "0x1C3036C", Length = "0x2D0")]
	public unsafe void ShowMenu()
	{
		IEnumerable<SampleMenu> containedSampleMenus = GetContainedSampleMenus();
		bool flag = containedSampleMenus == null;
		object obj = 66658304;
		if (flag)
		{
			goto IL_03c8;
		}
		nint num = (nint)containedSampleMenus;
		// not recovered: Unmanaged memory load: [3CE44A8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v16 (Il2CppClass<System.Collections.Generic.IEnumerable`1<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>>)+126]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v16 (Il2CppClass<System.Collections.Generic.IEnumerable`1<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00e5;
		}
		// not recovered: Unmanaged memory load: [v50 @ X8_v16 (Il2CppClass<System.Collections.Generic.IEnumerable`1<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>>)+90]
		object obj4 = (nint)0 + (nint)8;
		bool flag3 = default;
		bool flag2 = flag3;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v164 @ X10_v32-8]
			object obj5 = 0 - obj2;
			// not recovered: Unmanaged memory load: [v164 @ X10_v32-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			obj3--;
			obj5 = obj3 - 1;
			bool flag4 = obj5 == null;
			obj2 = obj4 + 16;
			flag3 = (nint)obj3 != 1;
			flag2 = flag3;
			obj4 = obj2;
			if (flag3)
			{
				continue;
			}
			goto IL_00e5;
		}
		object obj6 = num + obj4;
		object obj7 = obj6 + 304;
		flag3 = flag2;
		obj2 = obj4;
		goto IL_0624;
		IL_03c8:
		NullReferenceException ex = new NullReferenceException();
		object obj8 = default;
		OutOfMemoryException ex3 = default;
		NullReferenceException ex2;
		nint num2 = default;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
		}
		else
		{
			bool flag5 = num2 != 1;
			ex2 = ex;
			if (flag5)
			{
				goto IL_07a3;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj9 = default;
			ex3 = (OutOfMemoryException)obj9;
		}
		goto IL_0466;
		IL_0466:
		object obj11 = default;
		object obj10 = obj11;
		if (obj11 == null)
		{
			goto IL_07c6;
		}
		object obj12 = obj10;
		// not recovered: Unmanaged memory load: [v439 @ X8_v9+126]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v439 @ X8_v9+126]
		if ((nint)0 == 0)
		{
			goto IL_051f;
		}
		// not recovered: Unmanaged memory load: [v439 @ X8_v9+90]
		object obj14 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v548 @ X10_v8-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj13--;
			obj14 += 16;
			if ((nint)obj13 != 1)
			{
				continue;
			}
			goto IL_051f;
		}
		object obj15 = obj12 + obj14;
		object obj16 = obj15 + 304;
		goto IL_0812;
		IL_07a3:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_07c6:
		bool flag6 = ex3 == null;
		object obj17 = !flag6;
		if (obj17 == null)
		{
			bool flag7 = obj8 == null;
			object obj18 = !flag7;
			OutOfMemoryException ex4 = ex3;
			if (obj18 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex2 = ex5;
		goto IL_07a3;
		IL_051f:
		// not recovered: Method not found @186D9C8
		object obj19 = 0;
		goto IL_0812;
		IL_00e5:
		// not recovered: Method not found @186D9C8
		obj19 = 0;
		goto IL_0624;
		IL_0624:
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CE44B0]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj = 0;
		// not recovered: Unmanaged memory load: [v202 @ X0_v30+8]
		num2 = 0;
		// not recovered: Indirect call: [v202 @ X0_v30] (should have been resolved before IL gen)
		object obj22 = default;
		object obj28 = default;
		SampleMenu sampleMenu = default;
		object obj30 = default;
		while (true)
		{
			if (obj22 != null)
			{
				object obj23 = obj22;
				// not recovered: Unmanaged memory load: [v319 @ X8_v23+126]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [v319 @ X8_v23+126]
				if ((nint)0 == 0)
				{
					goto IL_01fd;
				}
				// not recovered: Unmanaged memory load: [v319 @ X8_v23+90]
				object obj25 = (nint)0 + (nint)8;
				bool flag8 = flag3;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v428 @ X10_v27-8]
					object obj5 = 0 - obj20;
					// not recovered: Unmanaged memory load: [v428 @ X10_v27-8]
					if (0 == (nint)obj20)
					{
						break;
					}
					obj24--;
					obj5 = obj24 - 1;
					bool flag4 = obj5 == null;
					obj2 = obj25 + 16;
					flag3 = (nint)obj24 != 1;
					flag8 = flag3;
					obj25 = obj2;
					if (flag3)
					{
						continue;
					}
					goto IL_01fd;
				}
				object obj26 = obj23 + obj25;
				object obj27 = obj26 + 304;
				flag3 = flag8;
				obj2 = obj25;
				goto IL_06b4;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0396;
			IL_0332:
			// not recovered: Method not found @186D9C8
			obj19 = 0;
			goto IL_074f;
			IL_03a4:
			NullReferenceException ex7 = new NullReferenceException();
			obj11 = (object)(&obj28);
			ex3 = null;
			obj8 = 0;
			goto IL_03c8;
			IL_074f:
			// not recovered: Unmanaged memory load: [v624 @ X0_v42+8]
			num2 = 0;
			// not recovered: Indirect call: [v624 @ X0_v42] (should have been resolved before IL gen)
			if ((object)sampleMenu != null)
			{
				sampleMenu.Show();
				continue;
			}
			goto IL_03a4;
			IL_0396:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_03a4;
			IL_01fd:
			// not recovered: Method not found @186D9C8
			obj19 = 0;
			goto IL_06b4;
			IL_06b4:
			// not recovered: Unmanaged memory load: [v469 @ X0_v39+8]
			num2 = 0;
			// not recovered: Indirect call: [v469 @ X0_v39] (should have been resolved before IL gen)
			object obj29 = obj30 & 1;
			bool flag9 = obj29 == null;
			obj11 = (object)(&obj28);
			ex3 = null;
			obj8 = 0;
			if (flag9)
			{
				break;
			}
			if (obj22 == null)
			{
				goto IL_0396;
			}
			object obj31 = obj22;
			// not recovered: Unmanaged memory load: [v559 @ X8_v26+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v559 @ X8_v26+126]
			if ((nint)0 == 0)
			{
				goto IL_0332;
			}
			// not recovered: Unmanaged memory load: [v559 @ X8_v26+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag10 = flag3;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v610 @ X10_v22-8]
				object obj5 = 0 - obj21;
				// not recovered: Unmanaged memory load: [v610 @ X10_v22-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj32--;
				obj5 = obj32 - 1;
				bool flag4 = obj5 == null;
				obj2 = obj33 + 16;
				flag3 = (nint)obj32 != 1;
				flag10 = flag3;
				obj33 = obj2;
				if (flag3)
				{
					continue;
				}
				goto IL_0332;
			}
			object obj34 = obj31 + obj33;
			object obj35 = obj34 + 304;
			flag3 = flag10;
			obj2 = obj33;
			goto IL_074f;
		}
		goto IL_0466;
		IL_0812:
		// not recovered: Unmanaged memory load: [v567 @ X0_v16+8]
		num2 = 0;
		// not recovered: Indirect call: [v567 @ X0_v16] (should have been resolved before IL gen)
		goto IL_07c6;
	}

	[Token(Token = "0x6000381")]
	[Address(RVA = "0x1C34708", Offset = "0x1C30708", Length = "0x2D0")]
	public unsafe void HideMenu()
	{
		IEnumerable<SampleMenu> containedSampleMenus = GetContainedSampleMenus();
		bool flag = containedSampleMenus == null;
		object obj = 66658304;
		if (flag)
		{
			goto IL_03c8;
		}
		nint num = (nint)containedSampleMenus;
		// not recovered: Unmanaged memory load: [3CE44A8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v16 (Il2CppClass<System.Collections.Generic.IEnumerable`1<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>>)+126]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v16 (Il2CppClass<System.Collections.Generic.IEnumerable`1<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00e5;
		}
		// not recovered: Unmanaged memory load: [v50 @ X8_v16 (Il2CppClass<System.Collections.Generic.IEnumerable`1<PlayEveryWare.EpicOnlineServices.Samples.SampleMenu>>)+90]
		object obj4 = (nint)0 + (nint)8;
		bool flag3 = default;
		bool flag2 = flag3;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v164 @ X10_v32-8]
			object obj5 = 0 - obj2;
			// not recovered: Unmanaged memory load: [v164 @ X10_v32-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			obj3--;
			obj5 = obj3 - 1;
			bool flag4 = obj5 == null;
			obj2 = obj4 + 16;
			flag3 = (nint)obj3 != 1;
			flag2 = flag3;
			obj4 = obj2;
			if (flag3)
			{
				continue;
			}
			goto IL_00e5;
		}
		object obj6 = num + obj4;
		object obj7 = obj6 + 304;
		flag3 = flag2;
		obj2 = obj4;
		goto IL_0624;
		IL_03c8:
		NullReferenceException ex = new NullReferenceException();
		object obj8 = default;
		OutOfMemoryException ex3 = default;
		NullReferenceException ex2;
		nint num2 = default;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
		}
		else
		{
			bool flag5 = num2 != 1;
			ex2 = ex;
			if (flag5)
			{
				goto IL_07a3;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj9 = default;
			ex3 = (OutOfMemoryException)obj9;
		}
		goto IL_0466;
		IL_0466:
		object obj11 = default;
		object obj10 = obj11;
		if (obj11 == null)
		{
			goto IL_07c6;
		}
		object obj12 = obj10;
		// not recovered: Unmanaged memory load: [v439 @ X8_v9+126]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v439 @ X8_v9+126]
		if ((nint)0 == 0)
		{
			goto IL_051f;
		}
		// not recovered: Unmanaged memory load: [v439 @ X8_v9+90]
		object obj14 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v548 @ X10_v8-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj13--;
			obj14 += 16;
			if ((nint)obj13 != 1)
			{
				continue;
			}
			goto IL_051f;
		}
		object obj15 = obj12 + obj14;
		object obj16 = obj15 + 304;
		goto IL_0812;
		IL_07a3:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_07c6:
		bool flag6 = ex3 == null;
		object obj17 = !flag6;
		if (obj17 == null)
		{
			bool flag7 = obj8 == null;
			object obj18 = !flag7;
			OutOfMemoryException ex4 = ex3;
			if (obj18 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex5 = default;
		ex2 = ex5;
		goto IL_07a3;
		IL_051f:
		// not recovered: Method not found @186D9C8
		object obj19 = 0;
		goto IL_0812;
		IL_00e5:
		// not recovered: Method not found @186D9C8
		obj19 = 0;
		goto IL_0624;
		IL_0624:
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CE44B0]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj = 0;
		// not recovered: Unmanaged memory load: [v202 @ X0_v30+8]
		num2 = 0;
		// not recovered: Indirect call: [v202 @ X0_v30] (should have been resolved before IL gen)
		object obj22 = default;
		object obj28 = default;
		SampleMenu sampleMenu = default;
		object obj30 = default;
		while (true)
		{
			if (obj22 != null)
			{
				object obj23 = obj22;
				// not recovered: Unmanaged memory load: [v319 @ X8_v23+126]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [v319 @ X8_v23+126]
				if ((nint)0 == 0)
				{
					goto IL_01fd;
				}
				// not recovered: Unmanaged memory load: [v319 @ X8_v23+90]
				object obj25 = (nint)0 + (nint)8;
				bool flag8 = flag3;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v428 @ X10_v27-8]
					object obj5 = 0 - obj20;
					// not recovered: Unmanaged memory load: [v428 @ X10_v27-8]
					if (0 == (nint)obj20)
					{
						break;
					}
					obj24--;
					obj5 = obj24 - 1;
					bool flag4 = obj5 == null;
					obj2 = obj25 + 16;
					flag3 = (nint)obj24 != 1;
					flag8 = flag3;
					obj25 = obj2;
					if (flag3)
					{
						continue;
					}
					goto IL_01fd;
				}
				object obj26 = obj23 + obj25;
				object obj27 = obj26 + 304;
				flag3 = flag8;
				obj2 = obj25;
				goto IL_06b4;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0396;
			IL_0332:
			// not recovered: Method not found @186D9C8
			obj19 = 0;
			goto IL_074f;
			IL_03a4:
			NullReferenceException ex7 = new NullReferenceException();
			obj11 = (object)(&obj28);
			ex3 = null;
			obj8 = 0;
			goto IL_03c8;
			IL_074f:
			// not recovered: Unmanaged memory load: [v624 @ X0_v42+8]
			num2 = 0;
			// not recovered: Indirect call: [v624 @ X0_v42] (should have been resolved before IL gen)
			if ((object)sampleMenu != null)
			{
				sampleMenu.Hide();
				continue;
			}
			goto IL_03a4;
			IL_0396:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_03a4;
			IL_01fd:
			// not recovered: Method not found @186D9C8
			obj19 = 0;
			goto IL_06b4;
			IL_06b4:
			// not recovered: Unmanaged memory load: [v469 @ X0_v39+8]
			num2 = 0;
			// not recovered: Indirect call: [v469 @ X0_v39] (should have been resolved before IL gen)
			object obj29 = obj30 & 1;
			bool flag9 = obj29 == null;
			obj11 = (object)(&obj28);
			ex3 = null;
			obj8 = 0;
			if (flag9)
			{
				break;
			}
			if (obj22 == null)
			{
				goto IL_0396;
			}
			object obj31 = obj22;
			// not recovered: Unmanaged memory load: [v559 @ X8_v26+126]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v559 @ X8_v26+126]
			if ((nint)0 == 0)
			{
				goto IL_0332;
			}
			// not recovered: Unmanaged memory load: [v559 @ X8_v26+90]
			object obj33 = (nint)0 + (nint)8;
			bool flag10 = flag3;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v610 @ X10_v22-8]
				object obj5 = 0 - obj21;
				// not recovered: Unmanaged memory load: [v610 @ X10_v22-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj32--;
				obj5 = obj32 - 1;
				bool flag4 = obj5 == null;
				obj2 = obj33 + 16;
				flag3 = (nint)obj32 != 1;
				flag10 = flag3;
				obj33 = obj2;
				if (flag3)
				{
					continue;
				}
				goto IL_0332;
			}
			object obj34 = obj31 + obj33;
			object obj35 = obj34 + 304;
			flag3 = flag10;
			obj2 = obj33;
			goto IL_074f;
		}
		goto IL_0466;
		IL_0812:
		// not recovered: Unmanaged memory load: [v567 @ X0_v16+8]
		num2 = 0;
		// not recovered: Indirect call: [v567 @ X0_v16] (should have been resolved before IL gen)
		goto IL_07c6;
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x1C3463C", Offset = "0x1C3063C", Length = "0xCC")]
	private IEnumerable<SampleMenu> GetContainedSampleMenus()
	{
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CE44B8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE44C8]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE44D0]
			object obj3 = 0;
			// not recovered: Method not found @1E46280
			Func<System.__Canon, bool> predicate = new Func<System.__Canon, bool>(this, (IntPtr)obj3);
			IEnumerable<System.__Canon> source = default;
			return (IEnumerable<SampleMenu>)source.Where(predicate);
		}
		return (IEnumerable<SampleMenu>)new NullReferenceException();
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x1C3243C", Offset = "0x1C2E43C", Length = "0x30")]
	public void SetVisible(bool visible)
	{
		LayoutElement containerLayout = ContainerLayout;
		bool flag = !visible;
		float num = 0f;
		if (!flag)
		{
			num = InitialFlexHeight;
		}
		nint num2 = (nint)containerLayout;
		// not recovered: Unmanaged memory load: [v10 @ X8_v2 (Il2CppClass<UnityEngine.UI.LayoutElement>)+438]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v10 @ X8_v2 (Il2CppClass<UnityEngine.UI.LayoutElement>)+430]
		object obj2 = 0;
		// not recovered: Indirect jump: v12 @ X2_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1C349D8", Offset = "0x1C309D8", Length = "0x8")]
	public UISampleSceneUIContainer()
	{
	}
}
