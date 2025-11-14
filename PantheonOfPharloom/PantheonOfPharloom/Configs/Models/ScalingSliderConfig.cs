namespace PantheonOfPharloom
{
    /// <summary>
    /// Configuration for the health scaling slider UI
    /// </summary>
    public class ScalingSliderConfig
    {
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
        public float DefaultValue { get; set; }

        public ScalingSliderConfig(float minValue = 0.1f, float maxValue = 5f, float defaultValue = 0.5f)
        {
            MinValue = minValue;
            MaxValue = maxValue;
            DefaultValue = defaultValue;
        }
    }
}
