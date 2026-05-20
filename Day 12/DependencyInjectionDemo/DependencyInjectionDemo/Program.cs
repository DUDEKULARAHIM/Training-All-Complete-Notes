using System.Security.Cryptography;

interface ICreditCard {
    void Swipe(decimal amt);
}
class Visa : ICreditCard {
    public void Swipe(decimal amt) {
        System.Console.WriteLine($"Swiping Rs.{amt} using Visa");
    }
}
class MasterCard : ICreditCard {
    public void Swipe(decimal amt) {
        System.Console.WriteLine($"Swiping Rs.{amt} using MasterCard");
    }
}
class Shopping {
    ICreditCard creditCard;
    public Shopping(ICreditCard card) { // Dependency Injection
        creditCard=card;
    }
    public void Pay(decimal amt) {
        creditCard.Swipe(amt);
    }
}
class Program {
    public static void Main() {
        Shopping shop = new Shopping(new Visa());
        shop.Pay(1200);
        shop = new Shopping(new MasterCard());
        shop.Pay(2000);
    }
}
