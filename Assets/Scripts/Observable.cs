using System.Collections.Generic;
using UnityEngine;

public class Observable : MonoBehaviour
{
    private readonly List<IObserver> m_observers = new List<IObserver>();

    public void ClearObservers()
    {
        m_observers.Clear();
    }
    public void RegisterObserver(IObserver observer)
    {
        m_observers.Add(observer);
    }

    public void UnregisterObserver(IObserver observer)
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
