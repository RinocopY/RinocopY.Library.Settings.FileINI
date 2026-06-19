# RinocopY.Library.Settings.FileINI

## Deutsche Fassung

### Beschreibung

**RinocopY.Library.Settings.FileINI** speichert RinocopY-Settings in einer INI-Datei. Die Bibliothek kann komplette Settings-Dateien laden und speichern, einzelne KeyPaths und Werte gezielt bearbeiten und denselben Inhalt optional verschlüsselt ablegen.

Das INI-Format ist für einfache textbasierte Konfigurationsdateien gedacht. Die Bibliothek bildet die logischen KeyPaths und Werte auf eine klare INI-Struktur ab.

### Technische Daten

| Eigenschaft | Wert |
|---|---|
| Zielframework | .NET Framework 4.8 |
| Programmiersprache | Visual Basic .NET |
| Hersteller | Severino Remus / RinocopY |

### Autor

Copyright (c) 2026 Severino Remus / RinocopY.

### Lizenz

Die Nutzung richtet sich nach der Datei `LICENSE.md` im Repository.

### Grundkonzept

Die Datei ist das dauerhafte Speicherformat. Beim Laden wird die Datei in das gemeinsame Settings-Dictionary übertragen. Beim Speichern wird ein Dictionary wieder in das INI-Format geschrieben. Dadurch kann derselbe Einstellungsbestand zwischen FileINI, FileJSON, FileXML, Registry und Buffer übertragen werden.

### Datenmodell

Die Settings-Projekte verwenden gemeinsam diese Dictionary-Struktur:

```vb
Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))
```

Die erste Ebene ist der logische KeyPath. Die zweite Ebene ist der ValueName. Die dritte Ebene enthält die beiden festen Einträge `Data` und `Type`.

```text
KeyPath
  ValueName
    Data = Wertdaten
    Type = Werttyp als Text
```

