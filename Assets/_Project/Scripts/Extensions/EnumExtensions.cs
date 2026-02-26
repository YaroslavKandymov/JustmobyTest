using System;

namespace Project.Extensions
{
    public static class EnumExtensions
    {
        public static T GetRandomValue<T>() where T : Enum
        {
            Array values = Enum.GetValues(typeof(T));
    
            if (values.Length <= 1)
            {
                throw new InvalidOperationException("Enum должен содержать более одного значения.");
            }

            Random random = new Random();
            int randomIndex = random.Next(1, values.Length);
    
            return (T)values.GetValue(randomIndex);
        }
    }
}