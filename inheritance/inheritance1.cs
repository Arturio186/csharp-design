using System;

namespace Inheritance.DataStructure
{
    public class Category : IComparable
    {
        public readonly string productName;
        public readonly MessageType type;
        public readonly MessageTopic topic;

        public Category(string name, MessageType type, MessageTopic topic)
        {
            this.productName = name == null ? "" : name;
            this.type = type;
            this.topic = topic;
        }

        public int CompareTo(object obj)
        {
            int result = -1; 

            if (obj is Category)
            {
                Category target = (Category)obj;

                result = productName.CompareTo(target.productName);

                if (result == 0)
                    result = type.CompareTo(target.type);

                if (result == 0)
                    result = topic.CompareTo(target.topic);
            }

            return result;
        }

        public override bool Equals(object obj)
        {
            return this.CompareTo(obj) == 0;
        }

        public override int GetHashCode()
        {
            int hash = 0;

            foreach (char letter in productName.ToCharArray())
            {
                hash += (int)letter;
            }

            hash += (int)topic * 13;
            hash += (int)type * 31;

            return hash;
        }

        public override string ToString()
        {
            return string.Format("{0}.{1}.{2}", productName, type, topic);
        }

        public static bool operator >=(Category first, Category second)
        {
            return first.CompareTo(second) >= 0;
        }

        public static bool operator <=(Category first, Category second)
        {
            return first.CompareTo(second) <= 0;
        }

        public static bool operator >(Category first, Category second)
        {
            return first.CompareTo(second) > 0;
        }

        public static bool operator <(Category first, Category second)
        {
            return first.CompareTo(second) < 0;
        }
    }
}
