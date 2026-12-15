using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

//Skunk Studios by Upload to Github
public class GameManager : MonoBehaviour
{
    public enum Difficulty { Easy, Normal, Hard, Extreme }
    public static Difficulty difficulty;
    public enum PinMode { Tenpin, Spare, IronPin }
    public static PinMode pinMode;
    public static PinMode pinGameMode;
    public enum Alley { Retro, Zen, Jungle, Iceberg, Wacky, Vegas, Mineshaft, Barnyard, Cosmic }
    public static Alley chooseAlleys;
    public int[] isLockAlleys = new int[9];
    public string[] nameAlleys = new string[9];
    public Sprite[] spriteAlleys = new Sprite[9];
    public string[] AlleyNames { get { return nameAlleys; } }
    public enum GameState { Menu, Intro, Game, Replay, EndGame }
    public static GameState type;
    public enum GameDistribution { None, Steam, Agame, Kizi }
    public GameDistribution gameDistribution;

    public RenderTexture firstPersonCam;
    public ChooseBall[] chooseBalls;
    public CompuObj[] compuObj = new CompuObj[65];
    public CountriesObj[] countriesObj = new CountriesObj[90];
    public static bool isMusic = true;
    public static bool isSound = true;
    public static bool isCrowd = true;
    public static bool isVoice = true;
    public static bool isChars = true;
    public static bool isParticle = true;
    public static bool isReflect = true;
    public static bool isWeather = true;
    public static bool isShake = true;
    public static bool isHighScore = false;
    public static int qualityIndex;
    public static int resolutionIndex;
    public List<string> urlInfoScreen = new List<string>();
    public static bool isOpening = true;
    public static int startBall = 0;
    public static int chooseBallIndex = 0;
    public static int turnBalls1 = 0;
    public static int turnBalls2 = 0;
    public static int turnBalls3 = 0;
    public static int turnBalls4 = 0;
    public static int turnBallsCPU = 0;
    public static bool isStartBallsCPU = true;
    public static int turnNameIndex1 = 0;
    public static int turnNameIndex2 = 1;
    public static int turnNameIndex3 = 2;
    public static int turnNameIndex4 = 3;
    public static Resolution[] resolutions;
    public Material lockBallMat;
    public static int unlockBallEarn;
    public static int unlockBallScore;
    public static int unlockBallSpare;
    public AudioSource crowdAudio;
    public AudioSource rollCrowd;
    public AudioSource sfx;
    public AudioSource rainPorch;
    public AudioSource splashAudio;
    public AudioClip[] tubSplashs;
    public AudioClip[] ironPinHits;
    public GameObject hit;
    public GameObject splash;
    public AudioClip bowling1;
    public AudioClip bowling2;
    public AudioClip bowling4;
    public AudioClip bowling6;
    public AudioClip bowling10;
    public GameObject fireworks;
    public AudioClip[] exploreClips;
    public GameObject[] explores;
    public GameObject[] bigExplores;
    public List<PlayerObj> bowler = new List<PlayerObj>();
    public List<ScoreBowler> r_hs = new List<ScoreBowler>();
    public List<ScoreBowler> w_hs = new List<ScoreBowler>();
    public List<ScoreBowler> i_hs = new List<ScoreBowler>();
    public List<ScoreBowler> j_hs = new List<ScoreBowler>();
    public List<ScoreBowler> z_hs = new List<ScoreBowler>();
    public List<ScoreBowler> c_hs = new List<ScoreBowler>();
    public List<ScoreBowler> b_hs = new List<ScoreBowler>();
    public List<ScoreBowler> m_hs = new List<ScoreBowler>();
    public List<ScoreBowler> v_hs = new List<ScoreBowler>();
    public static int moneys;
    public static int bombBalls;
    public static int cloneBalls;
    public static int forcePulseBalls;
    public static int hyperBalls;
    public static int lightningBalls;
    public static int tournamentFirst2;
    public static int tournamentFirst3;
    public static int tournamentFirst4;
    public static int tournamentFirstWin;
    public static int tournamentSemiFinal;
    public static int tournamentSemiFinalWin;

