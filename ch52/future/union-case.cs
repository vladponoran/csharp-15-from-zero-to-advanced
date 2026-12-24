Payment payment = new Payment.Cash(20);
Console.WriteLine(payment);
union Payment { case Cash(int Amount); case Card(string Number); }
