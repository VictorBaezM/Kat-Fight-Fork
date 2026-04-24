using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Dances
{
    [CreateAssetMenu(fileName = "DanceLibrary", menuName = "Kat Fight/Dance Library", order = 0)]
    public class DanceLibrary : ScriptableObject
    {
        public List<Dance> Dances = new();
        private readonly Dictionary<Dance.DanceLevel, string> _equipdDances = new();
        
        public int PlayerLevel { get; private set; }
        public event Action Changed;

        public void Initialize(int playerLevel)
        {
            PlayerLevel = playerLevel;
            _equipdDances.Clear();

            foreach (Dance.DanceLevel slot in Enum.GetValues(typeof(Dance.DanceLevel)))
            {
                var first = Dances.Find(d => d.level == slot && d.unlockByDefault);
                if (first != null) _equipdDances[slot] = first.id;
            }
            Changed?.Invoke();
        }

        public void SetPlayerLevel(int level)
        {
            PlayerLevel = level;
        }

        private void OnEnable()
        {
            if (GameManager.Instance)
            {
                GameManager.Instance.playerEvents.onPlayerLevelChange += SetPlayerLevel;
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance)
            {
                GameManager.Instance.playerEvents.onPlayerLevelChange -= SetPlayerLevel;
            }
        }

        public Dance GetEquipped(Dance.DanceLevel slot)
        {
            if (_equipdDances.TryGetValue(slot, out var id))
            {
                return Dances.Find(d => d.id == id);
            }

            return null;
        }

        public void Equip(Dance d)
        {
            if (d == null || !d.IsUnlockedAt(PlayerLevel)) return;
            _equipdDances[d.level] = d.id;
            Changed?.Invoke();
        }

        // public void Unequip(Dance.DanceLevel slot)
        // {
        //     if (_equipdDances.Remove(slot)) Changed?.Invoke();
        //     var first = Dances.Find(d => d.level == slot && d.unlockByDefault);
        //     if (first != null) _equipdDances[slot] = first.id;
        // }
    }
}