Der Root-KeyPath `\` steht für die oberste Ebene des jeweiligen Speicherbereichs. Unterpfade werden mit Backslashes geschrieben, zum Beispiel `\App\Window`. Ein absoluter KeyPath mit abschließendem Backslash wird auf dieselbe eindeutige Form ohne abschließenden Backslash normalisiert.

### Funktionsübersicht

- Erstellen, Löschen, Prüfen und Leeren einer INI-Datei.
- Laden und Speichern eines vollständigen Settings-Dictionaries.
- Verschlüsseltes Laden und Speichern mit RSEV1-Container.
- Umwandeln zwischen offener und verschlüsselter Speicherung.
- Anlegen, Löschen und Prüfen logischer KeyPaths.
- Setzen, Lesen, Löschen und Prüfen einzelner Werte.
- Auslesen von Wertnamen, Wertanzahl, Unterkeynamen und Unterkeyanzahl.

### Öffentliche Funktionen

#### FileINI.Create

Erstellt eine neue leere INI-Datei am angegebenen Dateipfad. Die Funktion ist für den gezielten Neuaufbau eines Speicherorts gedacht.

#### FileINI.Delete

Löscht die angegebene INI-Datei. Die Funktion verändert keine anderen Dateien und meldet über das Ergebnis-Enum, ob die Datei gelöscht werden konnte.

#### FileINI.Exists

Prüft, ob die angegebene INI-Datei vorhanden ist.

#### FileINI.Clear

Leert die vorhandene INI-Datei und setzt sie auf eine gültige leere Settings-Struktur zurück.

#### FileINI.Load

Liest die komplette INI-Datei und gibt den Inhalt als gemeinsames Settings-Dictionary zurück. Die Datei bleibt dadurch in ein anderes Speicherformat übertragbar, weil das Dictionary unabhängig vom Dateiformat aufgebaut ist.

#### FileINI.Save

Schreibt ein vollständiges Settings-Dictionary in die INI-Datei. Der vorhandene Dateiinhalt wird durch die übergebene Dictionary-Struktur ersetzt.

#### FileINI.LoadEncrypted

Liest einen verschlüsselten Settings-Block aus der Datei, prüft und entschlüsselt ihn mit dem angegebenen Schlüssel und gibt danach wieder das gemeinsame Settings-Dictionary zurück.

#### FileINI.SaveEncrypted

Serialisiert ein Settings-Dictionary, verschlüsselt es und speichert es als verschlüsselten Settings-Block. Der Name des verschlüsselten Blocks wird über `_EncryptedValueName_` festgelegt.

#### FileINI.Encrypt

Lädt vorhandene offene Settings aus der Datei und speichert dieselben Daten anschließend verschlüsselt. Diese Funktion ist für die Umstellung einer offenen Datei auf verschlüsselte Speicherung gedacht.

#### FileINI.Decrypt

Lädt vorhandene verschlüsselte Settings aus der Datei und speichert dieselben Daten anschließend wieder offen. Diese Funktion ist für die Rückumstellung von verschlüsselter auf offene Speicherung gedacht.

### Key-Funktionen

#### FileINI.Key.Create

Erstellt einen logischen KeyPath. Fehlende Zwischenpfade werden dabei mit angelegt, damit ein Unterpfad vollständig erreichbar ist.

#### FileINI.Key.Delete

Löscht einen KeyPath nur dann, wenn dieser keine Unterkeys mehr enthält. Damit wird verhindert, dass versehentlich eine komplette Struktur entfernt wird.

#### FileINI.Key.DeleteTree

Löscht einen KeyPath inklusive aller darunterliegenden Unterkeys und Werte. Diese Funktion ist für bewusstes Entfernen eines ganzen Zweigs gedacht.

#### FileINI.Key.Exists

Prüft, ob ein KeyPath vorhanden ist.

#### FileINI.Key.GetSubKeyNames

Gibt die Namen der direkten Unterkeys eines KeyPath zurück. Es werden nur direkte Kinder geliefert, nicht die komplette Baumstruktur.

#### FileINI.Key.GetSubKeyCount

Gibt die Anzahl der direkten Unterkeys eines KeyPath zurück.

### Value-Funktionen

#### FileINI.Value.Set

Erstellt oder überschreibt einen Wert unter einem KeyPath. Dabei werden die Wertdaten unter `Data` und der Werttyp unter `Type` gespeichert.

#### FileINI.Value.Get

Liest die Wertdaten eines vorhandenen Wertes aus und gibt den gespeicherten Inhalt zurück.

#### FileINI.Value.GetValueKind

Liest den gespeicherten Werttyp eines vorhandenen Wertes aus.

#### FileINI.Value.Delete

Löscht einen einzelnen Wert unter einem KeyPath, ohne den KeyPath selbst zu entfernen.

#### FileINI.Value.Exists

Prüft, ob ein bestimmter Wert unter einem KeyPath vorhanden ist.

#### FileINI.Value.GetValueNames

Gibt die Namen aller Werte zurück, die direkt unter einem KeyPath gespeichert sind.

#### FileINI.Value.GetValueCount

Gibt die Anzahl der Werte zurück, die direkt unter einem KeyPath gespeichert sind.

### Werttypen

Die unterstützten Werttypen sind `String`, `ExpandString`, `DWord`, `QWord`, `Binary` und `MultiString`. Die Typbezeichnung wird im Dictionary als Text unter `Type` gespeichert, damit die Daten zwischen den Settings-Projekten austauschbar bleiben.

### Verschlüsselung

Die verschlüsselten Funktionen verwenden den Containerpräfix `RSEV1`. Der Container enthält Salt, Initialisierungsvektor, Chiffretext und HMAC. Dadurch kann geprüft werden, ob die verschlüsselten Daten unverändert sind und mit dem richtigen Schlüssel entschlüsselt wurden.

### Praxisbeispiel

Ein typischer Einsatzfall ist das Anlegen einer einfachen Konfigurationsdatei, das Setzen einzelner Werte und das spätere Laden der vollständigen Struktur als Dictionary.

```vb
Dim _FilePath_ As String = "C:\Temp\Demo.ini"
Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

