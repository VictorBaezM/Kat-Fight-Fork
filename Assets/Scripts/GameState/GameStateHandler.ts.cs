using System.Collections.Generic;
using UnityEngine;

namespace GameState
{
    [CreateAssetMenu(fileName = "GameState", menuName = "ScriptableObjects/GameState", order = 0)]
    public class GameStateHandler : ScriptableObject
    {
        public int ReturnSceneIndex { get; set; } = 0;
    }
}