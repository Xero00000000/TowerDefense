using UnityEngine;

public class FloatEventListener : EventListener
{
    [SerializeField] private CustomFloatEvent _response;

    public void OnEventRaised(Component sender, float number)
    {
        _response.Invoke(sender, number);
    }
}
