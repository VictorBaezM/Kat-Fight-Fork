using System;
using Dances;
using Player;
using UnityEngine;

namespace UI
{
    public class EquipDanceList : MonoBehaviour
    {
        [SerializeField] private DanceLibrary danceLibrary;
        [SerializeField] private GameObject selectDancePrefab;
        [SerializeField] private Transform contentView;
        [SerializeField] private PlayerController player;
    
        private void Awake()
        { 
            foreach (var dance in danceLibrary.Dances)
            {
                var selectDance = Instantiate(selectDancePrefab, contentView);
                selectDance.GetComponent<DanceSelect>().Setup(dance,player);
            }
        }
    }
}
