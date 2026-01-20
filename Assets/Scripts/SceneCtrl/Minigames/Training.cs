using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.Splines.SplineInstantiate;

public class Training : MonoBehaviour
{
    [SerializeField] GameObject nelio;   
    [SerializeField] Image blackBg;
    [SerializeField] GameObject background;
    [SerializeField] GameObject portal;
    [SerializeField] GameObject tutorial1;
    [SerializeField] GameObject tutorial2;
    [SerializeField] GameObject tutorial3;
    [SerializeField] GameObject tutorial4;
    [SerializeField] GameObject mouseDownL;
    [SerializeField] GameObject mouseDownR;
    [SerializeField] GameObject mouseDownBoth;
    [SerializeField] GameObject aUp;
    [SerializeField] GameObject dUp;
    [SerializeField] GameObject shiftUp;
    [SerializeField] GameObject spaceUp;

    [Header("Audio")]
    [SerializeField] AudioSource bgMusic;
    [SerializeField] AudioSource bgMusic2;
    [SerializeField] AudioSource portalSound;
    void Start()
    {
        StartCoroutine(PlayScene());
    }
    
    void Update()
    {
        if (tutorial1.activeSelf)
        {
            aUp.SetActive(!Input.GetKey(KeyCode.A));
            dUp.SetActive(!Input.GetKey(KeyCode.D));
        }
        if (tutorial2.activeSelf)
        {
            spaceUp.SetActive(!Input.GetKey(KeyCode.Space));
        }
        if (tutorial3.activeSelf)
        {
            shiftUp.SetActive(!Input.GetKey(KeyCode.LeftShift));
        }
        if (tutorial4.activeSelf)
        {
            mouseDownL.SetActive(Input.GetMouseButton(0) && !Input.GetMouseButton(1));
            mouseDownR.SetActive(Input.GetMouseButton(1) && !Input.GetMouseButton(0));
            mouseDownBoth.SetActive(Input.GetMouseButton(0) && Input.GetMouseButton(1));
        }


        if (Input.GetKeyDown(KeyCode.M))
        {
            SceneManager.LoadScene("MenuMinigame");
        }
    }

    IEnumerator PlayScene()
    {
        bgMusic2.Play();
        blackBg.gameObject.SetActive(true);
        background.GetComponent<SpriteRenderer>().color = new Color32(139, 159, 158, 255);
        nelio.GetComponent<P_Block>().isBlock = true;
        blackBg.CrossFadeAlpha(0, 15f, false);
        yield return new WaitForSeconds(3f);
        blackBg.CrossFadeAlpha(0, 1f, false);
        yield return new WaitForSeconds(1f);
        nelio.GetComponent<P_Block>().isBlock = false;
        tutorial1.SetActive(true);
        tutorial2.SetActive(true);
        tutorial3.SetActive(true);
        tutorial4.SetActive(true);
        yield return new WaitUntil(() => nelio.transform.position.x >= 83f);
        nelio.SetActive(false);
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        yield return new WaitForSeconds(2f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal.SetActive(false);
        yield return StartCoroutine(BossFight1());
    }

    IEnumerator BossFight1()
    {
        blackBg.CrossFadeAlpha(0, 0.1f, false);
        yield return new WaitForSeconds(0.5f);
        blackBg.gameObject.SetActive(true);
        blackBg.CrossFadeAlpha(1, 3f, false);
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene("BossFight1");
    }
}
