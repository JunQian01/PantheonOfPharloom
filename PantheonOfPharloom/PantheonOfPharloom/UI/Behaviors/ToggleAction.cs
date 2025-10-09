using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PantheonOfPharloom
{
    abstract class ToggleAction : MonoBehaviour
    {
        public virtual bool CloseUI { get; set; } = false;
        public abstract IEnumerator Toggle();
    }
} 