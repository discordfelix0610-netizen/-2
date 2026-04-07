using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000045 RID: 69
public static class D6jfwcCKH3g6hE5EGMhY1HTH3
{
	// Token: 0x0600019F RID: 415 RVA: 0x0001D5EC File Offset: 0x0001B7EC
	public static DiRb6WmcO81bWtEo4Djao1f5M DFqXIXR7zxA1stIz8O2l0k9pU(this Player p)
	{
		DiRb6WmcO81bWtEo4Djao1f5M diRb6WmcO81bWtEo4Djao1f5M;
		bool flag = DiRb6WmcO81bWtEo4Djao1f5M.DS770PX3o0ASt0F35eQmidk2U.TryGetValue(p.GetNetId().id, out diRb6WmcO81bWtEo4Djao1f5M) || DiRb6WmcO81bWtEo4Djao1f5M.DwrhyabbJb1WzT0Kzq8iZNmXE.TryGetValue(p, out diRb6WmcO81bWtEo4Djao1f5M);
		DiRb6WmcO81bWtEo4Djao1f5M result;
		if (flag)
		{
			result = diRb6WmcO81bWtEo4Djao1f5M;
		}
		else
		{
			bool flag2 = p.TryGetComponent<DiRb6WmcO81bWtEo4Djao1f5M>(ref diRb6WmcO81bWtEo4Djao1f5M);
			if (flag2)
			{
				result = diRb6WmcO81bWtEo4Djao1f5M;
			}
			else
			{
				result = p.gameObject.AddComponent<DiRb6WmcO81bWtEo4Djao1f5M>();
			}
		}
		return result;
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0001D64C File Offset: 0x0001B84C
	public static Vector3 D0gsvbaF3Sc85kBupgB4dTQj7(this Player p)
	{
		Vector3 result;
		try
		{
			bool flag = AimOptions.enableAimbot && !AimOptions.enableSilentAim;
			if (flag)
			{
				bool bestAimbotPartPreselective = AimOptions.bestAimbotPartPreselective;
				if (bestAimbotPartPreselective)
				{
					result = p.DFqXIXR7zxA1stIz8O2l0k9pU().D07bOYhd4f0YVE9K8ybSwFup6();
				}
				else
				{
					result = p.DFqXIXR7zxA1stIz8O2l0k9pU().DlqDXe3Rhz6eckJN1t2ZGCMmn(AimOptions.aimbotLimb);
				}
			}
			else
			{
				bool hitPointToTransform = AimOptions.hitPointToTransform;
				if (hitPointToTransform)
				{
					result = p.transform.position;
				}
				else
				{
					bool bestSilentAimPartPreselective = AimOptions.bestSilentAimPartPreselective;
					if (bestSilentAimPartPreselective)
					{
						result = p.DFqXIXR7zxA1stIz8O2l0k9pU().D07bOYhd4f0YVE9K8ybSwFup6();
					}
					else
					{
						result = p.DFqXIXR7zxA1stIz8O2l0k9pU().DlqDXe3Rhz6eckJN1t2ZGCMmn(AimOptions.silentAimHitPointLimb);
					}
				}
			}
		}
		catch
		{
			result = p.transform.position;
		}
		return result;
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0001D700 File Offset: 0x0001B900
	public static Transform DMrBxbehT00ZGusoW3D0PFbxV(this Player p)
	{
		bool flag = AimOptions.enableAimbot && !AimOptions.enableSilentAim;
		Transform result;
		if (flag)
		{
			bool bestAimbotPartPreselective = AimOptions.bestAimbotPartPreselective;
			if (bestAimbotPartPreselective)
			{
				result = p.DFqXIXR7zxA1stIz8O2l0k9pU().Decf1RWJg0UWKQghgtp7yjLxv();
			}
			else
			{
				result = p.DFqXIXR7zxA1stIz8O2l0k9pU().DVxv0regG0LFeGKHcHPwCY5FL(AimOptions.aimbotLimb);
			}
		}
		else
		{
			bool hitPointToTransform = AimOptions.hitPointToTransform;
			if (hitPointToTransform)
			{
				result = p.transform;
			}
			else
			{
				bool bestSilentAimPartPreselective = AimOptions.bestSilentAimPartPreselective;
				if (bestSilentAimPartPreselective)
				{
					result = p.DFqXIXR7zxA1stIz8O2l0k9pU().Decf1RWJg0UWKQghgtp7yjLxv();
				}
				else
				{
					result = p.DFqXIXR7zxA1stIz8O2l0k9pU().DVxv0regG0LFeGKHcHPwCY5FL(AimOptions.silentAimHitPointLimb);
				}
			}
		}
		return result;
	}
}
