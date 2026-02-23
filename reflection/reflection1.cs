using System;
using System.Linq;
using System.Reflection;

namespace Reflection.Randomness
{
    public class Generator<T>
        where T : new()
    {
        private static readonly PropertyInfo[] targetProperties;
        private static readonly FromDistributionAttribute[] attributes;
        private static readonly ConstructorInfo[] distributionConstructors;

        static Generator()
        {
            targetProperties = typeof(T)
                .GetProperties()
                .Where(property => Attribute.IsDefined(property, typeof(FromDistributionAttribute)))
                .ToArray();

            attributes = targetProperties
                .Select(property => property.GetCustomAttribute<FromDistributionAttribute>())
                .ToArray();

            distributionConstructors = targetProperties
                .Select(property => GetDistributionTypeConstructor(
                    property.GetCustomAttribute<FromDistributionAttribute>()))
                .ToArray();
        }

        private static ConstructorInfo GetDistributionTypeConstructor(FromDistributionAttribute attribute)
        {
            if (!typeof(IContinuousDistribution).IsAssignableFrom(attribute.DistributionType))
            {
                throw new ArgumentException(
                    $"{attribute.DistributionType.Name} does not implement the IContinuousDistribution");
            }

            ConstructorInfo distributionConstructor = attribute.DistributionType.GetConstructor(
                Array.ConvertAll(attribute.Parameters, parameter => typeof(double)));

            if (distributionConstructor == null)
            {
                throw new ArgumentException(
                    $"{attribute.DistributionType.Name} does not have the necessary constructor");
            }

            return distributionConstructor;
        }

        public T Generate(Random rand)
        {
            T result = new T();

            for (int i = 0; i < distributionConstructors.Length; i++)
            {
                ConstructorInfo distributionConstructor = distributionConstructors[i];

                IContinuousDistribution distributionInstance = GetDistibutionInstance(attributes[i].Parameters,
                    distributionConstructor);

                targetProperties[i].SetValue(result, distributionInstance.Generate(rand));
            }

            return result;
        }

        private IContinuousDistribution GetDistibutionInstance(double[] parameters, ConstructorInfo constuctor)
        {
            object[] objectParams = Array.ConvertAll(parameters, param => (object)param);

            return (IContinuousDistribution)constuctor.Invoke(objectParams);
        }
    }

    public class FromDistributionAttribute : Attribute
    {
        public double[] Parameters { get; }
        public Type DistributionType { get; }

        public FromDistributionAttribute(Type distributionType, params double[] parameters)
        {
            DistributionType = distributionType;
            Parameters = parameters;
        }
    }
}