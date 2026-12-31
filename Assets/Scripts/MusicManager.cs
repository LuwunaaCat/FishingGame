using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class MusicManager : MonoBehaviour
{
    public enum State { MENU, EXPLORING, ADVENTURE }
    public enum Weather { SUNNY, RAINY }
    public enum Location { GRASS, BEACH, MOUNTAIN, LAKE }

    static public MusicManager Instance;

    [SerializeField] EventReference menu;
    [SerializeField] EventReference[] exploring;
    [SerializeField] EventReference[] adventure;

    EventInstance music;
    State _state = State.MENU;
    float nextPlay = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (music.isValid())
        {
            music.getPlaybackState(out PLAYBACK_STATE state);
            if (state == PLAYBACK_STATE.STOPPED)
            {
                music.release();
                music = default;
                nextPlay = Time.time + Random.Range(15, 45);
            }
            if (Time.time >= nextPlay && state != PLAYBACK_STATE.STOPPED)
            {
                nextPlay = Time.time + 10f;
            }
        }
        if (Time.time >= nextPlay)
            PlayRandSong();
    }

    // repeats are possible here, may change later
    public void PlayRandSong()
    {
        if (_state == State.MENU)
        {
            music = RuntimeManager.CreateInstance(menu);
        }
        else
        {
            EventReference[] list = _state == State.ADVENTURE ? adventure : exploring;
            int index = Random.Range(0, list.Length);
            if (list[index].IsNull)
            {
                // try again in 10 seconds
                nextPlay = Time.time + 10f;
                return;
            }
            music = RuntimeManager.CreateInstance(list[index]);
        }
        music.start();
    }

    // switching scenes/states means stopping the song immediately
    public void SetState(State state)
    {
        if (state == _state) return;
        _state = state;
        StopSong(true);
        nextPlay = Time.time + 1f;
    }

    // sets global "Weather" variable
    public void SetWeather(Weather weather) => RuntimeManager.StudioSystem.setParameterByName("Weather", (int)weather);

    // sets global "Location" variable
    public void SetLocation(Location location) => RuntimeManager.StudioSystem.setParameterByName("Location", (int)location);

    public void StopSong(bool allowFadeout = true)
    {
        if (!music.isValid()) return;

        music.stop(allowFadeout ? STOP_MODE.ALLOWFADEOUT : STOP_MODE.IMMEDIATE);
        music.release();
        music = default;
    }

    void OnDestroy()
    {
        StopSong(false);
    }
}