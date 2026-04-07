using System;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000088 RID: 136
public static class DEBUz6whfMQSHQFL38npmSeKO
{
	// Token: 0x0600028B RID: 651 RVA: 0x000214F8 File Offset: 0x0001F6F8
	[Override(typeof(PlayerDashboardInventoryUI), "updateNearbyDrops", new Type[]
	{

	})]
	public static void D6OvXPYF6OP5AfkvsQY4e7M1S()
	{
		bool flag = !PlayerDashboardInventoryUI.active || DEBUz6whfMQSHQFL38npmSeKO.DKKo3iuPWlH9d73NBUWrKmxLL.value.Count < 1;
		if (!flag)
		{
			int height = (int)DEBUz6whfMQSHQFL38npmSeKO.DDVjeLNVMZD2KcrzPV5ROgTbR.value.height;
			Vector3 eyesPositionWithoutLeaning = Player.player.look.GetEyesPositionWithoutLeaning();
			int num = Mathf.Max(0, DEBUz6whfMQSHQFL38npmSeKO.DKKo3iuPWlH9d73NBUWrKmxLL.value.Count - 20);
			for (int i = DEBUz6whfMQSHQFL38npmSeKO.DKKo3iuPWlH9d73NBUWrKmxLL.value.Count - 1; i >= num; i--)
			{
				InteractableItem interactableItem = DEBUz6whfMQSHQFL38npmSeKO.DKKo3iuPWlH9d73NBUWrKmxLL.value[i];
				DEBUz6whfMQSHQFL38npmSeKO.DKKo3iuPWlH9d73NBUWrKmxLL.value.RemoveAt(i);
				bool flag2 = !(interactableItem == null) && interactableItem.item != null;
				if (flag2)
				{
					Renderer componentInChildren = interactableItem.transform.GetComponentInChildren<Renderer>();
					bool flag3 = !(componentInChildren == null);
					if (flag3)
					{
						Vector3 center = componentInChildren.bounds.center;
						RaycastHit raycastHit;
						bool flag4 = MiscOptions.extendRegionInteractThroughWalls || !Physics.Linecast(eyesPositionWithoutLeaning, center, ref raycastHit, RayMasks.BLOCK_PICKUP, 1);
						if (flag4)
						{
							DEBUz6whfMQSHQFL38npmSeKO.Dem4HJqYeUwInaYrg6k0M0h8g.DiUHNmijgE9mKGh3uJuZ8HXlp(new object[]
							{
								interactableItem
							});
						}
					}
				}
			}
			bool flag5 = (int)DEBUz6whfMQSHQFL38npmSeKO.DDVjeLNVMZD2KcrzPV5ROgTbR.value.height > height;
			if (flag5)
			{
				DEBUz6whfMQSHQFL38npmSeKO.D3rqT3BA63eS7XzkSDigprzH0.DiUHNmijgE9mKGh3uJuZ8HXlp(Array.Empty<object>());
			}
		}
	}

	// Token: 0x040002B7 RID: 695
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<List<InteractableItem>> DKKo3iuPWlH9d73NBUWrKmxLL = new DGMCZZrRyFA7ltgZvAwi2DwbA<List<InteractableItem>>(typeof(PlayerDashboardInventoryUI), "pendingItemsInRadius", BindingFlags.Static | BindingFlags.NonPublic);

	// Token: 0x040002B8 RID: 696
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<Items> DDVjeLNVMZD2KcrzPV5ROgTbR = new DGMCZZrRyFA7ltgZvAwi2DwbA<Items>(typeof(PlayerDashboardInventoryUI), "areaItems", BindingFlags.Static | BindingFlags.NonPublic);

	// Token: 0x040002B9 RID: 697
	public static DnsoJeJI6BfSVzp1yh99LDEmU Dem4HJqYeUwInaYrg6k0M0h8g = new DnsoJeJI6BfSVzp1yh99LDEmU(typeof(PlayerDashboardInventoryUI), "createElementForNearbyDrop", BindingFlags.Static | BindingFlags.NonPublic);

	// Token: 0x040002BA RID: 698
	public static DnsoJeJI6BfSVzp1yh99LDEmU D3rqT3BA63eS7XzkSDigprzH0 = new DnsoJeJI6BfSVzp1yh99LDEmU(typeof(PlayerDashboardInventoryUI), "updateBoxAreas", BindingFlags.Static | BindingFlags.NonPublic);
}
