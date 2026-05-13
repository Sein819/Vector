using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    [SerializeField] AudioMixer mixer;
    [SerializeField] private AudioMixerGroup sfxGroup;
    const string BGM_KEY = "BGMVolume";
    const string SFX_KEY = "SFXVolume";
    AudioSource bgmSource;
    AudioSource sfxSource;
    [SerializeField] AudioClip[] bgm;

    float bgmVolume = 1f;
    float sfxVolume = 1f;

    void Awake(){
        if(instance==null){
            instance=this;
            DontDestroyOnLoad(gameObject);
            LoadVolume();
        }
        else{
            Destroy(gameObject);
        }

        bgmSource= GetComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.outputAudioMixerGroup = sfxGroup; // 믹서 연결
    }

    void Update(){
        mixer.SetFloat("PitchParam", Mathf.Pow(Time.timeScale,10));
    }

    public void SetBGMVolume(float value){
        bgmVolume = value;
        float dB = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
        mixer.SetFloat(BGM_KEY, dB);
        PlayerPrefs.SetFloat(BGM_KEY, value);
    }

    public void SetSFXVolume(float value){
        sfxVolume = value;
        float dB = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
        mixer.SetFloat(SFX_KEY, dB);
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    void LoadVolume(){
        bgmVolume = PlayerPrefs.GetFloat(BGM_KEY, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        SetBGMVolume(bgmVolume);
        SetSFXVolume(sfxVolume);
    }

    public float GetBGMVolume() => bgmVolume;
    public float GetSFXVolume() => sfxVolume;

    public void PlaySFX(AudioClip clip){
        sfxSource.PlayOneShot(clip);
    }

    void OnEnable(){
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable(){
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode){
        PlayBGM();
    }

    public void PlayBGM(){
        bgmSource.clip = bgm[SceneManager.GetActiveScene().buildIndex];
        bgmSource.Play();
    }
}