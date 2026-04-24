// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=2

using System;

public class MiscEvents
{
    public event Action onCatnipCollected;
    public void CatnipCollected() 
    {
        if (onCatnipCollected != null) 
        {
            onCatnipCollected();
        }
    }

    public event Action<string> onItemPickedUp;

    public void PickedUpItem(string name)
    {
        onItemPickedUp?.Invoke(name);
    }
}
