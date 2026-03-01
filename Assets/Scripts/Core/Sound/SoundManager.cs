using System.Collections.Generic;
using UnityEngine;

namespace Core.Sound
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundManager : MonoBehaviour
    {
       [SerializeField] private SoundSettings settings;
        
       private AudioSource _audioSource;
       private Dictionary<SoundType, AudioClip> _sounds;

       void Awake()
       {
           _audioSource = GetComponent<AudioSource>();
           _sounds = new Dictionary<SoundType, AudioClip>();

           foreach (var sound in settings.sounds)
           {
               _sounds.Add(sound.type, sound.clip);
           }
       }
       
       public void PlaySound(SoundType soundType)
       {
           AudioClip clip = _sounds[soundType];
           _audioSource.PlayOneShot(clip);
       }
    }
}   