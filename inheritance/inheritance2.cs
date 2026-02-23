using System;

namespace Inheritance.MapObjects
{
    interface IEnemy
    { 
        Army Army { get; set; }
    }

    interface IHavable
    {
        int Owner { get; set; }
        void SetOwner(Player player);
    }

    interface IConsumable
    {
        Treasure Treasure { get; set; }
    }

    public class Mine : IEnemy, IHavable, IConsumable
    {
        public int Owner { get; set; }
        public Army Army { get; set; }
        public Treasure Treasure { get; set; }

        public void SetOwner(Player player)
        {
            Owner = player.Id;
        }
    }

    public class Creeps : IEnemy, IConsumable
    {
        public Army Army { get; set; }
        public Treasure Treasure { get; set; }
    }

    public class Wolves : IEnemy
    {
        public Army Army { get; set; }
    }

    public class Dwelling : IHavable
    {
        public int Owner { get; set; }

        public void SetOwner(Player player)
        {
            Owner = player.Id;
        }
    }

    public class ResourcePile : IConsumable
    {
        public Treasure Treasure { get; set; }
    }

    public static class Interaction
    {
        public static void Make(Player player, object mapObject)
        {
            if (mapObject is IEnemy enemy)
            {
                if (!player.CanBeat(enemy.Army))
                {
                    player.Die();
                    return;
                }
            }

            if (mapObject is IConsumable consumableObj)
            {
                player.Consume(consumableObj.Treasure);
            }

            if (mapObject is IHavable havableObj)
            {
                havableObj.SetOwner(player);
            }
        }
    }
}
