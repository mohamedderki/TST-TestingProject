# A1 – Unit-Tests

Für A1 wurden Unit-Tests für eigenen Code geschrieben. Als Beispiel wurde die Klasse `DiscountCalculator` erstellt.

Die Klasse enthält die Methode `ApplyDiscount`. Diese Methode berechnet einen reduzierten Preis auf Basis eines ursprünglichen Preises und eines Rabattwertes in Prozent.

Getestet wurden folgende Fälle:

* ein gültiger Rabatt
* ein Rabatt von 0 Prozent
* ein negativer Preis als Fehlerfall

Der Exception-Test prüft, ob bei einem negativen Preis eine `ArgumentOutOfRangeException` ausgelöst wird.

Die Tests befinden sich in der Datei:

`tests/TstTestingProject.Tests/DiscountCalculatorTests.cs`

Der getestete Code befindet sich in der Datei:

`src/TstTestingProject/DiscountCalculator.cs`

Ausgeführt wurden die Tests mit:

```powershell
dotnet test
```

Ergebnis:

Alle Unit-Tests wurden erfolgreich ausgeführt.
