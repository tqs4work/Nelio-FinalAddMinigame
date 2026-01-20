using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameMenu : MonoBehaviour
{
    public AudioSource music;
    void Start()
    {
        if (music != null)
        {
            music.Play();
        }
    }
    public void LoadGame1()
    {
        SceneManager.LoadScene("BossFight1");
    }
    public void LoadGame2()
    {
        SceneManager.LoadScene("BossFight2");
    }
    public void LoadGame3()
    {
        SceneManager.LoadScene("BossFight3");
    }
    public void LoadTraining()
    {
        SceneManager.LoadScene("Training");
    }

    public void PointerEnter(GameObject target)
    {
        Transform fire = target.transform.Find("Fire");
        if (fire != null)
        {
            fire.gameObject.SetActive(true);
        }
    }
    public void PointerExit(GameObject target)
    {
        Transform fire = target.transform.Find("Fire");
        if (fire != null)
        {
            fire.gameObject.SetActive(false);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
