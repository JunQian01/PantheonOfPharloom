using System;

namespace PantheonOfPharloom.Attributes
{
    public class GroupInfo(string key, int priority = 0) : Attribute
    {
        public string Key { get; init; } = key;

        public int Priority { get; init; } = priority;
    }
}