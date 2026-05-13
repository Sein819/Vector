using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] ScriptableRendererFeature fullScreenEffect;
    [SerializeField] LayerMask targetLayer;
    [SerializeField] Transform arrowHead;
    Camera cam;
    LineRenderer line;

    Rigidbody2D targetRb;
    Vector3 startMousePos;
    Vector3 endMousePos;

    float forceMultiplier;
    bool isDragging;
    float maxForce;

    bool isVectorEnabled;
    float vectorEnableTime;

    public GameObject settingsUI;
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider sfxSlider;
    bool isSettingsUIOpen;
    

    void Awake(){
        if(!instance) instance=this;
        else Destroy(gameObject);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        fullScreenEffect.SetActive(false);
    }

    void Start(){
        line = gameObject.GetComponent<LineRenderer>();
        line.enabled = false;
        arrowHead.gameObject.SetActive(false);

        cam = Camera.main;
        forceMultiplier=7f;
        maxForce=30;
        isVectorEnabled=false;
        vectorEnableTime=1f;

        settingsUI.SetActive(false);
        isSettingsUIOpen=false;

        bgmSlider.onValueChanged.AddListener(AudioManager.instance.SetBGMVolume);
        sfxSlider.onValueChanged.AddListener(AudioManager.instance.SetSFXVolume);
        bgmSlider.SetValueWithoutNotify(AudioManager.instance.GetBGMVolume());
        sfxSlider.SetValueWithoutNotify(AudioManager.instance.GetSFXVolume());
        AudioManager.instance.SetBGMVolume(bgmSlider.value);
        AudioManager.instance.SetSFXVolume(sfxSlider.value);
    }

    void Update(){
        if(!isVectorEnabled) return;

        if(Input.GetMouseButtonDown(0)){ //마우스 처음 누를 시
            Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mouseWorld, Vector2.zero, Mathf.Infinity, targetLayer);

            if(hit.collider != null){
                Rigidbody2D rb = hit.collider.GetComponent<Rigidbody2D>();

                if(rb != null){
                    targetRb = rb;
                    startMousePos = targetRb.transform.position;
                    startMousePos.z = 0;
                    isDragging = true;
                    line.enabled = true;
                    arrowHead.gameObject.SetActive(true);
                }
            }
        }

        if(Input.GetMouseButton(0) && isDragging){ //마우스를 누르고 있을 시
            startMousePos = targetRb.transform.position;
            
            endMousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            endMousePos.z = 0;

            Vector3 dir = endMousePos - startMousePos;

            float mag = Mathf.Clamp(dir.magnitude, 0, maxForce/forceMultiplier);
            dir = dir.normalized * mag;

            line.SetPosition(0, startMousePos);
            line.SetPosition(1, startMousePos + dir);
            arrowHead.position = startMousePos + (Vector3)dir;

            Vector2 lookDir = dir.normalized;
            float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
            arrowHead.rotation = Quaternion.Euler(0,0,angle-90);
        }

        if(Input.GetMouseButtonUp(0) && isDragging){ //마우스를 뗄 시
            Vector2 forceDir = endMousePos - startMousePos;

            forceDir = Vector2.ClampMagnitude(forceDir * forceMultiplier, maxForce);
            // Debug.Log(forceDir.magnitude);

            targetRb.AddForce(forceDir, ForceMode2D.Impulse);

            Entity target=targetRb.GetComponent<Entity>();
            if(target!=null) StartCoroutine(target.SwitchLayer());

            isDragging = false;
            targetRb = null;
            line.enabled = false;
            arrowHead.gameObject.SetActive(false);
        }
    }

    //스킬 발동 함수
    public void ActiveVector(){
        StartCoroutine(Vector());
    }

    IEnumerator Vector(){
        fullScreenEffect.SetActive(true);
        Time.timeScale = 0.1f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        isVectorEnabled=true;
        yield return new WaitForSecondsRealtime(vectorEnableTime);

        fullScreenEffect.SetActive(false);
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        isVectorEnabled=false;

        isDragging = false;
        targetRb = null;
        line.enabled = false;
        arrowHead.gameObject.SetActive(false);
    }

    //씬 전환
    public void NextStage(int type){
        if(type==0) SceneManager.LoadScene("Menu");
        else if(type==1) SceneManager.LoadScene("Aether");
        else if(type==2) SceneManager.LoadScene("Grave");
        else if(type==3) SceneManager.LoadScene("Sky");
        else if(type==4) SceneManager.LoadScene("Mirror");
        else if(type==5) SceneManager.LoadScene("Gravity");
        else if(type==-1) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //설정
    public void Settings(){
        if(isSettingsUIOpen){
            settingsUI.SetActive(false);
            isSettingsUIOpen=false;
        }
        else{
            settingsUI.SetActive(true);
            isSettingsUIOpen=true;
        }
    }
}