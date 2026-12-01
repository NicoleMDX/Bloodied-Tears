using UnityEngine;

public class LootCollect : MonoBehaviour
{
    [SerializeField] float internalDistance;
    [SerializeField] bool collectLoot = false;
    [SerializeField] GameObject Loot;

    void Update()
    {
        internalDistance = Raycasting.distanceFromTarget;
        if (collectLoot == false && internalDistance < 2)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                collectLoot = true;
            }
        }
    }
}
