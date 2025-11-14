using POO_CSharp_P30.Entities;

internal class Program
{
    private static void Main(string[] args)
    {
        List<Product> list = new List<Product>();
        list.Add(new Product("TV", 900.00));
        list.Add(new Product("Notebook", 1200.00));
        list.Add(new Product("Mouse", 50.00));
        list.Add(new Product("Tablet", 450.00));
        list.Add(new Product("HD CASE", 80.90));


        //Action<Product> act = p => { p.Price += p.Price * 0.1; };
        
        
        list.ForEach(p => { p.Price += p.Price * 0.1; });
        foreach (Product p in list)
        {
            Console.WriteLine(p);
        }
    }

    //static void UpdatePrice(Product p)
    //{
    //    p.Price += p.Price * 0.1;
    //}

}