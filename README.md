# AyzioSwift

🏦 **SWIFT Finansal Mesaj İşleme Kütüphanesi**

MT103, MT202 ve MT950 mesaj türlerini destekleyen SWIFT finansal mesajlarını okuma ve ayrıştırma için güçlü C# kütüphanesi.

## Genel Bakış

AyzioSwift, .NET uygulamalarında SWIFT (Society for Worldwide Interbank Financial Telecommunication) mesajlarını işlemek için kapsamlı bir çözüm sunar. Kütüphane, uluslararası bankacılık ve finansal işlemlerde yaygın olarak kullanılan çeşitli SWIFT mesaj formatlarını işlemek için hem okuyucu hem de ayrıştırıcı bileşenlerini içerir.

## Özellikler

- **SWIFT Mesaj Okuma**: SWIFT mesaj dosyalarını işlemek için güçlü okuyucu
- **Mesaj Ayrıştırma**: SWIFT mesajlarından yapılandırılmış veri çıkarmak için eksiksiz ayrıştırıcı
- **Çoklu Mesaj Türleri**: Şunları destekler:
  - **MT103**: Tek Müşteri Kredi Transferi
  - **MT202**: Genel Finansal Kurum Transferi
  - **MT950**: Ekstre Mesajı
- **Hata İşleme**: Hatalı biçimlendirilmiş mesajlar için kapsamlı hata işleme
- **Esnek Mimari**: Ayrı okuyucu ve ayrıştırıcı bileşenleri ile modüler tasarım

## Proje Yapısı

- [`SwiftReader/`](SwiftReader/) - SWIFT mesaj dosyaları için temel okuma işlevselliği
- [`SwiftParser/`](SwiftParser/) - Mesaj ayrıştırma ve veri çıkarma bileşenleri
- [`TestApp/`](TestApp/) - Kütüphane kullanımını gösteren örnek uygulama
  - [`examples/`](TestApp/examples/) - Test için örnek SWIFT mesaj dosyaları
- [`Doc/`](Doc/) - Dokümantasyon ve SWIFT mesaj spesifikasyonları

## Kurulum

### Gereksinimler
- .NET Framework 4.0 veya üzeri
- Mono C# derleyicisi (Linux/macOS için)

### Derleme
```bash
# Tüm projeleri derle
mcs -target:library -out:SwiftReader.dll SwiftReader/*.cs
mcs -target:library -out:SwiftParser.dll -reference:SwiftReader.dll SwiftParser/*.cs
mcs -target:exe -out:TestApp.exe -reference:SwiftReader.dll,SwiftParser.dll TestApp/*.cs
```

## Başlangıç

### Temel Kullanım

```csharp
using Swift;

// SWIFT mesaj dosyası okuma
using (var reader = Swift.Reader.Create("path/to/swift/message.txt"))
{
    var section = reader.ReadSection();
    // Bölümü işle
}
```

### Örnek Uygulama

[`TestApp`](TestApp/) projesi kütüphanenin nasıl kullanılacağını gösterir:

```csharp
// TestApp/Program.cs'den örnek
Swift.Section section;
using (var r = Swift.Reader.Create("examples/MT103-72-2.txt"))
{
    section = r.ReadSection();
}

// Mesaj ayrıştırma
var parser = new Swift.Parser();
var parsedMessage = parser.Parse(section);
Console.WriteLine($"Mesaj Türü: {parsedMessage.MessageType}");
Console.WriteLine($"Para Birimi: {parsedMessage.Currency}");
```

### Hızlı Test
```bash
# Örnek SWIFT mesajını test et
./TestApp.exe
```

## Desteklenen Mesaj Türleri

### MT103 - Tek Müşteri Kredi Transferi
- Standart müşteri ödeme mesajları
- Havale bilgileri dahil çeşitli alan kombinasyonları desteği

### MT202 - Genel Finansal Kurum Transferi
- Banka-banka transfer mesajları
- Kapak ödemeleri ve finansal kurum transferleri

### MT950 - Ekstre Mesajı
- Hesap ekstre bilgileri
- Bakiye ve işlem detayları

Detaylı alan spesifikasyonları için [`SwiftParser/ReadMe.txt`](SwiftParser/ReadMe.txt) dosyasına bakın.

## Dokümantasyon

Ek dokümantasyon ve SWIFT mesaj spesifikasyonları [`Doc/`](Doc/) dizininde bulunabilir:
- SWIFT mesaj yapısı kılavuzları
- Alan tanımları
- İşlem dokümantasyonu

