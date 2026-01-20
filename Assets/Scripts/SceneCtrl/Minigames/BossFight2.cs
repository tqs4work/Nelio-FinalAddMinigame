using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BossFight2 : MonoBehaviour
{
    [SerializeField] GameObject nelio;
    [SerializeField] GameObject hpSystem;    
    [SerializeField] GameObject scarletBoss;
    [SerializeField] GameObject whiteLonelibet;
    [SerializeField] GameObject whiteLonelibetBoss;
    [SerializeField] GameObject bossHPSystem;
    [SerializeField] Image blackBg;
    
    [SerializeField] GameObject portal3;
    [SerializeField] GameObject portal4;

    [SerializeField] GameObject W5;
    [SerializeField] GameObject gift;
    [SerializeField] GameObject tutorialE2;
    [SerializeField] GameObject eUp2;

    [SerializeField] GameObject teleGhost;

    [SerializeField] Image VicPan;
    [SerializeField] TextMeshProUGUI vicTitle;

    [SerializeField] Image DeadPan;
    [SerializeField] TextMeshProUGUI deadTitle;
    [SerializeField] TextMeshProUGUI deadTitle2;
        

    [Header("Camera")]
    [SerializeField] GameObject cam1;
    [SerializeField] GameObject cam2;
    [SerializeField] GameObject cam3;

    [Header("Audio")]
    [SerializeField] AudioSource bgMusic;
    [SerializeField] AudioSource bgMusic2;
    [SerializeField] AudioSource portalSound;
    [SerializeField] AudioSource hitSound;
    [SerializeField] AudioSource victorySound;
    [SerializeField] AudioSource deadSound;
    [SerializeField] AudioSource giftSound;
    [SerializeField] AudioSource teleportSound;
    void Start()
    {
        StartCoroutine(Test());
        StartCoroutine(NelioDead());
    }

    
    void Update()
    {
        if (tutorialE2.activeSelf)
        {
            eUp2.SetActive(!Input.GetKey(KeyCode.E));
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            SceneManager.LoadScene("MenuMinigame");
        }
    }
    IEnumerator Test()
    {        
        blackBg.gameObject.SetActive(true);
        hpSystem.SetActive(false);
        bgMusic.Play();
        BlockNelio();
        nelio.SetActive(false);
        scarletBoss.SetActive(false);
        //intro

        scarletBoss.transform.position = new Vector3(82, -2.75f, 0);
        nelio.transform.position = new Vector3(81, -1.9f, 0);
        cam2.SetActive(true);
        cam1.SetActive(false);
        yield return new WaitForSeconds(1.5f);
        yield return StartCoroutine(BGApear());
        yield return new WaitForSeconds(0.5f);
        yield return new WaitForSeconds(0.5f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal3.SetActive(true);
        nelio.SetActive(true);
        nelio.GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(1f);
        nelio.GetComponent<Animator>().SetBool("isRun", true);
        nelio.GetComponent<SpriteRenderer>().enabled = true;
        nelio.GetComponent<Rigidbody2D>().gravityScale = 0;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(2f, 0);
        yield return new WaitUntil(() => nelio.transform.position.x >= 86f);
        BlockNelio();
        scarletBoss.SetActive(true);
        scarletBoss.GetComponent<Rigidbody2D>().gravityScale = 0;
        scarletBoss.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(2f, 0);
        scarletBoss.GetComponent<Animator>().SetBool("isRun", true);
        yield return new WaitUntil(() => scarletBoss.transform.position.x >= 85f);
        scarletBoss.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        scarletBoss.GetComponent<Animator>().SetBool("isRun", false);
        scarletBoss.GetComponent<Rigidbody2D>().gravityScale = 1;        
        yield return new WaitForSeconds(0.1f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal3.SetActive(false);
        yield return new WaitForSeconds(1f);
        cam3.SetActive(true);
        cam2.SetActive(false);
        W5.SetActive(true);
        hpSystem.SetActive(true);
        yield return new WaitForSeconds(2f);
        whiteLonelibet.GetComponent<Lonelibet>().Bark();
        yield return new WaitForSeconds(0.3f);
        whiteLonelibet.GetComponent<Lonelibet>().Bark();
        yield return new WaitForSeconds(1f);
        // skip talking
        whiteLonelibet.GetComponent<Lonelibet>().Bark();
        yield return new WaitForSeconds(0.3f);
        whiteLonelibet.GetComponent<Lonelibet>().Bark();
        yield return new WaitForSeconds(1f);
        // skip talking
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(scarletBoss.GetComponent<Scarlet_Attack>().A3());
        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(nelio.GetComponent<P_Dash>().Roll());
        BlockNelio();
        nelio.transform.localScale = new Vector3(-1, 1, 1);
        yield return new WaitForSeconds(1f);
        // skip talking
        bossHPSystem.SetActive(true);
        UnblockNelio();
        bgMusic.Stop();
        bgMusic2.Play();
        yield return new WaitForSeconds(1f);
        scarletBoss.GetComponent<Scarlet_Attack>().isBattle = true;

        // boss dead
        yield return new WaitUntil(() => scarletBoss.GetComponent<EnemyLife>().isDead);
        bgMusic2.Stop();
        yield return StartCoroutine(scarletBoss.GetComponent<Scarlet_Attack>().BacktoScarlet());
        BlockNelio();
        nelio.transform.localScale = new Vector3(scarletBoss.transform.position.x > nelio.transform.position.x ? 1 : -1, 1, 1);
        yield return new WaitForSeconds(1f);
        // skip talking
        teleportSound.Play();
        yield return new WaitForSeconds(1f);        
        GameObject tG = Instantiate(teleGhost, scarletBoss.transform.position + new Vector3(0, 0.7f, 0), Quaternion.Euler(0, 0, 0));
        Destroy(tG, 4 / 6f);
        yield return new WaitForSeconds(4 / 6f);
        scarletBoss.SetActive(false);
        whiteLonelibetBoss.SetActive(false);
        bossHPSystem.SetActive(false);
        yield return StartCoroutine(VicPanShow());
        yield return new WaitForSeconds(1f);
        giftSound.Play();
        gift.SetActive(true);
        tutorialE2.SetActive(true);
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));
        yield return new WaitForSeconds(0.3f);
        gift.SetActive(false);
        tutorialE2.SetActive(false);
        yield return new WaitForSeconds(1f);
        yield return new WaitForSeconds(0.5f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal4.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        cam2.SetActive(true);
        cam3.SetActive(false);
        yield return new WaitForSeconds(2f);
        nelio.GetComponent<P_Block>().isBlock = false;
        yield return new WaitUntil(() => nelio.transform.position.x >= 100f);
        hpSystem.SetActive(false);
        nelio.SetActive(false);
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
        yield return new WaitForSeconds(1f);
        portalSound.Play();
        yield return new WaitForSeconds(0.75f);
        portal4.SetActive(false);
        yield return StartCoroutine(NextScene8());


    }
    IEnumerator NextScene8()
    {
        blackBg.CrossFadeAlpha(0, 0.1f, false);
        yield return new WaitForSeconds(0.5f);
        blackBg.gameObject.SetActive(true);
        blackBg.CrossFadeAlpha(1, 4f, false);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("MenuMinigame");
    }

    IEnumerator VicPanShow()
    {
        yield return new WaitForSeconds(0.1f);
        VicPan.CrossFadeAlpha(0f, 0.1f, false);
        vicTitle.CrossFadeAlpha(0f, 0.1f, false);
        yield return new WaitForSeconds(1f);
        VicPan.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);
        victorySound.Play();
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

    IEnumerator BGFade()
    {
        blackBg.CrossFadeAlpha(0, 0.1f, false);
        yield return new WaitForSeconds(0.5f);
        blackBg.gameObject.SetActive(true);
        blackBg.CrossFadeAlpha(1, 5f, false);
        yield return new WaitForSeconds(6f);
    }
    IEnumerator BGApear()
    {
        blackBg.CrossFadeAlpha(1, 0.1f, false);
        yield return new WaitForSeconds(0.5f);
        blackBg.gameObject.SetActive(true);
        blackBg.CrossFadeAlpha(0, 13f, false);
        yield return new WaitForSeconds(3f);
        blackBg.CrossFadeAlpha(0, 1f, false);
        yield return new WaitForSeconds(1f);
    }
    void BlockNelio()
    {
        nelio.GetComponent<P_Block>().isBlock = true;
        nelio.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        nelio.GetComponent<Rigidbody2D>().gravityScale = 1;
        nelio.GetComponent<Animator>().SetBool("isRun", false);
    }

    void UnblockNelio()
    {
        nelio.GetComponent<P_Block>().isBlock = false;
    }

    IEnumerator NelioDead()
    {
        yield return new WaitUntil(() => nelio.GetComponent<P_Life>().isDead);
        yield return StartCoroutine(DeadPanShow());
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.R));
        SceneManager.LoadScene("BossFight2");
    }
}
