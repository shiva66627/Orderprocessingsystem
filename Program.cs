namespace OrderProcessingsyatem
{

   
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Enter Product price!");
            double price = Convert.ToDouble(Console.ReadLine());
            Func<double, double> CalcDiscount=Discount;
            Func<double, double> CalcFinalprice=Finalprice;

            double fdiscount = CalcDiscount(price);
            double fprice = CalcFinalprice(price);
            Console.WriteLine("Your total discount : " + fdiscount);
            Console.WriteLine("Your final price : " + fprice);


        }

        public static double Discount(Double price)
        {
            if (price > 1000)
            {
                return price * (0.15);
            }
            else
            {
              return price * (0.05);
            }
        }
        public static double Finalprice(Double price)
        {
            double d = Discount(price);
            return price - d;
        }
    }
}
