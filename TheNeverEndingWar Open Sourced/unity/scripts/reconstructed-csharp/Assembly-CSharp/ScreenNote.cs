using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000133")]
public class ScreenNote : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000A64")]
	private static ScreenNote _0024RITmKu;

	[Token(Token = "0x4000A65")]
	[FieldOffset(Offset = "0x20")]
	public Material textMaterial;

	[Token(Token = "0x4000A66")]
	[FieldOffset(Offset = "0x28")]
	public Material plateMaterial;

	[Token(Token = "0x4000A67")]
	[FieldOffset(Offset = "0x30")]
	public Vector3 spot;

	[Token(Token = "0x4000A68")]
	[FieldOffset(Offset = "0x3C")]
	public float fontSize;

	[Token(Token = "0x4000A69")]
	[FieldOffset(Offset = "0x40")]
	private Transform _0024vKTpKE;

	[Token(Token = "0x4000A6A")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024GtWLRZ;

	[Token(Token = "0x4000A6B")]
	[FieldOffset(Offset = "0x50")]
	private TextMeshPro _0024eRvvQr;

	[Token(Token = "0x4000A6C")]
	[FieldOffset(Offset = "0x58")]
	private float _0024iNCiJz;

	[Token(Token = "0x4000A6D")]
	[FieldOffset(Offset = "0x60")]
	private string _0024kZiQZQ;

	[Token(Token = "0x1700011A")]
	public static ScreenNote _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000881")]
		[Address(RVA = "0x1B06B24", Offset = "0x1B02B24", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB518]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (ScreenNote)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000882")]
		[Address(RVA = "0x1B06B6C", Offset = "0x1B02B6C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CDB518]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000883")]
	[Address(RVA = "0x1B06BC4", Offset = "0x1B02BC4", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CDB518]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000884")]
	[Address(RVA = "0x1B06C1C", Offset = "0x1B02C1C", Length = "0xF4")]
	public static void _0024EBsKtf(string _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CDB518]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v84 @ X8_v9+98]
			object obj5 = 0;
			((ScreenNote)obj5)._0024JaMQKF(_1, _2);
		}
	}

	[Token(Token = "0x6000885")]
	[Address(RVA = "0x1B06E80", Offset = "0x1B02E80", Length = "0x110")]
	public static void _0024BFwJsB(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDB518]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v93 @ X8_v10+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v81 @ X8_v12+60]
			if ((string)0 == _1)
			{
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v122 @ X8_v16+98]
				object obj8 = 0;
				object obj9 = obj8;
				_ = 0;
			}
		}
	}

	[Token(Token = "0x6000886")]
	[Address(RVA = "0x1B06D10", Offset = "0x1B02D10", Length = "0x170")]
	private void _0024JaMQKF(string _1, float _2)
	{
		bool flag = _0024vKTpKE;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || _0024OkVLkG())
		{
			float time = Time.time;
			float num = time + _2;
			object obj2 = this + 96;
			if (_1 != (string)obj2)
			{
				_0024kZiQZQ = _1;
				// not recovered: Method not found @1833880
				TextMeshPro textMeshPro = _0024eRvvQr;
				nint num2 = (nint)textMeshPro;
				// not recovered: Indirect call: [v171 @ X8_v7 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				Vector2 preferredValues = _0024eRvvQr.GetPreferredValues(_1);
				// not recovered: Unmanaged memory load: [A1DE44]
				Vector3 localScale = (Vector3)(num + 0);
				_0024GtWLRZ.localScale = localScale;
			}
			GameObject gameObject = _0024vKTpKE.gameObject;
			if (!gameObject.activeSelf)
			{
				GameObject gameObject2 = _0024vKTpKE.gameObject;
				gameObject2.SetActive(value: true);
			}
		}
	}

	[Token(Token = "0x6000887")]
	[Address(RVA = "0x1B06F90", Offset = "0x1B02F90", Length = "0x468")]
	private bool _0024OkVLkG()
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		Camera main = Camera.main;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)main && (bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			object obj6 = default;
			GameObject gameObject = new GameObject((string)obj6);
			// not recovered: Unmanaged memory load: [3CDB520]
			obj6 = 0;
			if ((object)gameObject != null)
			{
				Transform transform = gameObject.transform;
				object obj7 = this + 64;
				obj7 = transform;
				// not recovered: Method not found @1833880
				if ((object)main != null)
				{
					Transform parent = main.transform;
					if (obj7 != null)
					{
						((Transform)obj7).SetParent(parent, false);
						if (obj7 != null)
						{
							((Transform)obj7).localPosition = spot;
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj8 = 0;
							object obj9 = obj8;
							// not recovered: Unmanaged memory load: [v324 @ X8_v14+98]
							object obj10 = 0;
							Vector3 forward = default;
							Vector3 upwards = default;
							Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
							if ((object)_0024vKTpKE != null)
							{
								Transform transform2 = _0024vKTpKE;
								// not recovered: Unmanaged memory load: [v305 @ X8_v15+18]
								transform2.localRotation = (Quaternion)0;
								GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
								if ((object)gameObject2 != null)
								{
									// not recovered: Unmanaged memory load: [3CD48E0]
									object obj11 = 0;
									// not recovered: Method not found @1E8AD04
									UnityEngine.Object obj12 = default;
									UnityEngine.Object.Destroy(obj12);
									Transform transform3 = gameObject2.transform;
									object obj13 = this + 72;
									obj13 = transform3;
									// not recovered: Method not found @1833880
									if (obj13 != null)
									{
										((Transform)obj13).SetParent((Transform)obj7, false);
										// not recovered: Unmanaged memory load: [3CD48E8]
										object obj14 = 0;
										// not recovered: Method not found @1E8AD04
										Renderer renderer = default;
										if ((object)renderer != null)
										{
											renderer.sharedMaterial = plateMaterial;
											renderer.shadowCastingMode = ShadowCastingMode.Off;
											object obj15 = default;
											GameObject gameObject3 = new GameObject((string)obj15);
											// not recovered: Unmanaged memory load: [3CD6B08]
											obj15 = 0;
											if ((object)gameObject3 != null)
											{
												Transform transform4 = gameObject3.transform;
												if ((object)transform4 != null)
												{
													transform4.SetParent(_0024vKTpKE, worldPositionStays: false);
													// not recovered: Unmanaged memory load: [3CD4970]
													object obj16 = 0;
													// not recovered: Method not found @1E8AC94
													object obj17 = this + 80;
													object obj18 = default;
													obj17 = obj18;
													// not recovered: Method not found @1833880
													if (obj3 != null && obj17 != null)
													{
														object obj19 = obj17;
														// not recovered: Unmanaged memory load: [v89 @ X21_v5 (UnityEngine.Object)+20]
														((TMP_Text)obj19).font = (TMP_FontAsset)0;
														bool flag = textMaterial;
														bool flag2 = !flag;
														object obj20 = 0;
														if (!flag2)
														{
															object obj21 = obj17;
															if (obj17 == null)
															{
																goto IL_0642;
															}
															object obj22 = obj21;
															// not recovered: Unmanaged memory load: [v368 @ X8_v27+558]
															obj20 = 0;
															// not recovered: Indirect call: [v368 @ X8_v27+550] (should have been resolved before IL gen)
														}
														if (obj17 != null)
														{
															((TMP_Text)obj17).fontSize = fontSize;
															TextMeshPro textMeshPro = _0024eRvvQr;
															if ((object)_0024eRvvQr != null)
															{
																nint num = (nint)textMeshPro;
																// not recovered: Indirect call: [v311 @ X8_v25 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
																if (obj17 != null)
																{
																	((TMP_Text)obj17).alignment = TextAlignmentOptions.Center;
																	if (obj17 != null)
																	{
																		((TMP_Text)obj17).textWrappingMode = TextWrappingModes.NoWrap;
																		if (obj17 != null)
																		{
																			RectTransform rectTransform = ((TMP_Text)obj17).rectTransform;
																			if ((object)rectTransform != null)
																			{
																				// not recovered: Unmanaged memory load: [A1D90C]
																				rectTransform.sizeDelta = (Vector2)0;
																				if (obj17 != null)
																				{
																					((TextMeshPro)obj17).sortingOrder = 1;
																					gameObject2.layer = 2;
																					gameObject3.layer = 2;
																					if (obj7 != null)
																					{
																						GameObject gameObject4 = ((Component)obj7).gameObject;
																						if ((object)gameObject4 != null)
																						{
																							gameObject4.SetActive(value: false);
																							return true;
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0642;
		}
		return false;
		IL_0642:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000888")]
	[Address(RVA = "0x1B073F8", Offset = "0x1B033F8", Length = "0xC4")]
	private void Update()
	{
		if (!_0024vKTpKE)
		{
			return;
		}
		GameObject gameObject = _0024vKTpKE.gameObject;
		if (gameObject.activeSelf)
		{
			float time = Time.time;
			if (!(time < _0024iNCiJz))
			{
				GameObject gameObject2 = _0024vKTpKE.gameObject;
				gameObject2.SetActive(value: false);
			}
		}
	}

	[Token(Token = "0x6000889")]
	[Address(RVA = "0x1B074BC", Offset = "0x1B034BC", Length = "0x14")]
	public ScreenNote()
	{
		// not recovered: Unmanaged memory load: [A21200]
		spot = (Vector3)0;
		base._002Ector();
	}
}
