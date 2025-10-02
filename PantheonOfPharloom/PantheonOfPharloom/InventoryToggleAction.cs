namespace PantheonOfPharloom.Actions
{
    using HutongGames.PlayMaker;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using UnityEngine;

    public class InventoryToggleAction : FsmStateAction
    {
        public enum MoveDirection
        {
            Left,
            Right
        }

        private readonly InventoryUIController _controller;
        private readonly MoveDirection _direction;

        public InventoryToggleAction(InventoryUIController controller, MoveDirection direction)
        {
            _controller = controller;
            _direction = direction;
        }

        public override void OnEnter()
        {
            if (_direction == MoveDirection.Left)
            {
                _controller.Previous();
            }
            else
            {
                _controller.Next();
            }

            Finish();
        }
    }
}