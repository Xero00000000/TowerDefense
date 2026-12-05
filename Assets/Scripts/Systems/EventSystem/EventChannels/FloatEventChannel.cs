using UnityEngine;

[CreateAssetMenu(fileName = "FloatEventChannel", menuName = "ScriptableObjects/EventsChannels/FloatEventChannel")]
public class FloatEventChannel : EventChannel
{
    public void Raise(Component sender, float number) //se le suele decir raise, pero siento que "broadcast" seria mas correcto lol
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            if (listeners[i] is FloatEventListener listener)
            {
                listener.OnEventRaised(sender, number);
            }
        }
    }
}