FileINI.Create(_FilePath_)
FileINI.Key.Create(_FilePath_, "\App\Window")
FileINI.Value.Set(_FilePath_, "\App\Window", "Width", 1024, FileINI.ValueKind.DWord)
FileINI.Value.Set(_FilePath_, "\App\Window", "Title", "Demo", FileINI.ValueKind.[String])

_Settings_ = FileINI.Load(_FilePath_)
```

Wenn die gesamte Struktur bereits als Dictionary vorliegt, kann sie mit `Save` vollständig in die INI-Datei geschrieben werden. Für sensible Inhalte stehen die verschlüsselten Funktionen mit dem RSEV1-Containerformat zur Verfügung.

### Fehler- und Rückgabeverhalten

Datei-, Key- und Value-Funktionen, die etwas verändern, geben eigene Result-Enums zurück. Dadurch lassen sich typische Zustände wie Erfolg, ungültiger Dateipfad, ungültiger KeyPath, fehlende Datei, fehlender Wert oder allgemeiner Fehler gezielt unterscheiden.

`Load` gibt ein vollständiges Settings-Dictionary zurück. Wenn die Datei fehlt oder leer ist, wird eine leere Konfigurationsstruktur initialisiert und ein leeres Dictionary zurückgegeben. Bei echten Fehlern, beschädigten Daten oder nicht auswertbaren verschlüsselten Inhalten wird `Nothing` zurückgegeben. Lesende Value-Funktionen geben den angefragten Wert, eine Liste, eine Anzahl, einen ValueKind oder `Nothing` zurück.

### Hinweise

Das geladene Dictionary ist formatunabhängig. Ein mit FileINI.Load geladener Inhalt kann deshalb an ein anderes Settings-Projekt übergeben und dort gespeichert werden.

---

## English Version

### Description

**RinocopY.Library.Settings.FileINI** stores RinocopY settings in a INI file. The library can load and save complete settings files, edit individual KeyPaths and values, and optionally store the same content encrypted.

The INI format is intended for simple text-based configuration files. The library maps logical KeyPaths and values to a clear INI structure.

### Technical data

| Property | Value |
|---|---|
| Target framework | .NET Framework 4.8 |
| Programming language | Visual Basic .NET |
| Publisher | Severino Remus / RinocopY |

### Author

Copyright (c) 2026 Severino Remus / RinocopY.

### License

Usage is governed by the `LICENSE.md` file in the repository.

### Basic concept

The file is the persistent storage format. Loading converts the file into the shared settings dictionary. Saving writes a dictionary back into the INI format. This allows the same settings content to be transferred between FileINI, FileJSON, FileXML, Registry and Buffer.

### Data model

The settings projects share this dictionary structure:

```vb
Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))
```

The first level is the logical KeyPath. The second level is the ValueName. The third level contains the two fixed entries `Data` and `Type`.

```text
KeyPath
  ValueName
    Data = value data
    Type = value type as text
