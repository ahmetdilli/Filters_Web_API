Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# Filters Web API

ASP.NET Core Web API üzerinde özel action filter kullanýmýný gösteren .NET 9 örnek projesidir. Projede `IActionFilter` uygulanarak controller action'larýnýn çalýþmaya baþlama ve tamamlanma anlarý izlenir; action'ýn çalýþma süresi ölçülerek konsola yazdýrýlýr.

## Ýçindekiler

- [Projenin Amacý](#projenin-amacý)
- [Teknolojiler ve NuGet Baðýmlýlýklarý](#teknolojiler-ve-nuget-baðýmlýlýklarý)
- [Proje Yapýsý](#proje-yapýsý)
- [Action Filter Nasýl Çalýþýr?](#action-filter-nasýl-çalýþýr)
- [Çalýþma Akýþý](#çalýþma-akýþý)
- [Kurulum ve Çalýþtýrma](#kurulum-ve-çalýþtýrma)
- [Filtrenin Kullaným Kapsamý](#filtrenin-kullaným-kapsamý)
- [Önemli Teknik Notlar](#önemli-teknik-notlar)
- [Geliþtirme Önerileri](#geliþtirme-önerileri)
- [Lisans](#lisans)

## Projenin Amacý

Bu proje, ASP.NET Core MVC filter pipeline içindeki action filter aþamasýný uygulamalý olarak göstermek için hazýrlanmýþtýr. `ActionAPIFilter` sýnýfý:

1. Bir action çalýþtýrýlmadan önce `OnActionExecuting` metodunu çalýþtýrýr.
2. `Stopwatch` ile süre ölçümünü baþlatýr.
3. Action tamamlandýktan sonra `OnActionExecuted` metodunu çalýþtýrýr.
4. Toplam geçen süreyi milisaniye cinsinden konsola yazar.

Bu yaklaþým; performans gözlemi, istek günlükleme, ortak doðrulama ve action öncesi/sonrasý iþlemler için temel oluþturur.

## Teknolojiler ve NuGet Baðýmlýlýklarý

| Bileþen | Açýklama |
|---|---|
| .NET 9 | Projenin hedef çalýþma platformudur. |
| ASP.NET Core Web API | HTTP tabanlý API uygulamasýnýn temel framework'üdür. |
| `Microsoft.AspNetCore.Mvc.Filters` | `IActionFilter`, `ActionExecutingContext` ve `ActionExecutedContext` tiplerini saðlar. |
| `System.Diagnostics` | Süre ölçümü için kullanýlan `Stopwatch` sýnýfýný saðlar. |
| `System` | `Console` ve temel .NET tiplerini saðlar. |

### NuGet deðerlendirmesi

Kodda görünen baðýmlýlýklar için ayrýca bir üçüncü taraf NuGet paketi kullanýlmasýna gerek yoktur. `Microsoft.AspNetCore.Mvc.Filters` ASP.NET Core framework'ünün parçasýdýr; `System.Diagnostics` ve `System` ise .NET ile birlikte gelir. Bu nedenle bu örnekte filtre için ayrýca Swashbuckle, Entity Framework Core veya baþka bir harici paket gerekmemektedir.

Projenin kesin paket listesini görmek için proje klasöründe aþaðýdaki komutlar çalýþtýrýlabilir:

dotnet list package

Örtük framework baðýmlýlýklarýný da görmek için:

dotnet list package --include-transitive

## Proje Yapýsý

Filters_Web_API/
??? Filters/
    ??? ActionAPIFilter.cs

### `ActionAPIFilter.cs`

`ActionAPIFilter` sýnýfý `IActionFilter` arayüzünü uygular:

public class ActionAPIFilter : IActionFilter

Sýnýfýn iki yaþam döngüsü metodu vardýr:

- `OnActionExecuting(ActionExecutingContext context)`: Controller action'ý çalýþmadan hemen önce çaðrýlýr. Action adý `context.ActionDescriptor.DisplayName` üzerinden alýnýr ve `Stopwatch` baþlatýlýr.
- `OnActionExecuted(ActionExecutedContext context)`: Action tamamlandýktan sonra çaðrýlýr. `ElapsedMilliseconds` deðeri okunarak geçen süre konsola yazýlýr.

## Action Filter Nasýl Çalýþýr?

ASP.NET Core MVC request pipeline içinde action filter, model binding tamamlandýktan sonra ve controller action'ý çaðrýlmadan hemen önce devreye girer.

Genel akýþ aþaðýdaki gibidir:

HTTP isteði
    ?
Routing
    ?
Model binding ve model validation
    ?
OnActionExecuting
    ?
Controller action
    ?
OnActionExecuted
    ?
HTTP yanýtý

`context` nesnesi üzerinden action hakkýnda bilgi alýnabilir. Örneðin mevcut action'ýn adý, route bilgileri ve action parametreleri incelenebilir.

## Çalýþma Akýþý

Örnek bir istek sýrasýnda konsolda aþaðýdakine benzer kayýtlar görülür:

ActionFilter baþladý.. Filters.Controllers.SampleController.Get
ActionFilter Bitti.. Süre: 12

Buradaki süre, filtre baþlatýldýktan sonra action tamamlanana kadar geçen yaklaþýk süredir ve milisaniye cinsindendir.

## Kurulum ve Çalýþtýrma

### Gereksinimler

- .NET 9 SDK
- Visual Studio 2022 veya .NET CLI
- Proje baðýmlýlýklarýnýn indirilebilmesi için internet baðlantýsý

.NET SDK sürümünü doðrulamak için:

dotnet --version

### Visual Studio ile çalýþtýrma

1. Çözümü Visual Studio 2022 ile açýn.
2. Projeyi baþlangýç projesi olarak seçin.
3. `Ctrl+F5` ile hata ayýklama olmadan veya `F5` ile hata ayýklayarak çalýþtýrýn.
4. Bir API endpoint'ine istek gönderin.
5. Visual Studio içindeki Output penceresinden veya uygulamanýn konsolundan filtre kayýtlarýný izleyin.

### .NET CLI ile çalýþtýrma

Proje dosyasýnýn bulunduðu klasörde:

dotnet restore
dotnet build
dotnet run

Uygulama çalýþtýktan sonra terminalde gösterilen adres üzerinden API endpoint'lerine istek gönderilebilir.

## Filtrenin Kullaným Kapsamý

Bir action filter aþaðýdaki senaryolarda kullanýlabilir:

- Action çalýþma süresinin ölçülmesi
- Ýstek ve yanýt bilgilerinin günlüklenmesi
- Ortak ön koþul kontrolleri
- Yetki veya özel iþ kuralý kontrolleri
- Action çalýþmadan önce kaynak hazýrlanmasý
- Action tamamlandýktan sonra sonuçlarýn iþlenmesi
- Hata veya sonuç durumlarýnýn merkezi olarak izlenmesi

Filtrenin controller veya action seviyesinde etkinleþtirilmesi, projenin `Program.cs` içindeki MVC kayýtlarýna ve filtre kullaným biçimine baðlýdýr. Filtre kayýt yöntemi; doðrudan attribute kullanýmý, controller seviyesinde tanýmlama veya global MVC filtresi olarak ekleme þeklinde olabilir.

## Önemli Teknik Notlar

### `Stopwatch` alanýnýn yaþam döngüsü

Mevcut sýnýfta `Stopwatch` sýnýfý örnek alan olarak tutulmaktadýr. Filtre örneðinin birden fazla istek arasýnda paylaþýlabileceði bir kayýt ömrü kullanýlýrsa ayný `Stopwatch` nesnesi eþzamanlý isteklerde güvenilir sonuç vermeyebilir. Gerçek uygulamalarda her istek için ayrý ölçüm baþlatýlmasý veya ölçüm bilgisinin request scope içinde tutulmasý tercih edilmelidir.

### Konsola yazma

`Console.WriteLine` eðitim ve hýzlý test için yeterlidir. Üretim ortamýnda ASP.NET Core'un `ILogger<T>` altyapýsý kullanýlmalýdýr. Böylece log seviyesi, hedef saðlayýcý, yapýlandýrma ve merkezi log toplama desteði elde edilir.

### Milisaniye ölçümünün sýnýrlarý

`ElapsedMilliseconds` okunabilir bir ölçümdür; ancak çok kýsa iþlemler için daha yüksek hassasiyet gerekirse `Elapsed.TotalMilliseconds` veya uygun bir `Stopwatch` ölçümü kullanýlabilir. Performans karþýlaþtýrmalarýnda tek bir istek yerine birden fazla örnek deðerlendirilmelidir.

### Exception durumu

Action bir exception ile sonlanýrsa `OnActionExecuted` yine pipeline davranýþýna göre çaðrýlabilir; ancak hata bilgisi `ActionExecutedContext.Exception` üzerinden kontrol edilmelidir. Üretim uygulamalarýnda exception yönetimi için merkezi exception middleware'i veya uygun bir exception filter kullanýlmalýdýr.

## Geliþtirme Önerileri

- `Console.WriteLine` yerine `ILogger<ActionAPIFilter>` kullanýn.
- Süre, action adý, HTTP metodu ve route bilgilerini yapýlandýrýlmýþ log olarak yazýn.
- Her request için ayrý bir `Stopwatch` oluþturun.
- Filtreyi dependency injection üzerinden kaydedin.
- Ölçüm sonuçlarýný bir telemetry sistemine aktarýn.
- Filtrenin normal tamamlanma ve exception senaryolarýný test edin.
- Hassas request veya response verilerini loglamaktan kaçýnýn.

## Lisans

Bu bölüm proje için ayrýca bir lisans belgesi eklendiðinde güncellenmelidir.

This version maintains the original structure while ensuring clarity and coherence throughout the document. Each section is clearly defined, and the content flows logically from one topic to the next.