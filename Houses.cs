using System;

namespace HouseFactoryLib
{
    public class StoneHouse : IHouse
    {
        public string Address { get; private set; }
        public StoneHouse(string address) => Address = address;
        public string Describe()
            => $"StoneHouse at {Address}. Materials: stone, concrete, reinforced foundation.";
    }

    public class WoodenHouse : IHouse
    {
        public string Address { get; private set; }
        public WoodenHouse(string address) => Address = address;
        public string Describe()
            => $"WoodenHouse at {Address}. Materials: timber, wooden beams, eco-insulation.";
    }

    // Додатковий приклад: цегляний
    public class BrickHouse : IHouse
    {
        public string Address { get; private set; }
        public BrickHouse(string address) => Address = address;
        public string Describe()
            => $"BrickHouse at {Address}. Materials: bricks, cement, thermal insulation.";
    }
}
