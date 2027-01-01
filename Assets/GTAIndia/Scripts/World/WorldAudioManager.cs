using UnityEngine;
using UnityEngine.Audio;

namespace GTAIndia.World
{
    /// <summary>Small central audio routing point for ambience and music placeholders.</summary>
    public class WorldAudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource ambience;
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioMixer mixer;
        [SerializeField, Range(0f, 1f)] private float masterVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.65f;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;

        private void Awake() { ApplyVolumes(); }
        public void Configure(AudioSource ambienceSource, AudioSource musicSource)
        {
            ambience = ambienceSource;
            music = musicSource;
            ApplyVolumes();
        }
        public void SetVolumes(float master, float ambient, float musicLevel)
        {
            masterVolume = Mathf.Clamp01(master);
            ambienceVolume = Mathf.Clamp01(ambient);
            musicVolume = Mathf.Clamp01(musicLevel);
            ApplyVolumes();
        }
        public void SetAmbience(AudioClip clip, bool loop = true)
        {
            if (ambience == null) return;
            ambience.clip = clip; ambience.loop = loop;
            if (clip != null) ambience.Play(); else ambience.Stop();
        }
        public void SetMusic(AudioClip clip, bool loop = true)
        {
            if (music == null) return;
            music.clip = clip; music.loop = loop;
            if (clip != null) music.Play(); else music.Stop();
        }
        private void ApplyVolumes()
        {
            if (ambience != null) ambience.volume = masterVolume * ambienceVolume;
            if (music != null) music.volume = masterVolume * musicVolume;
            if (mixer != null) mixer.SetFloat("MasterVolume", masterVolume <= 0.001f ? -80f : 20f * Mathf.Log10(masterVolume));
        }
    }
}