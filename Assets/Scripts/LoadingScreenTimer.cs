using UnityEngine.SceneManagement;
using UnityEngine;

public class LoadingScreenTimer : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        Invoke("Timer", 6f);
    }

    void Timer()
    {
        SceneManager.LoadScene(1);
    }

}
