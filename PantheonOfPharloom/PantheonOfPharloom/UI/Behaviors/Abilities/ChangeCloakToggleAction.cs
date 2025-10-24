using System;
using System.Collections;
using HarmonyLib;
using MonoMod.RuntimeDetour;
using TMProOld;
using UnityEngine;


namespace PantheonOfPharloom
{
    using CloakState = (bool HasFloat, bool HasDoubleJump);
    class ChangeCloakToggleAction : ToggleAction
    {
        private readonly CloakState[] _state =
        [
            (false, false),
            (true, false),
            (true, true)
        ];

        private InventoryItemCollectable _inventoryItemCollectable;

        private SpriteRenderer _sprite;

        private CloakState CurrentState => (PlayerData.instance.hasBrolly, PlayerData.instance.hasDoubleJump);

        private bool IsDisabled => CurrentState == (false, false);

        void AssignNewState(CloakState state)
        {
            PlayerData.instance.hasBrolly = state.HasFloat;
            PlayerData.instance.hasDoubleJump = state.HasDoubleJump;
        }
        public override IEnumerator Toggle()
        {
            var prev_state = Array.IndexOf(_state, CurrentState);
            var new_state = _state[(prev_state + 1) % _state.Length];
            PopLogger.Log($"{prev_state} -> {new_state}");
            AssignNewState(new_state);
            float duration = 0.1f;
            AnimationUtil.Shake(gameObject, duration, new Vector3(0.3f, 0, 0));
            yield return new WaitForSecondsRealtime(duration);
            _sprite.material.color = IsDisabled ? Colors.Disable : Color.white;
            _inventoryItemCollectable.UpdateItemDisplay();
        }

        void Start()
        {
            _sprite = transform.Find("Group/Parent/Icon").GetComponent<SpriteRenderer>();
            _sprite.material.color = IsDisabled ? Colors.Disable : Color.white;

            _inventoryItemCollectable = gameObject.GetComponent<InventoryItemCollectable>();
        }
    }
}