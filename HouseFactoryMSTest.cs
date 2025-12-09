using Microsoft.VisualStudio.TestTools.UnitTesting;
using HouseFactoryLib;
using System;
using System.Collections.Generic;

namespace HouseFactoryTests
{
    [TestClass]
    public class HouseFactoryMSTest
    {
        [TestMethod]
        public void StoneCreator_Produces_StoneHouse()
        {
            var creator = new StoneHouseCreator();
            var house = creator.ConstructHouse("Test Address");

            Assert.IsNotNull(house);
            Assert.IsTrue(
                house.Describe().Contains("StoneHouse")
                || house is StoneHouse
            );
        }

        [TestMethod]
        public void WoodenCreator_Produces_WoodenHouse()
        {
            var creator = new WoodenHouseCreator();
            var house = creator.ConstructHouse("Addr");

            Assert.IsNotNull(house);
            Assert.IsTrue(
                house.Describe().Contains("WoodenHouse")
                || house is WoodenHouse
            );
        }

        [TestMethod]
        public void LibraryConnector_Is_Singleton()
        {
            var a = LibraryConnector.Instance;
            var b = LibraryConnector.Instance;

            Assert.AreSame(a, b);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void LibraryConnector_GetCreator_Throws_On_Invalid()
        {
            var lib = LibraryConnector.Instance;
            lib.GetCreator("unknown-type"); // має викинути виняток
        }

        [TestMethod]
        public void Custom_RegisterCreator_Works()
        {
            var lib = LibraryConnector.Instance;
            var customKey = "custom";

            lib.RegisterCreator(customKey, new StoneHouseCreator());

            var creator = lib.GetCreator(customKey);
            var house = creator.ConstructHouse("X");

            Assert.IsNotNull(house);
        }
    }
}
