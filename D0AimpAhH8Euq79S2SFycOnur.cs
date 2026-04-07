using System;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class D0AimpAhH8Euq79S2SFycOnur
{
	// Token: 0x06000112 RID: 274 RVA: 0x00013924 File Offset: 0x00011B24
	public static void DUgCw1VFPiTsqIBtF1uYCruKL(ref Rect rect)
	{
		bool flag = !Input.GetMouseButton(0) || Input.GetMouseButtonUp(0);
		if (flag)
		{
			D0AimpAhH8Euq79S2SFycOnur.DUSxmQcWCgYGWbtR6JoJz9Idr = false;
		}
		bool flag2 = (Input.GetMouseButtonDown(0) || D0AimpAhH8Euq79S2SFycOnur.DUSxmQcWCgYGWbtR6JoJz9Idr) && rect.Contains(D0AimpAhH8Euq79S2SFycOnur.DH3BQ0fplsZDiNlG3NKZ6Aemh) && D0AimpAhH8Euq79S2SFycOnur.DH3BQ0fplsZDiNlG3NKZ6Aemh != new Vector2(Input.mousePosition.x, Input.mousePosition.y);
		if (flag2)
		{
			D0AimpAhH8Euq79S2SFycOnur.DUSxmQcWCgYGWbtR6JoJz9Idr = true;
			rect.x -= D0AimpAhH8Euq79S2SFycOnur.DH3BQ0fplsZDiNlG3NKZ6Aemh.x - Input.mousePosition.x;
			rect.y -= D0AimpAhH8Euq79S2SFycOnur.DH3BQ0fplsZDiNlG3NKZ6Aemh.y - ((float)Screen.height - Input.mousePosition.y);
		}
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00004553 File Offset: 0x00002753
	public static void D1FBIj6R0k0v59An0MJH4Pqet()
	{
		D0AimpAhH8Euq79S2SFycOnur.DH3BQ0fplsZDiNlG3NKZ6Aemh = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
	}

	// Token: 0x0400007B RID: 123
	public static bool DUSxmQcWCgYGWbtR6JoJz9Idr = false;

	// Token: 0x0400007C RID: 124
	public static Vector2 DH3BQ0fplsZDiNlG3NKZ6Aemh = Vector2.zero;
}
