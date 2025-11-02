using System.Threading.Tasks;

namespace CustomerDB;

public partial class HomePage : ContentPage
{
    private readonly LocalDBService _dBService;
    private int _editingCustomerId; // To track if we are editing an existing customer. by default, it's 0 
    public HomePage(LocalDBService dBService)
	{
		InitializeComponent();
        _dBService = dBService; 
        //Task.Run(async() => Lv.ItemsSource = await _dBService.GetCustomers());
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Lv.ItemsSource = await _dBService.GetCustomers();
    }

    private async void saveButton_Clicked(object sender, EventArgs e)
    {
        if (_editingCustomerId == 0)
        {
            await _dBService.Create(new Customer
            {
                CustomerName = nameEntry.Text,
                Email = emailEntry.Text,
                Mobile = mobileEntry.Text
            });
        }
        else
        {
            await _dBService.Update(new Customer
            {
                Id = _editingCustomerId,
                CustomerName = nameEntry.Text,
                Email = emailEntry.Text,
                Mobile = mobileEntry.Text
            });
            _editingCustomerId = 0; // Reset after editing
        }
        // Clear input fields after saving
        nameEntry.Text = string.Empty;
        emailEntry.Text = string.Empty;
        mobileEntry.Text = string.Empty;
        
        Lv.ItemsSource = await _dBService.GetCustomers();
    }

    private async void Lv_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        var customer = e.Item as Customer; // Cast the tapped item to Customer
        var action = await DisplayActionSheet("Actions", "Cancel", null, "Edit", "Delete");
        switch (action)
        {
            case "Edit":
                // Populate the input fields with the selected customer's data for editing
                _editingCustomerId = customer.Id; // Set the editing customer ID
                nameEntry.Text = customer.CustomerName;
                emailEntry.Text = customer.Email;
                mobileEntry.Text = customer.Mobile;
                break;
            case "Delete":
                // Delete the selected customer
                
                    await _dBService.Delete(customer);
                    Lv.ItemsSource = await _dBService.GetCustomers();
              
                break;
        }

    }
}