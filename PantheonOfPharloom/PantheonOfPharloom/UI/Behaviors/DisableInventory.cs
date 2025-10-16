using TMProOld;
using UnityEngine;

namespace PantheonOfPharloom
{
    class DisableInventory : MonoBehaviour
    {
        private GameObject _msg;
        private TextMeshPro _displayText;

        private PlayMakerFSM _inventoryProxy;
        void Awake()
        {
            _msg = transform.Find("Disabled Overlay").gameObject;
            _displayText = _msg.transform.Find("Text").GetComponent<TextMeshPro>();
            _inventoryProxy = gameObject.LocateMyFSM("Inventory Proxy");
        }
        void OnEnable()
        {
            if (!BossRushController.Instance.AllowUI)
            {
                _msg.SetActive(true);
                //_displayText.text = "Cannot use this menu during an active boss rush.";
                _inventoryProxy.enabled = false;
            }
        }

        void OnDisable()
        {
            _inventoryProxy.enabled = true;
            _msg.SetActive(false);
        }
    }
}