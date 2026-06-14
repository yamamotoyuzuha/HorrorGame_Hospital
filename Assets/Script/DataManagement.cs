using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu]
public class DataManagement : ScriptableObject
{
    [System.Serializable]
    public class ItemObj
    {
        [SerializeField] string name;
        [SerializeField] string explanation;
        [SerializeField] string hint;
        [SerializeField] GameObject prefab;
        [SerializeField] int id;

        [SerializeField] bool isCombine; //組み合わせ可能か
        [SerializeField] List<int> combineItemID; //組み合わせ可能なアイテムのID
        [SerializeField] int createID; //組み合わせた後の新しいアイテムのID

        [SerializeField] bool isPickUpItemHand; //アイテムが取得済みかどうか

        [SerializeField] bool isItemCamera; //入手時にカメラに移すか

        public string Name { get => name; }
        public string Explanation { get => explanation; }
        public string Hint { get => hint; }

        public GameObject Prefab { get => prefab; }

        public int ID { get => id; }

        public bool IsCombine { get => isCombine; }
        public List<int> CombinableItemIDs { get => combineItemID; }
        public int CreateID { get => createID; }

        public bool IsPickUpItem { get => isPickUpItemHand; set => isPickUpItemHand = value; }

        public bool IsItemCamera { get => isItemCamera; set => isItemCamera = value; }
    }

    [SerializeField] ItemObj[] items;

    public ItemObj[] Item => items;
}
