namespace HouseFactoryLib
{
    // Продукт
    public interface IHouse
    {
        string Address { get; }
        string Describe();
    }

    // Підрядник (будівельник) — фабрика продукту
    public interface IContractor
    {
        IHouse BuildHouse(string address);
    }

    // "Creator" інтерфейс (Factory Method)
    // Містить фабричний метод та допоміжну конструючу операцію
    public interface IHouseCreator
    {
        IContractor CreateContractor();
        // Утилітний метод який показує використання фабричного методу
        IHouse ConstructHouse(string address);
    }
}
