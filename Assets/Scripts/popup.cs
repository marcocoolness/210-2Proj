using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class popup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    RectTransform position,skillpos;
    float moveinypos = -14f;
    float moveoutypos = -50f;
    Vector2 posref;
    TMP_Text text;
    PlayerMovement playerid;
    GameObject HiArcRef, StopCheck, Point, skillmeter, Scene1;
    string sceneName;
    private string[] textToType11;

    void Start()
    {
        //System.Array.Clear(textToType11, 0, textToType11.Length);
        //System.Array.Resize(ref textToType11, 1);
        textToType11 = new string[] { "Who would you like to meet with?" };
        //DontDestroyOnLoad(GameObject.Find("Canvas"));
        Scene currentScene = SceneManager.GetActiveScene();
        sceneName = currentScene.name;
        position = GetComponent<RectTransform>();
        posref=position.anchoredPosition;//Debug.Log(position.anchoredPosition);
        position.anchoredPosition = new Vector2(posref.x, moveoutypos);
        text = GetComponentInChildren<TMP_Text>();
        skillmeter = GameObject.Find("skillcheck");
        StopCheck=GameObject.Find("pie");
        Point=GameObject.Find("pointer");
        Scene1 = GameObject.Find("Triangle");
        skillpos = skillmeter.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    public void MoveIn()
    {
        //skillpos.anchoredPosition=new Vector2(0f,0f);
        StartCoroutine(Skillcheck(1f,1f));
        if (sceneName == "OutsideScene")
        {
            System.Array.Clear(textToType11, 0, textToType11.Length);
            System.Array.Resize(ref textToType11, 20);
            textToType11 = new string[]{
                "Hello Alexander!",
            "Hello Jack, how's your day going?",
            "My day could get better, I've just been focusing on my daily tasks is all!",
            "Oh really? What makes you say that?",
            "Well...",
            "I've been... thinking about things that's been making me feel like I have to be aware of my concious at all times...",
            "Hmm... That sounds interesting...",
            "You know, I've been having somewhat of the same feeling as you",
            "Oh, that so?",
            "Yeah, I'd always have these thoughts that'd traverse in my mind.",
            "Hello Alexander!",
            "Hello Jack, how's your day going?",
            "My day could get better, I've just been focusing on my daily tasks is all!",
            "Oh really? What makes you say that?",
            "Well...",
            "I've been... thinking about things that's been making me feel like I have to be aware of my concious at all times...",
            "Hmm... That sounds interesting...",
            "You know, I've been having somewhat of the same feeling as you",
            "Oh, that so?",
            "Yeah, I'd always have these thoughts that'd traverse in my mind."
            };
            string buffer = "";
            foreach (string textToType in textToType11)
            {
                buffer = buffer + " " + textToType;
                }
                Debug.Log(buffer);
            HiArcRef = GameObject.Find("Player");Debug.Log(HiArcRef);
        if (HiArcRef!=null)
        {
            playerid=HiArcRef.GetComponent<PlayerMovement>();Debug.Log(playerid);
        }
        }
          //StartCoroutine(DelayedAction());
          //transform
    }
    public void MoveOut()
    {
          StartCoroutine(DelayedAction2());

    }

    IEnumerator DelayedAction()
    {
        posref = position.anchoredPosition;
        do
        {
        yield return new WaitForSeconds(.01f);
        position.anchoredPosition += new Vector2(0f, .6f);// transform.position
        posref = position.anchoredPosition;
        }
        while (posref.y <= moveinypos);
        position.anchoredPosition = new Vector2(posref.x, moveinypos);
        string buffer = "";
        foreach (string textToType in textToType11)
        {
            buffer = buffer + " " + textToType;
        }
        Debug.Log(buffer);
        StartCoroutine(TypeText(textToType11));
    }
    IEnumerator DelayedAction2()
    {
        posref = position.anchoredPosition;
        do
        {
           yield return new WaitForSeconds(.01f);
        position.anchoredPosition += new Vector2(0f, -.6f);// transform.position
        posref = position.anchoredPosition;
        }
        while (posref.y >= moveoutypos);//transform
        position.anchoredPosition = new Vector2(posref.x, moveoutypos);
    }
    IEnumerator TypeText(string[] textref) {
   
        foreach (string textToType in textref){
      string buffer = "";   
        foreach (char c in textToType) {
            buffer += c;
            text.text = buffer;
            yield return new WaitForSeconds(.05f);
        }
        if (textref.Length!=1){
        float triangleposy=0f;
        float alpha=0f;
        do
        {
           triangleposy-=.05f;
           SpriteRenderer GetColor=Scene1.GetComponent<SpriteRenderer>();
                if (GetColor!=null) {
                Color colorchange = new Color(GetColor.color.r, GetColor.color.g, GetColor.color.b, alpha);
                GetColor.color=colorchange;}
            if (triangleposy<-5)
            {
triangleposy=0f;
            }
            RectTransform position2 = Scene1.GetComponent<RectTransform>();
        Vector2 posref2=position2.anchoredPosition;//Debug.Log(position.anchoredPosition);
        position2.anchoredPosition = new Vector2(posref2.x, triangleposy);
        alpha+=4f;
           yield return new WaitForSeconds(.01f); 
        }
        while (!playerid.interactable);
        }
    }
}
IEnumerator Skillcheck(float Speed, float S_Timer){
    HiArcRef= GameObject.Find("Player");
        if (HiArcRef!=null)
        {
            playerid=HiArcRef.GetComponent<PlayerMovement>();
        }
        RectTransform rectt = StopCheck.GetComponent<RectTransform>();
        RectTransform rectt2 = Point.GetComponent<RectTransform>();
        rectt.rotation= Quaternion.Euler(0f,0f,Random.Range(-180f, 180f));

        yield return new WaitForSeconds(.25f); 
        float incre=0f;
do
        {
           rectt2.rotation= Quaternion.Euler(0f,0f,incre);
           yield return new WaitForSeconds(.004f); 
           incre+=Speed;
        }
        while (!playerid.interactable);//180f+width && 180f-width
        Debug.Log("StopCheck Rotation: "+ (rectt.eulerAngles.z) + " Point: " + (rectt2.eulerAngles.z));//+180f
        if ((rectt.eulerAngles.z+15 >=rectt2.eulerAngles.z || (rectt.eulerAngles.z + 15f)%360f >= rectt2.eulerAngles.z ) &&(rectt.eulerAngles.z - 15f<=rectt2.eulerAngles.z || (rectt.eulerAngles.z - 15f)%360f <= rectt2.eulerAngles.z )){
Debug.Log("Win");
        }
        else{
            Debug.Log("Lose!");
        }
        yield return new WaitForSeconds(.25f);
    }
}