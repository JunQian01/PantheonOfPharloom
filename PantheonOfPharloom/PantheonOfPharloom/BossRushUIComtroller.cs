using UnityEngine;

namespace PantheonOfPharloom
{
    public class BossRushUIController : MonoBehaviour
    {
        public PlayMakerFSM InventoryProxyFSM;

        private InventoryCursor Cursor;

        private GameObject Needle;

        private GameObject NeedleShift;
        void Awake()
        {
            if (Needle == null)
            {
                Needle = transform.Find("Inv_Items/Needle").gameObject;
                NeedleShift = transform.Find("Inv_Items/Needle Shift").gameObject;
            }
            if (Cursor == null)
            {
                var cursor_go = transform.Find("Cursor").gameObject;
                cursor_go.SetActive(true);
                Cursor = cursor_go.GetComponent<InventoryCursor>();
            }
            if (InventoryProxyFSM == null)
            {
                InventoryProxyFSM = gameObject.LocateMyFSM("Inventory Proxy");
                PantheonOfPharloom.PatchInventoryProxy(transform.parent.gameObject.GetComponent<InventoryUIController>(), InventoryProxyFSM);

            }

        }

        void OnEnable()
        {
            Cursor?.ResetClampedPos();
        }
    }
    
}