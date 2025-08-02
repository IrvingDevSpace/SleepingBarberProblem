using System.ComponentModel;

namespace SleepingBarberProblem.Enums
{
    public enum BarberStateTag
    {
        [Description("理髮中")]
        Cutting,

        [Description("睡覺中")]
        Sleeping
    }
}
