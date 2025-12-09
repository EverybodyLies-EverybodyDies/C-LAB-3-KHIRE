using System;
using System.Collections.Generic;

namespace HouseFactoryLib
{
    // Singleton, який відповідає за "підключення" до бібліотеки та видає creators
    public sealed class LibraryConnector
    {
        private static readonly Lazy<LibraryConnector> _lazy =
            new Lazy<LibraryConnector>(() => new LibraryConnector());

        public static LibraryConnector Instance => _lazy.Value;

        // Приватний конструктор — запобігає зовнішньому створенню
        private LibraryConnector()
        {
            // реєстрація доступних creators
            _creators = new Dictionary<string, IHouseCreator>(StringComparer.OrdinalIgnoreCase)
            {
                { "stone", new StoneHouseCreator() },
                { "wood", new WoodenHouseCreator() },
                { "brick", new BrickHouseCreator() }
            };
        }

        private readonly Dictionary<string, IHouseCreator> _creators;

        // Повертає creator по типу (типи: "stone","wood","brick")
        public IHouseCreator GetCreator(string type)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            if (_creators.TryGetValue(type, out var creator)) return creator;
            throw new KeyNotFoundException($"Creator for '{type}' not registered.");
        }

        // Метод для динамічної реєстрації (опціонально)
        public void RegisterCreator(string key, IHouseCreator creator)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key required.");
            if (creator == null) throw new ArgumentNullException(nameof(creator));
            _creators[key] = creator;
        }
    }
}
