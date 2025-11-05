using System;
using System.IO;
using System.Linq;
using Swift;

namespace SwiftParserTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🔧 SwiftParser Kütüphanesi Test Uygulaması");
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
                
                // Önce SwiftReader ile dosyayı oku
                using (var reader = Swift.Reader.Create(testFile))
                {
                    Swift.Section section;
                    int messageCount = 0;
                    
                    while ((section = reader.Read()) != null)
                    {
                        messageCount++;
                        Console.WriteLine($"\n📨 Mesaj #{messageCount} - SwiftParser ile Ayrıştırma:");
                        Console.WriteLine("=" + new string('=', 50));
                        
                        try
                        {
                            // SwiftParser kullanarak mesajı ayrıştır
                            var message = GenericMessage.Create(section);
                            
                            Console.WriteLine("✅ GenericMessage başarıyla oluşturuldu");
                            Console.WriteLine($"   - Mesaj Türü: {message.GetType().Name}");
                            
                            // Temel header bilgileri
                            if (message.Basic != null)
                            {
                                Console.WriteLine($"   - Temel Header: {message.Basic.ApplicationID}{message.Basic.ServiceID}");
                                Console.WriteLine($"   - Logical Terminal Address: {message.Basic.LogicalTerminalAddress}");
                                Console.WriteLine($"   - Session Number: {message.Basic.SessionNumber}");
                                Console.WriteLine($"   - Sequence Number: {message.Basic.SequenceNumber}");
                            }
                            
                            // Application header bilgileri
                            if (message.App != null)
                            {
                                Console.WriteLine($"   - Uygulama Header Türü: {message.App.GetType().Name}");
                                Console.WriteLine($"   - Mesaj Türü: {message.App.MessageType}");
                                Console.WriteLine($"   - Öncelik: {message.App.Priority}");
                                
                                if (message.App is ApplicationHeaderBlockO)
                                {
                                    var appHeader = (ApplicationHeaderBlockO)message.App;
                                    Console.WriteLine($"   - Gönderen Adresi: {appHeader.SendersAddress}");
                                    Console.WriteLine($"   - Giriş Zamanı: {appHeader.InputTime}");
                                    Console.WriteLine($"   - Çıkış Tarihi: {appHeader.OutputDate}");
                                }
                            }
                            
                            // Text block alanları
                            if (message.Text != null)
                            {
                                Console.WriteLine($"   - Text Block mevcut: Evet");
                                Console.WriteLine($"   - Text Block Türü: {message.Text.GetType().Name}");
                                Console.WriteLine($"   - Text Block Eleman Sayısı: {message.Text.Count()}");
                                
                                // İlk birkaç tag'i göster
                                int tagCount = 0;
                                foreach (var tag in message.Text)
                                {
                                    if (tagCount >= 5) break; // İlk 5 tag'i göster
                                    Console.WriteLine($"     └─ Tag {tag.Id}: {(tag.Value?.Length > 30 ? tag.Value.Substring(0, 30) + "..." : tag.Value)}");
                                    tagCount++;
                                }
                                
                                if (message.Text.Count() > 5)
                                {
                                    Console.WriteLine($"     └─ ... ve {message.Text.Count() - 5} tag daha");
                                }
                            }
                            
                            // Trailer bilgileri
                            if (message.Trailer != null)
                            {
                                Console.WriteLine($"   - Trailer Türü: {message.Trailer.GetType().Name}");
                            }
                            
                        }
                        catch (Exception parseEx)
                        {
                            Console.WriteLine($"❌ Ayrıştırma hatası: {parseEx.Message}");
                            
                            // Ham veriyi göster
                            Console.WriteLine("\n📋 Ham Bölüm Verisi:");
                            Console.WriteLine($"   - Blok ID: {section.BlockId}");
                            Console.WriteLine($"   - Veri uzunluğu: {section.Data?.Length ?? 0} karakter");
                            if (!string.IsNullOrEmpty(section.Data))
                            {
                                string preview = section.Data.Length > 200 ? section.Data.Substring(0, 200) + "..." : section.Data;
                                Console.WriteLine($"   - Önizleme: {preview}");
                            }
                        }
                    }
                    
                    Console.WriteLine($"\n✅ Toplam {messageCount} mesaj işlendi");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Genel hata: {ex.Message}");
                Console.WriteLine($"Detay: {ex.StackTrace}");
            }
            
            Console.WriteLine("\nTest tamamlandı. Çıkmak için Enter'a basın...");
            Console.ReadLine();
        }
    }
}