```

The root KeyPath `\` represents the top level of the selected storage area. Subpaths use backslashes, for example `\App\Window`. An absolute KeyPath with a trailing backslash is normalized to the same unique form without the trailing backslash.

### Function overview

- Create, delete, check and clear a INI file.
- Load and save a complete settings dictionary.
- Encrypted loading and saving with an RSEV1 container.
- Convert between plain and encrypted storage.
- Create, delete and check logical KeyPaths.
- Set, read, delete and check individual values.
- Read value names, value counts, subkey names and subkey counts.

### Public functions

#### FileINI.Create

Creates a new empty INI file at the specified file path. The function is intended for deliberately creating a new storage location.

#### FileINI.Delete

Deletes the specified INI file. The function does not modify other files and reports the result through its result enum.

#### FileINI.Exists

Checks whether the specified INI file exists.

#### FileINI.Clear

Clears the existing INI file and resets it to a valid empty settings structure.

#### FileINI.Load

Reads the complete INI file and returns its content as the shared settings dictionary. This keeps the data transferable to another storage format because the dictionary is independent of the file format.

#### FileINI.Save

Writes a complete settings dictionary to the INI file. The existing file content is replaced by the supplied dictionary structure.

#### FileINI.LoadEncrypted

Reads an encrypted settings block from the file, verifies and decrypts it with the supplied key, and returns the shared settings dictionary.

#### FileINI.SaveEncrypted

Serializes a settings dictionary, encrypts it, and stores it as an encrypted settings block. The encrypted block name is defined by `_EncryptedValueName_`.

#### FileINI.Encrypt

Loads existing plain settings from the file and stores the same data encrypted. This function is intended for converting a plain file to encrypted storage.

#### FileINI.Decrypt

Loads existing encrypted settings from the file and stores the same data plain again. This function is intended for converting encrypted storage back to plain storage.

### Key functions

#### FileINI.Key.Create

Creates a logical KeyPath. Missing intermediate paths are created as well so a subpath becomes fully reachable.

#### FileINI.Key.Delete

Deletes a KeyPath only when it no longer contains subkeys. This prevents accidentally removing a complete structure.

#### FileINI.Key.DeleteTree

Deletes a KeyPath including all nested subkeys and values. This function is intended for deliberately removing an entire branch.

#### FileINI.Key.Exists

Checks whether a KeyPath exists.

#### FileINI.Key.GetSubKeyNames

Returns the names of the direct subkeys of a KeyPath. Only direct children are returned, not the complete tree.

#### FileINI.Key.GetSubKeyCount

Returns the number of direct subkeys of a KeyPath.

### Value functions

#### FileINI.Value.Set

Creates or overwrites a value below a KeyPath. The value data is stored under `Data` and the value type under `Type`.

#### FileINI.Value.Get

Reads and returns the data of an existing value.

#### FileINI.Value.GetValueKind

Reads the stored type of an existing value.

#### FileINI.Value.Delete

Deletes a single value below a KeyPath without removing the KeyPath itself.

#### FileINI.Value.Exists

Checks whether a specific value exists below a KeyPath.

#### FileINI.Value.GetValueNames

Returns all value names that are stored directly below a KeyPath.

#### FileINI.Value.GetValueCount

Returns the number of values stored directly below a KeyPath.

### Value types

The supported value types are `String`, `ExpandString`, `DWord`, `QWord`, `Binary` and `MultiString`. The type name is stored as text under `Type` so the data remains interchangeable between the settings projects.

### Encryption

The encrypted functions use the container prefix `RSEV1`. The container contains salt, initialization vector, ciphertext and HMAC. This allows checking whether the encrypted data is unchanged and was decrypted with the correct key.

### Practical example

A typical use case is creating a simple configuration file, setting individual values and later loading the complete structure as a dictionary.

```vb
Dim _FilePath_ As String = "C:\Temp\Demo.ini"
Dim _Settings_ As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, Object)))

FileINI.Create(_FilePath_)
FileINI.Key.Create(_FilePath_, "\App\Window")
FileINI.Value.Set(_FilePath_, "\App\Window", "Width", 1024, FileINI.ValueKind.DWord)
FileINI.Value.Set(_FilePath_, "\App\Window", "Title", "Demo", FileINI.ValueKind.[String])

_Settings_ = FileINI.Load(_FilePath_)
```

When the complete structure already exists as a dictionary, it can be written to the INI file with `Save`. For sensitive content, the encrypted functions use the RSEV1 container format.

### Error and result behavior

File, key and value functions that modify data return dedicated result enums. This allows typical states such as success, invalid file path, invalid key path, missing file, missing value or general error to be handled explicitly.

`Load` returns a complete settings dictionary. If the file is missing or empty, an empty configuration structure is initialized and an empty dictionary is returned. Real errors, damaged data or encrypted content that cannot be evaluated return `Nothing`. Read value functions return the requested value, a list, a count, a ValueKind or `Nothing`.

### Notes

The loaded dictionary is independent of the storage format. Content loaded with FileINI.Load can therefore be passed to another settings project and saved there.