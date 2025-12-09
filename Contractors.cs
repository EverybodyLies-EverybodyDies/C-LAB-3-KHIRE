namespace HouseFactoryLib
{
    public class StoneContractor : IContractor
    {
        public IHouse BuildHouse(string address)
        {
            return new StoneHouse(address);
        }
    }

    public class WoodenContractor : IContractor
    {
        public IHouse BuildHouse(string address)
        {
            return new WoodenHouse(address);
        }
    }

    public class BrickContractor : IContractor
    {
        public IHouse BuildHouse(string address)
        {
            return new BrickHouse(address);
        }
    }
}