    private static GameManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        if (File.Exists("InfoURL.ini") && Application.platform == RuntimePlatform.WindowsPlayer)
        {
            urlInfoScreen = FileData.InfoURL<string>();
        }
        bowler = FileData.ReadListFromSAV<PlayerObj>("SaveBowler");
        r_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Retro");
        w_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Wacky");
        i_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Iceberg");
        j_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Jungle");
        z_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Zen");
        c_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Cosmic");
        b_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Barnyard");
        m_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Mineshaft");
        v_hs = FileData.ReadListFromSAV<ScoreBowler>("HS_Vegas");
        resolutions = Screen.resolutions;
        SavePrefs();
    }

    public void SavePrefs()
    {
        QualitySettings.GetQualityLevel();
        isMusic = (PlayerPrefs.GetInt("SaveMusic") == 0);
        isSound = (PlayerPrefs.GetInt("SaveSound") == 0);
        isCrowd = (PlayerPrefs.GetInt("SaveCrowd") == 0);
        isVoice = (PlayerPrefs.GetInt("SaveVoice") == 0);
        isChars = (PlayerPrefs.GetInt("SaveChars") == 0);
        isParticle = (PlayerPrefs.GetInt("SaveParticle") == 0);
        isReflect = (PlayerPrefs.GetInt("SaveReflect") == 0);
        isWeather = (PlayerPrefs.GetInt("SaveWeather") == 0);
        isShake = (PlayerPrefs.GetInt("SaveShake") == 0);
        qualityIndex = PlayerPrefs.GetInt("SaveQuality", QualitySettings.GetQualityLevel());
        if (PlayerPrefs.GetInt("SaveResolution", resolutions.Length - 1) >= resolutions.Length)
        {
            PlayerPrefs.SetInt("SaveResolution", resolutions.Length - 1);
        }
        resolutionIndex = PlayerPrefs.GetInt("SaveResolution", resolutions.Length - 1);
        unlockBallEarn = PlayerPrefs.GetInt("SaveBallEarn", 4);
        unlockBallScore = PlayerPrefs.GetInt("SaveBallScore", 45);
        unlockBallSpare = PlayerPrefs.GetInt("SaveBallSpare", 55);
        if (turnNameIndex1 >= bowler.Count)
        {
            turnNameIndex1 = 0;
            PlayerPrefs.SetInt("SavePlayer1", 0);
        }
        else
        {
            turnNameIndex1 = PlayerPrefs.GetInt("SavePlayer1", 0);
        }
        if (turnNameIndex2 >= bowler.Count)
        {
            turnNameIndex2 = 1;
            PlayerPrefs.SetInt("SavePlayer2", 1);
        }
        else
        {
            turnNameIndex2 = PlayerPrefs.GetInt("SavePlayer2", 1);
        }
        if (turnNameIndex3 >= bowler.Count)
        {
            turnNameIndex3 = 2;
            PlayerPrefs.SetInt("SavePlayer3", 2);
        }
        else
        {
            turnNameIndex3 = PlayerPrefs.GetInt("SavePlayer3", 2);
        }
        if (turnNameIndex4 >= bowler.Count)
        {
            turnNameIndex4 = 3;
            PlayerPrefs.SetInt("SavePlayer4", 3);
        }
        else
        {
            turnNameIndex4 = PlayerPrefs.GetInt("SavePlayer4", 3);
        }
        for (int prefsAlleys = 0; prefsAlleys < isLockAlleys.Length; prefsAlleys++)
        {
            isLockAlleys[prefsAlleys] = PlayerPrefs.GetInt("SaveAlleys" + prefsAlleys, isLockAlleys[prefsAlleys]);
        }
        for (int prefsBalls = 0; prefsBalls < chooseBalls.Length; prefsBalls++)
        {
            chooseBalls[prefsBalls].isLock = PlayerPrefs.GetInt("SaveBalls" + prefsBalls, chooseBalls[prefsBalls].isLock);
        }
        chooseAlleys = (Alley)PlayerPrefs.GetInt("ChooseAlleys");
        pinMode = (PinMode)PlayerPrefs.GetInt("PinModes");
        pinGameMode = pinMode;
        moneys = PlayerPrefs.GetInt("SaveMoney", 5000);
        bombBalls = PlayerPrefs.GetInt("SaveBomb", 3);
        cloneBalls = PlayerPrefs.GetInt("SaveClone", 3);
        forcePulseBalls = PlayerPrefs.GetInt("SaveForcePulse", 3);
        hyperBalls = PlayerPrefs.GetInt("SaveHyper", 3);
        lightningBalls = PlayerPrefs.GetInt("SaveLightning", 3);
    }

    public IEnumerator DownloadTexture(string MediaUrl, Material ballMat)
    {
        for (int customBalls = 0; customBalls < chooseBalls.Length; customBalls++)
        {
            if (chooseBalls[customBalls].urlTextureBall != "")
            {
                using (UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(MediaUrl))
                {
                    yield return uwr.SendWebRequest();

                    if (uwr.isNetworkError || uwr.isHttpError)
                    {
                        Debug.Log(uwr.error);
                    }
                    else
                    {
                        ballMat.mainTexture = DownloadHandlerTexture.GetContent(uwr);
                    }
                }
            }
        }
    }
}
