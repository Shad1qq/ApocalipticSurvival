using UnityEngine;
using System;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> _subscribers = new Dictionary<Type, Delegate>();
    public static void Subscribe<T>(Action<T> action) where T : class
    {
        Type actionType = typeof(T);

        if(_subscribers.TryGetValue(actionType, out Delegate existDelegate)) 
        {
            _subscribers[actionType] = Delegate.Combine(existDelegate, action);
        }
        else _subscribers[actionType] = action;
    }

    public static void Unsubscribe<T>(Action<T> action) where T : class
    {
        Type actionType = typeof(T);

        if(_subscribers.TryGetValue(actionType, out Delegate existDelegate))
        {
            Delegate newDelegate = Delegate.Remove(existDelegate, action);
            if(newDelegate == null) _subscribers.Remove(actionType);
            else _subscribers[actionType] = newDelegate;
        }
    }

    public static void Publish<T>(T eventData) where T: class
    {
        Type actionType = typeof(T);

        if(_subscribers.TryGetValue(actionType, out Delegate existDelegate))
        {
            (existDelegate as Action<T>)?.Invoke(eventData);
        }
    }
}   
