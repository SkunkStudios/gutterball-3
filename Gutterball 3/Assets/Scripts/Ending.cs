using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ending : MonoBehaviour
{
    public MeshRenderer ballRender;
    public GameObject earthCloudBall;
    public GameObject saturnRingBall;
    public GameObject uranusRingBall;
    public GameObject sunBall;
    public AudioSource endMusic;
    public AudioSource endVoice;
    public AudioSource creditsMusic;
    public AudioSource creditsEnd;
    public ParticleSystem creditsXmasSnow;
    public Text creditsEndText;
    public GameObject websiteText;

    private int endIndex = 0;

    void Awake()
    {
        if (System.DateTime.Now.Month == 10)
        {
            creditsEndText.text = "Happy Halloween!";
        }
        else if (System.DateTime.Now.Month == 12 && System.DateTime.Now.Day <= 25)
        {
            creditsEndText.text = "Merry Christmas!";
        }
        else if (System.DateTime.Now.Month == 12 && System.DateTime.Now.Day == 31)
        {
            creditsEndText.text = "Happy New Year!";
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if (GameObject.FindObjectOfType<GameManager>().gameDistribution == GameManager.GameDistribution.None)
        {
            websiteText.SetActive(true);
        }
        ballRender.material = GameObject.FindObjectOfType<GameManager>().chooseBalls[GameManager.turnBalls1].ballMat;
        if (GameManager.turnBalls1 == 47)
        {
            earthCloudBall.SetActive(true);
            saturnRingBall.SetActive(false);
            uranusRingBall.SetActive(false);
            sunBall.SetActive(false);
        }
        else if (GameManager.turnBalls1 == 50)
        {
            earthCloudBall.SetActive(false);
            saturnRingBall.SetActive(true);
            uranusRingBall.SetActive(false);
            sunBall.SetActive(false);
        }
        else if (GameManager.turnBalls1 == 51)
        {
            earthCloudBall.SetActive(false);
            saturnRingBall.SetActive(false);
            uranusRingBall.SetActive(true);
            sunBall.SetActive(false);
        }
        else if (GameManager.turnBalls1 == 54)
        {
            earthCloudBall.SetActive(false);
            saturnRingBall.SetActive(false);
            uranusRingBall.SetActive(false);
            sunBall.SetActive(true);
        }
        else
        {
            earthCloudBall.SetActive(false);
            saturnRingBall.SetActive(false);
            uranusRingBall.SetActive(false);
            sunBall.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && endIndex == 1)
        {
            GetComponent<Animator>().SetTrigger("ClickEndCredits");
            endIndex = 0;
        }
        else if (Input.GetMouseButtonDown(0) && endIndex == 2)
        {
            SceneManager.LoadScene("Main");
            GameManager.type = GameManager.GameState.Menu;
        }
    }

    void LateUpdate()
    {
        saturnRingBall.transform.eulerAngles = Vector3.zero;
        uranusRingBall.transform.eulerAngles = Vector3.zero;
    }

    public void Explores1()
    {
        if (GameManager.isParticle)
        {
            Instantiate(GameObject.FindObjectOfType<GameManager>().explores[Random.Range(0, GameObject.FindObjectOfType<GameManager>().explores.Length)], new Vector3(Random.Range(-250, 250), Random.Range(-250, 250), -1250), Quaternion.identity);
            if (GameManager.isSound)
            {
                GameObject.FindObjectOfType<GameManager>().splashAudio.PlayOneShot(GameObject.FindObjectOfType<GameManager>().exploreClips[Random.Range(0, GameObject.FindObjectOfType<GameManager>().exploreClips.Length)]);
            }
            GameObject.FindObjectOfType<CameraShake>().Shake(10);
        }
    }

    public void Explores2()
    {
        if (GameManager.isParticle)
        {
            Instantiate(GameObject.FindObjectOfType<GameManager>().explores[Random.Range(0, GameObject.FindObjectOfType<GameManager>().explores.Length)], new Vector3(Random.Range(-175, 175), Random.Range(-175, 175), -1000), Quaternion.identity);
            if (GameManager.isSound)
            {
                GameObject.FindObjectOfType<GameManager>().splashAudio.PlayOneShot(GameObject.FindObjectOfType<GameManager>().exploreClips[Random.Range(0, GameObject.FindObjectOfType<GameManager>().exploreClips.Length)]);
            }
            GameObject.FindObjectOfType<CameraShake>().Shake(10);
        }
    }

    public void Explores3()
    {
        if (GameManager.isParticle)
        {
            Instantiate(GameObject.FindObjectOfType<GameManager>().explores[Random.Range(0, GameObject.FindObjectOfType<GameManager>().explores.Length)], new Vector3(Random.Range(-100, 100), Random.Range(-100, 100), -750), Quaternion.identity);
            if (GameManager.isSound)
            {
                GameObject.FindObjectOfType<GameManager>().splashAudio.PlayOneShot(GameObject.FindObjectOfType<GameManager>().exploreClips[Random.Range(0, GameObject.FindObjectOfType<GameManager>().exploreClips.Length)]);
            }
            GameObject.FindObjectOfType<CameraShake>().Shake(10);
        }
    }

    public void EarthExplores()
    {
        if (GameManager.isParticle)
        {
            Instantiate(GameObject.FindObjectOfType<GameManager>().bigExplores[Random.Range(0, GameObject.FindObjectOfType<GameManager>().bigExplores.Length)], new Vector3 (0, 0, -500), Quaternion.identity);
            if (GameManager.isSound)
            {
                GameObject.FindObjectOfType<GameManager>().sfx.PlayOneShot(Resources.Load<AudioClip>("Sound/earthexplosion"));
                GameObject.FindObjectOfType<GameManager>().splashAudio.PlayOneShot(GameObject.FindObjectOfType<GameManager>().exploreClips[Random.Range(0, GameObject.FindObjectOfType<GameManager>().exploreClips.Length)]);
            }
            GameObject.FindObjectOfType<CameraShake>().Shake(50);
        }
    }

    public void EndMusicPlay()
    {
        if (GameManager.isMusic)
        {
            endMusic.Play();
        }
    }

    public void EndVoicePlay()
    {
        endIndex = 1;
        if (GameManager.isVoice)
        {
            endVoice.Play();
        }
    }

    public void CreditsMusicPlay()
    {
        if (System.DateTime.Now.Month == 12 && System.DateTime.Now.Day <= 25)
        {
            creditsXmasSnow.Play();
        }
        if (GameManager.isMusic)
        {
            creditsMusic.Play();
        }
    }

    public void CreditsEndPlay()
    {
        endIndex = 2;
        if (GameManager.isSound)
        {
            creditsEnd.Play();
        }
    }
}
