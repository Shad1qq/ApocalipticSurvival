public class StatisticFieldChanged
{
    public readonly StatisticKey Key;
    public readonly float Value;
    public StatisticFieldChanged(StatisticKey key, float value)
    {
        Key = key;
        Value = value;
    }
}