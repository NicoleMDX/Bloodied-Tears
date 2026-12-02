using UnityEngine;
using UnityEngine.UI;

public class ObjectsCompleted : MonoBehaviour
{
	    public string nextLevel;
    public GameObject objToDestroy;
    GameObject objUI;
	// Use this for initialization
	void Start()
    {
        objUI = GameObject.Find("LootCollected");
    }
	// Update is called once per frame
	void Update () {
        objUI.GetComponent<Text>().text = ObjectsToCollect.objects.ToString();
        if (ObjectsToCollect.objects == 30)
        {
            Application.LoadLevel(nextLevel);
            //Destroy(objToDestroy);
            objUI.GetComponent<Text>().text = "All objects collected.";
        }

	}
}