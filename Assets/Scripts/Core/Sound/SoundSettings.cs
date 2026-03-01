using System;
using UnityEngine;

namespace Core.Sound
{
    [CreateAssetMenu(fileName = "SoundSettings", menuName = "Scriptable Objects/SoundSettings")]
    public class SoundSettings : ScriptableObject
    {
        [Serializable]
        public class SoundEntry
        {
            public SoundType type;
            public AudioClip clip;
        }
        
        public SoundEntry[] sounds;
    }
}
