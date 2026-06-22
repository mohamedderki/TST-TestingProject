# A2 – TDD Shopping Cart

Für A2 wurde ein einfacher Warenkorb im TDD-Modus entwickelt.

Dabei wurde für mehrere Features der Zyklus **red → green → refactor** verwendet. Das bedeutet:

* **red**: Zuerst wurde ein Test geschrieben, der noch fehlschlägt.
* **green**: Danach wurde nur so viel Code geschrieben, dass der Test erfolgreich ist.
* **refactor**: Anschließend wurde der Code verbessert, ohne das Verhalten zu ändern.

Umgesetzte Features:

1. Artikel zum Warenkorb hinzufügen
2. Gesamtpreis berechnen
3. Artikel aus dem Warenkorb entfernen
4. Ungültige Menge ablehnen

Die wichtigsten Klassen sind:

* `ShoppingCart`
* `CartItem`

Die Tests befinden sich in:

`tests/TstTestingProject.Tests/ShoppingCartTests.cs`

Der Produktivcode befindet sich in:

`src/TstTestingProject/ShoppingCart.cs`
`src/TstTestingProject/CartItem.cs`

Die Git-History zeigt die einzelnen TDD-Schritte. Beispiele für die Commits sind:

* `A2 red add item test`
* `A2 green implement add item`
* `A2 refactor cart item model`
* `A2 red calculate total test`
* `A2 green implement calculate total`
* `A2 refactor calculate total logic`
* `A2 red remove item test`
* `A2 green implement remove item`
* `A2 refactor remove item logic`
* `A2 red reject invalid quantity test`
* `A2 green reject invalid quantity`
* `A2 refactor invalid quantity validation`

Ergebnis:

Alle Tests wurden erfolgreich mit `dotnet test` ausgeführt.
