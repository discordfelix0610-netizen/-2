using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000003 RID: 3
public class DcvmKOeszTLJaefiL9LQjBA3U : MonoBehaviour
{
	// Token: 0x06000002 RID: 2 RVA: 0x000068FC File Offset: 0x00004AFC
	[OnConnected]
	private static void DFrVgvyGoEsf0NwjiwoGgsODT()
	{
		OVPlayer1.DXS4IhvDj79L0AbS5uoRe2OGS = (DDqxk7zBWZNwQD93vVcIa4NvS)Delegate.Combine(OVPlayer1.DXS4IhvDj79L0AbS5uoRe2OGS, new DDqxk7zBWZNwQD93vVcIa4NvS(DcvmKOeszTLJaefiL9LQjBA3U.DYNszePSJxWSh7809ZH7Exe2k));
		OVPlayer1.D42oSg0QKAxmpbvZZWztRrd0d = (DDqxk7zBWZNwQD93vVcIa4NvS)Delegate.Combine(OVPlayer1.D42oSg0QKAxmpbvZZWztRrd0d, new DDqxk7zBWZNwQD93vVcIa4NvS(DcvmKOeszTLJaefiL9LQjBA3U.D2M7KGfN9BPiv9gBtsUgVZgzq));
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0000694C File Offset: 0x00004B4C
	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK = base.gameObject.AddComponent<Camera>();
		bool flag = MainCamera.instance != null;
		if (flag)
		{
			base.transform.position = MainCamera.instance.transform.position;
			DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK.clearFlags = MainCamera.instance.clearFlags;
			DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK.fieldOfView = MainCamera.instance.fieldOfView;
			DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK.farClipPlane = MainCamera.instance.farClipPlane;
			DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK.nearClipPlane = MainCamera.instance.nearClipPlane;
			DcvmKOeszTLJaefiL9LQjBA3U.Dyv9JIGucfkgSAfMmssGN4PpK.cullingMask = MainCamera.instance.cullingMask;
			DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A = MainCamera.instance;
			DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A.enabled = false;
		}
		base.gameObject.tag = "MainCamera";
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00006A38 File Offset: 0x00004C38
	private void OnDestroy()
	{
		bool flag = DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A != null;
		if (flag)
		{
			DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A.enabled = true;
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00006A64 File Offset: 0x00004C64
	private static void DYNszePSJxWSh7809ZH7Exe2k()
	{
		bool flag = DcvmKOeszTLJaefiL9LQjBA3U.Dl0XWNiiKpSq21hJll7zw8oK6 != null && DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A != null;
		if (flag)
		{
			DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A.enabled = true;
			DcvmKOeszTLJaefiL9LQjBA3U.Dl0XWNiiKpSq21hJll7zw8oK6.enabled = false;
			DcvmKOeszTLJaefiL9LQjBA3U.Dl0XWNiiKpSq21hJll7zw8oK6.gameObject.tag = "Default";
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00006AC0 File Offset: 0x00004CC0
	private static void D2M7KGfN9BPiv9gBtsUgVZgzq()
	{
		bool flag = DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A != null && DcvmKOeszTLJaefiL9LQjBA3U.Dl0XWNiiKpSq21hJll7zw8oK6 != null;
		if (flag)
		{
			DcvmKOeszTLJaefiL9LQjBA3U.DlYDhHCFGeGsoGj0cdML8lu9A.enabled = false;
			DcvmKOeszTLJaefiL9LQjBA3U.Dl0XWNiiKpSq21hJll7zw8oK6.enabled = true;
			DcvmKOeszTLJaefiL9LQjBA3U.Dl0XWNiiKpSq21hJll7zw8oK6.gameObject.tag = "MainCamera";
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00006B1C File Offset: 0x00004D1C
	private void Update()
	{
		this.DHlOiKwMB3KN10ScdZUsr0xMx = 0f;
		this.DM23n5LeVQ9AczdcSVgwSDDi2 = 0f;
		this.DCWOM9MhTj1EEHXMXD1hNzp4S = 0f;
		bool key = InputEx.GetKey(ControlsSettings.sprint);
		if (key)
		{
			this.DSiwS7iC0dDfVEmMTmncup0Mj = MiscOptions.freeCameraSpeed * 2;
		}
		else
		{
			this.DSiwS7iC0dDfVEmMTmncup0Mj = MiscOptions.freeCameraSpeed;
		}
		bool key2 = InputEx.GetKey(ControlsSettings.jump);
		if (key2)
		{
			this.DHlOiKwMB3KN10ScdZUsr0xMx = (float)this.DSiwS7iC0dDfVEmMTmncup0Mj * Time.deltaTime;
		}
		else
		{
			bool key3 = InputEx.GetKey(ControlsSettings.crouch);
			if (key3)
			{
				this.DHlOiKwMB3KN10ScdZUsr0xMx = -((float)this.DSiwS7iC0dDfVEmMTmncup0Mj * Time.deltaTime);
			}
		}
		bool key4 = InputEx.GetKey(ControlsSettings.left);
		if (key4)
		{
			this.DM23n5LeVQ9AczdcSVgwSDDi2 = -((float)this.DSiwS7iC0dDfVEmMTmncup0Mj * Time.deltaTime);
		}
		else
		{
			bool key5 = InputEx.GetKey(ControlsSettings.right);
			if (key5)
			{
				this.DM23n5LeVQ9AczdcSVgwSDDi2 = (float)this.DSiwS7iC0dDfVEmMTmncup0Mj * Time.deltaTime;
			}
		}
		bool key6 = InputEx.GetKey(ControlsSettings.up);
		if (key6)
		{
			this.DCWOM9MhTj1EEHXMXD1hNzp4S = (float)this.DSiwS7iC0dDfVEmMTmncup0Mj * Time.deltaTime;
		}
		else
		{
			bool key7 = InputEx.GetKey(ControlsSettings.down);
			if (key7)
			{
				this.DCWOM9MhTj1EEHXMXD1hNzp4S = -((float)this.DSiwS7iC0dDfVEmMTmncup0Mj * Time.deltaTime);
			}
		}
		bool flag = Input.mouseScrollDelta.y != 0f;
		if (flag)
		{
			MiscOptions.freeCameraSpeed = (int)Mathf.Clamp((float)MiscOptions.freeCameraSpeed + Input.mouseScrollDelta.y * 4f, 3f, 35f);
		}
		this.DcHPjkY72vyoPJAkVcQElIL1u += ControlsSettings.mouseAimSensitivity * Input.GetAxis("mouse_x");
		this.D4sHUqK9Q2aFh085BHK2HLLbT -= ControlsSettings.mouseAimSensitivity * Input.GetAxis("mouse_y");
		base.transform.eulerAngles = new Vector3(this.D4sHUqK9Q2aFh085BHK2HLLbT, this.DcHPjkY72vyoPJAkVcQElIL1u, 0f);
		base.transform.Translate(this.DM23n5LeVQ9AczdcSVgwSDDi2, this.DHlOiKwMB3KN10ScdZUsr0xMx, this.DCWOM9MhTj1EEHXMXD1hNzp4S);
	}

	// Token: 0x04000002 RID: 2
	public static DcvmKOeszTLJaefiL9LQjBA3U Dl0XWNiiKpSq21hJll7zw8oK6;

	// Token: 0x04000003 RID: 3
	public static Camera DlYDhHCFGeGsoGj0cdML8lu9A;

	// Token: 0x04000004 RID: 4
	public static Camera Dyv9JIGucfkgSAfMmssGN4PpK;

	// Token: 0x04000005 RID: 5
	private float D4sHUqK9Q2aFh085BHK2HLLbT = 0f;

	// Token: 0x04000006 RID: 6
	private float DcHPjkY72vyoPJAkVcQElIL1u = 0f;

	// Token: 0x04000007 RID: 7
	private int DSiwS7iC0dDfVEmMTmncup0Mj = 5;

	// Token: 0x04000008 RID: 8
	private float DM23n5LeVQ9AczdcSVgwSDDi2 = 0f;

	// Token: 0x04000009 RID: 9
	private float DCWOM9MhTj1EEHXMXD1hNzp4S = 0f;

	// Token: 0x0400000A RID: 10
	private float DHlOiKwMB3KN10ScdZUsr0xMx = 0f;
}
