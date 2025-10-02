using UnityEngine;

namespace PantheonOfPharloom
{
    public class BossRushUIController : MonoBehaviour
    {
        public PlayMakerFSM InventoryProxyFSM;
        void Awake()
        {
            if (InventoryProxyFSM == null)
            {
                InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
                PantheonOfPharloom.PatchInventoryProxy(transform.parent.gameObject.GetComponent<InventoryUIController>(), InventoryProxyFSM);
            }
        }
    }
    
}