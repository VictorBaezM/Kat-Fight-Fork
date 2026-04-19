// REFERENCED: 
// - https://docs.unity3d.com/ScriptReference/LineRenderer.html
// - https://www.youtube.com/watch?v=DdAfwHYNFOE

using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class DrawCombatZone : MonoBehaviour
{
    public int steps = 50;
    public float radius = 10f;

    private LineRenderer line;

    public Vector3 center;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        line = GetComponent<LineRenderer>();

        // Base settings in case we want more circles in the future.
        line.useWorldSpace = true;
        line.loop = true;

        hideZone();
    }

    public void DrawZone(Vector3 centerPosition)
    {
        center = centerPosition;
        line.enabled = true;

        line.positionCount = steps;

        for (var i = 0; i < steps; i++)
        {
            var circumfrence = (float)i / steps;
            var angle = circumfrence * 2f * Mathf.PI;

            var x = Mathf.Sin(angle) * radius;
            var z = Mathf.Cos(angle) * radius;

            line.SetPosition(i, new Vector3(centerPosition.x + x, centerPosition.y + 0.1f, centerPosition.z + z));
        }
    }

    public void hideZone()
    {
        line.enabled = false;
    }
}