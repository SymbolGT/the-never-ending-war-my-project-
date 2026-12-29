using System.Collections.Generic;
using System.Threading;
using Cpp2ILInjected;
using UnityEngine;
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
	private void Start()
	{
	}

	[Token(Token = "0x6000249")]
	[Address(RVA = "0x1C2197C", Offset = "0x1C1D97C", Length = "0x110")]
	public void CPUTest()
	{
	}

	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1C21A8C", Offset = "0x1C1DA8C", Length = "0x268")]
	public void StartCPUTest()
	{
	}

	[Token(Token = "0x600024B")]
	[Address(RVA = "0x1C21CF4", Offset = "0x1C1DCF4", Length = "0x12C")]
	public void StopCPUTest()
	{
	}

	[Token(Token = "0x600024C")]
	[Address(RVA = "0x1C21E20", Offset = "0x1C1DE20", Length = "0x60")]
	public void ToggleOverride()
	{
	}

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x1C21EE4", Offset = "0x1C1DEE4", Length = "0x84")]
	public void StartGPUTest()
	{
	}

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x1C21F68", Offset = "0x1C1DF68", Length = "0x84")]
	public void StopGPUTest()
	{
	}

	[Token(Token = "0x600024F")]
	[Address(RVA = "0x1C21FEC", Offset = "0x1C1DFEC", Length = "0x9C")]
	private void memtest()
	{
	}

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x1C22088", Offset = "0x1C1E088", Length = "0xFC")]
	public void StartMemoryTest()
	{
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x1C22184", Offset = "0x1C1E184", Length = "0x18")]
	public void StopMemoryTest()
	{
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x1C2219C", Offset = "0x1C1E19C", Length = "0x8")]
	public PerformanceStressTest()
	{
	}
}
