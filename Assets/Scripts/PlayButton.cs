using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    // This method can be assigned to the button's OnClick event
    public void OnPlayButtonClicked()
    {
        SceneManager.LoadScene("mainscene");
    }
}
