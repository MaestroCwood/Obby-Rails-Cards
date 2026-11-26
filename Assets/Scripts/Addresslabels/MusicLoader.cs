using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

[System.Serializable]
public class AssetReferenceAudioClip : AssetReferenceT<AudioClip>
{
    public AssetReferenceAudioClip(string guid) : base(guid)
    {
    }
}

public class MusicLoader : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;

    [Header("Music List")]
    [SerializeField] private AssetReferenceAudioClip[] assetsMusicBg;

    private int currentTrackIndex = -1;

    private void Start()
    {
        if (assetsMusicBg.Length == 0)
        {
            Debug.LogWarning("Music list is empty!");
            return;
        }

        // случайный первый трек
        currentTrackIndex = Random.Range(0, assetsMusicBg.Length);

        LoadAndPlayTrack(currentTrackIndex);
    }

    private void Update()
    {
        // когда музыка закончилась
        if (!musicSource.isPlaying && musicSource.clip != null)
        {
            PlayNextTrack();
        }
    }

    private void PlayNextTrack()
    {
        currentTrackIndex++;

        // по кругу
        if (currentTrackIndex >= assetsMusicBg.Length)
        {
            currentTrackIndex = 0;
        }

        LoadAndPlayTrack(currentTrackIndex);
    }

    private void LoadAndPlayTrack(int index)
    {
        assetsMusicBg[index]
            .LoadAssetAsync()
            .Completed += OnTrackLoaded;
    }

    private void OnTrackLoaded(AsyncOperationHandle<AudioClip> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded &&
            handle.Result != null)
        {
            musicSource.clip = handle.Result;
            musicSource.Play();

            Debug.Log("Now playing: " + handle.Result.name);
        }
        else
        {
            Debug.LogError("Failed load music!");
        }
    }
}