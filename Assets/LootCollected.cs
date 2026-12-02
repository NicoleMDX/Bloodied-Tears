using UnityEngine;
using TMPro;

public class LootCollected : MonoBehaviour
{
	public TMP_Text lootText;
	public int lootCount = 0;

	public void AddLoot()
	{
		lootCount++;
		ObjectsToCollect.objects++;
	    lootText.text = "LootCollected:" + lootCount + "/30";
	}
}