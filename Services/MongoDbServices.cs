using MongoDB.Driver;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<MenuItem> _menuItemCollection;
        private readonly IMongoCollection<User> _users;
        private readonly IMongoCollection<Order> _ordersCollection;


        public MongoDbService(IConfiguration configuration)
        {
            var mongoClient = new MongoClient(configuration["MongoDB:ConnectionString"]);
            Console.WriteLine("MongoClient created successfully.");

            _database = mongoClient.GetDatabase(configuration["MongoDB:DatabaseName"]);
            Console.WriteLine($"Database '{configuration["MongoDB:DatabaseName"]}' accessed successfully.");

            // Access collections
            _reservationCollection = _database.GetCollection<Reservation>("Reservations");
            _menuItemCollection = _database.GetCollection<MenuItem>("MenuItem");
            _users = _database.GetCollection<User>("Users");
            _ordersCollection = _database.GetCollection<Order>("Orders");
        }

        // ... existing methods ...

        public async Task<List<MenuItem>> GetMenuItemsAsync()
        {
            return await _menuItemCollection.Find(Builders<MenuItem>.Filter.Empty).ToListAsync();
        }

        public async Task CreateMenuItemAsync(MenuItem item)
        {
            await _menuItemCollection.InsertOneAsync(item);
        }

        public async Task DeleteMenuItemAsync(string id)
        {
            await _menuItemCollection.DeleteOneAsync(Builders<MenuItem>.Filter.Eq("Id", id));
        }

        public async Task CreateOrderAsync(Order order)
        {
            await _ordersCollection.InsertOneAsync(order);
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _ordersCollection.Find(Builders<Order>.Filter.Empty).SortByDescending(o => o.OrderDate).ToListAsync();
        }

        public async Task UpdateOrderStatusAsync(string orderId, string status)
        {
            var filter = Builders<Order>.Filter.Eq("Id", orderId);
            var update = Builders<Order>.Update.Set("Status", status);
            await _ordersCollection.UpdateOneAsync(filter, update);
        }

        public async Task<User> GetUserAsync(string username, string password)
        {
            var filter = Builders<User>.Filter.And(
                Builders<User>.Filter.Eq("Username", username),
                Builders<User>.Filter.Eq("Password", password)
            );
            return await _users.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _users.Find(Builders<User>.Filter.Eq("Username", username)).FirstOrDefaultAsync();
        }

        public async Task CreateUserAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task CreateReservationAsync(Reservation reservation)
        {
            await _reservationCollection.InsertOneAsync(reservation);
        }

        public async Task<List<Reservation>> GetAllReservationsAsync()
        {
            return await _reservationCollection.Find(Builders<Reservation>.Filter.Empty).ToListAsync();
        }

        public async Task<MenuItem> GetMenuItemByIdAsync(string id)
        {
            return await _menuItemCollection.Find(Builders<MenuItem>.Filter.Eq("Id", id)).FirstOrDefaultAsync();
        }

        public async Task UpdateMenuItemAsync(MenuItem item)
        {
            await _menuItemCollection.ReplaceOneAsync(Builders<MenuItem>.Filter.Eq("Id", item.Id), item);
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(Builders<Reservation>.Filter.Eq("Id", id));
        }
    }
}
