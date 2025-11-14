
/*
List<IPayment> payments = new List<IPayment> {new CardPayment(), new CashPayment()};
   

foreach(IPayment payment in payments)
{
    payment.Pay(400);
    payment.GetPayment();
}

    
 



interface IPayment
{
    void Pay(decimal amount);
    void GetPayment();
}

class CardPayment:IPayment
{
    public decimal LastAmount;


    public void Pay(decimal amount)
    {
        LastAmount = amount;
        
    }
    public void GetPayment()
    {
        Console.WriteLine(LastAmount);
    }
}
class CashPayment:IPayment
{
    public decimal LastAmount;


    public void Pay(decimal amount)
    {
        LastAmount = amount;
        
    }
    public void GetPayment()
    {
        Console.WriteLine(LastAmount);
    }
}


*///1


/*InMemoryRepository<Student> a = new InMemoryRepository<Student>();

var s1 = (new Student(1, "A"));
var s2 = (new Student(2, "B"));
a.Add(s1);
a.Add(s2);
a.Remove(s2);

a.GetAll();
interface IRepository<T>
{
    void Add(T entity);
    void Remove(T entity);

    void GetAll();
} 

class InMemoryRepository<T>:IRepository<T>
{

    List<T> list  = new List<T>();
    public void Add(T entity) {
       list.Add(entity);
    }
    public void Remove(T entity) {
        list.Remove(entity);
    }

    public void GetAll()
    {
        foreach(var entity in list)
        {
            Console.WriteLine(entity.ToString());
            
        }
    }

}

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }
    public override string ToString()
    {
        return $"Id:{Id}, Name:{Name}";
    }

}*///2

/*        List<Product> products = new List<Product>
        {
            new Product(1, "A", 1500),
            new Product(2, "B", 25),
            new Product(3, "C", 45),
            new Product(4, "D", 300),
            new Product(5, "E", 15)
        };

     
        ProductFilter expensiveFilter = p => p.Price > 100;
        var expensiveProducts = FilterProducts(products, expensiveFilter);

        Console.WriteLine("baha:");
        foreach (var p in expensiveProducts)
            Console.WriteLine(p);

      
  

   
        var cheapProducts = FilterProducts(products, p => p.Price < 50);
        Console.WriteLine("\nucuz:");
        foreach (var p in cheapProducts)
            Console.WriteLine(p);
    


static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
{
    List<Product> result = new List<Product>();

    foreach (var product in products)
    {
        if (filter(product))
        {
            result.Add(product);
        }
    }

    return result;
}

delegate bool ProductFilter(Product product);

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }

    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Id:{Id}, Name:{Name}, Price:{Price}";
    }
}


*///3