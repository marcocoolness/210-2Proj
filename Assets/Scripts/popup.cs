using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class popup : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    RectTransform position,skillpos;
    float moveinypos = -50f;
    float moveoutypos = 600f;
    Vector2 posref;
    InteractableRadius playerid;
    GameObject HiArcRef, StopCheck, Point, skillmeter, Scene1;
    string sceneName;
    public bool TypeCheck,isactive;

    void Start()
    {
        position = GetComponent<RectTransform>();
        posref=position.anchoredPosition;//Debug.Log(position.anchoredPosition);
        position.anchoredPosition = new Vector2(posref.x, moveoutypos);
        skillmeter = GameObject.Find("skillcheck");
        StopCheck=GameObject.Find("pie");
        Point=GameObject.Find("pointer");
        Scene1 = GameObject.Find("Triangle");
        skillpos = skillmeter.GetComponent<RectTransform>();
        HiArcRef = GameObject.Find("InteractionDetector");
        if (HiArcRef!=null)
        {
            playerid=HiArcRef.GetComponent<InteractableRadius>();
        }
        isactive=false;
    }

    // Update is called once per frame
    public void MoveIn(float SPEED, float TIMER)
    {
        StartCoroutine(DelayedAction());
        StartCoroutine(Skillcheck(SPEED,TIMER));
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
        position.anchoredPosition += new Vector2(0f, -12f);// transform.position
        posref = position.anchoredPosition;
        }
        while (posref.y >= moveinypos);
        position.anchoredPosition = new Vector2(posref.x, moveinypos);
    }
    IEnumerator DelayedAction2()
    {
        posref = position.anchoredPosition;
        do
        {
           yield return new WaitForSeconds(.01f);
        position.anchoredPosition += new Vector2(0f, 12f);// transform.position
        posref = position.anchoredPosition;
        }
        while (posref.y <= moveoutypos);//transform
        position.anchoredPosition = new Vector2(posref.x, moveoutypos);
    }

IEnumerator Skillcheck(float Speed, float S_Timer){
    isactive=true;
    HiArcRef= GameObject.Find("InteractionDetector");
        if (HiArcRef!=null)
        {
            playerid=HiArcRef.GetComponent<InteractableRadius>();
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
TypeCheck=true;
        }
        else{
            Debug.Log("Lose!");
            TypeCheck=false;
        }
        yield return new WaitForSeconds(.25f);
        isactive=false;
        MoveOut();
    }
}