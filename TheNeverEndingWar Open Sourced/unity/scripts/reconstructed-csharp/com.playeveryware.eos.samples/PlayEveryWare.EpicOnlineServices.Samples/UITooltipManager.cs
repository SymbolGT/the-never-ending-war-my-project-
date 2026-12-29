using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000093")]
public class UITooltipManager : MonoBehaviour
{
	[Token(Token = "0x2000094")]
	private struct PositionArea
	{
		[Token(Token = "0x4000292")]
		[FieldOffset(Offset = "0x0")]
		public UITooltipPosition position;

		[Token(Token = "0x4000293")]
		[FieldOffset(Offset = "0x4")]
		public float area;
	}

	[Token(Token = "0x4000287")]
	private static UITooltipManager s_instance;

	[Token(Token = "0x4000288")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform TooltipContainer;

	[Token(Token = "0x4000289")]
	[FieldOffset(Offset = "0x28")]
	public Image TooltipBackground;

	[Token(Token = "0x400028A")]
	[FieldOffset(Offset = "0x30")]
	public Text TooltipText;

	[Token(Token = "0x400028B")]
	[FieldOffset(Offset = "0x38")]
	public LayoutElement TooltipLayout;

	[Tooltip("Amount of time for tooltip to appear on mouse hover in seconds")]
	[Token(Token = "0x400028C")]
	[FieldOffset(Offset = "0x40")]
	public float HoverTime = 2f;

	[Token(Token = "0x400028D")]
	[FieldOffset(Offset = "0x48")]
	private Canvas ownerCanvas;

	[Token(Token = "0x400028E")]
	[FieldOffset(Offset = "0x50")]
	private float tooltipPaddingWidth;

	[Token(Token = "0x400028F")]
	[FieldOffset(Offset = "0x58")]
	private Vector3[] ttWorldCorners;

	[Token(Token = "0x4000290")]
	[FieldOffset(Offset = "0x60")]
	private UITooltip currentTooltip;

	[Token(Token = "0x4000291")]
	[FieldOffset(Offset = "0x68")]
	private UITooltipPosition currentTooltipPosition;

	[Token(Token = "0x17000024")]
	public static UITooltipManager Instance
	{
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x1C353A0", Offset = "0x1C313A0", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE44D8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (UITooltipManager)0;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600039D")]
	[Address(RVA = "0x1C3534C", Offset = "0x1C3134C", Length = "0x54")]
	private static void InitOnPlayMode()
	{
		// not recovered: Unmanaged memory load: [3CE44D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600039F")]
	[Address(RVA = "0x1C353E8", Offset = "0x1C313E8", Length = "0x1DC")]
	public void Awake()
	{
		// not recovered: Unmanaged memory load: [3CE44D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CE4500]
			object message = 0;
			Debug.LogError(message);
			UnityEngine.Object.Destroy(this);
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X8_v5+98]
		object obj5 = 0;
		obj5 = this;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CE44F0]
		object obj8 = 0;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj9 = this + 88;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1E45D68
		object obj11 = this + 72;
		object obj12 = default;
		obj11 = obj12;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE44F8]
		object obj13 = 0;
		// not recovered: Method not found @1E45870
		UnityEngine.Object obj14 = default;
		if (obj14 != null)
		{
			// not recovered: Unmanaged memory load: [v152 @ X0_v20 (UnityEngine.Object)+20]
			int left = ((RectOffset)0).left;
			// not recovered: Unmanaged memory load: [v152 @ X0_v20 (UnityEngine.Object)+20]
			int right = ((RectOffset)0).right;
			float num = (float)right + (float)left;
			tooltipPaddingWidth = num;
		}
	}

	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x1C355C4", Offset = "0x1C315C4", Length = "0x114")]
	public void Update()
	{
		// not recovered: Unmanaged memory load: [3CE4508]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X8_v7+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			KeyControl backquoteKey = ((Keyboard)obj3).backquoteKey;
			bool wasPressedThisFrame = backquoteKey.wasPressedThisFrame;
			bool flag = !wasPressedThisFrame;
			object obj4 = !flag;
			if (obj4 != null)
			{
				goto IL_0092;
			}
		}
		// not recovered: Unmanaged memory load: [3CE4480]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v71 @ X8_v18+98]
		object obj7 = 0;
		if (obj7 != null)
		{
			ButtonControl yButton = ((Gamepad)obj7).yButton;
			if (yButton.wasPressedThisFrame)
			{
				goto IL_0092;
			}
			return;
		}
		return;
		IL_0092:
		EventSystem current = EventSystem.current;
		ToggleTooltip(current.m_CurrentSelected);
	}

	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x1C357E4", Offset = "0x1C317E4", Length = "0x4C")]
	private static Vector2 ScreenToCanvasPosition(Canvas canvas, Vector2 screenPosition)
	{
		int width = Screen.width;
		int height = Screen.height;
		Vector2 viewportPosition = screenPosition / width;
		return ViewportToCanvasPosition(canvas, viewportPosition);
	}

	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x1C35830", Offset = "0x1C31830", Length = "0x84")]
	private static Vector2 ViewportToCanvasPosition(Canvas canvas, Vector2 viewportPosition)
	{
		if ((object)canvas != null)
		{
			// not recovered: Unmanaged memory load: [3CE4200]
			object obj = 0;
			// not recovered: Method not found @1E45870
			RectTransform rectTransform = default;
			if ((object)rectTransform != null)
			{
				return rectTransform.sizeDelta;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	[Token(Token = "0x60003A3")]
	[Address(RVA = "0x1C358B4", Offset = "0x1C318B4", Length = "0x3B4")]
	private UITooltipPosition GetBestPosition()
	{
		// not recovered: Unmanaged memory load: [3CE4518]
		object obj = 0;
		List<PositionArea> list = new List<PositionArea>();
		Vector3[] array = ttWorldCorners;
		if (ttWorldCorners != null)
		{
			if (array.Length == 0)
			{
				goto IL_0783;
			}
			int height = Screen.height;
			if (list != null)
			{
				// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+1C]
				object obj3 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v190 @ X8_v6+18]
					bool flag = num < 0;
					object obj4 = !flag;
					// not recovered: Unmanaged memory load: [v57 @ X8_v3 (UnityEngine.Vector3[])+20]
					object obj5 = (nint)0 * (nint)height;
					PositionArea item = (PositionArea)(1 | obj5);
					if (obj4 == null)
					{
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
						object obj6 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v190 @ X8_v6+18]
						bool flag2 = num2 < 0;
						object obj7 = !flag2;
						if (obj7 != null)
						{
							goto IL_0783;
						}
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
						object obj8 = num3 + 0;
					}
					else
					{
						list.AddWithResize(item);
					}
					int width = Screen.width;
					Vector3[] array2 = ttWorldCorners;
					if (ttWorldCorners != null)
					{
						bool flag3 = array2.Length < 2;
						object obj9 = !flag3;
						object obj10 = array2.Length - 2;
						bool flag4 = obj10 == null;
						object obj11 = ~obj9;
						object obj12 = obj11 | flag4;
						if (obj12 != null)
						{
							goto IL_0783;
						}
						int height2 = Screen.height;
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+1C]
						object obj14 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
							nint num4 = 0;
							// not recovered: Unmanaged memory load: [v192 @ X8_v9+18]
							bool flag5 = num4 < 0;
							object obj15 = !flag5;
							// not recovered: Unmanaged memory load: [v191 @ X8_v8 (UnityEngine.Vector3[])+38]
							object obj16 = (nint)width - (nint)0;
							object obj17 = obj16 * height2;
							PositionArea item2 = (PositionArea)(2 | obj17);
							if (obj15 == null)
							{
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
								object obj18 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v192 @ X8_v9+18]
								bool flag6 = num5 < 0;
								object obj19 = !flag6;
								if (obj19 != null)
								{
									goto IL_0783;
								}
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
								nint num6 = 0;
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
								object obj20 = num6 + 0;
							}
							else
							{
								list.AddWithResize(item2);
							}
							int width2 = Screen.width;
							int height3 = Screen.height;
							Vector3[] array3 = ttWorldCorners;
							if (ttWorldCorners != null)
							{
								object obj21 = array3.Length & 0xFFFFFFFEL;
								if (obj21 == null)
								{
									goto IL_0783;
								}
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
								object obj22 = 0;
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+1C]
								object obj23 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
									nint num7 = 0;
									// not recovered: Unmanaged memory load: [v194 @ X8_v12+18]
									bool flag7 = num7 < 0;
									object obj24 = !flag7;
									// not recovered: Unmanaged memory load: [v166 @ X9_v9 (UnityEngine.Vector3[])+30]
									object obj25 = (nint)height3 - (nint)0;
									object obj26 = obj25 * width2;
									PositionArea item3 = (PositionArea)(3 | obj26);
									if (obj24 == null)
									{
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
										object obj27 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
										nint num8 = 0;
										// not recovered: Unmanaged memory load: [v194 @ X8_v12+18]
										bool flag8 = num8 < 0;
										object obj28 = !flag8;
										if (obj28 != null)
										{
											goto IL_0783;
										}
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
										nint num9 = 0;
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
										object obj29 = num9 + 0;
									}
									else
									{
										list.AddWithResize(item3);
									}
									int width3 = Screen.width;
									Vector3[] array4 = ttWorldCorners;
									if (ttWorldCorners != null)
									{
										if (array4.Length == 0)
										{
											goto IL_0783;
										}
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
										object obj30 = 0;
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+1C]
										object obj31 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
											nint num10 = 0;
											// not recovered: Unmanaged memory load: [v196 @ X8_v15+18]
											bool flag9 = num10 < 0;
											object obj32 = !flag9;
											// not recovered: Unmanaged memory load: [v168 @ X9_v12 (UnityEngine.Vector3[])+24]
											object obj33 = (nint)0 * (nint)width3;
											PositionArea item4 = (PositionArea)(4 | obj33);
											if (obj32 == null)
											{
												// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
												object obj34 = (nint)0 + (nint)1;
												// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
												nint num11 = 0;
												// not recovered: Unmanaged memory load: [v196 @ X8_v15+18]
												bool flag10 = num11 < 0;
												object obj35 = !flag10;
												if (obj35 != null)
												{
													goto IL_0783;
												}
												// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+10]
												nint num12 = 0;
												// not recovered: Unmanaged memory load: [v48 @ X0_v3 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.UITooltipManager+PositionArea>)+18]
												object obj36 = num12 + 0;
											}
											else
											{
												list.AddWithResize(item4);
											}
											// not recovered: Unmanaged memory load: [3CE4548]
											object obj37 = 0;
											object obj38 = obj37;
											// not recovered: Unmanaged memory load: [v432 @ X0_v25+98]
											object obj39 = 0;
											// not recovered: Unmanaged memory load: [v434 @ X8_v18+8]
											Comparison<PositionArea> comparison = (Comparison<PositionArea>)0;
											// not recovered: Unmanaged memory load: [v434 @ X8_v18+8]
											bool flag11 = (nint)0 == 0;
											object obj40 = !flag11;
											if (obj40 == null)
											{
												// not recovered: Unmanaged memory load: [3CE4528]
												object obj41 = 0;
												object obj42 = default;
												Comparison<PositionArea> comparison2 = new Comparison<PositionArea>(obj39, (IntPtr)obj42);
												// not recovered: Unmanaged memory load: [3CE4540]
												obj42 = 0;
												object obj43 = obj37;
												// not recovered: Unmanaged memory load: [v463 @ X8_v22+98]
												object obj44 = 0;
												// not recovered: Unmanaged memory load: [v463 @ X8_v22+98]
												object obj45 = (nint)0 + (nint)8;
												// not recovered: Method not found @1833880
												comparison = comparison2;
											}
											list.Sort(comparison);
											return (UITooltipPosition)list[0];
										}
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0783;
		IL_0783:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (UITooltipPosition)ex2;
	}

	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x1C356D8", Offset = "0x1C316D8", Length = "0x10C")]
	public void ToggleTooltip(GameObject tooltipObject)
	{
		bool flag = tooltipObject == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		bool activeInHierarchy = tooltipObject.activeInHierarchy;
		bool flag3 = !activeInHierarchy;
		object obj2 = !flag3;
		if (obj2 == null)
		{
			HideTooltip(tooltipObject);
		}
		// not recovered: Unmanaged memory load: [3CE4510]
		object obj3 = 0;
		// not recovered: Method not found @1E8AD04
		UnityEngine.Object obj4 = default;
		if (obj4 != null)
		{
			if (obj4 == currentTooltip)
			{
				HideTooltip(tooltipObject);
			}
			else
			{
				ShowTooltip(tooltipObject);
			}
		}
	}

	[Token(Token = "0x60003A5")]
	[Address(RVA = "0x1C35D2C", Offset = "0x1C31D2C", Length = "0xB0")]
	public void ShowTooltip(GameObject tooltipObject)
	{
		if (!(tooltipObject == null))
		{
			// not recovered: Unmanaged memory load: [3CE4510]
			object obj = 0;
			// not recovered: Method not found @1E8AD04
			UITooltip tooltipComp = default;
			ShowTooltip(tooltipComp);
		}
	}

	[Token(Token = "0x60003A6")]
	[Address(RVA = "0x1C35158", Offset = "0x1C31158", Length = "0x1AC")]
	public void ShowTooltip(UITooltip tooltipComp)
	{
		bool flag = tooltipComp == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		object obj2 = this + 96;
		bool flag3 = tooltipComp == (UnityEngine.Object)obj2;
		bool flag4 = !flag3;
		object obj3 = !flag4;
		if (obj3 == null && !string.IsNullOrWhiteSpace(tooltipComp.text))
		{
			currentTooltip = tooltipComp;
			// not recovered: Method not found @1833880
			currentTooltipPosition = tooltipComp.position;
			Transform transform = tooltipComp.transform;
			// not recovered: Unmanaged memory load: [3CE4348]
			object obj4 = 0;
			if (transform != obj4)
			{
				throw new NullReferenceException();
			}
			((RectTransform)transform).GetWorldCorners(ttWorldCorners);
			bool flag5 = currentTooltipPosition == UITooltipPosition.Auto;
			object obj5 = !flag5;
			if (obj5 == null)
			{
				UITooltipPosition bestPosition = GetBestPosition();
				currentTooltipPosition = bestPosition;
			}
			LayoutElement tooltipLayout = TooltipLayout;
			nint num = (nint)tooltipLayout;
			// not recovered: Indirect call: [v174 @ X8_v10 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3D0] (should have been resolved before IL gen)
			Text tooltipText = TooltipText;
			nint num2 = (nint)tooltipText;
			// not recovered: Indirect call: [v175 @ X8_v11 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			GameObject gameObject = TooltipContainer.gameObject;
			gameObject.SetActive(value: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipContainer);
			UpdateTooltipLayout();
		}
	}

	[Token(Token = "0x60003A7")]
	[Address(RVA = "0x1C35DDC", Offset = "0x1C31DDC", Length = "0x238")]
	private void UpdateTooltipLayout()
	{
		// not recovered: Unmanaged memory load: [3CD5B30]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v5+98]
		object obj3 = 0;
		Vector2 vector = (Vector2)obj3;
		Vector2 vector2;
		int num;
		if (currentTooltipPosition <= UITooltipPosition.Right)
		{
			if (currentTooltipPosition != UITooltipPosition.Left)
			{
				bool flag = currentTooltipPosition != UITooltipPosition.Right;
				vector2 = vector;
				if (flag)
				{
					goto IL_03d8;
				}
				Vector3[] array = ttWorldCorners;
				if (ttWorldCorners != null)
				{
					bool flag2 = array.Length < 2;
					object obj4 = !flag2;
					object obj5 = array.Length - 2;
					bool flag3 = obj5 == null;
					object obj6 = ~obj4;
					object obj7 = obj6 | flag3;
					if (obj7 != null)
					{
						goto IL_0382;
					}
					int width = Screen.width;
					int height = Screen.height;
					// not recovered: Unmanaged memory load: [v110 @ X8_v24 (UnityEngine.Vector3[])+38]
					vector = (Vector2)0;
					num = width;
					goto IL_0427;
				}
			}
			else
			{
				Vector3[] array2 = ttWorldCorners;
				if (ttWorldCorners != null)
				{
					int height2 = Screen.height;
					// not recovered: Unmanaged memory load: [v94 @ X8_v23 (UnityEngine.Vector3[])+20]
					vector2 = (Vector2)0;
					goto IL_0434;
				}
			}
		}
		else if (currentTooltipPosition != UITooltipPosition.Top)
		{
			bool flag4 = currentTooltipPosition != UITooltipPosition.Bottom;
			vector2 = vector;
			if (flag4)
			{
				goto IL_03d8;
			}
			int width2 = Screen.width;
			if (ttWorldCorners != null)
			{
				vector2 = (Vector2)width2;
				goto IL_0434;
			}
		}
		else if (ttWorldCorners != null)
		{
			int width3 = Screen.width;
			int height3 = Screen.height;
			vector = (Vector2)0;
			num = width3;
			goto IL_0427;
		}
		goto IL_0374;
		IL_0382:
		throw new IndexOutOfRangeException();
		IL_0427:
		vector2 = (Vector2)num;
		goto IL_03d8;
		IL_0374:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0382;
		IL_0434:
		vector = (Vector2)0;
		goto IL_03d8;
		IL_03d8:
		Vector2 vector3 = ScreenToCanvasPosition(ownerCanvas, vector);
		Vector2 vector4 = ScreenToCanvasPosition(ownerCanvas, vector2);
		UITooltip uITooltip = currentTooltip;
		if ((object)currentTooltip != null)
		{
			object obj8 = vector2 - vector;
			float num2 = (float)obj8 - tooltipPaddingWidth;
			float num3 = ((!(num2 < uITooltip.PreferredWidth)) ? uITooltip.PreferredWidth : num2);
			bool flag5 = uITooltip.PreferredWidth < 0f;
			bool flag6 = uITooltip.PreferredWidth == 0f;
			object obj9 = uITooltip.PreferredWidth ^ uITooltip.PreferredWidth;
			object obj10 = uITooltip.PreferredWidth & obj9;
			bool flag7 = (nint)obj10 < 0;
			bool flag8 = flag5 == flag7;
			object obj11 = !flag6;
			object obj12 = flag8 & obj11;
			object obj13 = ~obj12;
			float num4 = ((obj13 != null) ? num2 : num3);
			if ((object)TooltipText != null)
			{
				Transform transform = TooltipText.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CE4348]
					object obj14 = 0;
					if (transform == obj14)
					{
						Vector2 sizeDelta = ((RectTransform)transform).sizeDelta;
						if (num4 < num2)
						{
							LayoutElement tooltipLayout = TooltipLayout;
							if ((object)TooltipLayout == null)
							{
								goto IL_0374;
							}
							nint num5 = (nint)tooltipLayout;
							// not recovered: Indirect call: [v385 @ X8_v18 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3D0] (should have been resolved before IL gen)
						}
						LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipContainer);
						UpdateTooltipPosition();
						return;
					}
				}
			}
		}
		goto IL_0374;
	}

	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x1C36014", Offset = "0x1C32014", Length = "0x324")]
	private unsafe void UpdateTooltipPosition()
	{
		Vector3[] array = ttWorldCorners;
		Vector2 anchoredPosition;
		if (ttWorldCorners != null)
		{
			Vector2 vector = ScreenToCanvasPosition(ownerCanvas, (Vector2)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0]));
			Vector3[] array2 = ttWorldCorners;
			if (ttWorldCorners != null)
			{
				bool flag = array2.Length < 2;
				object obj = !flag;
				object obj2 = array2.Length - 2;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_0654;
				}
				Vector2 vector2 = ScreenToCanvasPosition(ownerCanvas, (Vector2)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array2[2]));
				if ((object)currentTooltip != null)
				{
					Transform transform = currentTooltip.transform;
					if ((object)transform != null)
					{
						// not recovered: Unmanaged memory load: [3CE4348]
						object obj5 = 0;
						if (transform == obj5)
						{
							Rect rect = ((RectTransform)transform).rect;
							if ((object)TooltipContainer != null)
							{
								Rect rect2 = TooltipContainer.rect;
								if ((object)ownerCanvas != null)
								{
									Transform transform2 = ownerCanvas.transform;
									if ((object)transform2 != null && transform2 == obj5)
									{
										Rect rect3 = ((RectTransform)transform2).rect;
										// not recovered: Unmanaged memory load: [3CD5B30]
										object obj6 = 0;
										object obj7 = obj6;
										// not recovered: Unmanaged memory load: [v298 @ X8_v11+98]
										object obj8 = 0;
										anchoredPosition = (Vector2)obj8;
										object obj10 = default;
										if (currentTooltipPosition <= UITooltipPosition.Right)
										{
											object obj9 = default;
											double num2;
											double num4;
											double num6;
											if (currentTooltipPosition != UITooltipPosition.Left)
											{
												if (currentTooltipPosition != UITooltipPosition.Right)
												{
													goto IL_0684;
												}
												double num = (double)obj9 * 0.5;
												num2 = (double)obj9 * 0.5;
												double num3 = (double)obj10 * 0.5;
												// not recovered: Unmanaged memory load: [v51 @ X8_v3 (UnityEngine.Vector3[])+24]
												num4 = 0.0 + num;
												double num5 = num2;
												// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+3C]
												num6 = num5 + 0.0;
												// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+38]
												double num7 = 0.0 + num3;
												anchoredPosition = (Vector2)num7;
											}
											else
											{
												double num8 = (double)obj9 * 0.5;
												num2 = (double)obj9 * 0.5;
												double num9 = (double)obj10 * 0.5;
												// not recovered: Unmanaged memory load: [v51 @ X8_v3 (UnityEngine.Vector3[])+24]
												num4 = 0.0 + num8;
												double num10 = num2;
												// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+3C]
												num6 = num10 + 0.0;
												// not recovered: Unmanaged memory load: [v51 @ X8_v3 (UnityEngine.Vector3[])+20]
												double num11 = 0.0 - num9;
												anchoredPosition = (Vector2)num11;
											}
											if (!(num4 < num6))
											{
												// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+3C]
												object obj11 = 0 + obj9;
												double num12 = (double)obj11 - num2;
												if (num4 > num12)
												{
												}
											}
										}
										else if (currentTooltipPosition != UITooltipPosition.Top)
										{
											if (currentTooltipPosition == UITooltipPosition.Bottom)
											{
												double num13 = (double)obj10 * 0.5;
												double num14 = (double)obj10 * 0.5;
												// not recovered: Unmanaged memory load: [v51 @ X8_v3 (UnityEngine.Vector3[])+20]
												double num15 = 0.0 + num13;
												double num16 = num14;
												// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+38]
												double num17 = num16 + 0.0;
												bool flag3 = num15 < num17;
												anchoredPosition = (Vector2)num17;
												if (!flag3)
												{
													// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+38]
													object obj12 = 0 + obj10;
													double num18 = (double)obj12 - num14;
													bool flag4 = !(num15 > num18);
													anchoredPosition = (Vector2)num15;
													if (!flag4)
													{
														anchoredPosition = (Vector2)num18;
													}
												}
											}
										}
										else
										{
											double num19 = (double)obj10 * 0.5;
											double num20 = (double)obj10 * 0.5;
											// not recovered: Unmanaged memory load: [v51 @ X8_v3 (UnityEngine.Vector3[])+20]
											double num21 = 0.0 + num19;
											double num22 = num20;
											// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+38]
											double num23 = num22 + 0.0;
											bool flag5 = num21 < num23;
											anchoredPosition = (Vector2)num23;
											if (!flag5)
											{
												// not recovered: Unmanaged memory load: [v195 @ X8_v6 (UnityEngine.Vector3[])+38]
												object obj13 = 0 + obj10;
												double num24 = (double)obj13 - num20;
												bool flag6 = !(num21 > num24);
												anchoredPosition = (Vector2)num21;
												if (!flag6)
												{
													anchoredPosition = (Vector2)num24;
												}
											}
										}
										goto IL_0684;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0646;
		IL_0646:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0654;
		IL_0684:
		if ((object)TooltipContainer != null)
		{
			TooltipContainer.anchoredPosition = anchoredPosition;
			if ((object)TooltipContainer != null)
			{
				GameObject gameObject = TooltipContainer.gameObject;
				if ((object)gameObject != null)
				{
					gameObject.SetActive(value: true);
					return;
				}
			}
		}
		goto IL_0646;
		IL_0654:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x1C35C68", Offset = "0x1C31C68", Length = "0xC4")]
	public void HideTooltip(GameObject tooltipObject)
	{
		bool flag = tooltipObject == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && !(currentTooltip == null))
		{
			// not recovered: Unmanaged memory load: [3CE4510]
			object obj2 = 0;
			// not recovered: Method not found @1E8AD04
			UITooltip tooltipComp = default;
			HideTooltip(tooltipComp);
		}
	}

	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x1C34D74", Offset = "0x1C30D74", Length = "0xB8")]
	public void HideTooltip(UITooltip tooltipComp)
	{
		object obj = this + 96;
		if (tooltipComp == (UnityEngine.Object)obj)
		{
			GameObject gameObject = TooltipContainer.gameObject;
			gameObject.SetActive(value: false);
			obj = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x1C36338", Offset = "0x1C32338", Length = "0x10")]
	public UITooltipManager()
	{
	}
}
