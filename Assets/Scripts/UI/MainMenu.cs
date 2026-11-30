using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        SoundManager.Instance.PlayMusic("MainMenu");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Play()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
    Application.ExternalEval(@"
        (function() {
            window.close();
            if (!window.closed) {
                window.location.reload();
            }
        })();
    ");
#else
        Application.Quit();
#endif
    }
}
