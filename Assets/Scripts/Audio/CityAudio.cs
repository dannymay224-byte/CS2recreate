using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CityAudio : MonoBehaviour
{
    public static CityAudio Instance { get; private set; }

    [System.Serializable]
    public class Audio
    {
        public AudioClip[] clips;
        [Range(0, 1)]
        public float volume;
        [Range(0, 1)]
        public float pitchVariation;
        public float minInterval;
        [HideInInspector]
        public float lastPlayed;
    }

    public Audio roadBuilt;
    public Audio buildingPlaced;
    public Audio demolished;
    public Audio uiClick;
    public Audio denied;
    private AudioSource[] _sources=new AudioSource[8];
    private int _next;
    

    private void Awake()
    {
        for (int i = 0; i < _sources.Length; i++)
        {
            GameObject GO=new GameObject("CityAudio");
            AudioSource AS=GO.AddComponent<AudioSource>();
            AS.playOnAwake=false;
            _sources[i] = AS;
        }

        Instance = this;
        
    }

    public static void RoadBuilt(Vector3 pos)
    {
        Play(Instance.roadBuilt, pos);
    }
    public static void BuildingPlaced(Vector3 pos)
    {
        Play(Instance.buildingPlaced, pos);
    }
    public static void Demolished(Vector3 pos)
    {
        Play(Instance.demolished, pos);
    }
    public static void Click()
    {
        if (Instance==null) return;
        Play(Instance.uiClick,Vector3.zero);
    }
    public static void Denied()
    {
        Play(Instance.denied,Vector3.zero);
    }
    
    private static void Play(Audio sound, Vector3 position)
    {
        if (Instance == null || sound == null) return;
        if (sound.clips == null || sound.clips.Length==0) return;
        if (Time.unscaledTime - sound.lastPlayed < sound.minInterval) return;
        sound.lastPlayed = Time.unscaledTime;
        AudioClip clip = sound.clips[Random.Range(0, sound.clips.Length)];

        AudioSource source = Instance.NextSource();
        source.clip = clip;
        source.transform.position = position;
        source.volume = sound.volume;
        source.pitch = 1f+Random.Range(-sound.pitchVariation, sound.pitchVariation);
        source.Play();
    }
    AudioSource NextSource()
    {
        var source = _sources[_next];
        _next = (_next + 1) % _sources.Length;
        return source;
    }
}
