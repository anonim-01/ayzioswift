using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Swift;

namespace TestApp
{
    class Program
    {
        static void PrintSwift(Swift.Section section, int whiteSpace = 0)
        {
            foreach (var section2 in section.Sections)
            {
                if (whiteSpace != 0)
                {
                    Console.Write(" ".PadLeft(whiteSpace));
                }
                Console.WriteLine(string.Format("{0} => {1}", section2.BlockId, section2.Data));
                PrintSwift(section2, whiteSpace + 5);
            }
        }

        static void Process(string fileName = "examples/MT103.txt")
        {
            Console.WriteLine($"SWIFT Dosyası İşleniyor: {fileName}");
            Console.WriteLine("=".PadLeft(50, '='));
            
            Swift.Section section;
            using (var r = Swift.Reader.Create(fileName))
            {
                var i = 0;
                while ((section = r.Read()) != null)
                {
                    ++i;
                    Console.WriteLine(i + " " + "-".PadLeft(30, '-'));

                    PrintSwift(section);

                    try
                    {
                        var m = GenericMessage.Create(section);

                        var f = m.Text.SwiftFirst("32A");
                        if (f != null)
                        {
                            Console.WriteLine(string.Format("32A:Amount:{0}", f.Value.SwiftToDecimal()));
                            Console.WriteLine(string.Format("32A:Currency:{0}", f["Currency"]));
                            Console.WriteLine(string.Format("32A:ValueDate:{0}", f["ValueDate"].SwiftToDateTime()));
                        }

                        f = m.Text.SwiftFirst("50K", "50F");
                        if (f != null)
                        {
                            Console.WriteLine(string.Format("50?:Account:{0}", f.Value));
                            Console.WriteLine(string.Format("50?:Name:{0}", f["Name"]));
                            Console.WriteLine(string.Format("50?:Address:{0}", f.SwiftConcat(new[] { "Address", "CountryAndTown" })));
                        }

                        f = m.Text.SwiftFirstOrDefault("72");
                        if (f != null)
                        {
                            var counter = 0;
                            foreach (var item in f.Where(x => x.Id == "Item"))
                            {
                                Console.WriteLine("72:Item:{0}", ++counter);
                                Console.WriteLine("72:Code:{0}", item["Code"]);
                                Console.WriteLine("72:Narrative:{0}", item.SwiftConcat("Narrative"));
                            }
                        }
                    }
                    catch (Exception parseEx)
                    {
                        Console.WriteLine($"Mesaj ayrıştırma hatası: {parseEx.Message}");
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            try
            {
                // Tüm örnek dosyaları test et
                string[] testFiles = {
                    "examples/MT103.txt",
                    "examples/MT103-72.txt", 
                    "examples/MT103-72-2.txt"
                };

                foreach (string file in testFiles)
                {
                    if (File.Exists(file))
                    {
                        Console.WriteLine();
                        Process(file);
                        Console.WriteLine();
                        Console.WriteLine("Devam etmek için Enter'a basın...");
                        Console.ReadLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
            }

            Console.WriteLine("Program tamamlandı. Çıkmak için Enter'a basın...");
            Console.ReadLine();
        }
    }
}
