using MemoryGenericRepository;

List<Customer> _customerList =new List<Customer>();
Repository<Customer> customerRepository = new Repository<Customer>();
Customer customer = new Customer(1, "Zaid", "Zaid@gmail.com");
Customer customer1 = new Customer(2, "Ahmed", "Ahmed@gmail.com");
Customer customer2 = new Customer(3, "marah", "marah@gmail.com");
customerRepository.Add(customer);
customerRepository.Add(customer1);
customerRepository.Add(customer2);
Console.WriteLine(customerRepository.Find(x => x.Name == "Zaid"));
List<Customer> customerList = customerRepository.GetAll();
if (customerList != null)
{
    foreach (var item in customerList)
    {
        Console.WriteLine($"The List Of Customer :");
        Console.WriteLine($"Id : {item.Id} , Name :  {item.Name} , Email : {item.Email}");
    }
    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
}

Employee employee = new Employee(1, "zaid");
Employee employee1 = new Employee(15, "Khaled");
Repository<Employee> employeeRepository = new Repository<Employee>();
employeeRepository.Add(employee);
employeeRepository.Add(employee1);
List<Employee> employeeList = employeeRepository.GetAll();
if (employeeList != null)
{
    foreach (var item in employeeList)
    {
        Console.WriteLine($"The List Of Employee :");
        Console.WriteLine($"Id : {item.Id} , Name : {item.Name}");
    }
    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
}
