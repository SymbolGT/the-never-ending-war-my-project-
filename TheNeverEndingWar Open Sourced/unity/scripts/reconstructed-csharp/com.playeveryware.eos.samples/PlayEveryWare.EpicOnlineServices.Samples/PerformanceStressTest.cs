using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200004F")]
public class PerformanceStressTest : MonoBehaviour
{
	[Token(Token = "0x2000050")]
	public class UISliderToText : MonoBehaviour
	{
		[Token(Token = "0x4000173")]
		[FieldOffset(Offset = "0x20")]
		public Slider sliderObject;

		[Token(Token = "0x4000174")]
		[FieldOffset(Offset = "0x28")]
		public Text SliderText;

		[Token(Token = "0x6000253")]
		[Address(RVA = "0x1C21E80", Offset = "0x1C1DE80", Length = "0x64")]
		public void updateText()
		{
			Slider slider = sliderObject;
			nint num = (nint)slider;
			Text sliderText = SliderText;
			// not recovered: Indirect call: [v8 @ X9_v2 (Il2CppClass<UnityEngine.UI.Slider>)+410] (should have been resolved before IL gen)
			float num2 = default;
			string text = num2.ToString();
			nint num3 = (nint)sliderText;
			// not recovered: Indirect call: [v43 @ X8_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		}

		[Token(Token = "0x6000254")]
		[Address(RVA = "0x1C221A4", Offset = "0x1C1E1A4", Length = "0x8")]
		public UISliderToText()
		{
		}
	}

	[Token(Token = "0x4000169")]
	[FieldOffset(Offset = "0x20")]
	private int threads;

	[Token(Token = "0x400016A")]
	[FieldOffset(Offset = "0x28")]
	private List<Thread> threadList;

	[Token(Token = "0x400016B")]
	[FieldOffset(Offset = "0x30")]
	private bool threadOverride;

	[Token(Token = "0x400016C")]
	[FieldOffset(Offset = "0x38")]
	public Slider threadSlider;

	[Token(Token = "0x400016D")]
	[FieldOffset(Offset = "0x40")]
	public Slider targetUtilizationSlider;

	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0x48")]
	private float targetUtilization;

	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x50")]
	private UISliderToText _coreSliderScript;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x58")]
	public GameObject gpuRenderObjects;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x60")]
	public Slider memorySlider;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x68")]
	private Thread memoryThread;

	[Token(Token = "0x6000248")]
	[Address(RVA = "0x1C21808", Offset = "0x1C1D808", Length = "0x174")]
	private unsafe void Start()
	{
		// not recovered: Unmanaged memory load: [3CE3BC0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3BC8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE3BE0]
		object obj3 = 0;
		int processorCount = SystemInfo.processorCount;
		int num = this + 32;
		((int*)num)->m_value = processorCount;
		string text = ((int*)num)->ToString();
		string message = (string)obj + text + (string)obj2;
		Debug.Log(message);
		List<System.__Canon> list = new List<System.__Canon>();
		object obj4 = this + 40;
		obj4 = list;
		// not recovered: Method not found @1833880
		EventSystem current = EventSystem.current;
		GameObject selectedGameObject = targetUtilizationSlider.gameObject;
		current.SetSelectedGameObject(selectedGameObject);
	}

