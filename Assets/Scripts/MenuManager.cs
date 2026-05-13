using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] ScriptableRendererFeature fullScreenEffect;

    public GameObject settingsUI;
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider sfxSlider;
    bool isSettingsUIOpen;
    
    void Awake(){
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        fullScreenEffect.SetActive(false);
    }

    void Start(){
        settingsUI.SetActive(false);
        isSettingsUIOpen=false;

        bgmSlider.onValueChanged.AddListener(AudioManager.instance.SetBGMVolume);
        sfxSlider.onValueChanged.AddListener(AudioManager.instance.SetSFXVolume);
        bgmSlider.SetValueWithoutNotify(AudioManager.instance.GetBGMVolume());
        sfxSlider.SetValueWithoutNotify(AudioManager.instance.GetSFXVolume());
        AudioManager.instance.SetBGMVolume(bgmSlider.value);
        AudioManager.instance.SetSFXVolume(sfxSlider.value);
    }

    //씬 전환
    public void StartGame(){
        SceneManager.LoadScene("Aether");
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