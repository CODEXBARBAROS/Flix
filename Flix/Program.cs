using Flix;

List<Dizi> diziler = new List<Dizi>();

while(true)
{
    Dizi dizi = new Dizi();

    Console.WriteLine("Dizi Adı:");
    dizi.Ad = Console.ReadLine();

    Console.WriteLine("Yapım Yılı:");
    dizi.YapimYili = int.Parse(Console.ReadLine());

    Console.Write("Türü: ");
    dizi.Tur = Console.ReadLine();

    Console.Write("Yayınlanmaya Başlama Yılı: ");
    dizi.BaslangicYili = int.Parse(Console.ReadLine());

    Console.Write("Yönetmen: ");
    dizi.Yonetmen = Console.ReadLine();

    Console.Write("Yayınlandığı İlk Platform: ");
    dizi.Platform = Console.ReadLine();

    diziler.Add(dizi);

    Console.Write("Yeni dizi eklemek istiyor musunuz? (e/h): ");
    string cevap = Console.ReadLine().ToLower();
    if (cevap != "e")
        break;
}


var komediDiziler = diziler
    .Where(d => d.Tur.ToLower().Contains("komedi"))
    .Select(d => new KucukDizi
    {
        Ad = d.Ad,
        Tur = d.Tur,
        Yonetmen = d.Yonetmen
    })
    .OrderBy(k => k.Ad)
    .ThenBy(k => k.Yonetmen)
    .ToList();


Console.WriteLine("--- Komedi Dizileri ---");
foreach (var k in komediDiziler)
{
    Console.WriteLine(k);
}
    
