using System.Collections.Generic;
using UnityEngine;

public class Observable : MonoBehaviour
{
    private readonly List<IObserver> m_observers = new List<IObserver>();

    protected void RegisterObserver(IObserver observer)
    {
        m_observers.Add(observer);
    }

    protected void UnregisterObserver(IObserver observer)
    {
        m_observers.Remove(observer);
    }

    protected void NotifyObservers(NotificationType notification)
    {
        m_observers.ForEach(
            (observer) =>
            {
                observer.UpdateOnNotify(notification);
            }
        );
    }
}
