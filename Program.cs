
using TrilhaNetPOO_Desafio.Models;

Console.Clear();
Nokia celularNokia = new Nokia("(31)99999-9999", "Modelo 1", "111111111", 256);
Console.WriteLine($"Celular Nokia, Número: {celularNokia.Numero}");
celularNokia.Ligar();
celularNokia.InstalarAplicativo("Instagram");

Console.WriteLine("\n");

Smartphone iphone = new Iphone(numero: "(31)98888-8888", modelo: "Modelo 2", imei: "33333333333", memoria: 512);
Console.WriteLine($"Celular Iphone, Número: {celularNokia.Numero}");
iphone.ReceberLigacao();
iphone.InstalarAplicativo("WhatsApp");
iphone.Numero = "(31)97777-7777";
Console.WriteLine($"Celular Iphone, Número Novo: {celularNokia.Numero}");