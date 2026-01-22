using System.Collections.Generic;
using UnityEngine;

public class InstantiateRandomly : MonoBehaviour
{
    public GameObject prefab;
    Vector3 position;
    public Transform targetLookAt;
    List<GameObject> numberOfInstances = new List<GameObject>();
    // Start is called before the first frame update
    private float range = 0.5f;
    private float y = 0.5f;
    private float y2 = 0.5f;

    private void Start()
    {
        //Invoke("RandomGenerator", 5.0f);
        
        InvokeRepeating("RandomGenerator",3f,5f);

        
    }
    //https://developer.vuforia.com/forum/unity/instantiating-gameobjects-image-target-runtime
    //https://library.vuforia.com/articles/Solution/Working-with-Vuforia-and-Unity.html
    private void RandomGenerator()
    {
        if(numberOfInstances.Count < 5) { 
        //Random.Range(-range, range)
        position = new Vector3(Random.Range(-range, range), Random.Range(-y, y2), Random.Range(-range, range));
        var RandomGenGo = Instantiate(prefab);
        RandomGenGo.transform.parent = gameObject.transform;
        RandomGenGo.transform.localRotation = Quaternion.identity;
        RandomGenGo.transform.localPosition = position;
        //RandomGenGo.transform.localScale = prefab.transform.localScale;
        RandomGenGo.transform.SetParent(gameObject.transform,true); // for adjusting to scale of parent
        RandomGenGo.transform.LookAt(2 * RandomGenGo.transform.position - targetLookAt.transform.position);

        numberOfInstances.Add(RandomGenGo);
        //Debug.Log(numberOfInstances.Count);
        }
        else
        {
            Debug.Log("Number of Gameobject has reached its limit");
        }
    }

    public void RemoveFromList(GameObject go)
    {
        numberOfInstances.Remove(go);
    }

}
