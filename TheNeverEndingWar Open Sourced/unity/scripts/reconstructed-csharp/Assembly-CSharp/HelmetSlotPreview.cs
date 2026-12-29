using System;
using UnityEngine;

[ExecuteAlways]
[SelectionBase]
[Token(Token = "0x20001B2")]
public class HelmetSlotPreview : MonoBehaviour
{
	[Token(Token = "0x400129A")]
	[FieldOffset(Offset = "0x20")]
	private GameObject _0024hTfbEL;

	[Token(Token = "0x6000E8E")]
	[Address(RVA = "0x19E1DA4", Offset = "0x19DDDA4", Length = "0x6C")]
	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			_0024TfsarM();
		}
	}

	[Token(Token = "0x6000E8F")]
	[Address(RVA = "0x19E204C", Offset = "0x19DE04C", Length = "0x4")]
	private void OnDisable()
	{
		_0024cqjEoc();
	}

	[Token(Token = "0x6000E90")]
	[Address(RVA = "0x19E1E10", Offset = "0x19DDE10", Length = "0x23C")]
	private void _0024TfsarM()
	{
		// not recovered: Unmanaged memory load: [3CD6D10]
		object obj = 0;
		_0024cqjEoc();
		// not recovered: Method not found @1F3A69C
		UnityEngine.Object obj2 = default;
		if (!obj2)
		{
			return;
		}
		if ((object)obj2 != null)
		{
			// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+20]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+38]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+28]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+28]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v90 @ X8_v7+18]
			if ((nint)0 == 0)
			{
				return;
			}
			if ((object)this != null)
			{
				Transform value = base.transform;
				// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+38]
				int num = Array.IndexOf((System.__Canon[])0, (System.__Canon)(object)value);
				int num2 = (int)(num & 0x80000000L);
				bool flag = num2 == 0;
				object obj4 = !flag;
				if (obj4 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+28]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v147 @ X8_v11+20]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v147 @ X8_v11+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD6D18]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v110 @ X23_v4+10]
						string text = (string)0 + (string)obj7;
						// not recovered: Unmanaged memory load: [3CD4940]
						object obj8 = 0;
						GameObject gameObject = new GameObject(text);
						object obj9 = this + 32;
						obj9 = gameObject;
						// not recovered: Method not found @1833880
						if (obj9 != null)
						{
							((UnityEngine.Object)obj9).hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
							if (obj9 != null)
							{
								Transform transform = ((GameObject)obj9).transform;
								Transform parent = base.transform;
								if ((object)transform != null)
								{
									transform.SetParent(parent, worldPositionStays: false);
									if (obj9 != null)
									{
										// not recovered: Unmanaged memory load: [3CD4948]
										object obj10 = 0;
										// not recovered: Method not found @1E8AC94
										MeshFilter meshFilter = default;
										if ((object)meshFilter != null)
										{
											// not recovered: Unmanaged memory load: [v59 @ X0_v6 (UnityEngine.Object)+20]
											meshFilter.sharedMesh = (Mesh)0;
											if (obj9 != null)
											{
												// not recovered: Unmanaged memory load: [3CD4950]
												object obj11 = 0;
												// not recovered: Method not found @1E8AC94
												Renderer renderer = default;
												if ((object)renderer != null)
												{
													// not recovered: Unmanaged memory load: [v110 @ X23_v4+18]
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
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E91")]
	[Address(RVA = "0x19E2050", Offset = "0x19DE050", Length = "0x7C")]
	private void _0024cqjEoc()
	{
		object obj = this + 32;
		if ((bool)(UnityEngine.Object)obj)
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)obj);
		}
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000E92")]
	[Address(RVA = "0x19E20CC", Offset = "0x19DE0CC", Length = "0x8")]
	public HelmetSlotPreview()
	{
	}
}
