namespace HouseFactoryLib
{
    // Конкретні "creators" реалізують фабричний метод
    public class StoneHouseCreator : IHouseCreator
    {
        public IContractor CreateContractor() => new StoneContractor();

        public IHouse ConstructHouse(string address)
        {
            var contractor = CreateContractor();
            return contractor.BuildHouse(address);
        }
    }

    public class WoodenHouseCreator : IHouseCreator
    {
        public IContractor CreateContractor() => new WoodenContractor();

        public IHouse ConstructHouse(string address)
        {
            var contractor = CreateContractor();
            return contractor.BuildHouse(address);
        }
    }

    public class BrickHouseCreator : IHouseCreator
    {
        public IContractor CreateContractor() => new BrickContractor();

        public IHouse ConstructHouse(string address)
        {
            var contractor = CreateContractor();
            return contractor.BuildHouse(address);
        }
    }
}
