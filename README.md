# Laboration 2 – Concert Booking

## Projektbeskrivning

Projektet är ett konsertbokningssystem utvecklat med .NET MAUI och ASP.NET Core Web API. Applikationen gör det möjligt för användare att:

- Visa tillgängliga konserter och deras beskrivningar.
- Visa konserternas tillhörande spelningar med datum, tid och plats.
- Se hur många bokningar som finns för varje konsert och spelning.
- Boka en spelning genom att ange namn och e-postadress.
- Visa och avboka befintliga bokningar.

Applikationen består av tre separata projekt:

| Projekt | Beskrivning |
|---|---|
| ConcertBooking.MAUI | Mobilapplikationens gränssnitt, utvecklat med .NET MAUI och MVVM. |
| ConcertBooking.API | ASP.NET Core Web API som hanterar HTTP-anrop och applikationens logik. |
| ConcertBooking.Data | Datalager med Entity Framework Core, SQL Server, Repository och Unit of Work. |

## Tekniker

- C# och .NET 10
- .NET MAUI
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- CommunityToolkit.Mvvm
- REST API och Data Transfer Objects (DTOs)

## Databas

Applikationen använder SQL Server LocalDB som databas och Entity Framework Core för dataåtkomst.

### Databaskonfiguration

Databasens connection string finns i:

`ConcertBooking.API/appsettings.json`

Standardkonfigurationen är:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ConcertBookingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

Om du vill använda en annan databas eller instans ändrar du connection string här.

SQL Server LocalDB behöver vara installerat på datorn.

### Skapa databasen

Databasen skapas automatiskt när API:et startas.

I `ConcertBooking.API/Program.cs` körs följande kod vid uppstart:

```csharp
await context.Database.MigrateAsync();

await SeedData.SeedAsync(context);
```

Detta innebär att:

1. Entity Framework Core kontrollerar och applicerar eventuella väntande migrationer.
2. Databasen och dess tabeller skapas om de inte redan finns.
3. SeedData lägger in exempeldata om databasen saknar fördefinierade konserter.

Det krävs därför ingen manuell databasskapning innan applikationen startas.

## Starta projektet i Visual Studio

**Viktigt:** ASP.NET Core Web API måste startas för att MAUI-applikationen ska kunna hämta och skicka information. API:et behöver därför köras samtidigt som mobilapplikationen.

### 1. Konfigurera Startup Projects

1. Öppna lösningen `Laboration 2 Rasmus Serrestam.slnx` i Visual Studio.
2. Högerklicka på Solution i Solution Explorer.
3. Välj **Configure Startup Projects...**.
4. Välj **Multiple startup projects**.
5. Konfigurera projekten enligt följande:

| Projekt | Action |
|---|---|
| ConcertBooking.API | Start |
| ConcertBooking.MAUI | Start |

Se till att `ConcertBooking.API` ligger före `ConcertBooking.MAUI` i listan.

### 2. Välj Android-emulator

För `ConcertBooking.MAUI` väljer du önskad Android-emulator som **Debug Target**, exempelvis din Pixel-emulator.

Inställningarna ska alltså vara:

- ConcertBooking.API – Action: Start
- ConcertBooking.MAUI – Action: Start
- ConcertBooking.MAUI – Debug Target: Din Android-emulator

Klicka på Apply och sedan OK.

### 3. Kontrollera Configuration Manager

Innan du startar applikationen behöver du kontrollera att MAUI-projektet är konfigurerat för deployment.

1. Öppna menyn **Build** i Visual Studio.
2. Välj **Configuration Manager**.
3. Kontrollera att rätt konfiguration, exempelvis Debug, är vald.
4. Kontrollera att rutan **Deploy** är ikryssad för `ConcertBooking.MAUI`.

Detta behövs för att Visual Studio ska kunna installera och starta MAUI-applikationen på Android-emulatorn.

### 4. Starta applikationen

När inställningarna är klara väljer du Start (F5) i Visual Studio.

Visual Studio startar då både API-projektet och MAUI-applikationen.

API:et startas först och MAUI-applikationen använder sedan API:et för att hämta och skicka information.

## API-konfiguration

API:ets portar konfigureras i:

`ConcertBooking.API/Properties/launchSettings.json`

Standardkonfigurationen använder följande portar:

| Protokoll | Adress | Port |
|---|---|---|
| HTTP | http://localhost | 5148 |
| HTTPS | https://localhost | 7237 |

Om portarna ändras behöver även API-adressen i MAUI-applikationen uppdateras.

### Ändra API-adress i MAUI

API-adressen som mobilapplikationen kommunicerar med konfigureras i:

`ConcertBooking.MAUI/MauiProgram.cs`

Nuvarande konfiguration:

```csharp
#if ANDROID
builder.Services.AddSingleton(
    new HttpClient
    {
        BaseAddress = new Uri("http://10.0.2.2:5148/")
    });
#else
builder.Services.AddSingleton(
    new HttpClient
    {
        BaseAddress = new Uri("https://localhost:7237/")
    });
#endif
```

**Förklaring:**

- Android använder `10.0.2.2` för att nå datorns localhost från Android-emulatorn.
- Windows använder `localhost` direkt.
- Portnumret måste överensstämma med API-projektets konfiguration i `launchSettings.json`.

Om API-portarna ändras måste motsvarande adress uppdateras i `MauiProgram.cs`.

**Observera:** Android-konfigurationen använder HTTP i utvecklingsmiljön. API:et måste därför tillåta HTTP-kommunikation för att emulatorn ska kunna ansluta.

## Felsökning

Om MAUI-applikationen inte kan ansluta till API:et:

1. Kontrollera att `ConcertBooking.API` har startats.
2. Kontrollera att API:et använder rätt port.
3. Kontrollera att adressen i `MauiProgram.cs` överensstämmer med API-konfigurationen.
4. Kontrollera att Android-emulatorn är igång.
5. Kontrollera att SQL Server LocalDB är installerat och att databasen kan skapas.

Om databasen inte skapas automatiskt, kontrollera felmeddelandena i API-projektets Output-fönster.
