# AI-Nutzung

Für diese Einsendeaufgabe wurden AI-Werkzeuge unterstützend verwendet. Die AI wurde vor allem genutzt, um die Aufgabenstellung besser zu verstehen, mögliche Arbeitsschritte zu strukturieren und einzelne Formulierungen für die Dokumentation zu verbessern.

## Prompt

Ein beispielhafter Prompt war:

```text
Erkläre mir die Aufgabe TST-E1 und welche Teile praktisch umgesetzt werden müssen.
```

Ein weiterer Prompt war:

```text
Warum eignet sich ein externer API-Aufruf als Beispiel für Mocking?
```

## AI-Ausgabe

Die AI erklärte, dass die Aufgabe aus drei praktischen Teilen besteht: Unit-Tests, ein Shopping-Cart-Beispiel im TDD-Modus und entweder Mocking oder Mutation Testing. Außerdem wurde erklärt, dass beim TDD-Teil die Git-History den Ablauf red → green → refactor zeigen soll.

Für den Mocking-Teil wurde als Idee eine externe Abhängigkeit vorgeschlagen, zum Beispiel ein API- oder Netzwerkaufruf.

## Eigene Kritik

Die AI war hilfreich, um die Aufgabe schneller zu verstehen. Die praktische Umsetzung wurde jedoch manuell durchgeführt. Das Projekt wurde selbst angelegt, die Tests wurden lokal ausgeführt und die Git-Commits wurden bewusst einzeln erstellt.

Wichtig war mir, dass die TDD-Schritte wirklich nachvollziehbar bleiben. Deshalb wurden fehlschlagende Tests, minimale Implementierungen und Refactorings getrennt committed.

Außerdem wurden die Ergebnisse mit `dotnet test` überprüft. Dadurch wurde kontrolliert, ob die Tests tatsächlich erfolgreich laufen.

## Ergebnis

Die AI wurde nur als Hilfsmittel verwendet. Die Umsetzung, Prüfung und Bewertung der Ergebnisse erfolgte selbstständig.