	[Token(Token = "0x6000249")]
	[Address(RVA = "0x1C2197C", Offset = "0x1C1D97C", Length = "0x110")]
	public void CPUTest()
	{
		// not recovered: Unmanaged memory load: [3CE3BE8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3CD9178]
		object obj = 0;
		Debug.Log(message);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (true)
		{
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			float num = targetUtilization;
			if (targetUtilization < (float)elapsedMilliseconds)
			{
				long elapsedMilliseconds2;
				do
				{
					int millisecondsTimeout = (int)(1120403456 - num);
					Thread.Sleep(millisecondsTimeout);
					stopwatch.Reset();
					stopwatch.Start();
					elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
					num = targetUtilization;
				}
				while (targetUtilization < (float)elapsedMilliseconds2);
			}
		}
	}

	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1C21A8C", Offset = "0x1C1DA8C", Length = "0x268")]
	public unsafe void StartCPUTest()
	{
		bool flag = (byte)(~(threadOverride ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			Slider slider = threadSlider;
			if ((object)threadSlider == null)
			{
				goto IL_0313;
			}
			nint num = (nint)slider;
			// not recovered: Indirect call: [v75 @ X8_v17 (Il2CppClass<UnityEngine.UI.Slider>)+410] (should have been resolved before IL gen)
		}
		Slider slider2 = targetUtilizationSlider;
		if ((object)targetUtilizationSlider != null)
		{
			// not recovered: Unmanaged memory load: [3CE3C00]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE3C08]
			object obj3 = 0;
			nint num2 = (nint)slider2;
			// not recovered: Indirect call: [v177 @ X8_v5 (Il2CppClass<UnityEngine.UI.Slider>)+410] (should have been resolved before IL gen)
			object obj4 = default;
			double num3 = (double)obj4 + -5.0;
			float num4 = (float)this + 72f;
			((float*)(nint)num4)->m_value = (float)num3;
			int num5 = default;
			string text = num5.ToString();
			string text2 = ((float*)num4)->ToString();
			string message = (string)obj2 + text + (string)obj3 + text2;
			Debug.Log(message);
			if (num5 < 1)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD9180]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE3BF8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD9190]
			object obj7 = 0;
			int num6 = 0;
			while (true)
			{
				List<System.__Canon> list = (List<System.__Canon>)(object)threadList;
				ThreadStart start = new ThreadStart(this, (IntPtr)obj6);
				Thread thread = new Thread(start);
				thread._002Ector(start);
				if (threadList == null)
				{
					break;
				}
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items == null)
				{
					break;
				}
				bool flag2 = list._size < items.Length;
				object obj8 = !flag2;
				if (obj8 == null)
				{
					int size = list._size + 1;
					list._size = size;
					bool flag3 = list._size < items.Length;
					object obj9 = !flag3;
					if (obj9 != null)
					{
						goto IL_0321;
					}
					object obj10 = list._items + list._size;
					object obj11 = obj10 + 32;
					obj11 = thread;
					// not recovered: Method not found @1833880
				}
				else
				{
					((List<System.__Canon>)(object)threadList).AddWithResize((System.__Canon)(object)thread);
				}
				if (threadList == null)
				{
					break;
				}
				System.__Canon _Canon = ((List<System.__Canon>)(object)threadList)[num6];
				if (_Canon == null)
				{
					break;
				}
				((Thread)(object)_Canon).Start();
				num6++;
				if (num6 >= num5)
				{
					return;
				}
			}
		}
		goto IL_0313;
		IL_0321:
		throw new IndexOutOfRangeException();
		IL_0313:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0321;
	}

	[Token(Token = "0x600024B")]
	[Address(RVA = "0x1C21CF4", Offset = "0x1C1DCF4", Length = "0x12C")]
	public void StopCPUTest()
	{
		string text2 = default;
		int num3;
		NullReferenceException ex;
		if (threadList != null)
		{
			// not recovered: Unmanaged memory load: [3CE3C10]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE3BC8]
			object obj2 = 0;
			int num = default;
			string text = num.ToString();
			text2 = (string)obj2;
			string message = (string)obj + text + (string)obj2;
			Debug.Log(message);
			List<System.__Canon> list = (List<System.__Canon>)(object)threadList;
			if (threadList != null)
			{
				int num2 = 0;
				while (true)
				{
					num3 = list._size;
					bool flag = num2 >= list._size;
					ex = (NullReferenceException)(object)list;
					if (flag)
					{
						break;
					}
					System.__Canon _Canon = list[num2];
					bool flag2 = _Canon == null;
					text2 = null;
					if (!flag2)
					{
						((Thread)(object)_Canon).Abort();
						list = (List<System.__Canon>)(object)threadList;
						num2++;
						bool flag3 = threadList == null;
						object obj3 = !flag3;
						text2 = null;
						if (obj3 != null)
						{
							continue;
						}
					}
					goto IL_011c;
				}
				goto IL_0132;
			}
		}
		goto IL_011c;
		IL_0132:
		// not recovered: Unmanaged memory load: [v137 @ X0_v2 (System.NullReferenceException)+1C]
		object obj4 = (nint)0 + (nint)1;
		((Exception)ex)._message = null;
		if (num3 >= 1)
		{
			Array.Clear((Array)(object)((Exception)ex)._className, 0, num3);
		}
		return;
		IL_011c:
		ex = new NullReferenceException();
		num3 = (int)text2;
		goto IL_0132;
	}

	[Token(Token = "0x600024C")]
	[Address(RVA = "0x1C21E20", Offset = "0x1C1DE20", Length = "0x60")]
	public unsafe void ToggleOverride()
	{
		UISliderToText coreSliderScript = _coreSliderScript;
		bool flag = (byte)((threadOverride ? 1u : 0u) ^ 1u) != 0;
		threadOverride = flag;
		if (~(threadOverride ? 1u : 0u) == 0)
		{
			coreSliderScript.updateText();
			return;
		}
		Text sliderText = coreSliderScript.SliderText;
		int num = this + 32;
		string text = ((int*)num)->ToString();
		nint num2 = (nint)sliderText;
		// not recovered: Unmanaged memory load: [v53 @ X8_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
		object obj2 = 0;
		// not recovered: Indirect jump: v40 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x1C21EE4", Offset = "0x1C1DEE4", Length = "0x84")]
	public void StartGPUTest()
	{
		// not recovered: Unmanaged memory load: [3CE3C18]
		object message = 0;
		Debug.Log(message);
		gpuRenderObjects.SetActive(value: true);
	}

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x1C21F68", Offset = "0x1C1DF68", Length = "0x84")]
	public void StopGPUTest()
	{
		// not recovered: Unmanaged memory load: [3CE3C20]
		object message = 0;
		Debug.Log(message);
		gpuRenderObjects.SetActive(value: false);
	}

	[Token(Token = "0x600024F")]
	[Address(RVA = "0x1C21FEC", Offset = "0x1C1DFEC", Length = "0x9C")]
	private void memtest()
	{
		// not recovered: Unmanaged memory load: [3CE3C28]
		object message = 0;
		// not recovered: Unmanaged memory load: [3CE3C30]
		object obj = 0;
		MonoBehaviour.print(message);
		GaseousArray gaseousArray = new GaseousArray();
		Slider slider = memorySlider;
		nint num = (nint)slider;
		// not recovered: Indirect call: [v52 @ X8_v4 (Il2CppClass<UnityEngine.UI.Slider>)+410] (should have been resolved before IL gen)
		GaseousArray gaseousArray2 = default;
		int goalGB = default;
		gaseousArray2.grow(goalGB);
	}

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x1C22088", Offset = "0x1C1E088", Length = "0xFC")]
	public void StartMemoryTest()
	{
		// not recovered: Unmanaged memory load: [3CE3C40]
		object message = 0;
		// not recovered: Unmanaged memory load: [3CD9180]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3C38]
		object obj2 = 0;
		Debug.Log(message);
		ThreadStart start = new ThreadStart(this, (IntPtr)obj2);
		// not recovered: Unmanaged memory load: [3CD9190]
		object obj3 = 0;
		Thread thread = new Thread(start);
		object obj4 = this + 104;
		obj4 = thread;
		// not recovered: Method not found @1833880
		((Thread)obj4).Start();
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x1C22184", Offset = "0x1C1E184", Length = "0x18")]
	public void StopMemoryTest()
	{
		memoryThread.Abort();
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x1C2219C", Offset = "0x1C1E19C", Length = "0x8")]
	public PerformanceStressTest()
	{
	}
}
