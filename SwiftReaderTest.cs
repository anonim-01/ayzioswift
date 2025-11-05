using System;
using System.IO;
using Swift;

namespace SwiftReaderTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🔍 SwiftReader Kütüphanesi Test Uygulaması");
            Console.WriteLine("==========================================");
            
            try
            {
                // Test dosyası yolu
                string testFile = "TestApp/examples/MT103.txt";
                
                if (!File.Exists(testFile))
                {
                    Console.WriteLine($"❌ Test dosyası bulunamadı: {testFile}");
                    return;
                }
                
                Console.WriteLine($"📄 Test dosyası: {testFile}");
                Console.WriteLine();
                
                // SwiftReader kullanarak dosyayı oku
                using (var reader = Swift.Reader.Create(testFile))
                {
                    Console.WriteLine("✅ SwiftReader başarıyla oluşturuldu");
                    
                    Swift.Section section;
                    int messageCount = 0;
                    
                    while ((section = reader.Read()) != null)
                    {
                        messageCount++;
                        Console.WriteLine($"\n📨 Mesaj #{messageCount}:");
                        Console.WriteLine($"   - Blok ID: {section.BlockId}");
                        Console.WriteLine($"   - Veri: {(string.IsNullOrEmpty(section.Data) ? "[Boş]" : section.Data.Substring(0, Math.Min(50, section.Data.Length)) + "...")}");
                        Console.WriteLine($"   - Alt bölüm sayısı: {section.Sections.Count}");
                        
                        // Alt bölümleri göster
                        foreach (var subSection in section.Sections)
                        {
                            Console.WriteLine($"     └─ Alt Blok {subSection.BlockId}: {(string.IsNullOrEmpty(subSection.Data) ? "[Boş]" : subSection.Data.Substring(0, Math.Min(30, subSection.Data.Length)))}");
                        }
                    }
                    
                    Console.WriteLine($"\n✅ Toplam {messageCount} mesaj başarıyla okundu");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Hata: {ex.Message}");
                Console.WriteLine($"Detay: {ex.StackTrace}");
            }
            
            Console.WriteLine("\nTest tamamlandı. Çıkmak için Enter'a basın...");
            Console.ReadLine();
        }
    }
}