#if ODIN_INSPECTOR
using Sirenix.OdinInspector; // THÊM DÒNG NÀY
#endif
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Custom serializable dictionary for Unity, allowing serialization of key-value pairs.
/// Optimized for performance with O(1) add/remove operations and Odin Inspector support.
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TValue"></typeparam>
[Serializable]
public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver
{
#if ODIN_INSPECTOR
    [TableList(ShowIndexLabels = false, AlwaysExpanded = true)]
#endif
    [SerializeField]
    private List<Dict> _serializableList = new(); public List<Dict> SerializableList => _serializableList;

    // Dữ liệu runtime không thay đổi
    private Dictionary<TKey, int> _runtimeDict = new();

    [Serializable]
    public struct Dict
    {
        public TKey Key;
        public TValue Value;
    }

    #region ISerializationCallbackReceiver Implementation
    public void OnBeforeSerialize() { }

    public void OnAfterDeserialize()
    {
        _runtimeDict.Clear();
        for (int i = 0; i < _serializableList.Count; i++)
        {
            _runtimeDict[_serializableList[i].Key] = i;
        }
    }
    #endregion

    // Phần còn lại của code được giữ nguyên...
    #region Dictionary-like API
    public TValue this[TKey key]
    {
        get
        {
            if (_runtimeDict.TryGetValue(key, out int index))
            {
                return _serializableList[index].Value;
            }
            throw new KeyNotFoundException($"SerializeDictionary - Key '{key}' not found.");
        }
        set
        {
            if (_runtimeDict.TryGetValue(key, out int index))
            {
                var dict = _serializableList[index];
                dict.Value = value;
                _serializableList[index] = dict;
            }
            else
            {
                Add(key, value);
            }
        }
    }

    public void Add(TKey key, TValue value)
    {
        if (_runtimeDict.ContainsKey(key))
        {
            throw new ArgumentException($"SerializeDictionary - Key '{key}' already exists.");
        }

        _serializableList.Add(new() { Key = key, Value = value });
        _runtimeDict.Add(key, _serializableList.Count - 1);
    }

    public bool Remove(TKey key)
    {
        if (!_runtimeDict.TryGetValue(key, out int indexToRemove))
        {
            return false;
        }

        _runtimeDict.Remove(key);
        int lastIndex = _serializableList.Count - 1;

        if (indexToRemove < lastIndex)
        {
            var lastElement = _serializableList[lastIndex];
            _serializableList[indexToRemove] = lastElement;
            _runtimeDict[lastElement.Key] = indexToRemove;
        }

        _serializableList.RemoveAt(lastIndex);
        return true;
    }

    public bool ContainsKey(TKey key)
    {
        return _runtimeDict.ContainsKey(key);
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        if (_runtimeDict.TryGetValue(key, out int index))
        {
            value = _serializableList[index].Value;
            return true;
        }
        value = default;
        return false;
    }

    public bool TryGetKeyByValue(TValue value, out TKey key)
    {
        var comparer = EqualityComparer<TValue>.Default;
        foreach (var element in _serializableList)
        {
            if (comparer.Equals(element.Value, value))
            {
                key = element.Key;
                return true;
            }
        }
        key = default;
        return false;
    }

    public void Clear()
    {
        _runtimeDict.Clear();
        _serializableList.Clear();
    }

    public int Count => _serializableList.Count;
    #endregion
}

