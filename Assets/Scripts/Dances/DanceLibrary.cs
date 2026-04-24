using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Dances
{
    [CreateAssetMenu(fileName = "DanceLibrary", menuName = "Kat Fight/Dance Library", order = 0)]
    public class DanceLibrary : ScriptableObject
    {
        public List<Dance> dances = new();
        private readonly Dictionary<Dance.DanceLevel, string> _equippedDances = new();
        private int _playerLevel;

        public event Action Changed;

        private bool Initialized => _equippedDances.Count != 0;


        private void Initialize()
        {
            if (!Initialized)
            {
                foreach (Dance.DanceLevel slot in Enum.GetValues(typeof(Dance.DanceLevel)))
                {
                    var first = dances.Find(d => d.level == slot && d.unlockByDefault);
                    if (first != null) _equippedDances[slot] = first.id;
                }
            };
            Changed?.Invoke();
        }

        private void SetPlayerLevel(int level)
        {
            _playerLevel = level;
        }

        private void OnEnable()
        {
            Initialize();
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
            return _equippedDances.TryGetValue(slot, out var id) ? dances.Find(d => d.id == id) : null;
        }

        public void Equip(Dance d)
        {
            if (d == null || !d.IsUnlockedAt(_playerLevel)) return;
            _equippedDances[d.level] = d.id;
            Changed?.Invoke();
        }

        public void Unequip(Dance.DanceLevel slot)
        {
            if (_equippedDances.Remove(slot)) Changed?.Invoke();
            var first = dances.Find(d => d.level == slot && d.unlockByDefault);
            if (first != null) _equippedDances[slot] = first.id;
        }

        public bool IsUnlocked(Dance dance)
        {
            return dance.unlockByDefault || dance.unlockedAtLevel <= _playerLevel;
        }
    }
}