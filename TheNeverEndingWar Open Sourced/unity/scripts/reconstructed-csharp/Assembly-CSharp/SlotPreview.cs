using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteAlways]
[SelectionBase]
[Token(Token = "0x20001F5")]
public class SlotPreview : MonoBehaviour
{
	[Token(Token = "0x400150A")]
	[FieldOffset(Offset = "0x20")]
	private GameObject _0024PcFfit;

	[Token(Token = "0x400150B")]
	[FieldOffset(Offset = "0x28")]
	private int _0024HVsLED = -1;

	[Token(Token = "0x400150C")]
	[FieldOffset(Offset = "0x30")]
	private Armory _0024BCzwza;

	[Token(Token = "0x600106A")]
	[Address(RVA = "0x1A0DBCC", Offset = "0x1A09BCC", Length = "0x6C")]
	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			_0024ihHXoe();
		}
	}

	[Token(Token = "0x600106B")]
	[Address(RVA = "0x1A0E18C", Offset = "0x1A0A18C", Length = "0x4")]
	private void OnDisable()
	{
		_0024oOXcaw();
	}

	[Token(Token = "0x600106C")]
	[Address(RVA = "0x1A0E248", Offset = "0x1A0A248", Length = "0xE4")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			if ((bool)_0024PcFfit)
			{
				_0024oOXcaw();
			}
			return;
		}
		if ((bool)_0024PcFfit)
		{
			int num = _0024meOBOv();
			if (num == _0024HVsLED)
			{
				return;
			}
		}
		_0024ihHXoe();
	}

	[Token(Token = "0x600106D")]
	[Address(RVA = "0x1A0E32C", Offset = "0x1A0A32C", Length = "0x11C")]
	private int _0024meOBOv()
	{
		object obj = this + 48;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD77E8]
			object obj3 = 0;
			// not recovered: Method not found @1F3A69C
			object obj4 = default;
			obj = obj4;
			// not recovered: Method not found @1833880
		}
		if ((bool)(UnityEngine.Object)obj)
		{
			object obj5 = obj;
			if (obj == null)
			{
				goto IL_01d9;
			}
			// not recovered: Unmanaged memory load: [v74 @ X8_v6+30]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v74 @ X8_v6+20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v74 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v88 @ X8_v8+18]
					if ((nint)0 != 0)
					{
						Transform value = transform;
						// not recovered: Unmanaged memory load: [v74 @ X8_v6+30]
						int num = Array.IndexOf((System.__Canon[])0, (System.__Canon)(object)value);
						int num2 = (int)(num & 0x80000000L);
						bool flag3 = num2 == 0;
						object obj7 = !flag3;
						if (obj7 == null)
						{
							if (obj != null)
							{
								return ((Armory)obj)._0024sbKbcR(num);
							}
							goto IL_01d9;
						}
					}
				}
			}
		}
		return -1;
		IL_01d9:
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600106E")]
	[Address(RVA = "0x1A0DC38", Offset = "0x1A09C38", Length = "0x554")]
	private void _0024ihHXoe()
	{
		_0024oOXcaw();
		int num = (_0024HVsLED = _0024meOBOv());
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		Armory armory = _0024BCzwza;
		if ((object)_0024BCzwza != null)
		{
			Gun[] guns = armory.guns;
			if (armory.guns != null)
			{
				bool flag2 = num < guns.Length;
				object obj2 = !flag2;
				if (obj2 != null)
				{
					goto IL_0916;
				}
				object obj3 = armory.guns + num;
				// not recovered: Unmanaged memory load: [v243 @ X8_v8+20]
				if (!(UnityEngine.Object)0)
				{
					return;
				}
				Armory armory2 = _0024BCzwza;
				if ((object)_0024BCzwza != null)
				{
					Gun[] guns2 = armory2.guns;
					if (armory2.guns != null)
					{
						bool flag3 = num < guns2.Length;
						object obj4 = !flag3;
						if (obj4 != null)
						{
							goto IL_0916;
						}
						object obj5 = armory2.guns + num;
						// not recovered: Unmanaged memory load: [v487 @ X8_v11+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v487 @ X8_v11+20]
							Transform transform = ((Component)0).transform;
							Armory armory3 = _0024BCzwza;
							if ((object)_0024BCzwza != null)
							{
								Gun[] guns3 = armory3.guns;
								if (armory3.guns != null)
								{
									bool flag4 = num < guns3.Length;
									object obj6 = !flag4;
									if (obj6 != null)
									{
										goto IL_0916;
									}
									object obj7 = armory3.guns + num;
									// not recovered: Unmanaged memory load: [v490 @ X8_v14+20]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v490 @ X8_v14+20]
										string text = ((UnityEngine.Object)0).name;
										// not recovered: Unmanaged memory load: [3CD6D18]
										object obj8 = 0;
										string text2 = text + (string)obj8;
										// not recovered: Unmanaged memory load: [3CD4940]
										object obj9 = 0;
										GameObject gameObject = new GameObject(text2);
										object obj10 = this + 32;
										obj10 = gameObject;
										// not recovered: Method not found @1833880
										if (obj10 != null)
										{
											((UnityEngine.Object)obj10).hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
											if (obj10 != null)
											{
												Transform transform2 = ((GameObject)obj10).transform;
												Transform parent = base.transform;
												if ((object)transform2 != null)
												{
													transform2.SetParent(parent, worldPositionStays: false);
													Transform transform3 = base.transform;
													if ((object)transform3 != null)
													{
														Vector3 lossyScale = transform3.lossyScale;
														if ((object)transform != null)
														{
															Vector3 localScale = transform.localScale;
															if (obj10 != null)
															{
																Transform transform4 = ((GameObject)obj10).transform;
																if ((object)transform4 != null)
																{
																	// not recovered: Unmanaged memory load: [A1DF14]
																	Matrix4x4 matrix4x = (Matrix4x4)0;
																	// not recovered: Unmanaged memory load: [A1DF14]
																	Matrix4x4 matrix4x2 = default;
																	if (matrix4x2 < (object)0)
																	{
																	}
																	Matrix4x4 matrix4x3 = default;
																	if (matrix4x3 < matrix4x)
																	{
																		Matrix4x4 matrix4x4 = matrix4x;
																	}
																	else
																	{
																		Matrix4x4 matrix4x4 = matrix4x3;
																	}
																	if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) >= System.Runtime.CompilerServices.Unsafe.As<Matrix4x4, UIntPtr>(ref matrix4x))
																	{
																		matrix4x = (Matrix4x4)0;
																	}
																	Vector3 localScale2 = (Vector3)(0 / matrix4x);
																	transform4.localScale = localScale2;
																	// not recovered: Unmanaged memory load: [3CD77E0]
																	object obj11 = 0;
																	// not recovered: Method not found @1E46280
																	object obj12 = default;
																	if (obj12 != null)
																	{
																		// not recovered: Unmanaged memory load: [v236 @ X0_v37+18]
																		object obj13 = 0;
																		// not recovered: Unmanaged memory load: [v236 @ X0_v37+18]
																		if ((nint)0 < (nint)1)
																		{
																			return;
																		}
																		// not recovered: Unmanaged memory load: [3CD77D8]
																		object obj14 = 0;
																		// not recovered: Unmanaged memory load: [3CD4948]
																		object obj15 = 0;
																		// not recovered: Unmanaged memory load: [3CD4950]
																		object obj16 = 0;
																		Matrix4x4 matrix4x5 = (Matrix4x4)0;
																		object obj17 = 0;
																		UnityEngine.Object obj20 = default;
																		Vector3 vector = default;
																		MeshFilter meshFilter = default;
																		Renderer renderer = default;
																		Matrix4x4 matrix4x6 = default;
																		object obj24 = default;
																		object obj26 = default;
																		while (true)
																		{
																			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
																			object obj18 = !flag5;
																			if (obj18 != null)
																			{
																				break;
																			}
																			object obj19 = obj12 + obj17;
																			// not recovered: Unmanaged memory load: [v493 @ X8_v25+20]
																			if ((nint)0 != 0)
																			{
																				// not recovered: Method not found @1E45870
																				if ((bool)obj20)
																				{
																					// not recovered: Unmanaged memory load: [v493 @ X8_v25+20]
																					Mesh sharedMesh = ((MeshFilter)0).sharedMesh;
																					if ((bool)sharedMesh)
																					{
																						// not recovered: Unmanaged memory load: [v493 @ X8_v25+20]
																						Transform _ = ((Component)0).transform;
																						bool flag6 = _0024AvDWdq(_, transform);
																						bool flag7 = !flag6;
																						object obj21 = !flag7;
																						if (obj21 == null)
																						{
																							// not recovered: Unmanaged memory load: [v493 @ X8_v25+20]
																							string text3 = ((UnityEngine.Object)0).name;
																							// not recovered: Unmanaged memory load: [3CD4940]
																							object obj22 = 0;
																							GameObject gameObject2 = new GameObject(text3);
																							if ((object)gameObject2 != null)
																							{
																								gameObject2.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
																								Transform transform5 = gameObject2.transform;
																								if (obj10 != null)
																								{
																									Transform parent2 = ((GameObject)obj10).transform;
																									if ((object)transform5 != null)
																									{
																										transform5.SetParent(parent2, worldPositionStays: false);
																										Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
																										// not recovered: Unmanaged memory load: [v493 @ X8_v25+20]
																										Transform transform6 = ((Component)0).transform;
																										if ((object)transform6 != null)
																										{
																											Matrix4x4 localToWorldMatrix = transform6.localToWorldMatrix;
																											// not recovered: Method not found @198C7C0
																											Transform transform7 = gameObject2.transform;
																											if ((object)transform7 != null)
																											{
																												transform7.localPosition = vector;
																												Transform transform8 = gameObject2.transform;
																												Quaternion rotation = matrix4x5.GetRotation();
																												if ((object)transform8 != null)
																												{
																													transform8.localRotation = (Quaternion)vector;
																													Transform transform9 = gameObject2.transform;
																													Vector3 lossyScale2 = matrix4x5.GetLossyScale();
																													if ((object)transform9 != null)
																													{
																														transform9.localScale = vector;
																														// not recovered: Method not found @1E8AC94
																														// not recovered: Unmanaged memory load: [v493 @ X8_v25+20]
																														Mesh sharedMesh2 = ((MeshFilter)0).sharedMesh;
																														if ((object)meshFilter != null)
																														{
																															meshFilter.sharedMesh = sharedMesh2;
																															// not recovered: Method not found @1E8AC94
																															if ((object)obj20 != null)
																															{
																																Material[] sharedMaterials = ((Renderer)obj20).sharedMaterials;
																																if ((object)renderer != null)
																																{
																																	renderer.sharedMaterials = sharedMaterials;
																																	matrix4x5 = matrix4x6;
																																	object obj23 = obj24;
																																	object obj25 = obj26;
																																	goto IL_08c5;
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
																							goto IL_0908;
																						}
																					}
																				}
																				goto IL_08c5;
																			}
																			goto IL_0908;
																			IL_08c5:
																			// not recovered: Unmanaged memory load: [v236 @ X0_v37+18]
																			obj13 = 0;
																			obj17++;
																			object obj27 = obj17;
																			// not recovered: Unmanaged memory load: [v236 @ X0_v37+18]
																			if ((nint)obj27 >= 0)
																			{
																				return;
																			}
																		}
																		goto IL_0916;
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
		goto IL_0908;
		IL_0916:
		throw new IndexOutOfRangeException();
		IL_0908:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0916;
	}

	[Token(Token = "0x600106F")]
	[Address(RVA = "0x1A0E448", Offset = "0x1A0A448", Length = "0xD4")]
	private static bool _0024AvDWdq(Transform _1, Transform _2)
	{
		Transform transform = _1;
		object obj = 0;
		Transform transform2 = _1;
		while (true)
		{
			if ((bool)transform2 && transform2 != _2)
			{
				if ((object)transform2 == null)
				{
					break;
				}
				GameObject gameObject = transform2.gameObject;
				if ((object)gameObject == null)
				{
					break;
				}
				if (gameObject.activeSelf)
				{
					Transform parent = transform2.parent;
					bool flag = obj == null;
					object obj2 = !flag;
					transform2 = parent;
					if (obj2 == null)
					{
						transform = parent;
						obj = 1;
						transform2 = transform;
					}
					continue;
				}
				return true;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6001070")]
	[Address(RVA = "0x1A0E190", Offset = "0x1A0A190", Length = "0xB8")]
	private void _0024oOXcaw()
	{
		object obj = this + 32;
		if ((bool)(UnityEngine.Object)obj)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)obj);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)obj);
			}
		}
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001071")]
	[Address(RVA = "0x1A0E51C", Offset = "0x1A0A51C", Length = "0x10")]
	public SlotPreview()
	{
	}
}
