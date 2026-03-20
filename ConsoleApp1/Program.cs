using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JsonIdmanlari
{

    public class Urun() 
    {
        public string UrunKodu { get; set; }
        public string Ad { get; set; }
        public double Fiyat { get; set; }
    }

    public class Alici() 
    {
        public string MusteriIsmi { get; set; }
        [JsonIgnore]
        public string KartNo { get; set; }
    }

    public class Sipariş() 
    {
        public string KargoDurumu { get; set; }
        public string SiparisNo { get; set; }
        public double ToplamTutar { get; set; }
        public bool PremiumMu { get; set; }
        public Alici MusteriBilgisi { get; set; }
        public List<Urun> Sepet { get; set; }
    }


    public class  ReisCevirici : JsonConverter<bool> 
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string gelenyazi = reader.GetString();
            return gelenyazi == "Evet Reis";
        }

        public override void Write(Utf8JsonWriter writer, bool deger, JsonSerializerOptions options)
        {
            
            if (deger) writer.WriteStringValue("EVET REİS");
            else writer.WriteStringValue("HAYIR REİS");
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {

            Alici musteri = new Alici();
            musteri.MusteriIsmi = "Metehan Reis";
            musteri.KartNo = "4543-XXXX-XXXX-1234"; 

            Urun klavye = new Urun();
            klavye.UrunKodu = "KLV-01";
            klavye.Ad = "Mekanik Klavye";
            klavye.Fiyat = 1450.00;

            Urun fare = new Urun();
            fare.UrunKodu = "MS-02";
            fare.Ad = "Lazer Mouse";
            fare.Fiyat = 1000.50;

            List<Urun> sepetListesi = new List<Urun>();
            sepetListesi.Add(fare);
            sepetListesi.Add(klavye);

            Sipariş yeniSiparis = new Sipariş();

            yeniSiparis.SiparisNo = "TR-2026-998877";
            yeniSiparis.KargoDurumu = "Hazirlaniyor";
            yeniSiparis.ToplamTutar = 2450.50;
            yeniSiparis.PremiumMu = true;
            yeniSiparis.MusteriBilgisi = musteri;
            yeniSiparis.Sepet = sepetListesi;

            JsonSerializerOptions ayarlar = new JsonSerializerOptions();
            ayarlar.WriteIndented = true;
            ayarlar.Converters.Add(new ReisCevirici());

            string json = JsonSerializer.Serialize(yeniSiparis, ayarlar);

            string klasör = System.AppDomain.CurrentDomain.BaseDirectory;

            string tamyol = Path.GetFullPath(Path.Combine(klasör, @"..\..\..\"));

            string hedefyol = Path.Combine(tamyol, "jsconfig1.json");
            using (StreamWriter yazıcı = new StreamWriter(hedefyol))
            {
                yazıcı.Write(json);

                Console.WriteLine("Dosya Başarıyla Yazıldı.");

            }


            using (JsonDocument document = JsonDocument.Parse(json)) 
            {
                JsonElement kök = document.RootElement;
                JsonElement sepetListesii = kök.GetProperty("Sepet");


                string urunAdı = sepetListesii[1].GetProperty("Ad").GetString();

                Console.WriteLine("Cımbızla Çekilen Ürün: " + urunAdı);
            }

        }
    }
}