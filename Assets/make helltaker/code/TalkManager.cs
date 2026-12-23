using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// 1001= 1챕터보스
// 2002= 2챕터 NPC
public class TalkManager : MonoBehaviour
{
    public static TalkManager Instance;
    Dictionary<int, string[]> talkData;//고유번호,말
    Dictionary<int, Sprite> portraitData;//고유번호,이미지

    public GameObject talkPanel;
    public TextMeshProUGUI talk;
    public TextMeshProUGUI NPC_NAME;
    public Sprite[] portraitArr;
    public Image portraitImg;

    public Animator textAnim;

    public Animator img_anim;
    public bool isTalk;
    public int talkindex;
    public int id;
    public bool isNPC;
    public int count;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        talkData = new Dictionary<int, string[]>();
        portraitData = new Dictionary<int, Sprite>();
        GenerateData();
    }

    private void Start()
    {
        id = 1003;
        talkindex = 0;
        count = 0;
        Talk();
    }

    private void Update()
    {
        if (isTalk && Input.GetKeyDown(KeyCode.Space))
        {
            Talk();
        }
    }

    public void Talk()
    {
        string line = GetTalk(id, talkindex);
        if (line == null)
        {
            FinishTalk();
            return;
        }

        isTalk = true;
        talkPanel.SetActive(true);
        SetGameplayUI(false);
        textAnim.SetTrigger("gogo");

        int separator = line.LastIndexOf(':');
        int portraitIndex = -1;
        isNPC = separator >= 0
            && int.TryParse(line.Substring(separator + 1), out portraitIndex)
            && portraitIndex >= 0
            && portraitIndex < portraitArr.Length;

        NPC_NAME.gameObject.SetActive(isNPC);
        if (isNPC)
        {
            if (count == 0)
            {
                img_anim.SetTrigger("go_img");
                count++;
            }
            talk.text = line.Substring(0, separator);
            portraitImg.sprite = portraitArr[portraitIndex];
            portraitImg.color = Color.white;
        }
        else
        {
            talk.text = line;
            portraitImg.color = new Color(1, 1, 1, 0);
        }

        talkindex++;
    }

    private void FinishTalk()
    {
        talkindex = 0;
        count = 0;
        isTalk = false;
        isNPC = false;
        talkPanel.SetActive(false);
        SetGameplayUI(true);

        if (id == 1003 && gameObject.scene.name == "Mainmenu")
        {
            // Keep the dialogue UI available when a level starts a new conversation.
            transform.SetParent(null, true);
            DontDestroyOnLoad(gameObject);
            if (EventSystem.current != null)
            {
                DontDestroyOnLoad(EventSystem.current.gameObject);
            }
            SceneManager.LoadScene("HELLTAKER", LoadSceneMode.Single);
        }
    }

    private void SetGameplayUI(bool visible)
    {
        if (GameManager.Instance != null && GameManager.Instance.global_UI != null)
        {
            GameManager.Instance.global_UI.SetActive(visible);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public string GetTalk(int id, int talkIndex)
    {
        if (!talkData.TryGetValue(id, out string[] lines) || talkIndex < 0 || talkIndex >= lines.Length)
        {
            return null;
        }
        return lines[talkIndex];
    }


    public Sprite Getportrait(int id, int portraitIndex)
    {
        return portraitData[id + portraitIndex];
    }



    // 모든 대화
    void GenerateData()
    {
        //talkData.Add(해당하는 ID를 넣어주면 됩니다, new string[] { "원하는 말넣고"}
        talkData.Add(1003, new string[] { "you find youreself surronded by the void.\nPress[SPACEBAR] to continue. ",
            "Greeting little one. Please don't mind me.\n It is junst I, good old Beelzebub.:1", "Start Game:1" });
        talkData.Add(2003, new string[] { "It's not finished yet.:6", "so please go back.:5" });
        talkData.Add(3005, new string[] { "It's not finished yet.", "so please go back.", "그런데 무빙워크처럼 움직이는거야?", " 다른프레임은 없어?" });
        talkData.Add(4001, new string[] { "It's not finished yet.", "so please go back.", "그런데 무빙워크처럼 움직이는거야?", " 다른프레임은 없어?" });
        talkData.Add(301, new string[] { "It's not finished yet.", "so please go back.", "그런데 무빙워크처럼 움직이는거야?", " 다른프레임은 없어?" });


        //portraitArr[1]이면 scale을 1로
        //portraitArr[1]이 아니면 scale을 0.7로 바꾸면 해결될듯?
        portraitData.Add(1003 + 0, portraitArr[0]);//0은 NONE
        portraitData.Add(1003 + 1, portraitArr[1]);//1은 메인메뉴 1
        portraitData.Add(2003 + 0, portraitArr[2]);//2는 메인메뉴 2
        portraitData.Add(2003 + 1, portraitArr[3]);//3은 판데모니카
        portraitData.Add(1003 + 2, portraitArr[4]);//4는 판데모니카2
        portraitData.Add(1003 + 3, portraitArr[5]);//5는 만데모니카3
        portraitData.Add(1003 + 4, portraitArr[6]);//5는 만데모니카3

    }
    //scale을 isnpc가 true인경우에 전부 0.7로 바꾸기 챕터 0인 친구만 npc가 아닌걸로 바꾸면될듯? 어차피 none 있으니까 none으로 is npc를 체크하면될수도? 애초에 


}
