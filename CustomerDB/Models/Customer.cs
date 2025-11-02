using SQLite;


namespace CustomerDB
{
    // Define the Customer class to map to the 'customers' table in the SQLite database

    [Table("customers")] // Maps to 'customers' table in the database
    public class Customer
    {
        [PrimaryKey] 
        [AutoIncrement]
        [Column("id")] // Maps to 'id' column in the database
        public int Id { get; set; }

        [Column("customer_name")] 
        public string CustomerName { get; set; }
        [Column("mobile")]
        public string Mobile { get; set; }
        [Column("email")]
        public string Email { get; set; }
    }
}
