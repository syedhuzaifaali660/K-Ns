
using UnityEngine;

public class Hit : MonoBehaviour
{
    
    public GameObject AfterHitPrefab;
    Vector3 position;
    private Collider coll;


    void Start()
    {
        coll = GetComponent<Collider>();
    }
    // Update is called once per frame
    void Update()
    {
        //sahe kaam nahe kr raha ye saray gameobject per create kr raha hai iamge single click pe 
        //if (Input.GetMouseButtonDown(0))
        //{
        //    RandomGeneratorCandy();    
        //}
        #region Touch input test 1
        //RaycastHit hit;
        //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //if (Input.GetMouseButtonDown(0))
        //{
        //    if (Physics.Raycast(ray, out hit))
        //    {
        //        Debug.Log(hit.collider.gameObject.name);
        //        Destroy(gameObject);
        //    }
        //}
        #endregion

       
        #region Touch input test 2 Works Perfectly
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (coll.Raycast(ray, out hit,Mathf.Infinity))
            {
                FindObjectOfType<AudioManager>().Play("PacketTapSound");
                Destroy(gameObject);
                GameManager.singleton.HitCount(1);
                RandomGeneratorCandy();
                FindObjectOfType<InstantiateRandomly>().RemoveFromList(gameObject);

                
                if(GameManager.singleton.hitCount == 3)
                {
                    FindObjectOfType<AudioManager>().Play("Wohoo");
                    GameManager.singleton.hitCount = 0;
                }
                else
                {
                    //Do nothing
                }
            }
        }
        #endregion
    }

    private void RandomGeneratorCandy()
    {

        var RandomGenGo = Instantiate(AfterHitPrefab, transform.position,Quaternion.identity);
        
        RandomGenGo.transform.LookAt(2 * RandomGenGo.transform.position - Camera.main.transform.position);
        Destroy(RandomGenGo, 2.0f);

        
    }
}
