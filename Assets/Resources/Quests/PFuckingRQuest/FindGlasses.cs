using System;

namespace Quests.PFuckingRQuest
{
    public class FindGlasses : QuestStep
    {
        private bool _glassesFound;

        private void OnEnable()
        {
            GameManager.Instance.miscEvents.onItemPickedUp += OnPickedUpItem;
        }

        private void OnDisable()
        {
            GameManager.Instance.miscEvents.onItemPickedUp -= OnPickedUpItem;
        }

        private void OnPickedUpItem(string item)
        {
            if (item == "YurissunGlasses")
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