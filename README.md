# Pusula Talent Answers

Bu repository, Pusula şirketi için yapılan teknik mülakat sorularının çözümlerini içermektedir. Tüm çözümler dinamik ve konfigürasyonlu olarak tasarlanmıştır.

## 📋 İçerik

### Class1 - MaxIncreasingSubarrayAsJson
- **Amaç**: Ardışık artan alt dizilerden toplamı en yüksek olanı bulma
- **Giriş**: `List<int> numbers`
- **Çıkış**: JSON formatında alt dizi
- **Dinamik Özellikler**:
  - `FindMaxIncreasingSubarray()`: Alt dizi bulma algoritması
  - `GetIncreasingSubarrayFromIndex()`: Belirli indexten başlayarak alt dizi bulma

### Class2 - LongestVowelSubsequenceAsJson
- **Amaç**: Her kelimede ardışık sesli harflerden oluşan en uzun alt diziyi bulma
- **Giriş**: `List<string> words`
- **Çıkış**: JSON formatında kelime, alt dizi ve uzunluk bilgileri
- **Dinamik Özellikler**:
  - `FindLongestVowelSequence(word, vowels)`: Özelleştirilebilir sesli harf seti
  - `GetVowelSequenceResults()`: Detaylı sonuç objesi döndürme
  - `VowelSequenceResult` sınıfı: Tip güvenli sonuç yapısı

### Class3 - FilterPeopleFromXml
- **Amaç**: XML verisinden belirli kriterlere uyan kişileri filtreleme
- **Giriş**: `string xmlData`
- **Çıkış**: JSON formatında filtrelenmiş kişi bilgileri
- **Dinamik Özellikler**:
  - `FilterPeopleFromXml(xmlData, criteria)`: Özelleştirilebilir filtreleme
  - `PersonFilterCriteria` sınıfı: Esnek filtreleme kriterleri

### Class4 - FilterEmployees
- **Amaç**: Tuple koleksiyonundan belirli kriterlere uyan çalışanları filtreleme
- **Giriş**: `IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees`
- **Çıkış**: JSON formatında sıralanmış çalışan bilgileri
- **Dinamik Özellikler**:
  - `FilterEmployees(employees, criteria)`: Özelleştirilebilir filtreleme
  - `EmployeeFilterCriteria` sınıfı: Esnek filtreleme kriterleri

## 🛠️ Teknolojiler

- .NET Framework 4.7.2
- C# 7.0+ (Tuple, LINQ, Pattern Matching)
- XML Parsing (System.Xml.Linq)
- Custom JSON Serialization
- Object-Oriented Design Patterns

## 🚀 Çalıştırma

```bash
dotnet build
dotnet run
```

## 📝 Özellikler

### ✅ Dinamik Tasarım
- Tüm metodlar konfigürasyonlu parametrelerle çalışır
- Varsayılan değerlerle geriye uyumluluk sağlanır
- Esnek filtreleme kriterleri

### ✅ Temiz Kod
- Yorum satırları olmadan temiz kod
- Single Responsibility Principle
- Method extraction ile modüler yapı

### ✅ Tip Güvenliği
- Strongly typed result classes
- Null safety kontrolleri
- Exception handling

### ✅ Performans
- LINQ optimizasyonları
- Memory efficient operations
- Lazy evaluation kullanımı

## 🎯 Kullanım Örnekleri

```csharp
// Class1 - Dinamik kullanım
var result = Class1.FindMaxIncreasingSubarray(numbers);

// Class2 - Özelleştirilmiş sesli harf seti
var sequence = Class2.FindLongestVowelSequence("hello", "aeiou");

// Class3 - Özel filtreleme kriterleri
var criteria = new PersonFilterCriteria 
{ 
    MinAge = 25, 
    Department = "HR" 
};
var filtered = Class3.FilterPeopleFromXml(xmlData, criteria);

// Class4 - Özel çalışan filtreleme
var empCriteria = new EmployeeFilterCriteria
{
    AllowedDepartments = new[] { "IT", "Marketing" },
    MinSalary = 6000m
};
var employees = Class4.FilterEmployees(employeeList, empCriteria);
```