## Lisans

Bu proje [`LICENSE`](LICENSE) dosyasında belirtilen şartlar altında lisanslanmıştır.

## Test Durumu

✅ **Proje Başarıyla Test Edildi**
- Tüm C# projeleri başarıyla derlendi
- MT103 mesaj ayrıştırma test edildi ve çalışıyor
- SWIFT blok yapısı doğru şekilde tanınıyor
- Para birimi, tutar ve banka kodları doğru çıkarılıyor

## Katkıda Bulunma

Bu kütüphane genişletilebilir olacak şekilde tasarlanmıştır. Ek mesaj türü desteği veya mevcut işlevselliğe geliştirmeler için katkıda bulunmaktan çekinmeyin.

---

# AyzioSwift (English)

🏦 **SWIFT Financial Message Processing Library**

A powerful C# library for reading and parsing SWIFT financial messages, supporting MT103, MT202, and MT950 message types.

## Overview

AyzioSwift provides a comprehensive solution for processing SWIFT (Society for Worldwide Interbank Financial Telecommunication) messages in .NET applications. The library includes both reader and parser components to handle various SWIFT message formats commonly used in international banking and financial transactions.

## Features

- **SWIFT Message Reading**: Robust reader for processing SWIFT message files
- **Message Parsing**: Complete parser for extracting structured data from SWIFT messages
- **Multiple Message Types**: Supports:
  - **MT103**: Single Customer Credit Transfer
  - **MT202**: General Financial Institution Transfer
  - **MT950**: Statement Message
- **Error Handling**: Comprehensive error handling for malformed messages
- **Flexible Architecture**: Modular design with separate reader and parser components

## Project Structure

- [`SwiftReader/`](SwiftReader/) - Core reading functionality for SWIFT message files
- [`SwiftParser/`](SwiftParser/) - Message parsing and data extraction components
- [`TestApp/`](TestApp/) - Sample application demonstrating library usage
  - [`examples/`](TestApp/examples/) - Sample SWIFT message files for testing
- [`Doc/`](Doc/) - Documentation and SWIFT message specifications

## Installation

### Requirements
- .NET Framework 4.0 or higher
- Mono C# compiler (for Linux/macOS)

### Building
```bash
# Compile all projects
mcs -target:library -out:SwiftReader.dll SwiftReader/*.cs
mcs -target:library -out:SwiftParser.dll -reference:SwiftReader.dll SwiftParser/*.cs
mcs -target:exe -out:TestApp.exe -reference:SwiftReader.dll,SwiftParser.dll TestApp/*.cs
```

## Getting Started

### Basic Usage

```csharp
using Swift;

// Reading SWIFT message file
using (var reader = Swift.Reader.Create("path/to/swift/message.txt"))
{
    var section = reader.ReadSection();
    // Process section
}
```

### Sample Application

The [`TestApp`](TestApp/) project demonstrates how to use the library:

```csharp
// Example from TestApp/Program.cs
Swift.Section section;
using (var r = Swift.Reader.Create("examples/MT103-72-2.txt"))
{
    section = r.ReadSection();
}

// Message parsing
var parser = new Swift.Parser();
var parsedMessage = parser.Parse(section);
Console.WriteLine($"Message Type: {parsedMessage.MessageType}");
Console.WriteLine($"Currency: {parsedMessage.Currency}");
```

### Quick Test
```bash
# Test sample SWIFT message
./TestApp.exe
```

## Supported Message Types

### MT103 - Single Customer Credit Transfer
- Standard customer payment messages
- Support for various field combinations including remittance information

### MT202 - General Financial Institution Transfer
- Bank-to-bank transfer messages
- Cover payments and financial institution transfers

### MT950 - Statement Message
- Account statement information
- Balance and transaction details

For detailed field specifications, see [`SwiftParser/ReadMe.txt`](SwiftParser/ReadMe.txt).

## Documentation

Additional documentation and SWIFT message specifications can be found in the [`Doc/`](Doc/) directory:
- SWIFT message structure guides
- Field definitions
- Operations documentation

## Test Status

✅ **Project Successfully Tested**
- All C# projects compiled successfully
- MT103 message parsing tested and working
- SWIFT block structure correctly recognized
- Currency, amounts, and bank codes properly extracted

## License

This project is licensed under the terms specified in the [`LICENSE`](LICENSE) file.

## Contributing

This library is designed to be extensible. Feel free to contribute additional message type support or improvements to existing functionality.
