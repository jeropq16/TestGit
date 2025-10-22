using apiWeb.Domain.Models;

namespace apiWeb.Application.Services;

public class CustomerService
{
    private readonly List<Customer> _customers = new();
    private int _nextId = 1;
    //Endpoints

    public IEnumerable<Customer> GetAll()
    {
        return _customers;
    }

    public Customer Add(Customer customer)
    {
        customer.Id = _nextId++;
        _customers.Add(customer);
        return customer;
    }
    
    public Customer Update(Customer customer)
    {
        var exite = _customers.Find(c => c.Id == customer.Id);
        if (exite != null)
        {
            exite.Name = customer.Name;
            exite.Email = customer.Email;
        }
        return exite;
    }

    public void Delete(int id)
    {
        var product = _customers.Find(c => c.Id == id);
        if (product != null) 
            _customers.Remove(product);
    }
}