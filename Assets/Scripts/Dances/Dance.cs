using UnityEngine;

namespace Dances
{
    [CreateAssetMenu(fileName = "NewDance", menuName = "Kat Fight/Dance", order = 0)]
    public class Dance : ScriptableObject
    {

        public enum DanceLevel
        {
            Good = 1,
            Ok,
            Perfect
        }
        
        [Header("Identity")] 
        public string id;
        public string displayName;
        public DanceLevel level = DanceLevel.Ok;
        public float Duration => clip.length;

        [Header("Preview")]
        public AnimationClip clip;

        [Header("Unlock")] 
        public bool unlockByDefault;
        public int unlockedAtLevel = 0;

        public bool IsUnlockedAt(int playerLevel) => unlockByDefault || playerLevel >= unlockedAtLevel;
    }
}