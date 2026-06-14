using UnityEngine;
using UnityEngine.SceneManagement;

public class Credits : MonoBehaviour
{
  public void Quit()
    {
        Debug.Log("Quit Happening");
        Application.Quit();
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
}
