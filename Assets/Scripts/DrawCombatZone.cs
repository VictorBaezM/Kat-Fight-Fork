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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        line = GetComponent<LineRenderer>();
        
        // Base settings in case we want more circles in the future.
        line.useWorldSpace = true;        
        line.loop = true;
        
        hideZone();
    }

    public void drawZone(Vector3 centerPosition)
    {
        line.enabled = true;

        line.positionCount = steps;

        for (int i = 0; i < steps; i++)
        {
            float circumfrence = (float)i / steps;
            float angle = circumfrence * 2f * Mathf.PI;

            float x = Mathf.Sin(angle) * radius;
            float z = Mathf.Cos(angle) * radius;

            line.SetPosition(i, new Vector3(centerPosition.x + x, centerPosition.y + 0.1f, centerPosition.z + z));
        }
    }

    public void hideZone()
    {
        line.enabled = false;
    }
}
