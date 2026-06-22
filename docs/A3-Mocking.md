# A3 – Mocking

Für den Mocking-Teil wurde im Projekt ein `ShippingService` erstellt. Dieser Service berechnet den Gesamtpreis eines Warenkorbs inklusive Versandkosten.

Der `ShippingService` hängt von der Schnittstelle `IShippingApi` ab. Diese Schnittstelle stellt eine externe Versandkosten-Abfrage dar. Eine solche Abhängigkeit ist für Unit-Tests unangenehm, weil ein echter API- oder Netzwerkaufruf langsam, instabil oder nicht immer verfügbar sein kann.

Deshalb wurde `IShippingApi` im Test mit **Moq** gemockt. Der Mock gibt im Test eine feste Versandkosten-Antwort zurück. Dadurch kann der `ShippingService` isoliert getestet werden, ohne eine echte externe Verbindung zu benötigen.

Im Test `CalculateTotalWithShippingAsync_WithMockedShippingApi_ReturnsCartTotalPlusShipping` wird geprüft, ob der Warenkorbwert korrekt mit den gemockten Versandkosten addiert wird. Zusätzlich wird mit `Verify` überprüft, ob die gemockte Methode genau einmal aufgerufen wurde.

Die gemockte Methode ist:

```csharp
IShippingApi.GetShippingCostAsync(...)
```

Begründung für Mocking:

Die Methode wurde gemockt, weil sie in einer realen Anwendung einen externen Dienst oder Netzwerkzugriff darstellen würde. Solche Abhängigkeiten sind für Unit-Tests ungeeignet, da sie langsam, fehleranfällig und abhängig von der Umgebung sein können. Durch den Mock bleibt der Test schnell, stabil und reproduzierbar.
