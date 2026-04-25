using System;
using UnityEngine;

namespace Quests.PFuckingRQuest
{
    
    [RequireComponent(typeof(Pickup))]
    [RequireComponent(typeof(Collider))]
    public class FindGlasses : QuestStep
    {
        private Pickup _pickup;
        private Collider _collider;
        [SerializeField] private GameObject promptCanvas;
        
        private bool _glassesFound;

        private void Start()
        {
            _pickup = GetComponent<Pickup>();
            _collider = GetComponent<Collider>();
        }

        private void OnEnable()
        {
            GameManager.Instance.miscEvents.onItemPickedUp += OnPickedUpItem;
            GameManager.Instance.questEvents.onStartQuest += OnStartQuest;
        }

        private void OnStartQuest(string id)
        {
            if (id == "HelpFindGlasses")
            {
                _pickup.enabled = true;
                _collider.enabled = true;
                promptCanvas.SetActive(true);
            }
        }

        private void OnDisable()
        {
            GameManager.Instance.miscEvents.onItemPickedUp -= OnPickedUpItem;
            GameManager.Instance.questEvents.onStartQuest -= OnStartQuest;
        }

        private void OnPickedUpItem(string item)
        {
            if (item == "YurisSunGlasses")
            {
                _glassesFound = true;
                FinishQuestStep();
            }
            UpdateState();
        }
        

        private void UpdateState()
        {
            var status = _glassesFound ? "Found sunglasses" : "Still not found";
            ChangeState(_glassesFound.ToString(), status);
        }
        
        protected override void SetQuestStepState(string state)
        {
            Boolean.TryParse(state, out _glassesFound);
            UpdateState();
        }
    }
}