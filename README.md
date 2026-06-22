# TST-TestingProject

Dieses Projekt wurde für die Einsendeaufgabe **TST-E1: Projektaufgabe Testen** erstellt.

Das Ziel war es, praktische Erfahrung mit Unit-Tests, Test-Driven Development und Mocking zu sammeln. Das Projekt wurde mit **C# / .NET**, **xUnit** und **Moq** umgesetzt.

## Projektstruktur

```text
src/TstTestingProject
tests/TstTestingProject.Tests
docs
```

## A1 – Unit-Tests

Für A1 wurden Unit-Tests für eigenen Code geschrieben. Dafür wurde die Klasse `DiscountCalculator` erstellt.

Getestet wurden:

* ein gültiger Rabatt
* ein Rabatt von 0 Prozent
* ein negativer Preis als Exception-Fall

Der Exception-Test prüft, ob bei einem negativen Preis eine `ArgumentOutOfRangeException` ausgelöst wird.

Wichtige Dateien:

```text
src/TstTestingProject/DiscountCalculator.cs
tests/TstTestingProject.Tests/DiscountCalculatorTests.cs
docs/A1-Unit-Tests.md
```

## A2 – TDD Shopping Cart

Für A2 wurde ein einfacher Warenkorb im TDD-Modus entwickelt.

Dabei wurde der Ablauf **red → green → refactor** verwendet:

* **red**: Zuerst wurde ein Test geschrieben, der fehlschlägt.
* **green**: Danach wurde nur so viel Code geschrieben, dass der Test erfolgreich ist.
* **refactor**: Anschließend wurde der Code verbessert, ohne das Verhalten zu ändern.

Umgesetzte Features:

* Artikel zum Warenkorb hinzufügen
* Gesamtpreis berechnen
* Artikel aus dem Warenkorb entfernen
* ungültige Menge ablehnen

Die Git-History zeigt die einzelnen TDD-Schritte durch getrennte Commits.

Wichtige Dateien:

```text
src/TstTestingProject/ShoppingCart.cs
src/TstTestingProject/CartItem.cs
tests/TstTestingProject.Tests/ShoppingCartTests.cs
docs/A2-TDD-Shopping-Cart.md
```

## A3 – Mocking

Für A3 wurde ein `ShippingService` erstellt. Dieser Service hängt von der Schnittstelle `IShippingApi` ab.

`IShippingApi` stellt einen externen API- oder Netzwerkaufruf dar. Diese Abhängigkeit wurde im Test mit **Moq** gemockt, damit der Test schnell, stabil und unabhängig von einer echten externen Verbindung bleibt.

Wichtige Dateien:

```text
src/TstTestingProject/IShippingApi.cs
src/TstTestingProject/ShippingService.cs
tests/TstTestingProject.Tests/ShippingServiceTests.cs
docs/A3-Mocking.md
```

## AI-Nutzung

AI-Werkzeuge wurden nur unterstützend verwendet, zum Beispiel zum besseren Verständnis der Aufgabenstellung und zur sprachlichen Formulierung einzelner Dokumentationsteile.

Die praktische Umsetzung, das Ausführen der Tests und die Git-Commits wurden selbstständig durchgeführt.

Weitere Informationen befinden sich in:

```text
docs/AI-Nutzung.md
```

## Tests ausführen

Alle Tests können mit folgendem Befehl ausgeführt werden:

```powershell
dotnet test
```

Aktuelles Ergebnis:

```text
8 Tests erfolgreich
0 Tests fehlgeschlagen
```

## Abgabe

Die Abgabe erfolgt über den Link zum GitHub-Repository inklusive vollständiger Git-History.

Die Abgabe ist gemäß Aufgabenstellung in folgende Teile gegliedert:

```text
A1 – Unit-Tests
A2 – TDD Shopping Cart
A3 – Mocking
AI-Nutzung
```
