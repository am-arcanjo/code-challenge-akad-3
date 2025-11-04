using DesafioPOO.Models;

Console.WriteLine("Smartphone Nokia:");
Smartphone nokia = new Nokia("99999-9999", "Nokia 3310", "123456789", 64);
nokia.Ligar();
nokia.InstalarAplicativo("WhatsApp");

Console.WriteLine("\nSmartphone iPhone:");
Smartphone iphone = new Iphone("88888-8888", "iPhone 15", "987654321", 256);
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Telegram");
