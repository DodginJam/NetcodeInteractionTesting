using UnityEngine;

public static class Utilities
{
    /// <summary>
    /// Debug a TryGetComponent when no component can be found on the attached monobehaviour.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="mono"></param>
    /// <returns></returns>
    public static T FindComponentDebug<T>(MonoBehaviour mono)
    {
        if (mono.TryGetComponent<T>(out T component))
        {
            return component;
        }
        else
        {
            Debug.LogError($"No component of {typeof(T)} found on {mono.name}");
            return default;
        }
    }
}
