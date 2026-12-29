using System;
using UnityEngine;

[ExecuteAlways]
[SelectionBase]
[Token(Token = "0x2000214")]
public class VestSlotPreview : MonoBehaviour
{
	[Token(Token = "0x4001627")]
	[FieldOffset(Offset = "0x20")]
	private GameObject _0024Agndlk;

	[Token(Token = "0x4001628")]
	[FieldOffset(Offset = "0x28")]
	private int _0024HGezuC = -1;

	[Token(Token = "0x4001629")]
	[FieldOffset(Offset = "0x30")]
	private VestArmor _0024aUbcdI;

	[Token(Token = "0x6001199")]
	[Address(RVA = "0x1A29A30", Offset = "0x1A25A30", Length = "0x6C")]
	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			_0024jvNWPG();
		}
	}

	[Token(Token = "0x600119A")]
	[Address(RVA = "0x1A29D68", Offset = "0x1A25D68", Length = "0x4")]
	private void OnDisable()
	{
		_0024SwvzDP();
	}

	[Token(Token = "0x600119B")]
	[Address(RVA = "0x1A29E24", Offset = "0x1A25E24", Length = "0xE4")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			if ((bool)_0024Agndlk)
			{
				_0024SwvzDP();
			}
			return;
		}
		if ((bool)_0024Agndlk)
		{
			int num = _0024fnJUed();
			if (num == _0024HGezuC)
			{
				return;
			}
		}
		_0024jvNWPG();
	}

	[Token(Token = "0x600119C")]
	[Address(RVA = "0x1A29F08", Offset = "0x1A25F08", Length = "0x12C")]
	private int _0024fnJUed()
	{
		object obj = this + 48;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD7B70]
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
				goto IL_02dc;
			}
			// not recovered: Unmanaged memory load: [v74 @ X8_v7+60]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v74 @ X8_v7+50]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v74 @ X8_v7+50]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v88 @ X8_v9+18]
					if ((nint)0 != 0)
					{
						Transform value = transform;
						// not recovered: Unmanaged memory load: [v74 @ X8_v7+60]
						int num = Array.IndexOf((System.__Canon[])0, (System.__Canon)(object)value);
						int num2 = (int)(num & 0x80000000L);
						bool flag3 = num2 == 0;
						object obj7 = !flag3;
						if (obj7 == null)
						{
							object obj8 = obj;
							if (obj != null)
							{
								// not recovered: Unmanaged memory load: [v104 @ X8_v13+50]
								object obj9 = 0;
								// not recovered: Unmanaged memory load: [v104 @ X8_v13+50]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v104 @ X8_v13+74]
									object obj10 = 0;
									// not recovered: Unmanaged memory load: [v104 @ X8_v13+74]
									nint num3 = 0;
									// not recovered: Unmanaged memory load: [v96 @ X9_v3+18]
									object obj11 = num3 - 0;
									bool flag4 = (nint)obj11 < 0;
									// not recovered: Unmanaged memory load: [v104 @ X8_v13+74]
									nint num4 = 0;
									// not recovered: Unmanaged memory load: [v96 @ X9_v3+18]
									object obj12 = num4 ^ 0;
									// not recovered: Unmanaged memory load: [v104 @ X8_v13+74]
									object obj13 = 0 ^ obj11;
									object obj14 = obj12 & obj13;
									bool flag5 = (nint)obj14 < 0;
									bool flag6 = flag4 == flag5;
									object obj15 = !flag6;
									object obj16 = ~obj15;
									if (obj16 != null)
									{
										// not recovered: Unmanaged memory load: [v96 @ X9_v3+18]
										obj10 = 0;
									}
									int num5 = num / obj10;
									object obj17 = num5 * obj10;
									return num - obj17;
								}
							}
							goto IL_02dc;
						}
					}
				}
			}
		}
		return -1;
		IL_02dc:
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600119D")]
	[Address(RVA = "0x1A29A9C", Offset = "0x1A25A9C", Length = "0x2CC")]
	private void _0024jvNWPG()
	{
		_0024SwvzDP();
		int num = (_0024HGezuC = _0024fnJUed());
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		VestArmor vestArmor = _0024aUbcdI;
		if ((object)_0024aUbcdI != null)
		{
			VestArmor.Variant[] variants = vestArmor.variants;
			if (vestArmor.variants != null)
			{
				bool flag2 = num < variants.Length;
				object obj2 = !flag2;
				if (obj2 != null)
				{
					goto IL_0526;
				}
				Mesh[] designs = vestArmor.designs;
				if (vestArmor.designs == null)
				{
					return;
				}
				object obj3 = vestArmor.variants + num;
				// not recovered: Unmanaged memory load: [v207 @ X9_v5+20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v207 @ X9_v5+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v68 @ X22_v5+18]
					object obj5 = 0 & 0x80000000L;
					bool flag3 = obj5 == null;
					object obj6 = !flag3;
					if (obj6 != null)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [v68 @ X22_v5+18]
					if ((nint)0 >= (nint)designs.Length)
					{
						return;
					}
					Mesh[] designs2 = vestArmor.designs;
					// not recovered: Unmanaged memory load: [v68 @ X22_v5+18]
					object obj7 = designs2 + 0;
					// not recovered: Unmanaged memory load: [v119 @ X8_v8+20]
					if (!(UnityEngine.Object)0)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD6D18]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v68 @ X22_v5+10]
					string text = (string)0 + (string)obj8;
					// not recovered: Unmanaged memory load: [3CD4940]
					object obj9 = 0;
					GameObject gameObject = new GameObject(text);
					object obj10 = this + 32;
					obj10 = gameObject;
					// not recovered: Method not found @1833880
					if (obj10 != null)
					{
						((UnityEngine.Object)obj10).hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
						if (obj10 != null)
						{
							Transform transform = ((GameObject)obj10).transform;
							Transform parent = base.transform;
							if ((object)transform != null)
							{
								transform.SetParent(parent, worldPositionStays: false);
								Transform transform2 = base.transform;
								if ((object)transform2 != null)
								{
									Vector3 lossyScale = transform2.lossyScale;
									VestArmor vestArmor2 = _0024aUbcdI;
									if ((object)_0024aUbcdI != null && obj10 != null)
									{
										Transform transform3 = ((GameObject)obj10).transform;
										if ((object)transform3 != null)
										{
											// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
											// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
											// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
											object obj11 = default;
											Vector3 localScale = vestArmor2.wornScale / obj11;
											// not recovered: Unmanaged memory load: [A1DF14]
											object obj12 = default;
											if ((nint)obj12 < 0)
											{
											}
											transform3.localScale = localScale;
											if (obj10 != null)
											{
												// not recovered: Unmanaged memory load: [3CD4948]
												object obj13 = 0;
												// not recovered: Method not found @1E8AC94
												VestArmor vestArmor3 = _0024aUbcdI;
												if ((object)_0024aUbcdI != null)
												{
													Mesh[] designs3 = vestArmor3.designs;
													if (vestArmor3.designs != null)
													{
														// not recovered: Unmanaged memory load: [v68 @ X22_v5+18]
														bool flag4 = (nint)0 < (nint)designs3.Length;
														object obj14 = !flag4;
														if (obj14 != null)
														{
															goto IL_0526;
														}
														MeshFilter meshFilter = default;
														if ((object)meshFilter != null)
														{
															Mesh[] designs4 = vestArmor3.designs;
															// not recovered: Unmanaged memory load: [v68 @ X22_v5+18]
															object obj15 = designs4 + 0;
															// not recovered: Unmanaged memory load: [v242 @ X8_v22+20]
															meshFilter.sharedMesh = (Mesh)0;
															if (obj10 != null)
															{
																// not recovered: Unmanaged memory load: [3CD4950]
																object obj16 = 0;
																// not recovered: Method not found @1E8AC94
																Renderer renderer = default;
																if ((object)renderer != null)
																{
																	// not recovered: Unmanaged memory load: [v68 @ X22_v5+20]
																	renderer.sharedMaterial = (Material)0;
																	return;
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
		NullReferenceException ex = new NullReferenceException();
		goto IL_0526;
		IL_0526:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600119E")]
	[Address(RVA = "0x1A29D6C", Offset = "0x1A25D6C", Length = "0xB8")]
	private void _0024SwvzDP()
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

	[Token(Token = "0x600119F")]
	[Address(RVA = "0x1A2A034", Offset = "0x1A26034", Length = "0x10")]
	public VestSlotPreview()
	{
	}
}
