# Computerconfigurator

`Computerconfigurator` ist eine Konsolenanwendung in C# zur Konfiguration eines PCs auf Basis vordefinierter Hardware-Komponenten. Der Schwerpunkt des Projekts liegt auf objektorientierter Modellierung, Validierung von Abhängigkeiten zwischen Bauteilen und einer klaren Benutzerführung über ein textbasiertes Menü.

## Projektziel

Dieses Projekt wurde umgesetzt, um die Grundlagen der Softwareentwicklung praxisnah anzuwenden:

- Modellierung technischer Domänenobjekte wie Mainboard, CPU, RAM, Grafikkarte, Netzteil, Gehäuse und Festplatte
- Abbildung von Kompatibilitätsregeln zwischen Hardware-Komponenten
- Berechnung des Gesamtpreises einer Konfiguration
- Prüfung, ob ein System auf Basis des Netzteils und der Leistungsaufnahme gestartet werden kann
- Umsetzung einer vollständigen Benutzerinteraktion über eine Konsolenoberfläche

## Funktionen

- Auswahl einzelner PC-Komponenten über ein Menü
- Validierung von Kompatibilität bereits bei der Zuweisung von Komponenten
- Anzeige aller aktuell gewählten Bauteile
- Berechnung des Gesamtpreises
- Prüfung der Stromversorgung beim "Starten" des konfigurierten PCs
- Austausch einzelner Komponenten nachträglich im laufenden Programm

## Technischer Aufbau

Die Anwendung ist als klassisches objektorientiertes Konsolenprojekt aufgebaut.

- `Computer` bündelt den Zustand der aktuellen Konfiguration und enthält die zentrale Geschäftslogik.
- Die Klassen `Mainboard`, `Prozessor`, `Grafikkarte`, `Arbeitsspeicher`, `Festplatte`, `Netzteil` und `Gehaeuse` modellieren die einzelnen Hardware-Komponenten.
- `Menü` steuert die Benutzerführung und die Auswahlprozesse.
- `TestDaten` stellt Beispielkomponenten bereit, mit denen das Programm direkt lauffähig ist.
- `Komponenten` liest zusätzlich CSV-Dateien aus dem Ordner `Daten`.

## Beispiel für umgesetzte Fachlogik

Im Projekt werden mehrere Abhängigkeiten zwischen Komponenten geprüft, unter anderem:

- CPU und Mainboard müssen denselben Sockel verwenden
- RAM und Mainboard müssen dieselbe RAM-Generation unterstützen
- Grafikkarte und Mainboard müssen zur selben PCIe-Generation passen
- Das Gehäuse muss den Formfaktor des Mainboards aufnehmen können
- Die Festplatte muss zu den verfügbaren Anschlüssen des Mainboards passen
- Das Netzteil muss genügend Leistung für Mainboard, CPU und Grafikkarte bereitstellen

## Technologien

- C#
- .NET 8
- Konsolenanwendung
- CSV-Dateien als einfache Datenbasis
- Objektorientierte Programmierung

## Projektstruktur

```text
Computerconfigurator.sln
Computerconfigurator/
|-- Program.cs
|-- Menü.cs
|-- Computer.cs
|-- Mainboard.cs
|-- Prozessor.cs
|-- Grafikkarte.cs
|-- Arbeitsspeicher.cs
|-- Festplatte.cs
|-- Netzteil.cs
|-- Gehaeuse.cs
|-- Komponenten.cs
|-- TestDaten.cs
`-- Daten/
```

## Anwendung starten

Voraussetzungen:

- .NET 8 SDK
- Zugriff auf die Projektabhängigkeit `HelfersHelfer.dll`, die im Projektfile als Referenz eingebunden ist

Start über die Konsole:

```powershell
dotnet run --project .\Computerconfigurator\Computerconfigurator.csproj
```

## Einordnung

Das Projekt zeigt vor allem:

- saubere Zerlegung einer Aufgabenstellung in Klassen und Verantwortlichkeiten
- Umsetzung von Validierungslogik direkt in Properties und Domänenobjekten
- Verständnis für technische Abhängigkeiten in einer fachlichen Modellierung
- Entwicklung einer lauffähigen Benutzeranwendung ohne grafische Oberfläche

Gleichzeitig ist das Projekt bewusst einfach gehalten. Die Datenhaltung ist statisch, es gibt aktuell keine automatisierten Tests und die Benutzeroberfläche ist rein konsolenbasiert. Für eine Weiterentwicklung wären beispielsweise externe Datenquellen, persistente Speicherung von Konfigurationen, Unit-Tests und eine grafische Oberfläche sinnvolle nächste Schritte.

## Zielgruppe dieses Repositories

Dieses Repository soll zukünftigen Personalverantwortlichen und technischen Ansprechpartnern einen kompakten Einblick in meinen Arbeitsstand geben. Es zeigt, dass ich fachliche Regeln in Code übersetzen, Datenmodelle strukturieren und eine vollständige Anwendung von der Eingabe bis zur Validierung umsetzen kann.
