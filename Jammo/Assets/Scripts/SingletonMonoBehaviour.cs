using System;
using UnityEngine;

public class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
  private static T _instance;

  public static T Instance
  {
    get
    {
      if (_instance == null)
      {
        throw new NullReferenceException();
      }

      return _instance;
    }
  }

  public virtual void Awake()
  {
    if (_instance == null)
    {
      _instance = this as T;
    }
    else
    {
      throw new Exception("Duplicate singleton instance");
    }
  }

  protected virtual void OnDestroy()
  {
    if (_instance != null && _instance.GetInstanceID() == GetInstanceID())
    {
      _instance = null;
    }
  }
}
