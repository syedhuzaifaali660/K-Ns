using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class UIManager : MonoBehaviour
{

    [Header("UI Elements")]

    public GameObject scoreCanvas;
    public GameObject screenCanvas;
    public GameObject scanCanvas;
    //[Header("Timeline")]
    //public PlayableDirector timeline;


    // Start is called before the first frame update
    void Awake()
    {
        scanCanvas.SetActive(true);
        screenCanvas.SetActive(true);

        scoreCanvas.SetActive(false);
        GameManager.singleton.StopGame();

        
    }
    public void Screen3OnOffButton()
    {
        //StartCoroutine("WaitForSoundToPlay");
        ButtonSoundPlay();

        screenCanvas.SetActive(false);
        //scanCanvas.SetActive(true);

        GameManager.singleton.StartCam();
        GameManager.singleton.GameSound();


    }

    public void ScanPacket()
    {
        if (DefaultTrackableEventHandler.ObjectFound == true)
        {
            GameManager.singleton.StartGame();
            scoreCanvas.SetActive(true);
            scanCanvas.SetActive(false);

        }
        else
        {

        }
    }

    //IEnumerator WaitForSoundToPlay()
    //{
    //    FindObjectOfType<AudioManager>().Play("ButtonClickSound");
    //    yield return new WaitForSeconds(0.1f);
        
    //}

void ButtonSoundPlay()
    {
        FindObjectOfType<AudioManager>().Play("ButtonClickSound");
    }
    private void LateUpdate()
    {
        ScanPacket();
    }

}
