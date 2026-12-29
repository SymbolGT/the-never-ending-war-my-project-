using System;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(700)]
[Token(Token = "0x2000229")]
public class WristDisplay : MonoBehaviour
{
	[Token(Token = "0x4001735")]
	[FieldOffset(Offset = "0x20")]
	public float upArm;

	[Token(Token = "0x4001736")]
	[FieldOffset(Offset = "0x24")]
	public float faceHeight;

	[Token(Token = "0x4001737")]
	[FieldOffset(Offset = "0x28")]
	public float faceScale = 0.8f;

	[Token(Token = "0x4001738")]
	public const string _0024YganZL = "war_hud";

	[Token(Token = "0x4001739")]
	private static int _0024LybuSj;

	[Token(Token = "0x400173A")]
	[FieldOffset(Offset = "0x30")]
	private Transform _0024aXAbcO;

	[Token(Token = "0x400173B")]
	[FieldOffset(Offset = "0x38")]
	private Transform _0024pBPHJK;

	[Token(Token = "0x400173C")]
	[FieldOffset(Offset = "0x40")]
	private Transform _0024fpocrU;

	[Token(Token = "0x400173D")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024ZOXUxX;

	[Token(Token = "0x400173E")]
	[FieldOffset(Offset = "0x50")]
	private TextMeshPro _0024LmvJfk;

	[Token(Token = "0x400173F")]
	[FieldOffset(Offset = "0x58")]
	private TextMeshPro _0024KWPFGK;

	[Token(Token = "0x4001740")]
	[FieldOffset(Offset = "0x60")]
	private TextMeshPro _0024GfGhSS;

	[Token(Token = "0x4001741")]
	[FieldOffset(Offset = "0x68")]
	private TextMeshPro _0024HDcFnl;

	[Token(Token = "0x4001742")]
	[FieldOffset(Offset = "0x70")]
	private TextMeshPro _0024bdzOaq;

	[Token(Token = "0x4001743")]
	[FieldOffset(Offset = "0x78")]
	private Renderer[] _0024RCOqEB;

	[Token(Token = "0x4001744")]
	[FieldOffset(Offset = "0x80")]
	private Material _0024oqDvok;

	[Token(Token = "0x4001745")]
	[FieldOffset(Offset = "0x88")]
	private Material _0024kguzev;

	[Token(Token = "0x4001746")]
	[FieldOffset(Offset = "0x90")]
	private int _0024YLQoqT = -1;

	[Token(Token = "0x4001747")]
	[FieldOffset(Offset = "0x94")]
	private float _0024TKNPrK;

	[Token(Token = "0x4001748")]
	[FieldOffset(Offset = "0x98")]
	private float _0024tFCITW;

	[Token(Token = "0x4001749")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024JShneR;

	[Token(Token = "0x400174A")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024NqMZfD;

	[Token(Token = "0x400174B")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024tCnVIm;

	[Token(Token = "0x400174C")]
	[FieldOffset(Offset = "0xA8")]
	private bool _0024viAAsM;

	[Token(Token = "0x400174D")]
	private const float _0024TmGVCm = 0.058f;

	[Token(Token = "0x1700026F")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x600126E")]
		[Address(RVA = "0x1A602B8", Offset = "0x1A5C2B8", Length = "0xA0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4B88]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			object obj4 = obj3;
			object obj5 = obj3 & 0x80000000L;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD8550]
				object key = 0;
				int num = PlayerPrefs.GetInt((string)key, 1);
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v9+98]
				object obj7 = 0;
				obj7 = num;
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v75 @ X8_v11+98]
				object obj9 = 0;
				obj4 = obj9;
			}
			object obj10 = obj4 - 1;
			return obj10 == null;
		}
		[Token(Token = "0x600126F")]
		[Address(RVA = "0x1A60358", Offset = "0x1A5C358", Length = "0xBC")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD4B88]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CD8550]
			object key = 0;
			// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v58 @ X8_v5+98]
			object obj5 = 0;
			PlayerPrefs.SetInt((string)key, (int)obj5);
			Saves._0024BwxHZw();
		}
	}

	[Token(Token = "0x6001270")]
	[Address(RVA = "0x1A60414", Offset = "0x1A5C414", Length = "0x8E8")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		Camera main = Camera.main;
		object obj2 = obj;
		bool flag = main;
		bool flag2 = !flag;
		string text = null;
		Camera camera;
		if (!flag2)
		{
			Camera main2 = Camera.main;
			bool flag3 = (object)main2 == null;
			text = null;
			camera = main;
			if (flag3)
			{
				goto IL_103f;
			}
			Transform transform = main2.transform;
			text = (string)(object)transform;
		}
		bool flag4 = (object)this == null;
		camera = main;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [3CD48F8]
			object obj3 = 0;
			object obj4 = this + 48;
			obj4 = text;
			// not recovered: Method not found @1833880
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v462 @ X0_v16+98]
			object obj6 = 0;
			UnityEngine.Object obj8;
			if (!(UnityEngine.Object)obj6)
			{
				// not recovered: Unmanaged memory load: [3CD8558]
				object obj7 = 0;
				// not recovered: Method not found @1F3A69C
				UnityEngine.Object obj9 = default;
				obj8 = obj9;
			}
			else
			{
				object obj10 = obj3;
				// not recovered: Unmanaged memory load: [v618 @ X0_v120+98]
				object obj11 = 0;
				obj8 = (UnityEngine.Object)obj11;
			}
			if (!obj8)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4940]
			Material material = (Material)0;
			GameObject gameObject = new GameObject((string)obj2);
			// not recovered: Unmanaged memory load: [3CD8568]
			obj2 = 0;
			text = (string)obj2;
			bool flag5 = (object)gameObject == null;
			Material material2 = null;
			camera = (Camera)(object)gameObject;
			if (!flag5)
			{
				Transform transform2 = gameObject.transform;
				camera = (Camera)(this + 56);
				camera = (Camera)(object)transform2;
				// not recovered: Method not found @1833880
				Transform parent = base.transform;
				bool flag6 = (object)camera == null;
				material2 = null;
				text = null;
				if (!flag6)
				{
					((Transform)(object)camera).SetParent(parent, false);
					GameObject gameObject2 = new GameObject((string)obj2);
					// not recovered: Unmanaged memory load: [3CD4B48]
					obj2 = 0;
					bool flag7 = (object)gameObject2 == null;
					string text2 = null;
					material2 = null;
					if (!flag7)
					{
						Transform transform3 = gameObject2.transform;
						bool flag8 = (object)transform3 == null;
						text2 = null;
						material2 = null;
						text = null;
						if (!flag8)
						{
							transform3.SetParent(_0024pBPHJK, worldPositionStays: false);
							transform3.localPosition = (Vector3)0;
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj12 = 0;
							object obj13 = obj12;
							// not recovered: Unmanaged memory load: [v656 @ X8_v18+98]
							obj2 = 0;
							// not recovered: Unmanaged memory load: [v406 @ X8_v64+14]
							Vector2 vector = (Vector2)0;
							// not recovered: Unmanaged memory load: [v406 @ X8_v64+C]
							Vector3 localScale = (Vector3)(0 * faceScale);
							// not recovered: Unmanaged memory load: [v406 @ X8_v64+10]
							float num = 0f * faceScale;
							transform3.localScale = localScale;
							bool flag9 = (object)obj8 == null;
							text2 = null;
							material2 = null;
							text = null;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [A1DBB4]
								num = 0f;
								// not recovered: Unmanaged memory load: [v308 @ X22_v11 (UnityEngine.Object)+28]
								nint num2 = 0;
								// not recovered: Unmanaged memory load: [A1DAB0]
								Transform transform4 = ((WristDisplay)(object)transform3)._0024ttkkCp(transform3, (Material)num2, (Vector3)0, (Vector2)0);
								// not recovered: Unmanaged memory load: [3CD7448]
								object obj14 = 0;
								Shader shader = Shader.Find((string)obj14);
								// not recovered: Unmanaged memory load: [3CD4810]
								object obj15 = 0;
								obj2 = obj15;
								Material material3 = new Material(shader);
								bool flag10 = (object)material3 == null;
								localScale = (Vector3)0;
								Vector2 vector2 = (Vector2)0;
								text2 = null;
								material2 = null;
								material = material3;
								if (!flag10)
								{
									// not recovered: Unmanaged memory load: [A1DDC8]
									Vector2 vector3 = (Vector2)0;
									// not recovered: Unmanaged memory load: [A1D764]
									material3.color = (Color)0;
									Shader shader2 = Shader.Find((string)obj14);
									obj2 = obj15;
									Material material4 = new Material(shader2);
									bool flag11 = (object)material4 == null;
									Material material5 = material4;
									vector = (Vector2)1.0;
									// not recovered: Unmanaged memory load: [A1DDC8]
									num = 0f;
									// not recovered: Unmanaged memory load: [A1D764]
									localScale = (Vector3)0;
									// not recovered: Unmanaged memory load: [A1DDC8]
									vector2 = (Vector2)0;
									text2 = null;
									material2 = null;
									material = material3;
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [A1D790]
										vector2 = (Vector2)0;
										// not recovered: Unmanaged memory load: [A1DAC0]
										material4.color = (Color)0;
										Shader shader3 = Shader.Find((string)obj14);
										obj2 = obj15;
										Material material6 = new Material(shader3);
										bool flag12 = (object)material6 == null;
										Shader shader4 = shader3;
										material5 = material4;
										vector = (Vector2)1.0;
										// not recovered: Unmanaged memory load: [A1DC98]
										num = 0f;
										// not recovered: Unmanaged memory load: [A1DAC0]
										localScale = (Vector3)0;
										text2 = null;
										material2 = null;
										material = material3;
										if (!flag12)
										{
											// not recovered: Unmanaged memory load: [A1DEB0]
											material6.color = (Color)0;
											// not recovered: Unmanaged memory load: [3CD8570]
											object _ = 0;
											// not recovered: Unmanaged memory load: [A1DCAC]
											Vector3 vector4 = (Vector3)0;
											// not recovered: Unmanaged memory load: [A1DBB0]
											Vector2 vector5 = (Vector2)0;
											UnityEngine.Object _2 = obj8;
											// not recovered: Unmanaged memory load: [A1D870]
											TextMeshPro textMeshPro = ((WristDisplay)(object)material6)._0024OMVCfT(transform3, (GameMenu)_2, (Vector3)0, (string)_);
											object obj16 = this + 80;
											obj16 = textMeshPro;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CD8578]
											object _3 = 0;
											// not recovered: Unmanaged memory load: [A1DA40]
											float num3 = 0f;
											UnityEngine.Object _4 = obj8;
											// not recovered: Unmanaged memory load: [A1D870]
											WristDisplay wristDisplay = default;
											TextMeshPro textMeshPro2 = wristDisplay._0024OMVCfT(transform3, (GameMenu)_4, (Vector3)0, (string)_3);
											object obj17 = this + 88;
											obj17 = textMeshPro2;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CD8580]
											object _5 = 0;
											UnityEngine.Object _6 = obj8;
											// not recovered: Unmanaged memory load: [A1D870]
											WristDisplay wristDisplay2 = default;
											TextMeshPro textMeshPro3 = wristDisplay2._0024OMVCfT(transform3, (GameMenu)_6, (Vector3)0, (string)_5);
											object obj18 = this + 104;
											obj18 = textMeshPro3;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CD4A78]
											object obj19 = 0;
											// not recovered: Unmanaged memory load: [A1DBF4]
											num = 0f;
											text2 = (string)obj19;
											WristDisplay wristDisplay3 = default;
											TextMeshPro textMeshPro4 = wristDisplay3._0024OMVCfT(transform3, (GameMenu)obj8, (Vector3)0, (string)obj19);
											shader4 = (Shader)(this + 96);
											shader4 = (Shader)(object)textMeshPro4;
											// not recovered: Method not found @1833880
											bool flag13 = (object)shader4 == null;
											material5 = material4;
											vector = (Vector2)1.0;
											localScale = (Vector3)0;
											material2 = (Material)obj8;
											material = material3;
											obj2 = 10604544;
											if (!flag13)
											{
												((TMP_Text)(object)shader4).alignment = TextAlignmentOptions.Center;
												bool flag14 = (object)shader4 == null;
												material5 = material4;
												vector = (Vector2)1.0;
												localScale = (Vector3)0;
												material2 = null;
												material = material3;
												text = (string)514;
												obj2 = 10604544;
												if (!flag14)
												{
													RectTransform rectTransform = ((TMP_Text)(object)shader4).rectTransform;
													bool flag15 = (object)rectTransform == null;
													material5 = material4;
													vector = (Vector2)1.0;
													localScale = (Vector3)0;
													material2 = null;
													material = material3;
													text = null;
													obj2 = 10604544;
													if (!flag15)
													{
														// not recovered: Unmanaged memory load: [A1DDC8]
														rectTransform.sizeDelta = (Vector2)0;
														text2 = (string)obj19;
														// not recovered: Unmanaged memory load: [A1DFE8]
														num = 0f;
														TextMeshPro textMeshPro5 = ((WristDisplay)(object)rectTransform)._0024OMVCfT(transform3, (GameMenu)obj8, (Vector3)0, (string)obj19);
														UnityEngine.Object obj20 = (UnityEngine.Object)(this + 112);
														obj20 = textMeshPro5;
														// not recovered: Method not found @1833880
														bool flag16 = (object)obj20 == null;
														material5 = material4;
														vector = (Vector2)1.0;
														localScale = (Vector3)0;
														material2 = (Material)obj8;
														material = material3;
														obj8 = obj20;
														obj2 = 10604544;
														if (!flag16)
														{
															((TMP_Text)obj20).alignment = TextAlignmentOptions.Center;
															bool flag17 = (object)obj20 == null;
															material5 = material4;
															vector = (Vector2)1.0;
															localScale = (Vector3)0;
															material2 = null;
															material = material3;
															obj8 = obj20;
															text = (string)514;
															obj2 = 10604544;
															if (!flag17)
															{
																UnityEngine.Object obj21 = obj20;
																// not recovered: Unmanaged memory load: [A1D99C]
																((TMP_Text)obj21).fontSize = 0f;
																bool flag18 = (object)obj20 == null;
																material5 = material4;
																vector = (Vector2)1.0;
																// not recovered: Unmanaged memory load: [A1D99C]
																localScale = (Vector3)0;
																material2 = null;
																material = material3;
																obj8 = obj20;
																text = null;
																obj2 = 10604544;
																if (!flag18)
																{
																	((TMP_Text)obj20).lineSpacing = -20f;
																	bool flag19 = (object)obj20 == null;
																	material5 = material4;
																	vector = (Vector2)1.0;
																	localScale = (Vector3)(-20.0);
																	material2 = null;
																	material = material3;
																	obj8 = obj20;
																	text = null;
																	obj2 = 10604544;
																	if (!flag19)
																	{
																		RectTransform rectTransform2 = ((TMP_Text)obj20).rectTransform;
																		bool flag20 = (object)rectTransform2 == null;
																		material5 = material4;
																		vector = (Vector2)1.0;
																		localScale = (Vector3)(-20.0);
																		material2 = null;
																		material = material3;
																		obj8 = obj20;
																		text = null;
																		obj2 = 10604544;
																		if (!flag20)
																		{
																			// not recovered: Unmanaged memory load: [A1DE4C]
																			num = 0f;
																			// not recovered: Unmanaged memory load: [A1DFB4]
																			rectTransform2.sizeDelta = (Vector2)0;
																			bool flag21 = (object)obj20 == null;
																			material5 = material4;
																			vector = (Vector2)1.0;
																			// not recovered: Unmanaged memory load: [A1DFB4]
																			localScale = (Vector3)0;
																			material2 = null;
																			material = material3;
																			obj8 = obj20;
																			text = null;
																			obj2 = 10604544;
																			if (!flag21)
																			{
																				((TMP_Text)obj20).richText = true;
																				// not recovered: Unmanaged memory load: [A1E058]
																				vector5 = (Vector2)0;
																				UnityEngine.Object obj22 = obj20;
																				// not recovered: Unmanaged memory load: [A1DCAC]
																				nint num4 = 0;
																				// not recovered: Unmanaged memory load: [A1E058]
																				Transform transform5 = ((WristDisplay)obj22)._0024ttkkCp(transform3, material6, (Vector3)num4, (Vector2)0);
																				// not recovered: Unmanaged memory load: [A1DCAC]
																				nint num5 = 0;
																				// not recovered: Unmanaged memory load: [A1E058]
																				Transform transform6 = ((WristDisplay)(object)transform5)._0024ttkkCp(transform3, material6, (Vector3)num5, (Vector2)0);
																				// not recovered: Unmanaged memory load: [A1DB30]
																				vector3 = (Vector2)0;
																				// not recovered: Unmanaged memory load: [A1DCAC]
																				nint num6 = 0;
																				// not recovered: Unmanaged memory load: [A1E058]
																				Transform transform7 = ((WristDisplay)(object)transform6)._0024ttkkCp(transform3, material3, (Vector3)num6, (Vector2)0);
																				object obj23 = this + 64;
																				obj23 = transform7;
																				// not recovered: Method not found @1833880
																				// not recovered: Unmanaged memory load: [A1DCAC]
																				nint num7 = 0;
																				// not recovered: Unmanaged memory load: [A1E058]
																				WristDisplay wristDisplay4 = default;
																				Transform transform8 = wristDisplay4._0024ttkkCp(transform3, material4, (Vector3)num7, (Vector2)0);
																				object obj24 = this + 72;
																				obj24 = transform8;
																				// not recovered: Method not found @1833880
																				Shader shader5 = Shader.Find((string)obj14);
																				obj2 = obj15;
																				Material material7 = new Material(shader5);
																				bool flag22 = (object)material7 == null;
																				material5 = material4;
																				// not recovered: Unmanaged memory load: [A1DA40]
																				num = 0f;
																				// not recovered: Unmanaged memory load: [A1DCAC]
																				localScale = (Vector3)0;
																				material2 = null;
																				material = material7;
																				obj8 = shader5;
																				if (!flag22)
																				{
																					// not recovered: Unmanaged memory load: [A1DB10]
																					material7.color = (Color)0;
																					obj8 = (UnityEngine.Object)(this + 128);
																					obj8 = material7;
																					// not recovered: Method not found @1833880
																					object obj25 = this + 136;
																					obj25 = material6;
																					// not recovered: Method not found @1833880
																					// not recovered: Unmanaged memory load: [3CD8560]
																					obj2 = 0;
																					// not recovered: Unknown call target operand: "SzArrayNew"
																					material = (Material)(this + 120);
																					string text3 = default;
																					material = (Material)(object)text3;
																					// not recovered: Method not found @1833880
																					shader4 = (Shader)(object)material;
																					bool flag23 = (object)material == null;
																					material5 = material4;
																					vector = (Vector2)1.0;
																					// not recovered: Unmanaged memory load: [A1DB10]
																					localScale = (Vector3)0;
																					material2 = null;
																					if (!flag23)
																					{
																						// not recovered: Unmanaged memory load: [A1D854]
																						num3 = 0f;
																						// not recovered: Unmanaged memory load: [A1DAEC]
																						vector5 = (Vector2)0;
																						// not recovered: Unmanaged memory load: [A1DD8C]
																						vector4 = (Vector3)0;
																						// not recovered: Unmanaged memory load: [3CD4968]
																						obj14 = 0;
																						Shader shader6 = (Shader)(object)material;
																						Material material8 = null;
																						object obj26 = 32;
																						// not recovered: Unmanaged memory load: [A1DB10]
																						Vector3 vector6 = (Vector3)0;
																						Material material9 = null;
																						WristDisplay wristDisplay5 = default;
																						Material material12 = default;
																						IndexOutOfRangeException ex = default;
																						while (true)
																						{
																							Material material10 = material8;
																							// not recovered: Unmanaged memory load: [v186 @ X26_v7 (UnityEngine.Shader)+18]
																							bool flag24 = (nint)material10 < 0;
																							object obj27 = !flag24;
																							Material material11 = material8;
																							// not recovered: Unmanaged memory load: [v186 @ X26_v7 (UnityEngine.Shader)+18]
																							bool flag25 = (nint)material11 >= 0;
																							material5 = material8;
																							obj15 = obj26;
																							localScale = vector6;
																							material2 = material9;
																							if (!flag25)
																							{
																								material2 = (Material)obj8;
																								float num8 = (float)material8 * num3;
																								localScale = (Vector3)(num8 + vector5);
																								UnityEngine.Object _7 = obj8;
																								Vector3 _8 = localScale;
																								// not recovered: Unmanaged memory load: [A1D8BC]
																								Transform transform9 = wristDisplay5._0024ttkkCp(transform3, (Material)_7, _8, (Vector2)0);
																								bool flag26 = (object)transform9 == null;
																								material5 = material8;
																								obj15 = obj26;
																								if (flag26)
																								{
																									break;
																								}
																								object obj28 = obj14;
																								// not recovered: Method not found @1E45870
																								object obj29;
																								if ((object)material12 != null)
																								{
																									nint num9 = (nint)shader6;
																									// not recovered: Unmanaged memory load: [v830 @ X8_v55 (Il2CppClass<UnityEngine.Shader>)+40]
																									obj28 = 0;
																									// not recovered: Method not found @1833984
																									bool flag27 = ex == null;
																									// not recovered: Unmanaged memory load: [v830 @ X8_v55 (Il2CppClass<UnityEngine.Shader>)+40]
																									obj29 = 0;
																									if (flag27)
																									{
																										goto IL_10ca;
																									}
																								}
																								Material material13 = material8;
																								// not recovered: Unmanaged memory load: [v186 @ X26_v7 (UnityEngine.Shader)+18]
																								bool flag28 = (nint)material13 < 0;
																								obj27 = !flag28;
																								if (obj27 == null)
																								{
																									obj2 = (object)shader6 + (object)material8;
																									object obj30 = (object)shader6 + obj26;
																									// not recovered: Method not found @1833880
																									material5 = (Material)(material8 + 1);
																									obj15 = obj26 + 8;
																									bool flag29 = (object)material == null;
																									object obj31 = !flag29;
																									shader6 = (Shader)(object)material;
																									material8 = material5;
																									obj26 = obj15;
																									vector6 = localScale;
																									material9 = material2;
																									if (obj31 == null)
																									{
																										break;
																									}
																									continue;
																								}
																								ex = new IndexOutOfRangeException();
																								obj29 = obj28;
																								goto IL_10ca;
																							}
																							if ((object)camera == null)
																							{
																								break;
																							}
																							GameObject gameObject3 = camera.gameObject;
																							bool flag30 = (object)gameObject3 == null;
																							text = null;
																							if (flag30)
																							{
																								break;
																							}
																							gameObject3.SetActive(value: false);
																							_0024viAAsM = true;
																							return;
																							IL_10ca:
																							// not recovered: Method not found @1833D8C
																							throw new ArgumentNullException();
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
		}
		goto IL_103f;
		IL_103f:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001271")]
	[Address(RVA = "0x1A610DC", Offset = "0x1A5D0DC", Length = "0x3C8")]
	private bool _0024CSkFmi(GorillaBodyRig _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				if (!_1.leftHand || !_1.leftLower)
				{
					goto IL_0416;
				}
				if ((object)_1.leftHand != null)
				{
					Vector3 position = _1.leftHand.position;
					Quaternion quaternion = _1._0024SdFBuA(_1: true);
					if ((object)_1.leftLower != null)
					{
						Vector3 position2 = _1.leftLower.position;
						Quaternion quaternion3 = default;
						Quaternion quaternion2 = (Quaternion)(quaternion3 - quaternion3);
						object obj2 = default;
						object obj = obj2 - obj2;
						object obj4 = default;
						object obj3 = obj4 - obj4;
						object obj5 = quaternion2 * quaternion2;
						object obj6 = obj * obj;
						object obj7 = obj5 + obj6;
						object obj8 = obj3 * obj3;
						object obj9 = obj8 + obj7;
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj10 = 0;
						// not recovered: Unmanaged memory load: [A1DF14]
						if ((nint)obj9 < 0)
						{
							object obj11 = obj10;
							// not recovered: Unmanaged memory load: [v416 @ X8_v24+98]
							object obj12 = 0;
							// not recovered: Unmanaged memory load: [v422 @ X8_v25+48]
							Vector3 vector = quaternion3 * (Vector3)0;
							obj3 = obj4;
							quaternion2 = quaternion3;
							obj = obj2;
						}
						object obj13 = quaternion2 * quaternion2;
						object obj14 = obj * obj;
						object obj15 = obj13 + obj14;
						object obj16 = obj3 * obj3;
						object obj17 = obj15 + obj16;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DF8C]
						bool flag = (nint)obj17 <= 0;
						object obj18 = 0;
						object obj19 = 0;
						object obj20 = 0;
						if (!flag)
						{
							obj18 = quaternion2 / obj17;
							obj19 = obj / obj17;
							obj20 = obj3 / obj17;
						}
						object obj21 = obj10;
						// not recovered: Unmanaged memory load: [v482 @ X8_v13+98]
						object obj22 = 0;
						// not recovered: Unmanaged memory load: [v488 @ X8_v14+18]
						Vector3 vector2 = quaternion3 * (Vector3)0;
						object obj23 = obj18 * obj18;
						object obj24 = obj19 * obj19;
						// not recovered: Unmanaged memory load: [3CD4860]
						object obj25 = 0;
						object obj26 = obj25;
						object obj27 = obj23 + obj24;
						object obj28 = obj20 * obj20;
						// not recovered: Unmanaged memory load: [v496 @ X8_v17+98]
						object obj29 = 0;
						object obj30 = obj28 + obj27;
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29);
						object obj31 = obj2;
						Quaternion quaternion4 = quaternion3;
						object obj32 = obj4;
						object obj35 = default;
						if (!flag2)
						{
							object obj33 = obj18 * quaternion3;
							object obj34 = obj19 * obj2;
							obj35 = obj20 * obj4;
							object obj36 = obj33 + obj34;
							object obj37 = obj35 + obj36;
							object obj38 = obj37 / obj30;
							object obj39 = obj18 * obj38;
							object obj40 = obj19 * obj38;
							object obj41 = obj20 * obj38;
							quaternion4 = (Quaternion)(quaternion3 - obj39);
							obj31 = obj2 - obj40;
							obj32 = obj4 - obj41;
						}
						object obj42 = quaternion4 * quaternion4;
						object obj43 = obj31 * obj31;
						object obj44 = obj42 + obj43;
						object obj45 = obj32 * obj32;
						object obj46 = obj44 + obj45;
						// not recovered: Unmanaged memory load: [A1DF14]
						if ((nint)obj46 < 0)
						{
							goto IL_0416;
						}
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						object obj47 = obj35;
						// not recovered: Unmanaged memory load: [A1DF8C]
						bool flag3 = (nint)obj47 <= 0;
						object obj48 = 0;
						object obj49 = 0;
						if (!flag3)
						{
							obj49 = quaternion4 / obj35;
							obj48 = obj31 / obj35;
						}
						object obj50 = obj18 * obj48;
						object obj51 = obj19 * obj49;
						Quaternion rotation = (Quaternion)(obj50 - obj51);
						Vector3 forward = default;
						Vector3 upwards = default;
						Quaternion quaternion5 = Quaternion.Internal_LookRotation(in forward, in upwards);
						if ((object)_0024pBPHJK != null)
						{
							float num = (float)obj18 * upArm;
							Vector3 position3 = (Vector3)(quaternion3 - num);
							_0024pBPHJK.SetPositionAndRotation(position3, rotation);
							return true;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0416;
		IL_0416:
		return false;
	}

	[Token(Token = "0x6001272")]
	[Address(RVA = "0x1A60CFC", Offset = "0x1A5CCFC", Length = "0x1A4")]
	private Transform _0024ttkkCp(Transform _1, Material _2, Vector3 _3, Vector2 _4)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj2 = default;
			UnityEngine.Object.DestroyImmediate(obj2);
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					transform2.localPosition = _3;
					Transform transform3 = gameObject.transform;
					if ((object)transform3 != null)
					{
						// not recovered: Unmanaged memory load: [3CD48E8]
						object obj3 = 0;
						transform3.localScale = _4;
						// not recovered: Method not found @1E8AD04
						Renderer renderer = default;
						if ((object)renderer != null)
						{
							renderer.sharedMaterial = _2;
							renderer.shadowCastingMode = ShadowCastingMode.Off;
							renderer.receiveShadows = false;
							return gameObject.transform;
						}
					}
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001273")]
	[Address(RVA = "0x1A60EA0", Offset = "0x1A5CEA0", Length = "0x23C")]
	private TextMeshPro _0024OMVCfT(Transform _1, GameMenu _2, Vector3 _3, string _4)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4AA0]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		TMP_Text tMP_Text = default;
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4970]
					object obj3 = 0;
					transform2.localPosition = _3;
					// not recovered: Method not found @1E8AC94
					if ((object)_2 != null)
					{
						if ((bool)_2.font)
						{
							if ((object)tMP_Text != null)
							{
								tMP_Text.font = _2.font;
								bool flag = false;
								goto IL_0170;
							}
						}
						else
						{
							bool flag2 = (object)tMP_Text == null;
							bool flag = false;
							if (!flag2)
							{
								goto IL_0170;
							}
						}
					}
				}
			}
		}
		goto IL_026b;
		IL_0170:
		// not recovered: Unmanaged memory load: [A1DFE0]
		tMP_Text.fontSize = 0f;
		nint num = (nint)tMP_Text;
		// not recovered: Indirect call: [v126 @ X8_v8 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)
		tMP_Text.alignment = TextAlignmentOptions.Left;
		tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
		tMP_Text.overflowMode = TextOverflowModes.Overflow;
		RectTransform rectTransform = tMP_Text.rectTransform;
		if ((object)rectTransform != null)
		{
			// not recovered: Unmanaged memory load: [3CD4968]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [A1E014]
			rectTransform.sizeDelta = (Vector2)0;
			nint num2 = (nint)tMP_Text;
			// not recovered: Indirect call: [v127 @ X8_v10 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)
			// not recovered: Method not found @1E45870
			Renderer renderer = default;
			if ((object)renderer != null)
			{
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				return (TextMeshPro)tMP_Text;
			}
		}
		goto IL_026b;
		IL_026b:
		return (TextMeshPro)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001274")]
	[Address(RVA = "0x1A614A4", Offset = "0x1A5D4A4", Length = "0x13C")]
	private void _0024bchSSG(Transform _1, float _2)
	{
		bool flag = _2 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_2 > 1.0);
			num = _2;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		double num2 = num;
		// not recovered: Unmanaged memory load: [A1E058]
		double num3 = num2 * 0.0;
		// not recovered: Unmanaged memory load: [A1DF14]
		double num4;
		if (num3 < 0.0)
		{
			// not recovered: Unmanaged memory load: [A1DF14]
			num4 = 0.0;
		}
		else
		{
			num4 = num3;
		}
		Vector3 localScale = _1.localScale;
		_1.localScale = (Vector3)num4;
		Vector3 localPosition = _1.localPosition;
		Vector3 localPosition2 = _1.localPosition;
		double num5 = 1.0 - num;
		double num6 = num5;
		// not recovered: Unmanaged memory load: [A1E058]
		double num7 = num6 * 0.0;
		double num8 = num7 * -0.5;
		// not recovered: Unmanaged memory load: [A1DCAC]
		Vector3 localPosition3 = (Vector3)(num8 + 0);
		_1.localPosition = localPosition3;
		GameObject gameObject = _1.gameObject;
		double num9 = num;
		// not recovered: Unmanaged memory load: [A1DFD4]
		double num10 = num9 - 0.0;
		bool flag3 = num10 < 0.0;
		bool flag4 = num10 == 0.0;
		double num11 = num;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj = num11 ^ 0;
		object obj2 = num ^ num10;
		object obj3 = obj & obj2;
		bool flag5 = (nint)obj3 < 0;
		bool flag6 = flag3 == flag5;
		object obj4 = !flag4;
		object obj5 = flag6 & obj4;
		bool activeSelf = gameObject.activeSelf;
		if ((nint)obj5 != (activeSelf ? 1 : 0))
		{
			GameObject gameObject2 = _1.gameObject;
			double num12 = num;
			// not recovered: Unmanaged memory load: [A1DFD4]
			double num13 = num12 - 0.0;
			bool flag7 = num13 < 0.0;
			bool flag8 = num13 == 0.0;
			double num14 = num;
			// not recovered: Unmanaged memory load: [A1DFD4]
			object obj6 = num14 ^ 0;
			object obj7 = num ^ num13;
			object obj8 = obj6 & obj7;
			bool flag9 = (nint)obj8 < 0;
			bool flag10 = flag7 == flag9;
			object obj9 = !flag8;
			bool active = (byte)((flag10 & obj9) ? 1 : 0) != 0;
			gameObject2.SetActive(active);
		}
	}

	[Token(Token = "0x6001275")]
	[Address(RVA = "0x1A615E0", Offset = "0x1A5D5E0", Length = "0x10F8")]
	private unsafe void LateUpdate()
	{
		if (~(_0024viAAsM ? 1u : 0u) != 0)
		{
			return;
		}
		UnityEngine.Object obj = (UnityEngine.Object)(this + 48);
		bool flag = obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		Material material;
		int num2;
		int num;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				bool flag3 = (object)main2 == null;
				num = 0;
				num2 = 0;
				material = null;
				if (flag3)
				{
					goto IL_225e;
				}
				Transform transform = main2.transform;
				obj = transform;
				// not recovered: Method not found @1833880
			}
		}
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v390 @ X0_v89+98]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		if (!obj || !(UnityEngine.Object)obj5)
		{
			return;
		}
		bool flag4 = obj5 == null;
		num = 0;
		num2 = 0;
		bool flag5 = false;
		material = null;
		bool flag26;
		object obj20;
		object obj19;
		double num9;
		bool flag22;
		bool flag23;
		int num8;
		int num6;
		int num7;
		bool flag24;
		UnityEngine.Object obj16;
		int num3;
		float num4;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
			bool flag6 = (nint)0 == 0;
			num = 0;
			num2 = 0;
			flag5 = false;
			material = null;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [v837 @ X8_v67+18]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v837 @ X8_v67+20]
				if ((nint)0 == 0)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v1123 @ X0_v100+98]
				object obj10 = 0;
				UnityEngine.Object obj11 = (UnityEngine.Object)obj10;
				bool flag7 = (UnityEngine.Object)obj10;
				bool flag8 = !flag7;
				obj = null;
				if (!flag8)
				{
					bool flag9 = obj10 == null;
					num = 0;
					num2 = 0;
					flag5 = (byte)(int)obj10 != 0;
					material = null;
					obj = null;
					if (flag9)
					{
						goto IL_225e;
					}
					// not recovered: Unmanaged memory load: [v682 @ X22_v13 (UnityEngine.Object)+28]
					obj = (UnityEngine.Object)0;
				}
				bool flag10 = _0024ZMneaX;
				bool flag11 = !flag10;
				object obj12 = !flag11;
				if (obj12 == null)
				{
					bool flag12 = Traitors._0024RNniif;
					bool flag13 = !flag12;
					material = null;
					if (flag13)
					{
						goto IL_04f7;
					}
				}
				// not recovered: Unmanaged memory load: [3CD48A0]
				flag5 = false;
				bool value = ((bool*)(flag5 ? 1 : 0))->m_value;
				// not recovered: Unmanaged memory load: [v1246 @ X0_v310 (System.Boolean)+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v1302 @ X8_v225+10]
				object obj14 = 0 & 0x80000000L;
				bool flag14 = obj14 == null;
				object obj15 = !flag14;
				material = null;
				if (obj15 == null)
				{
					bool flag15 = obj;
					bool flag16 = !flag15;
					material = null;
					if (!flag16)
					{
						bool flag17 = (object)obj == null;
						num = 0;
						num2 = 0;
						obj16 = (UnityEngine.Object)66646016;
						material = null;
						if (flag17)
						{
							goto IL_225e;
						}
						bool flag18 = ((Behaviour)obj).isActiveAndEnabled;
						bool flag19 = !flag18;
						material = null;
						if (!flag19)
						{
							// not recovered: Method not found @1939EC8
							UnityEngine.Object obj17 = default;
							if ((bool)obj17)
							{
								// not recovered: Method not found @1939EC8
								object obj18 = default;
								bool flag20 = obj18 == null;
								num = 0;
								num2 = 0;
								obj16 = (UnityEngine.Object)66646016;
								material = null;
								if (flag20)
								{
									goto IL_225e;
								}
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								num4 = 0f;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								bool flag21 = (nint)0 < (nint)0;
								obj19 = !flag21;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								flag22 = (nint)0 < (nint)0;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								flag23 = (nint)0 == 0;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								num6 = (int)(num5 ^ 0);
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								num7 = (int)((nint)0 & (nint)num6);
								flag24 = num7 < 0;
								bool flag25 = flag22 == flag24;
								obj20 = !flag23;
								flag26 = (byte)((flag25 & obj20) ? 1 : 0) != 0;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								num8 = 0;
								// not recovered: Unmanaged memory load: [v746 @ X0_v321+D0]
								num9 = 0.0;
								obj16 = null;
								flag5 = flag26;
								material = null;
							}
							else
							{
								obj16 = null;
								flag5 = true;
								material = null;
							}
							goto IL_2895;
						}
					}
				}
				goto IL_04f7;
			}
		}
		goto IL_225e;
		IL_04f7:
		obj16 = (UnityEngine.Object)1;
		flag5 = false;
		goto IL_2895;
		IL_22c4:
		string text2;
		string text = text2;
		goto IL_22d1;
		IL_1466:
		string text4;
		string text3 = text4;
		goto IL_2e76;
		IL_127c:
		bool flag28;
		bool flag27 = !flag28;
		object obj21 = !flag27;
		bool flag30;
		float num10;
		string text5;
		if (obj21 == null)
		{
			if (Traitors._0024RNniif)
			{
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj22 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array = default;
				bool flag29 = array == null;
				num = 0;
				flag26 = flag30;
				num9 = num10;
				flag5 = flag28;
				material = (Material)5;
				if (!flag29)
				{
					// not recovered: Unmanaged memory load: [3CD85D0]
					object obj23 = 0;
					text5 = (string)obj23;
					// not recovered: Method not found @15D4AC4
					// not recovered: Unmanaged memory load: [3CD6238]
					object obj24 = 0;
					object obj25 = obj24;
					// not recovered: Unmanaged memory load: [v1725 @ X8_v173+98]
					object obj26 = 0;
					bool flag31 = obj26 == null;
					num = 0;
					flag26 = flag30;
					num9 = num10;
					flag5 = flag28;
					material = null;
					if (!flag31)
					{
						Traitors.Role _ = ((Traitors)obj26)._0024RDPaOs;
						Color color = ((Traitors)obj26)._0024lLWtUp(_);
						Color color2 = default;
						string text6 = ColorUtility.ToHtmlStringRGB(in color2);
						// not recovered: Method not found @15D4AC4
						// not recovered: Unmanaged memory load: [3CD62F0]
						object obj27 = 0;
						text5 = (string)obj27;
						// not recovered: Method not found @15D4AC4
						object obj28 = obj24;
						// not recovered: Unmanaged memory load: [v1908 @ X8_v178+98]
						object obj29 = 0;
						bool flag32 = obj29 == null;
						num = 0;
						Traitors traitors = (Traitors)1;
						flag26 = flag30;
						num9 = num10;
						flag5 = flag28;
						material = (Material)2;
						if (!flag32)
						{
							Traitors.Role _2 = ((Traitors)obj29)._0024RDPaOs;
							string text7 = Traitors._0024uwqcCi(_2);
							// not recovered: Method not found @15D4AC4
							// not recovered: Unmanaged memory load: [3CD85E0]
							object obj30 = 0;
							text5 = (string)obj30;
							// not recovered: Method not found @15D4AC4
							text4 = string.Concat(array);
							traitors = (Traitors)1;
							goto IL_1466;
						}
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4C20]
				Traitors traitors = (Traitors)0;
				nint num11 = (nint)traitors;
				// not recovered: Unmanaged memory load: [v1681 @ X8_v154 (Il2CppClass<Traitors>)+98]
				object obj31 = 0;
				if (!(UnityEngine.Object)obj31)
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj32 = 0;
					text3 = (string)obj32;
					goto IL_2e76;
				}
				nint num12 = (nint)traitors;
				// not recovered: Unmanaged memory load: [v1732 @ X8_v160 (Il2CppClass<Traitors>)+98]
				object obj33 = 0;
				bool flag33 = obj33 == null;
				num = 0;
				flag26 = flag30;
				num9 = num10;
				obj16 = (UnityEngine.Object)66646016;
				flag5 = flag28;
				material = null;
				if (!flag33)
				{
					string text8 = ((Loadout)obj33)._0024qpRVuG;
					// not recovered: Unmanaged memory load: [3CD85C8]
					object obj34 = 0;
					text4 = (string)obj34 + text8;
					text5 = null;
					goto IL_1466;
				}
			}
			goto IL_225e;
		}
		goto IL_2cc1;
		IL_225e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_226c;
		IL_2895:
		bool flag34 = (object)_0024pBPHJK == null;
		num = 0;
		num2 = 0;
		if (!flag34)
		{
			GameObject gameObject = _0024pBPHJK.gameObject;
			bool flag35 = (object)gameObject == null;
			num = 0;
			num2 = 0;
			material = null;
			if (!flag35)
			{
				bool activeSelf = gameObject.activeSelf;
				bool flag36 = (flag5 ? 1 : 0) < (activeSelf ? 1 : 0);
				obj19 = !flag36;
				num9 = (double)(flag5 ? 1 : 0) - (double)(activeSelf ? 1 : 0);
				flag22 = num9 < 0.0;
				flag23 = flag5 == activeSelf;
				num8 = ((flag5 ^ activeSelf) ? 1 : 0);
				num6 = ((flag5 ^ num9) ? 1 : 0);
				num7 = num8 & num6;
				flag24 = num7 < 0;
				bool flag37 = false;
				if (flag23)
				{
					goto IL_0689;
				}
				bool flag38 = (object)_0024pBPHJK == null;
				num = 0;
				num2 = 0;
				material = null;
				if (!flag38)
				{
					GameObject gameObject2 = _0024pBPHJK.gameObject;
					bool flag39 = (object)gameObject2 == null;
					num = 0;
					num2 = 0;
					material = null;
					if (!flag39)
					{
						gameObject2.SetActive(flag5);
						text5 = null;
						flag37 = flag5;
						goto IL_0689;
					}
				}
			}
		}
		goto IL_225e;
		IL_2cc1:
		int num13;
		if ((bool)obj)
		{
			bool flag40 = (object)obj == null;
			num = 0;
			flag26 = flag30;
			num9 = num10;
			flag5 = flag28;
			material = null;
			if (flag40)
			{
				goto IL_225e;
			}
			// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+54]
			num13 = 0;
		}
		else
		{
			num13 = 0;
		}
		bool flag41 = !flag28;
		int num14 = num13;
		flag5 = flag28;
		material = null;
		bool flag46 = default;
		if (!flag41)
		{
			num3 = _0024YLQoqT;
			bool flag42 = num13 < _0024YLQoqT;
			obj19 = !flag42;
			num10 = (float)num13 - (float)_0024YLQoqT;
			flag22 = num10 < 0f;
			flag23 = num10 == 0f;
			num8 = num13 ^ _0024YLQoqT;
			num6 = num13 ^ num10;
			num7 = num8 & num6;
			flag24 = num7 < 0;
			flag30 = num13 != _0024YLQoqT;
			num14 = num13;
			flag5 = flag28;
			material = null;
			if (flag30)
			{
				obj = _0024HDcFnl;
				_0024YLQoqT = num13;
				string text9 = num14.ToString();
				// not recovered: Unmanaged memory load: [3CD85E8]
				object obj35 = 0;
				string text10 = (string)obj35 + text9;
				bool flag43 = (object)_0024HDcFnl == null;
				num = 0;
				text5 = null;
				flag26 = flag30;
				num9 = num10;
				flag5 = flag28;
				material = (Material)(object)text9;
				if (!flag43)
				{
					nint num15 = (nint)obj;
					// not recovered: Unmanaged memory load: [v1808 @ X8_v125 (Il2CppClass<UnityEngine.Object>)+530]
					num3 = 0;
					// not recovered: Unmanaged memory load: [v1808 @ X8_v125 (Il2CppClass<UnityEngine.Object>)+538]
					text5 = (string)0;
					// not recovered: Indirect call: [v1808 @ X8_v125 (Il2CppClass<UnityEngine.Object>)+530] (should have been resolved before IL gen)
					Renderer[] array2 = _0024RCOqEB;
					bool flag44 = _0024RCOqEB == null;
					num = 0;
					flag26 = flag30;
					num9 = num10;
					flag5 = flag28;
					material = (Material)(object)text10;
					if (!flag44)
					{
						bool flag45 = flag46;
						// not recovered: Unmanaged memory load: [v1808 @ X8_v125 (Il2CppClass<UnityEngine.Object>)+538]
						string text11 = (string)0;
						Material material2 = (Material)(object)text10;
						UnityEngine.Object obj36 = null;
						while (true)
						{
							num3 = array2.Length;
							bool flag47 = (nint)obj36 < array2.Length;
							obj19 = !flag47;
							num10 = (float)obj36 - (float)array2.Length;
							flag22 = num10 < 0f;
							flag23 = num10 == 0f;
							num8 = obj36 ^ array2.Length;
							num6 = ((obj36 ^ num10) ? 1 : 0);
							num7 = num8 & num6;
							flag24 = num7 < 0;
							flag30 = (nint)obj36 >= array2.Length;
							flag46 = flag45;
							text5 = text11;
							obj16 = (UnityEngine.Object)128;
							flag5 = true;
							material = material2;
							obj = obj36;
							if (flag30)
							{
								break;
							}
							bool flag48 = (nint)obj36 < array2.Length;
							obj19 = !flag48;
							num9 = (double)obj36 - (double)array2.Length;
							flag22 = num9 < 0.0;
							flag23 = num9 == 0.0;
							num8 = obj36 ^ array2.Length;
							num6 = ((obj36 ^ num9) ? 1 : 0);
							num7 = num8 & num6;
							flag24 = num7 < 0;
							if (obj19 == null)
							{
								object obj37 = (object)array2 + (object)obj36;
								// not recovered: Unmanaged memory load: [v862 @ X8_v128+20]
								bool flag49 = (nint)0 == 0;
								num = 0;
								flag46 = flag45;
								text5 = text11;
								flag26 = flag30;
								obj16 = (UnityEngine.Object)128;
								flag5 = true;
								material = material2;
								obj = obj36;
								if (!flag49)
								{
									bool flag50 = (nint)obj36 < num14;
									obj19 = !flag50;
									num9 = (double)obj36 - (double)num14;
									flag22 = num9 < 0.0;
									flag23 = num9 == 0.0;
									num8 = obj36 ^ num14;
									num6 = ((obj36 ^ num9) ? 1 : 0);
									num7 = num8 & num6;
									flag24 = num7 < 0;
									bool flag51 = flag22 == flag24;
									flag26 = !flag51;
									flag46 = !flag26;
									if (!flag46)
									{
										bool flag52 = true;
									}
									else
									{
										bool flag52 = true;
									}
									// not recovered: Unmanaged memory load: [this @ X0 (WristDisplay)+v1930 @ X8_v130 (System.Boolean)]
									material = (Material)0;
									// not recovered: Unmanaged memory load: [v862 @ X8_v128+20]
									nint num16 = 0;
									// not recovered: Unmanaged memory load: [this @ X0 (WristDisplay)+v1930 @ X8_v130 (System.Boolean)]
									((Renderer)num16).sharedMaterial = (Material)0;
									array2 = _0024RCOqEB;
									obj = (UnityEngine.Object)(obj36 + 1);
									bool flag53 = _0024RCOqEB == null;
									object obj38 = !flag53;
									num = 0;
									text5 = null;
									obj16 = (UnityEngine.Object)128;
									flag5 = true;
									flag45 = flag46;
									text11 = null;
									// not recovered: Unmanaged memory load: [this @ X0 (WristDisplay)+v1930 @ X8_v130 (System.Boolean)]
									material2 = (Material)0;
									obj36 = obj;
									if (obj38 != null)
									{
										continue;
									}
								}
								goto IL_225e;
							}
							goto IL_2842;
						}
						goto IL_1881;
					}
				}
				goto IL_225e;
			}
		}
		goto IL_1881;
		IL_2a6f:
		float num17;
		object obj39;
		float _3 = num17 / (float)obj39;
		WristDisplay wristDisplay = default;
		float num18 = wristDisplay._0024wwqtey(_0024fpocrU, _0024JShneR, _3);
		float num20;
		float num19;
		float _4 = num19 / num20;
		_0024JShneR = num18;
		float num21 = wristDisplay._0024wwqtey(_0024ZOXUxX, _0024NqMZfD, _4);
		_0024NqMZfD = num21;
		bool flag54 = _0024CSkFmi((GorillaBodyRig)obj);
		float time = Time.time;
		bool flag55 = time < _0024tCnVIm;
		obj19 = !flag55;
		num10 = time - _0024tCnVIm;
		flag22 = time < _0024tCnVIm;
		flag23 = num10 == 0f;
		num8 = time ^ _0024tCnVIm;
		num6 = time ^ num10;
		num7 = num8 & num6;
		flag24 = num7 < 0;
		if (flag22)
		{
			return;
		}
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [A1D99C]
		float num22 = 0f;
		float num23 = time2;
		// not recovered: Unmanaged memory load: [A1D99C]
		num4 = num23 + 0f;
		_0024tCnVIm = num4;
		// not recovered: Unmanaged memory load: [3CD6B10]
		obj16 = (UnityEngine.Object)0;
		nint num24 = (nint)obj16;
		// not recovered: Unmanaged memory load: [v1566 @ X8_v94 (Il2CppClass<UnityEngine.Object>)+98]
		object obj40 = 0;
		bool flag56 = (UnityEngine.Object)obj40;
		bool flag57 = !flag56;
		obj = null;
		if (!flag57)
		{
			nint num25 = (nint)obj16;
			// not recovered: Unmanaged memory load: [v1604 @ X8_v191 (Il2CppClass<UnityEngine.Object>)+98]
			object obj41 = 0;
			bool flag58 = obj41 == null;
			num = 0;
			flag26 = flag30;
			num9 = num10;
			flag5 = false;
			material = null;
			obj = null;
			if (flag58)
			{
				goto IL_225e;
			}
			bool flag59 = ((Behaviour)obj41).isActiveAndEnabled;
			bool flag60 = !flag59;
			obj = null;
			if (!flag60)
			{
				nint num26 = (nint)obj16;
				// not recovered: Unmanaged memory load: [v1666 @ X8_v195 (Il2CppClass<UnityEngine.Object>)+98]
				object obj42 = 0;
				obj = (UnityEngine.Object)obj42;
			}
		}
		flag28 = obj != null;
		Renderer[] array3 = _0024RCOqEB;
		bool flag61 = _0024RCOqEB == null;
		text5 = null;
		if (!flag61)
		{
			num3 = array3.Length;
			bool flag62 = array3.Length == 0;
			text5 = null;
			if (!flag62)
			{
				bool flag63 = array3[0];
				bool flag64 = !flag63;
				text5 = null;
				if (!flag64)
				{
					Renderer[] array4 = _0024RCOqEB;
					bool flag65 = _0024RCOqEB == null;
					num = 0;
					text5 = null;
					flag26 = flag30;
					num9 = num10;
					flag5 = flag28;
					material = null;
					if (!flag65)
					{
						num3 = array4.Length;
						bool flag66 = (object)array4[0] == null;
						num = 0;
						text5 = null;
						flag26 = flag30;
						num9 = num10;
						flag5 = flag28;
						material = null;
						if (!flag66)
						{
							GameObject gameObject3 = array4[0].gameObject;
							bool flag67 = (object)gameObject3 == null;
							num = 0;
							text5 = null;
							flag26 = flag30;
							num9 = num10;
							flag5 = flag28;
							material = null;
							if (!flag67)
							{
								bool activeSelf2 = gameObject3.activeSelf;
								bool flag68 = (flag28 ? 1 : 0) < (activeSelf2 ? 1 : 0);
								obj19 = !flag68;
								num10 = (float)(flag28 ? 1 : 0) - (float)(activeSelf2 ? 1 : 0);
								flag22 = num10 < 0f;
								flag23 = flag28 == activeSelf2;
								num8 = ((flag28 ^ activeSelf2) ? 1 : 0);
								num6 = ((flag28 ^ num10) ? 1 : 0);
								num7 = num8 & num6;
								flag24 = num7 < 0;
								text5 = null;
								num3 = (activeSelf2 ? 1 : 0);
								if (!flag23)
								{
									Traitors traitors = (Traitors)(object)_0024RCOqEB;
									bool flag69 = _0024RCOqEB == null;
									num = 0;
									num2 = 0;
									text5 = null;
									flag26 = flag30;
									num9 = num10;
									num3 = (activeSelf2 ? 1 : 0);
									flag5 = flag28;
									material = null;
									if (flag69)
									{
										goto IL_225e;
									}
									CancellationTokenSource cancellationTokenSource = ((MonoBehaviour)traitors).m_CancellationTokenSource;
									bool flag70 = (nint)((MonoBehaviour)traitors).m_CancellationTokenSource < 1;
									obj19 = !flag70;
									num10 = (float)((MonoBehaviour)traitors).m_CancellationTokenSource - 1f;
									flag22 = num10 < 0f;
									flag23 = num10 == 0f;
									num8 = ((MonoBehaviour)traitors).m_CancellationTokenSource ^ 1;
									num6 = ((MonoBehaviour)traitors).m_CancellationTokenSource ^ num10;
									num7 = num8 & num6;
									flag24 = num7 < 0;
									flag30 = (nint)((MonoBehaviour)traitors).m_CancellationTokenSource < 1;
									num2 = 0;
									text5 = null;
									num3 = (activeSelf2 ? 1 : 0);
									if (!flag30)
									{
										num2 = 0;
										string text12 = null;
										flag26 = flag30;
										int num27 = 0;
										while (true)
										{
											bool flag71 = num27 < (nint)cancellationTokenSource;
											obj19 = !flag71;
											num9 = (double)num27 - (double)cancellationTokenSource;
											flag22 = num9 < 0.0;
											flag23 = num9 == 0.0;
											num8 = num27 ^ cancellationTokenSource;
											num6 = num27 ^ num9;
											num7 = num8 & num6;
											flag24 = num7 < 0;
											if (obj19 != null)
											{
												break;
											}
											object obj43 = traitors + num27;
											// not recovered: Unmanaged memory load: [v849 @ X8_v187+20]
											if (!(UnityEngine.Object)0)
											{
												goto IL_118b;
											}
											// not recovered: Unmanaged memory load: [v849 @ X8_v187+20]
											bool flag72 = (nint)0 == 0;
											num = 0;
											text5 = text12;
											num3 = num27;
											flag5 = flag28;
											material = null;
											if (!flag72)
											{
												// not recovered: Unmanaged memory load: [v849 @ X8_v187+20]
												GameObject gameObject4 = ((Component)0).gameObject;
												bool flag73 = (object)gameObject4 == null;
												num = 0;
												text5 = text12;
												num3 = num27;
												flag5 = flag28;
												material = null;
												if (!flag73)
												{
													gameObject4.SetActive(flag28);
													text12 = null;
													goto IL_118b;
												}
											}
											goto IL_225e;
											IL_118b:
											cancellationTokenSource = ((MonoBehaviour)traitors).m_CancellationTokenSource;
											num3 = num2 + 1;
											bool flag74 = num3 < (nint)((MonoBehaviour)traitors).m_CancellationTokenSource;
											obj19 = !flag74;
											num10 = (float)num3 - (float)((MonoBehaviour)traitors).m_CancellationTokenSource;
											flag22 = num10 < 0f;
											flag23 = num10 == 0f;
											num8 = num3 ^ ((MonoBehaviour)traitors).m_CancellationTokenSource;
											num6 = num3 ^ num10;
											num7 = num8 & num6;
											flag24 = num7 < 0;
											flag30 = num3 < (nint)((MonoBehaviour)traitors).m_CancellationTokenSource;
											num2 = num3;
											text5 = text12;
											num2 = num3;
											flag26 = flag30;
											num27 = num3;
											if (flag30)
											{
												continue;
											}
											goto IL_127c;
										}
										goto IL_2842;
									}
								}
								goto IL_127c;
							}
						}
					}
					goto IL_225e;
				}
			}
		}
		goto IL_127c;
		IL_2aee:
		bool flag75 = (object)obj16 == null;
		num = 0;
		object obj44;
		flag5 = (byte)(int)obj44 != 0;
		if (flag75)
		{
			goto IL_225e;
		}
		nint num28 = (nint)obj16;
		// not recovered: Unmanaged memory load: [v1513 @ X8_v205 (Il2CppClass<UnityEngine.Object>)+530]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v1513 @ X8_v205 (Il2CppClass<UnityEngine.Object>)+538]
		text5 = (string)0;
		// not recovered: Indirect call: [v1513 @ X8_v205 (Il2CppClass<UnityEngine.Object>)+530] (should have been resolved before IL gen)
		flag30 = flag26;
		goto IL_2a6f;
		IL_2e76:
		bool flag76 = Traitors._0024RNniif;
		bool flag77 = !flag76;
		object obj45 = !flag77;
		if (obj45 == null)
		{
			bool flag78 = Loadout._0024WGppCI;
			bool flag79 = !flag78;
			object obj46 = !flag79;
			if (obj46 == null)
			{
				byte b = ((GunHands)obj5)._0024eBNpgR;
				int num29 = b & 0xFF;
				bool flag80 = num29 == 0;
				flag30 = !flag80;
				if (!flag30)
				{
					string text13 = num2.ToString();
					// not recovered: Unmanaged memory load: [3CD85B0]
					object obj47 = 0;
					string text14 = text3 + (string)obj47 + text13;
					string text15 = null;
					// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+270]
					num2 = 0;
					text5 = text13;
					text3 = text14;
				}
			}
		}
		byte b2 = ((GunHands)obj5)._0024eBNpgR;
		int num30 = b2 & 0xFF;
		flag22 = num30 < 0;
		flag23 = num30 == 0;
		flag24 = false;
		obj19 = 0;
		material = null;
		if (!flag23)
		{
			byte b3 = ((GunHands)obj5)._0024eBNpgR;
			num3 = b3 & 0xFF;
			// not recovered: Unmanaged memory load: [3CD85B8]
			object obj48 = 0;
			bool flag81 = num3 < 2;
			obj19 = !flag81;
			num10 = (float)num3 - 2f;
			flag22 = num10 < 0f;
			flag23 = num10 == 0f;
			num8 = num3 ^ 2;
			num6 = num3 ^ num10;
			num7 = num8 & num6;
			flag24 = num7 < 0;
			object obj49 = !flag23;
			flag30 = (byte)(obj19 & obj49) != 0;
			flag46 = !flag30;
			if (flag46)
			{
				// not recovered: Unmanaged memory load: [3CD85D8]
				obj48 = 0;
			}
			text3 = (string)obj48;
			material = null;
		}
		TextMeshPro textMeshPro = _0024HDcFnl;
		bool flag82 = (object)_0024HDcFnl == null;
		num = 0;
		flag26 = flag30;
		num9 = num10;
		flag5 = flag28;
		if (flag82)
		{
			goto IL_225e;
		}
		nint num31 = (nint)textMeshPro;
		// not recovered: Unmanaged memory load: [v851 @ X8_v139 (Il2CppClass<TMPro.TextMeshPro>)+520]
		num3 = 0;
		// not recovered: Indirect call: [v851 @ X8_v139 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
		string text16 = default;
		bool flag83 = text16 != text3;
		bool flag84 = !flag83;
		text5 = null;
		if (!flag84)
		{
			TextMeshPro textMeshPro2 = _0024HDcFnl;
			bool flag85 = (object)_0024HDcFnl == null;
			num = 0;
			text5 = null;
			flag26 = flag30;
			num9 = num10;
			flag5 = flag28;
			material = (Material)(object)text3;
			if (flag85)
			{
				goto IL_225e;
			}
			nint num32 = (nint)textMeshPro2;
			// not recovered: Unmanaged memory load: [v1916 @ X8_v142 (Il2CppClass<TMPro.TextMeshPro>)+530]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v1916 @ X8_v142 (Il2CppClass<TMPro.TextMeshPro>)+538]
			text5 = (string)0;
			// not recovered: Indirect call: [v1916 @ X8_v142 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		_0024YLQoqT = -1;
		goto IL_2cc1;
		IL_0689:
		if (!flag5)
		{
			return;
		}
		if ((object)obj16 != null)
		{
		}
		// not recovered: Method not found @1939EC8
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj50 = 0;
		object obj51 = obj50;
		// not recovered: Unmanaged memory load: [v1393 @ X8_v85+98]
		obj44 = 0;
		UnityEngine.Object obj52 = (UnityEngine.Object)obj44;
		UnityEngine.Object obj53 = default;
		if ((bool)obj53)
		{
			bool flag86 = (object)obj53 == null;
			num = 0;
			num2 = 0;
			obj16 = obj53;
			flag5 = (byte)(int)obj44 != 0;
			material = null;
			if (flag86)
			{
				goto IL_225e;
			}
			// not recovered: Unmanaged memory load: [v1370 @ X0_v113 (UnityEngine.Object)+D0]
			num17 = 0f;
		}
		else
		{
			num17 = 1.1204035E+09f;
		}
		if ((bool)obj53)
		{
			bool flag87 = (object)obj53 == null;
			num = 0;
			num2 = 0;
			obj16 = obj53;
			flag5 = (byte)(int)obj44 != 0;
			material = null;
			if (flag87)
			{
				goto IL_225e;
			}
			// not recovered: Unmanaged memory load: [v1370 @ X0_v113 (UnityEngine.Object)+38]
			obj39 = 0;
		}
		else
		{
			obj39 = 1120403456;
		}
		bool flag88 = (UnityEngine.Object)obj44;
		bool flag89 = !flag88;
		num19 = 0f;
		if (!flag89)
		{
			bool flag90 = obj44 == null;
			num = 0;
			num2 = 0;
			num19 = 0f;
			obj16 = obj53;
			flag5 = (byte)(int)obj44 != 0;
			material = null;
			if (flag90)
			{
				goto IL_225e;
			}
			// not recovered: Unmanaged memory load: [v198 @ X22_v16 (UnityEngine.Object)+98]
			num19 = 0f;
		}
		bool flag91 = (UnityEngine.Object)obj44;
		bool flag92 = !flag91;
		Material material3 = null;
		if (!flag92)
		{
			bool flag93 = obj44 == null;
			num = 0;
			num2 = 0;
			obj16 = obj53;
			flag5 = (byte)(int)obj44 != 0;
			material = null;
			if (flag93)
			{
				goto IL_225e;
			}
			float num33 = ((VestArmor)obj44)._0024rBVOZE;
			bool flag94 = !(num33 > 0f);
			material3 = null;
			flag91 = (byte)(int)obj44 != 0;
			if (!flag94)
			{
				float num34 = ((VestArmor)obj44)._0024rBVOZE;
				num20 = num34;
				material3 = null;
				flag91 = (byte)(int)obj44 != 0;
				goto IL_29ac;
			}
		}
		num20 = 1.1204035E+09f;
		goto IL_29ac;
		IL_1881:
		// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
		object obj54 = 0;
		// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
		bool flag95 = (nint)0 == 0;
		num = 0;
		flag26 = flag30;
		num9 = num10;
		bool flag99;
		if (!flag95)
		{
			// not recovered: Unmanaged memory load: [v853 @ X8_v102+18]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v853 @ X8_v102+18]
			int num35 = 0;
			flag22 = num35 < 0;
			flag23 = num35 == 0;
			// not recovered: Unmanaged memory load: [v853 @ X8_v102+28]
			object obj55 = 0;
			// not recovered: Unmanaged memory load: [v853 @ X8_v102+28]
			bool flag96 = (nint)0 == 0;
			num = 0;
			flag26 = flag30;
			flag24 = false;
			num9 = num10;
			obj19 = 0;
			if (!flag96)
			{
				// not recovered: Unmanaged memory load: [v854 @ X8_v103+38]
				bool flag97 = (UnityEngine.Object)0;
				// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
				object obj56 = 0;
				if (flag97)
				{
					// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
					bool flag98 = (nint)0 == 0;
					num = 0;
					flag26 = flag30;
					flag24 = false;
					num9 = num10;
					obj19 = 0;
					material = null;
					if (!flag98)
					{
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+18]
						num3 = 0;
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+18]
						int num36 = 0;
						flag99 = num36 == 0;
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+28]
						object obj57 = 0;
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+28]
						bool flag100 = (nint)0 == 0;
						object obj58 = !flag100;
						if (obj58 != null)
						{
							goto IL_1ba2;
						}
						num = 0;
						flag26 = flag30;
						flag24 = false;
						num9 = num10;
						obj19 = 0;
						material = null;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [v233 @ X20_v20 (UnityEngine.Object)+118]
					bool flag101 = (nint)0 == 0;
					num = 0;
					flag26 = flag30;
					flag24 = false;
					num9 = num10;
					obj19 = 0;
					material = null;
					if (!flag101)
					{
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+18]
						num3 = 0;
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+20]
						object obj57 = 0;
						// not recovered: Unmanaged memory load: [v855 @ X8_v104+20]
						bool flag102 = (nint)0 == 0;
						flag99 = flag23;
						num = 0;
						flag26 = flag30;
						flag24 = false;
						num9 = num10;
						obj19 = 0;
						material = null;
						if (!flag102)
						{
							goto IL_1ba2;
						}
					}
				}
			}
		}
		goto IL_225e;
		IL_32f2:
		TextMeshPro textMeshPro3 = _0024bdzOaq;
		bool flag103 = (object)_0024bdzOaq == null;
		int num37;
		num2 = num37;
		text5 = null;
		object obj59;
		flag5 = (byte)(int)obj59 != 0;
		string text18;
		if (!flag103)
		{
			nint num38 = (nint)textMeshPro3;
			// not recovered: Unmanaged memory load: [v230 @ X8_v34 (Il2CppClass<TMPro.TextMeshPro>)+520]
			num3 = 0;
			// not recovered: Indirect call: [v230 @ X8_v34 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text17 = default;
			if (!(text17 != text18))
			{
				return;
			}
			TextMeshPro textMeshPro4 = _0024bdzOaq;
			bool flag104 = (object)_0024bdzOaq == null;
			num2 = num37;
			text5 = null;
			flag5 = (byte)(int)obj59 != 0;
			material = (Material)(object)text18;
			if (!flag104)
			{
				nint num39 = (nint)textMeshPro4;
				// not recovered: Indirect call: [v225 @ X8_v35 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				return;
			}
		}
		goto IL_225e;
		IL_2842:
		throw new IndexOutOfRangeException();
		IL_226c:
		// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+79]
		string text19;
		if ((nint)0 != 0)
		{
			text2 = Drones._0024RNniif;
			text19 = (string)(object)material;
			goto IL_22c4;
		}
		// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+34]
		bool flag105 = (nint)0 == 0;
		object obj60 = !flag105;
		text19 = (string)(object)material;
		text = (string)(object)ex;
		if (obj60 == null)
		{
			// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+200]
			bool flag106 = (nint)0 == 0;
			object obj61 = !flag106;
			text19 = (string)(object)material;
			text = (string)(object)ex;
			if (obj61 == null)
			{
				// not recovered: Unmanaged memory load: [3CD85A0]
				object obj62 = 0;
				text19 = (string)obj62;
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+28]
				text2 = (string)0 + (string)obj62;
				text5 = null;
				goto IL_22c4;
			}
		}
		goto IL_22d1;
		IL_22d1:
		// not recovered: Method not found @19A2EBC
		object obj64 = default;
		object obj63 = obj64 & 1;
		if (obj63 != null)
		{
			// not recovered: Unmanaged memory load: [3CD8588]
			object obj65 = 0;
			text = (string)obj65;
			material = (Material)(object)text19;
		}
		else
		{
			bool flag107 = SpawnShield._0024TuhcKq;
			bool flag108 = !flag107;
			material = (Material)(object)text19;
			if (!flag108)
			{
				num4 = SpawnShield._0024RNniif;
				// not recovered: Method not found @194AC38
				string text20 = num2.ToString();
				// not recovered: Unmanaged memory load: [3CD8590]
				object obj66 = 0;
				string text21 = (string)obj66 + text20;
				int num40 = default;
				num2 = num40;
				text5 = null;
				material = (Material)(object)text20;
				text = text21;
			}
		}
		TextMeshPro textMeshPro5 = _0024GfGhSS;
		if ((object)_0024GfGhSS == null)
		{
			goto IL_225e;
		}
		nint num41 = (nint)textMeshPro5;
		// not recovered: Unmanaged memory load: [v863 @ X8_v13 (Il2CppClass<TMPro.TextMeshPro>)+520]
		num3 = 0;
		// not recovered: Indirect call: [v863 @ X8_v13 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
		string text22 = default;
		bool flag109 = text22 != text;
		bool flag110 = !flag109;
		text5 = null;
		if (!flag110)
		{
			TextMeshPro textMeshPro6 = _0024GfGhSS;
			bool flag111 = (object)_0024GfGhSS == null;
			text5 = null;
			material = (Material)(object)text;
			if (flag111)
			{
				goto IL_225e;
			}
			nint num42 = (nint)textMeshPro6;
			// not recovered: Unmanaged memory load: [v1137 @ X8_v45 (Il2CppClass<TMPro.TextMeshPro>)+530]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v1137 @ X8_v45 (Il2CppClass<TMPro.TextMeshPro>)+538]
			text5 = (string)0;
			// not recovered: Indirect call: [v1137 @ X8_v45 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CD5418]
		flag5 = false;
		bool value2 = ((bool*)(flag5 ? 1 : 0))->m_value;
		// not recovered: Unmanaged memory load: [v1155 @ X8_v17 (System.Boolean)+98]
		object obj67 = 0;
		bool flag112 = (UnityEngine.Object)obj67;
		// not recovered: Unmanaged memory load: [3CD85F8]
		object obj68 = 0;
		if (!flag112)
		{
			num37 = 0;
		}
		else
		{
			bool value3 = ((bool*)(flag5 ? 1 : 0))->m_value;
			// not recovered: Unmanaged memory load: [v1202 @ X8_v41 (System.Boolean)+98]
			object obj69 = 0;
			bool flag113 = obj69 == null;
			material = null;
			obj = (UnityEngine.Object)66646016;
			if (flag113)
			{
				goto IL_225e;
			}
			num37 = ((Grenades)obj69)._0024TuhcKq;
		}
		string text23 = num2.ToString();
		string text24 = (string)obj68 + text23;
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj70 = 0;
		// not recovered: Unmanaged memory load: [3F8F6EE]
		num3 = 0;
		object obj71 = obj70;
		// not recovered: Unmanaged memory load: [v1277 @ X8_v26+98]
		obj59 = 0;
		UnityEngine.Object obj72 = (UnityEngine.Object)obj59;
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj73 = 0;
		object obj74 = obj73;
		// not recovered: Unmanaged memory load: [v1318 @ X8_v31+98]
		object obj75 = 0;
		obj = (UnityEngine.Object)obj75;
		bool flag114 = (UnityEngine.Object)obj59;
		bool flag115 = !flag114;
		material = null;
		text18 = text24;
		if (!flag115)
		{
			bool flag116 = obj;
			bool flag117 = !flag116;
			material = null;
			text18 = text24;
			if (!flag117)
			{
				bool flag118 = obj59 == null;
				num2 = num37;
				text5 = null;
				flag5 = (byte)(int)obj59 != 0;
				material = null;
				if (flag118)
				{
					goto IL_225e;
				}
				// not recovered: Unmanaged memory load: [v195 @ X22_v6 (UnityEngine.Object)+110]
				bool flag119 = (nint)0 < (nint)1;
				obj19 = !flag119;
				// not recovered: Unmanaged memory load: [v195 @ X22_v6 (UnityEngine.Object)+110]
				num9 = 0.0 - 1.0;
				flag22 = num9 < 0.0;
				flag23 = num9 == 0.0;
				// not recovered: Unmanaged memory load: [v195 @ X22_v6 (UnityEngine.Object)+110]
				num8 = (int)((nint)0 ^ (nint)1);
				// not recovered: Unmanaged memory load: [v195 @ X22_v6 (UnityEngine.Object)+110]
				num6 = 0 ^ num9;
				num7 = num8 & num6;
				flag24 = num7 < 0;
				// not recovered: Unmanaged memory load: [v195 @ X22_v6 (UnityEngine.Object)+110]
				string text25;
				if ((nint)0 == 1)
				{
					num4 = ((MapVote)obj59)._0024WGppCI;
					bool flag120 = (object)obj == null;
					num2 = num37;
					text5 = null;
					flag5 = (byte)(int)obj59 != 0;
					material = null;
					if (flag120)
					{
						goto IL_225e;
					}
					text25 = ((GameModes)obj)._0024KwZDrl(num4);
					material = null;
				}
				else
				{
					bool flag121 = (object)obj == null;
					num2 = num37;
					text5 = null;
					flag5 = (byte)(int)obj59 != 0;
					material = null;
					if (flag121)
					{
						goto IL_225e;
					}
					bool flag122 = ((GameModes)obj)._0024rBVOZE;
					bool flag123 = !flag122;
					material = null;
					text18 = text24;
					if (flag123)
					{
						goto IL_32f2;
					}
					text25 = ((GameModes)obj)._0024lQxBLT();
					material = null;
				}
				text18 = text25;
			}
		}
		goto IL_32f2;
		IL_1ba2:
		// not recovered: Unmanaged memory load: [3CD4A78]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v858 @ X8_v105+38]
		obj = (UnityEngine.Object)0;
		text = (string)((int*)num3)->m_value;
		// not recovered: Unmanaged memory load: [v858 @ X8_v105+38]
		bool flag124 = (UnityEngine.Object)0;
		bool flag125 = !flag124;
		num = 0;
		flag26 = flag30;
		flag23 = flag99;
		num9 = num10;
		text19 = null;
		if (!flag125)
		{
			// not recovered: Unmanaged memory load: [v858 @ X8_v105+38]
			bool flag126 = (nint)0 == 0;
			num = 0;
			flag26 = flag30;
			flag23 = flag99;
			num9 = num10;
			material = null;
			if (!flag126)
			{
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+1F8]
				int num43 = 0;
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+34]
				bool flag127 = (nint)0 < (nint)2;
				obj19 = !flag127;
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+34]
				num9 = 0.0 - 2.0;
				flag22 = num9 < 0.0;
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+34]
				flag23 = (nint)0 == 2;
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+34]
				num8 = (int)((nint)0 ^ (nint)2);
				// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+34]
				num6 = 0 ^ num9;
				num7 = num8 & num6;
				flag24 = num7 < 0;
				if (!flag23)
				{
					// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+1FC]
					bool flag128 = (nint)0 < (nint)1;
					obj19 = !flag128;
					// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+1FC]
					num9 = 0.0 - 1.0;
					flag22 = num9 < 0.0;
					flag23 = num9 == 0.0;
					// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+1FC]
					num8 = (int)((nint)0 ^ (nint)1);
					// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+1FC]
					num6 = 0 ^ num9;
					num7 = num8 & num6;
					flag24 = num7 < 0;
					// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+1FC]
					if ((nint)0 == 1)
					{
						num43++;
					}
				}
				// not recovered: Unmanaged memory load: [3CD4B68]
				num3 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array5 = default;
				bool flag129 = array5 == null;
				num = num43;
				flag26 = flag30;
				material = (Material)5;
				if (!flag129)
				{
					// not recovered: Method not found @15D4AC4
					// not recovered: Unmanaged memory load: [3CD4BD8]
					object obj76 = 0;
					// not recovered: Method not found @15D4AC4
					string text26 = num.ToString();
					// not recovered: Method not found @15D4AC4
					// not recovered: Unmanaged memory load: [3CD4BC8]
					flag5 = false;
					// not recovered: Method not found @15D4AC4
					int num44 = obj + 56;
					string text27 = ((int*)num44)->ToString();
					// not recovered: Method not found @15D4AC4
					string text28 = string.Concat(array5);
					// not recovered: Unmanaged memory load: [v735 @ X21_v20 (UnityEngine.Object)+78]
					bool flag130 = (nint)0 == 0;
					text5 = text27;
					flag26 = flag30;
					material = null;
					ex = (NullReferenceException)(object)text28;
					if (flag130)
					{
						goto IL_226c;
					}
					if (TrainingGrounds._0024TuhcKq)
					{
						// not recovered: Unmanaged memory load: [3CD85C0]
						object obj77 = 0;
						text = (string)obj77;
						text5 = text27;
						flag26 = flag30;
						text19 = null;
						goto IL_22d1;
					}
					// not recovered: Unmanaged memory load: [3CD52E8]
					object obj78 = 0;
					object obj79 = obj78;
					// not recovered: Unmanaged memory load: [v2011 @ X0_v164+98]
					string text29 = ((int*)null)->ToString();
					string text30 = num2.ToString();
					// not recovered: Unmanaged memory load: [3CD85A8]
					object obj80 = 0;
					text5 = (string)((bool*)(flag5 ? 1 : 0))->m_value;
					text2 = (string)obj80 + text29 + (string)((bool*)(flag5 ? 1 : 0))->m_value + text30;
					string text15 = text30;
					num2 = 2;
					flag26 = flag30;
					text19 = text29;
					goto IL_22c4;
				}
			}
			goto IL_225e;
		}
		goto IL_22d1;
		IL_29ac:
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag131 = (double)num22 < 0.5;
		obj19 = !flag131;
		num9 = (double)num22 - 0.5;
		flag22 = num9 < 0.0;
		flag23 = num9 == 0.0;
		num8 = (double)num22 ^ 0.5;
		num6 = (double)num22 ^ num9;
		num7 = num8 & num6;
		flag24 = num7 < 0;
		obj20 = !flag23;
		flag26 = (double)num22 > 0.5;
		if (!flag26)
		{
			num22 = _0024tFCITW;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag132 = (double)_0024tFCITW < 0.5;
			obj19 = !flag132;
			num9 = (double)_0024tFCITW - 0.5;
			flag22 = num9 < 0.0;
			flag23 = num9 == 0.0;
			num8 = (double)_0024tFCITW ^ 0.5;
			num6 = (double)_0024tFCITW ^ num9;
			num7 = num8 & num6;
			flag24 = num7 < 0;
			flag26 = !((double)_0024tFCITW > 0.5);
			num2 = 0;
			flag30 = flag26;
			wristDisplay = (WristDisplay)flag91;
			if (flag26)
			{
				goto IL_2a6f;
			}
		}
		obj16 = _0024LmvJfk;
		_0024TKNPrK = num17;
		_0024tFCITW = num19;
		// not recovered: Method not found @194AC38
		string text31 = num2.ToString();
		// not recovered: Unmanaged memory load: [3CD85F0]
		object obj81 = 0;
		string text32 = (string)obj81 + text31;
		bool flag133 = (object)_0024LmvJfk == null;
		num = 0;
		int num45 = default;
		num2 = num45;
		text5 = null;
		num4 = num17;
		flag5 = (byte)(int)obj44 != 0;
		material = (Material)(object)text31;
		if (flag133)
		{
			goto IL_225e;
		}
		nint num46 = (nint)obj16;
		// not recovered: Unmanaged memory load: [v846 @ X8_v203 (Il2CppClass<UnityEngine.Object>)+530]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v846 @ X8_v203 (Il2CppClass<UnityEngine.Object>)+538]
		text5 = (string)0;
		// not recovered: Indirect call: [v846 @ X8_v203 (Il2CppClass<UnityEngine.Object>)+530] (should have been resolved before IL gen)
		obj16 = _0024KWPFGK;
		if ((bool)(UnityEngine.Object)obj44)
		{
			bool flag134 = obj44 == null;
			num = 0;
			num2 = num45;
			num4 = num17;
			flag5 = (byte)(int)obj44 != 0;
			material = null;
			if (flag134)
			{
				goto IL_225e;
			}
			// not recovered: Unmanaged memory load: [v198 @ X22_v16 (UnityEngine.Object)+94]
			object obj82 = 0 & 0x80000000L;
			bool flag135 = obj82 == null;
			object obj83 = !flag135;
			if (obj83 == null)
			{
				// not recovered: Method not found @194AC38
				string text33 = num2.ToString();
				// not recovered: Unmanaged memory load: [3CD8598]
				object obj84 = 0;
				string text34 = (string)obj84 + text33;
				int num47 = default;
				num2 = num47;
				text5 = null;
				num4 = num19;
				material = (Material)(object)text34;
				goto IL_2aee;
			}
		}
		// not recovered: Unmanaged memory load: [3CD7140]
		object obj85 = 0;
		material = (Material)obj85;
		num2 = num45;
		num4 = num17;
		goto IL_2aee;
	}

	[Token(Token = "0x6001276")]
	[Address(RVA = "0x1A626D8", Offset = "0x1A5E6D8", Length = "0xAC")]
	private float _0024wwqtey(Transform _1, float _2, float _3)
	{
		bool flag = _3 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_3 > 1.0);
			num = _3;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		float deltaTime = Time.deltaTime;
		float num2 = deltaTime * -12f;
		// not recovered: Method not found @3AE3DA0
		double num3 = 1.0 - (double)num2;
		bool flag3 = num3 < 0.0;
		double num4 = 0.0;
		if (!flag3)
		{
			bool flag4 = !(num3 > 1.0);
			num4 = num3;
			if (!flag4)
			{
				num4 = 1.0;
			}
		}
		double num5 = num - (double)_2;
		double num6 = num5 * num4;
		double num7 = num6 + (double)_2;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		// not recovered: Unmanaged memory load: [A1D7AC]
		double num8 = ((!(1.0 < 0.0)) ? num7 : num);
		WristDisplay wristDisplay = default;
		wristDisplay._0024bchSSG(_1, (float)num8);
		return (float)num8;
	}

	[Token(Token = "0x6001277")]
	[Address(RVA = "0x1A62784", Offset = "0x1A5E784", Length = "0x38")]
	public WristDisplay()
	{
		// not recovered: Unmanaged memory load: [A1D4D0]
		upArm = 0f;
		_0024TKNPrK = 0f;
		_0024JShneR = 1f;
		base._002Ector();
	}

	[Token(Token = "0x6001278")]
	[Address(RVA = "0x1A627BC", Offset = "0x1A5E7BC", Length = "0x4C")]
	static WristDisplay()
	{
		// not recovered: Unmanaged memory load: [3CD4B88]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 4294967295L;
	}
}
