using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossFight1 : MonoBehaviour
{
    [SerializeField] GameObject nelio;
    [SerializeField] GameObject hpSystem;
    [SerializeField] GameObject darker;
    [SerializeField] Image blackBg;
    [SerializeField] GameObject globalLight;

    [SerializeField] GameObject portal;

    [SerializeField] GameObject cam2;    

    [SerializeField] GameObject wall1;
    [SerializeField] GameObject wall2;
    [SerializeField] GameObject fire1;
    [SerializeField] GameObject fire2;
    [SerializeField] GameObject fire3;
    [SerializeField] GameObject d_head;
    [SerializeField] GameObject d_blade;
    [SerializeField] GameObject light_throne;
    [SerializeField] GameObject light_backthrone;
    [SerializeField] GameObject d_sit;
    [SerializeField] GameObject d_tele1;
    [SerializeField] GameObject d_tele2;
    [SerializeField] GameObject bossHpSystem;    


    [SerializeField] Image VicPan;
    [SerializeField] TextMeshProUGUI vicTitle;
    [SerializeField] GameObject gift;
    [SerializeField] GameObject tutorialE;
    [SerializeField] GameObject eUp;
    [SerializeField] GameObject portal2;

    [SerializeField] Image DeadPan;
    [SerializeField] TextMeshProUGUI deadTitle;
    [SerializeField] TextMeshProUGUI deadTitle2;


    [Header("Audio")]
    [SerializeField] AudioSource bgMusic;
    [SerializeField] AudioSource bgMusic2;
    [SerializeField] AudioSource portalSound;
    [SerializeField] AudioSource darkerTeleSound;
    [SerializeField] AudioSource victorySound;
    [SerializeField] AudioSource deadSound;
    [SerializeField] AudioSource giftSound;
    [SerializeField] AudioSource subDropSound;
    void Start()
    {
        StartCoroutine(NelioDead());
        //StartCoroutine(PlayScene6());
        StartCoroutine(Test());

        //StartCoroutine(NextScene7());
        //StartCoroutine(VicPanShow());
        //StartCoroutine(DarkerDead());
    }

    void Update()
    {
        if (tutorialE.activeSelf)
        {
            eUp.SetActive(!Input.GetKey(KeyCode.E));
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            SceneManager.LoadScene("MenuMinigame");
        }
    }

    IEnumerator Test()
    {        
        bgMusic.Play();
        nelio.transform.position = new Vector3(40, -5f, 0);
        blackBg.gameObject.SetActive(true);
        hpSystem.SetActive(false);
        portal.SetActive(false);
        nelio.SetActive(false);
        nelio.GetComponent<P_Block>().isBlock = true;
        darker.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        blackBg.CrossFadeAlpha(0, 15f, false);
        yield return new WaitForSeconds(3.5f);
        blackBg.CrossFadeAlpha(0, 1f, false);
        yield return new WaitForSeconds(1.5f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal.SetActive(true);
        nelio.SetActive(true);
        nelio.GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(1.5f);
        nelio.GetComponent<Animator>().SetBool("isRun", true);
        nelio.GetComponent<SpriteRenderer>().enabled = true;
        nelio.GetComponent<Rigidbody2D>().gravityScale = 0;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(2f, 0);
        yield return new WaitUntil(() => nelio.transform.position.x >= 42f);
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Rigidbody2D>().gravityScale = 1;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        yield return new WaitForSeconds(1f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal.SetActive(false);
        yield return new WaitForSeconds(1f);
        hpSystem.SetActive(true);
        nelio.GetComponent<P_Block>().isBlock = false;
        yield return new WaitUntil(() => nelio.transform.position.x >= 47f);
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        yield return new WaitForSeconds(0.1f);
        globalLight.GetComponent<Light2D>().intensity = 0.02f;
        yield return new WaitForSeconds(0.1f);
        globalLight.GetComponent<Light2D>().intensity = 0.01f;
        yield return new WaitForSeconds(0.1f);
        globalLight.GetComponent<Light2D>().intensity = 0f;
        wall1.SetActive(true);
        wall2.SetActive(true);
        cam2.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        fire1.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(0.75f);
        fire2.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(0.75f);
        fire3.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(0.5f);
        yield return new WaitUntil(() => fire1.activeSelf && fire2.activeSelf && fire3.activeSelf);
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        yield return new WaitForSeconds(0.75f);
        d_head.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(0.75f);
        d_blade.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(0.75f);
        light_throne.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(0.75f);
        light_backthrone.SetActive(true);
        subDropSound.Play();
        yield return new WaitForSeconds(1.5f);
        // skip talking

        yield return new WaitForSeconds(1.5f);
        d_sit.SetActive(false);
        darkerTeleSound.Play();
        GameObject d = Instantiate(d_tele1, d_sit.transform.position, Quaternion.identity);
        Destroy(d, 1 / 3f);
        GameObject d2 = Instantiate(d_tele2, darker.transform.position, Quaternion.identity);
        Destroy(d2, 0.5f);
        yield return new WaitForSeconds(1 / 3f);
        darker.transform.localScale = new Vector3(-1, 1, 1);
        darker.SetActive(true);
        // boss fight start

        yield return new WaitForSeconds(1.5f);
        nelio.GetComponent<P_Block>().isBlock = false;
        darker.GetComponent<Darker>().enabled = false;
        bgMusic.Stop();
        bgMusic2.Play();
        bossHpSystem.SetActive(true);
        yield return new WaitForSeconds(0.75f);
        darker.GetComponent<Darker>().enabled = true;        
        //boss dead
        yield return StartCoroutine(DarkerDead());
        darker.GetComponent<Animator>().SetTrigger("Dead");
        bgMusic2.Stop();
        bgMusic.Play();
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        yield return new WaitForSeconds(2f);
        // skip talking

        yield return new WaitForSeconds(1.5f);
        darkerTeleSound.Play();
        GameObject d3 = Instantiate(d_tele1, darker.transform.position + new Vector3(0, -0.5f, 0), Quaternion.identity);
        Destroy(d3, 1 / 3f);
        yield return new WaitForSeconds(1 / 3f);
        darker.SetActive(false);
        bossHpSystem.SetActive(false);
        yield return StartCoroutine(VicPanShow());
        yield return new WaitForSeconds(1f);
        giftSound.Play();
        gift.SetActive(true);
        tutorialE.SetActive(true);
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));
        yield return new WaitForSeconds(0.3f);
        gift.SetActive(false);
        tutorialE.SetActive(false);
        yield return new WaitForSeconds(1f);
        yield return new WaitForSeconds(0.5f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal2.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        cam2.SetActive(false);
        yield return new WaitForSeconds(2f);
        nelio.GetComponent<P_Block>().isBlock = false;
        yield return new WaitUntil(() => nelio.transform.position.x >= 63.5f);
        nelio.SetActive(false);
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        hpSystem.SetActive(false);
        yield return new WaitForSeconds(1f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal2.SetActive(false);
        yield return StartCoroutine(NextBossFight2());

    }

    IEnumerator DarkerDead()
    {
        yield return new WaitUntil(() => darker.GetComponent<EnemyLife>().isDead);
        darker.SetActive(false);        
        darkerTeleSound.Play();
        GameObject d = Instantiate(d_tele1, darker.transform.position, Quaternion.identity);
        Destroy(d, 1 / 3f);
        GameObject d2 = Instantiate(d_tele2, new Vector3(61f, -4.5f, 0), Quaternion.identity);
        Destroy(d2, 0.5f);
        yield return new WaitForSeconds(1 / 3f);
        darker.transform.localScale = new Vector3(-1, 1, 1);
        darker.transform.position = new Vector3(61f, -4.5f, 0);
        yield return new WaitForSeconds(0.1f);        
        darker.SetActive(true);
    }
    

    IEnumerator NextBossFight2()
    {
        blackBg.CrossFadeAlpha(0, 0.1f, false);
        yield return new WaitForSeconds(0.5f);
        blackBg.gameObject.SetActive(true);
        blackBg.CrossFadeAlpha(1, 3f, false);
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene("BossFight2");
    }

    IEnumerator NelioDead()
    {
        yield return new WaitUntil(() => nelio.GetComponent<P_Life>().isDead);
        yield return StartCoroutine(DeadPanShow());
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.R));
        SceneManager.LoadScene("BossFight1");
    }

    IEnumerator VicPanShow()
    {
        yield return new WaitForSeconds(0.1f);
        victorySound.Play();
        VicPan.CrossFadeAlpha(0f, 0.1f, false);
        vicTitle.CrossFadeAlpha(0f, 0.1f, false);
        yield return new WaitForSeconds(1f);
        VicPan.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        VicPan.CrossFadeAlpha(220 / 255f, 3f, false);
        vicTitle.CrossFadeAlpha(1f, 3f, false);
        yield return new WaitForSeconds(6f);
        VicPan.CrossFadeAlpha(0f, 3f, false);
        vicTitle.CrossFadeAlpha(0f, 3f, false);
        yield return new WaitForSeconds(3f);
        VicPan.gameObject.SetActive(false);
    }

    IEnumerator DeadPanShow()
    {
        yield return new WaitForSeconds(0.1f);
        DeadPan.CrossFadeAlpha(0f, 0.1f, false);
        deadTitle.CrossFadeAlpha(0f, 0.1f, false);
        deadTitle2.CrossFadeAlpha(0f, 0.1f, false);
        yield return new WaitForSeconds(1f);
        DeadPan.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        deadSound.Play();
        DeadPan.CrossFadeAlpha(220 / 255f, 3f, false);
        deadTitle.CrossFadeAlpha(1f, 3f, false);
        yield return new WaitForSeconds(6f);
        deadTitle2.CrossFadeAlpha(1f, 3f, false);
        yield return new WaitForSeconds(3f);
    }
}
