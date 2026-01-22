using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("GameComponents")]
    public GameObject ARCam;
    public GameObject imageTarget;
    public GameObject backgroundSound;
    public GameObject GamePlayHolder;

    [HideInInspector] public int hitCount=0;
    [HideInInspector] public static GameManager singleton;



    private void Awake()
    {
        if (singleton == null)
            singleton = this;
        else if (singleton != this)
            Destroy(gameObject);
        backgroundSound.SetActive(false);
        GamePlayHolder.SetActive(false);
    }


    public void StartCam()
    {
        ARCam.SetActive(true);
        imageTarget.SetActive(true);

    }
    public void StartGame()
    {
        GamePlayHolder.SetActive(true);
    }

    public void StopGame()
    {
        ARCam.SetActive(false);
        imageTarget.SetActive(false);
    }

    public void GameSound()
    {
        backgroundSound.SetActive(true);
    }

    public void HitCount(int hitAdded)
    {
        hitCount += hitAdded;
    }
}
