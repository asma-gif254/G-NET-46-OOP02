namespace G_NET_46_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        { }
            public decimal Balance { get; private set; }

        public class BankAccount
        {
            // 1-Owner and Balance are public fields, this wrong in encapsulation.
            // 2-no validation inside withdraw.
            // 3- Breaks Encapsulation as Public fields expose internal details, so the class cannot protect itself.

            //private string Owner;
            //private double Balance;
            //public void Withdraw(double amount)
            //{

            //    if (amount <= 0)
            //        throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be positive.");

            //    if (amount > Balance)
            //        throw new InvalidOperationException("Insufficient funds.");

            //    Balance -= amount;

            //}

            // Q2
            // property is a class member that provides controlled access to data. It looks like a field from outside, but behaves like methods inside.
            // Field , Breaks encapsulation, no validation,Direct data storage.
            // Yes, properties can have logic in get and set
        //    private int id;

        //    public int Id
        //    {
        //        get { return id; }            
        //    }

        //}
        //private int Id;
        //int x = new BankAccount().Id;




    }
}
