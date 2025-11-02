using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDB
{
    public class LocalDBService
    {
        private const string DB_NAME = "customer_db.db3";
        private readonly SQLite.SQLiteAsyncConnection _connection;

        public LocalDBService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DB_NAME);
            // Initialize the SQLite async connection
            _connection = new SQLite.SQLiteAsyncConnection(dbPath);
            // Create the Customer table if it doesn't exist
            _connection.CreateTableAsync<Customer>();
        }

        // fetch all customers from the database
        public async Task<List<Customer>> GetCustomers()
        {
            return await _connection.Table<Customer>().ToListAsync();
        }

        // fetch a customer by id
        public async Task<Customer> GetCustomerById(int id)
        {
            return await _connection.Table<Customer>().Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        // create a new customer
        public async Task Create(Customer customer)
        {
            await _connection.InsertAsync(customer);
        }

        // update an existing customer
        public async Task Update(Customer customer)
        {
            await _connection.UpdateAsync(customer);
        }

        // delete a customer
        public async Task Delete(Customer customer)
        {
            await _connection.DeleteAsync(customer);
        }
    }
}
