using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager instance;
    public List<Pool> poolList = new ();
    private Dictionary<string,Queue<GameObject>> poolDisctionary = new ();
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        //DontDestroyOnLoad(gameObject);
    }
    public void Initialize()
    {
        foreach(Pool pool in poolList)
        {
            Queue<GameObject> queue = new();
            for(int i = 0; i < pool.count; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                obj.transform.SetParent(transform);
                obj.transform.SetPositionAndRotation(transform.position,transform.rotation);
                obj.AddComponent<ObjectPoolID>().poolID = pool.tag;
                queue.Enqueue(obj);
            }
            poolDisctionary.Add(pool.tag,queue);
        }
    }
    public GameObject GetPrefab(string _tag)
    {
        if(!poolDisctionary.ContainsKey(_tag)) {
            Debug.Log($"Invalid Tag, No Gameobject in Tag {_tag} "); 
            return null;
        }
        Queue<GameObject> queue = poolDisctionary[_tag];
        if(queue.Count < 1){
            Debug.Log($"Tag: {_tag} Objects are already in use");
            return null;
        }
        GameObject obj = queue.Dequeue();
        obj.SetActive(true);
        return obj;
    }
    public void ReturnPrefab(GameObject _obj)
    {
        if(!_obj.TryGetComponent<ObjectPoolID>(out _)){ return;}
        string _tag = _obj.GetComponent<ObjectPoolID>().poolID;
        if(!poolDisctionary.ContainsKey(_tag)) {
            Debug.Log($"Invalid Tag, No Gameobject in Tag {_tag} "); 
            return;
        }
        _obj.transform.SetParent(transform);
        _obj.transform.position = transform.position;
        _obj.SetActive(false);
        poolDisctionary[_tag].Enqueue(_obj);
    }
}
[System.Serializable]
public class Pool
{
    public GameObject prefab;
    public int count;
    public string tag;
}