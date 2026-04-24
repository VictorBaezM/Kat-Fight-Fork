using System.Collections.Generic;
using UnityEngine;

namespace GameState
{
    [CreateAssetMenu(fileName = "GameState", menuName = "GameState/State", order = 0)]
    public class GameStateHandler : ScriptableObject
    {
        public int ReturnSceneIndex { get; set; } = 0;
    }
}